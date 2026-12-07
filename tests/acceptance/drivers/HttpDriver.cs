using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;

namespace Piranha.Acceptance.Drivers
{
    /// <summary>
    /// Layer 3: the HTTP driver. The only place that talks to the running
    /// RazorWeb site, or to an in-process Web API host; the DSL sees only the
    /// observed status and body.
    /// </summary>
    public sealed class HttpDriver : IAcceptanceDriver, IDisposable
    {
        /// <summary>Observation key holding the HTTP status code.</summary>
        public const string StatusKey = "status";

        /// <summary>Observation key holding the response body.</summary>
        public const string BodyKey = "body";

        /// <summary>Observation key holding the response media type, e.g. application/rss+xml (absent when the response names none).</summary>
        public const string ContentTypeKey = "contentType";

        private static readonly HttpClient Client = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };

        /// <summary>Action seeding an archive page in the in-process host (parameters: title, optional slug; observes archiveId, archiveSlug, archivePermalink).</summary>
        public const string CreateArchiveAction = "CreateArchive";

        /// <summary>Action seeding a post in the in-process host (parameters: archiveId, title; optional published (null = draft, WebApiTestHost.FarFuture = future-dated), blockText, excerpt, category, slug, tags, permission; observes postId).</summary>
        public const string CreatePostAction = "CreatePost";

        /// <summary>Action seeding a comment on a post in the in-process host (parameters: postId, approved, created, author; optional body, email, url, userId, ipAddress, userAgent; observes commentId).</summary>
        public const string CreateCommentAction = "CreateComment";

        /// <summary>Action setting the CommentsPageSize setting in the in-process host (parameter: pageSize).</summary>
        public const string SetCommentsPageSizeAction = "SetCommentsPageSize";

        /// <summary>Action setting the CommentsApprove setting in the in-process host (parameter: approve).</summary>
        public const string SetCommentsApproveAction = "SetCommentsApprove";

        /// <summary>Action reading every stored comment of a post (parameter: postId; observes comments as IReadOnlyList of Piranha.Models.Comment).</summary>
        public const string GetStoredCommentsAction = "GetStoredComments";

        /// <summary>Action submitting a comment through the post page model, then viewing the page twice (parameters: postId, author, email, body, optional remoteIpAddress, userAgent; observes page as PageCommentResult).</summary>
        public const string SubmitPageCommentAction = "SubmitPageComment";

        /// <summary>Action reading a post's CommentCount (parameter: postId; observes commentCount).</summary>
        public const string GetCommentCountAction = "GetCommentCount";

        /// <summary>Action registering comment hooks (optional parameters: onValidate, onAfterSave as Action of Piranha.Models.Comment).</summary>
        public const string RegisterCommentHooksAction = "RegisterCommentHooks";

        /// <summary>Action clearing the comment hooks registered through RegisterCommentHooks.</summary>
        public const string ClearCommentHooksAction = "ClearCommentHooks";

        /// <summary>Action reading the previous and next post the post page model offers (parameters: postId, readerHoldsMembers; observes page as AdjacentPageResult).</summary>
        public const string AdjacentPostsOnPageAction = "AdjacentPostsOnPage";

        /// <summary>Action reading the permalink of a post (parameter: postId; observes permalink, e.g. /blog/my-post).</summary>
        public const string GetPostPermalinkAction = "GetPostPermalink";

        private readonly string _baseUrl;
        private readonly HttpClient _client;
        private readonly WebApiTestHost _host;
        private IDisposable _commentHooks;

        /// <summary>Creates a driver over the SUT base URL (AURA_ACCEPTANCE_BASE_URL, default http://localhost:5080).</summary>
        public HttpDriver()
        {
            _baseUrl = (Environment.GetEnvironmentVariable("AURA_ACCEPTANCE_BASE_URL") ?? "http://localhost:5080").TrimEnd('/');
            _client = Client;
        }

        private HttpDriver(WebApiTestHost host)
        {
            _baseUrl = host.BaseAddress;
            _host = host;
            _client = host.Client;
        }

        /// <summary>
        /// Creates a driver over an in-process Web API host (Piranha, its Web API and SQLite, no running site).
        /// </summary>
        /// <param name="allowAnonymousAccess">Whether the Web API serves callers without the API permission.</param>
        /// <param name="callerHasPermission">Whether the calling user holds the post API permission.</param>
        /// <param name="siteRouting">Whether Piranha's RoutingMiddleware serves archive pages too (off by default).</param>
        /// <param name="baseAddress">The scheme and host requests are made to, e.g. https://example.org.</param>
        /// <param name="routingOptions">Configures the RoutingMiddleware options (e.g. UseFeedRouting); null keeps the defaults.</param>
        /// <param name="echoRoutedRequest">Whether a request routing did not answer is answered with the routed path and query as plain text.</param>
        /// <param name="callerHoldsMembersPermission">Whether the caller holds the <see cref="WebApiTestHost.MembersPermission"/> public permission.</param>
        /// <param name="renderSitePages">Whether the host renders the RazorWeb example's compiled Razor pages for routed permalinks (turns site routing on).</param>
        /// <returns>The driver; dispose it to stop the host.</returns>
        public static HttpDriver InProcess(
            bool allowAnonymousAccess = true,
            bool callerHasPermission = false,
            bool siteRouting = false,
            string baseAddress = WebApiTestHost.DefaultBaseAddress,
            Action<Piranha.AspNetCore.RoutingOptions> routingOptions = null,
            bool echoRoutedRequest = false,
            bool callerHoldsMembersPermission = false,
            bool renderSitePages = false) =>
            new HttpDriver(WebApiTestHost.Start(
                allowAnonymousAccess, callerHasPermission, siteRouting, baseAddress, routingOptions, echoRoutedRequest, callerHoldsMembersPermission, renderSitePages));

        /// <summary>Stops the in-process host, if this driver owns one.</summary>
        public void Dispose()
        {
            _commentHooks?.Dispose();
            _host?.Dispose();
        }

        /// <summary>Gets a page of the site.</summary>
        /// <param name="target">The site-relative path, e.g. /blog.</param>
        /// <returns>The observation: status, body and, when the response names one, the media type.</returns>
        public Result Fetch(string target)
        {
            try
            {
                var response = _client.GetAsync(_baseUrl + target).GetAwaiter().GetResult();
                var body = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                var observation = new Dictionary<string, object> { [StatusKey] = (int)response.StatusCode, [BodyKey] = body };
                var mediaType = response.Content.Headers.ContentType?.MediaType;
                if (mediaType != null)
                {
                    observation[ContentTypeKey] = mediaType;
                }
                return new Result(response.IsSuccessStatusCode, observation);
            }
            catch (HttpRequestException ex)
            {
                return new Result(false, new Dictionary<string, object> { ["error"] = ex.Message });
            }
        }

        /// <summary>Posts a JSON body to a path of the site.</summary>
        /// <param name="target">The site-relative path, e.g. /api/post/comments/{id}.</param>
        /// <param name="json">The JSON request body.</param>
        /// <returns>The observation: status, body and, when the response names one, the media type.</returns>
        public Result PostJson(string target, string json) => PostJson(target, json, null);

        /// <summary>Posts a JSON body with extra request headers (e.g. User-Agent, or WebApiTestHost.RemoteIpHeader on the in-process host).</summary>
        /// <param name="target">The site-relative path.</param>
        /// <param name="json">The JSON request body.</param>
        /// <param name="headers">The headers to send, or null for none.</param>
        /// <returns>The observation: status, body and, when the response names one, the media type.</returns>
        public Result PostJson(string target, string json, IReadOnlyDictionary<string, string> headers)
        {
            try
            {
                using (var content = new StringContent(json, Encoding.UTF8, "application/json"))
                using (var request = new HttpRequestMessage(HttpMethod.Post, _baseUrl + target) { Content = content })
                {
                    if (headers != null)
                    {
                        foreach (var header in headers)
                        {
                            request.Headers.TryAddWithoutValidation(header.Key, header.Value);
                        }
                    }
                    var response = _client.SendAsync(request).GetAwaiter().GetResult();
                    var body = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                    var observation = new Dictionary<string, object> { [StatusKey] = (int)response.StatusCode, [BodyKey] = body };
                    var mediaType = response.Content.Headers.ContentType?.MediaType;
                    if (mediaType != null)
                    {
                        observation[ContentTypeKey] = mediaType;
                    }
                    return new Result(response.IsSuccessStatusCode, observation);
                }
            }
            catch (HttpRequestException ex)
            {
                return new Result(false, new Dictionary<string, object> { ["error"] = ex.Message });
            }
        }

        /// <summary>Runs a named seeding operation against the in-process host; the running site has none.</summary>
        /// <param name="action">The operation: CreateArchive, CreatePost, CreateComment or SetCommentsPageSize.</param>
        /// <param name="parameters">The arguments.</param>
        /// <returns>The observation, or a failed result for an unknown operation.</returns>
        public Result Exec(string action, IReadOnlyDictionary<string, object> parameters)
        {
            if (_host != null && action == CreateArchiveAction)
            {
                var id = _host.CreateArchive(
                    (string)parameters["title"],
                    Optional<string>(parameters, "slug"),
                    !parameters.TryGetValue("published", out var pub) || (bool)pub,
                    Optional<string>(parameters, "permission"));
                return new Result(true, new Dictionary<string, object>
                {
                    ["archiveId"] = id,
                    ["archiveSlug"] = _host.GetArchiveSlug(id),
                    ["archivePermalink"] = _host.GetArchivePermalink(id)
                });
            }
            if (_host != null && action == CreatePostAction)
            {
                var id = _host.CreatePost(
                    (Guid)parameters["archiveId"],
                    (string)parameters["title"],
                    Optional<DateTime?>(parameters, "published"),
                    Optional<string>(parameters, "blockText"),
                    Optional<string>(parameters, "excerpt"),
                    Optional<string>(parameters, "category"),
                    Optional<string>(parameters, "slug"),
                    Optional<IEnumerable<string>>(parameters, "tags"),
                    Optional<string>(parameters, "permission"),
                    Optional<bool?>(parameters, "enableComments"),
                    Optional<int?>(parameters, "closeCommentsAfterDays"));
                return new Result(true, new Dictionary<string, object> { ["postId"] = id });
            }
            if (_host != null && action == CreateCommentAction)
            {
                var id = _host.CreateComment(
                    (Guid)parameters["postId"],
                    (bool)parameters["approved"],
                    (DateTime)parameters["created"],
                    (string)parameters["author"],
                    Optional<string>(parameters, "body"),
                    Optional<string>(parameters, "email"),
                    Optional<string>(parameters, "url"),
                    Optional<string>(parameters, "userId"),
                    Optional<string>(parameters, "ipAddress"),
                    Optional<string>(parameters, "userAgent"));
                return new Result(true, new Dictionary<string, object> { ["commentId"] = id });
            }
            if (_host != null && action == SetCommentsPageSizeAction)
            {
                _host.SetCommentsPageSize((int)parameters["pageSize"]);
                return new Result(true, new Dictionary<string, object>());
            }
            if (_host != null && action == SetCommentsApproveAction)
            {
                _host.SetCommentsApprove((bool)parameters["approve"]);
                return new Result(true, new Dictionary<string, object>());
            }
            if (_host != null && action == GetStoredCommentsAction)
            {
                return new Result(true, new Dictionary<string, object> { ["comments"] = _host.GetStoredComments((Guid)parameters["postId"]) });
            }
            if (_host != null && action == SubmitPageCommentAction)
            {
                var page = _host.SubmitCommentOnPage(
                    (Guid)parameters["postId"],
                    (string)parameters["author"],
                    (string)parameters["email"],
                    (string)parameters["body"],
                    Optional<string>(parameters, "remoteIpAddress"),
                    Optional<string>(parameters, "userAgent"));
                return new Result(true, new Dictionary<string, object> { ["page"] = page });
            }
            if (_host != null && action == AdjacentPostsOnPageAction)
            {
                var page = _host.AdjacentPostsOnPage((Guid)parameters["postId"], (bool)parameters["readerHoldsMembers"]);
                return new Result(true, new Dictionary<string, object> { ["page"] = page });
            }
            if (_host != null && action == GetPostPermalinkAction)
            {
                return new Result(true, new Dictionary<string, object> { ["permalink"] = _host.GetPostPermalink((Guid)parameters["postId"]) });
            }
            if (_host != null && action == GetCommentCountAction)
            {
                return new Result(true, new Dictionary<string, object> { ["commentCount"] = _host.GetCommentCount((Guid)parameters["postId"]) });
            }
            if (_host != null && action == RegisterCommentHooksAction)
            {
                _commentHooks?.Dispose();
                _commentHooks = _host.RegisterCommentHooks(
                    Optional<Action<Piranha.Models.Comment>>(parameters, "onValidate"),
                    Optional<Action<Piranha.Models.Comment>>(parameters, "onAfterSave"));
                return new Result(true, new Dictionary<string, object>());
            }
            if (_host != null && action == ClearCommentHooksAction)
            {
                _commentHooks?.Dispose();
                _commentHooks = null;
                return new Result(true, new Dictionary<string, object>());
            }
            return new Result(false, new Dictionary<string, object> { ["error"] = "HttpDriver has no action " + action });
        }

        private static T Optional<T>(IReadOnlyDictionary<string, object> parameters, string key) =>
            parameters.TryGetValue(key, out var value) && value != null ? (T)value : default;
    }
}
