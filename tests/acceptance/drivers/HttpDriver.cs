using System;
using System.Collections.Generic;
using System.Net.Http;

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

        /// <summary>Action storing a comment on a post as given (parameters: postId, approved, created, author; optional email, url, body, userId; observes commentId).</summary>
        public const string CreateCommentAction = "CreateComment";

        /// <summary>Action reading the comments stored on a post (parameter: postId; observes comments, a list of WebApiTestHost.StoredComment).</summary>
        public const string GetStoredCommentsAction = "GetStoredComments";

        /// <summary>Action setting the CommentsApprove setting (parameter: approve; observes previousApprove).</summary>
        public const string SetCommentsApproveAction = "SetCommentsApprove";

        /// <summary>Action reading the comment count of a post through the post service (parameter: postId; observes commentCount).</summary>
        public const string GetPostCommentCountAction = "GetPostCommentCount";

        /// <summary>Action registering a comment validation hook that records and optionally rejects (parameter: reject).</summary>
        public const string RegisterCommentHookAction = "RegisterCommentHook";

        /// <summary>Action reading what the validation hook saw (observes seen, ipAddress, userAgent).</summary>
        public const string GetValidatedCommentAction = "GetValidatedComment";

        /// <summary>Action posting the comment form of the post page through the real page model (parameters: postId, author, email, url, body; observes result, a WebApiTestHost.PageSubmitResult).</summary>
        public const string SubmitCommentOnPostPageAction = "SubmitCommentOnPostPage";

        /// <summary>Action saving a comment as the manager does (parameter: postId, author; observes error, null when saved).</summary>
        public const string ManagerSaveCommentAction = "ManagerSaveComment";

        /// <summary>Action counting the comments stored on a post, approved or not (parameter: postId; observes count).</summary>
        public const string CountCommentsAction = "CountComments";

        /// <summary>Action setting the configured comments page size in the in-process host (parameter: pageSize; observes previousPageSize, to restore).</summary>
        public const string SetCommentsPageSizeAction = "SetCommentsPageSize";

        private readonly string _baseUrl;
        private readonly HttpClient _client;
        private readonly WebApiTestHost _host;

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
        /// <returns>The driver; dispose it to stop the host.</returns>
        public static HttpDriver InProcess(
            bool allowAnonymousAccess = true,
            bool callerHasPermission = false,
            bool siteRouting = false,
            string baseAddress = WebApiTestHost.DefaultBaseAddress,
            Action<Piranha.AspNetCore.RoutingOptions> routingOptions = null,
            bool echoRoutedRequest = false) =>
            new HttpDriver(WebApiTestHost.Start(allowAnonymousAccess, callerHasPermission, siteRouting, baseAddress, routingOptions, echoRoutedRequest));

        /// <summary>Stops the in-process host, if this driver owns one.</summary>
        public void Dispose() => _host?.Dispose();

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
        /// <param name="path">The site-relative path, e.g. /api/post/comments/{id}.</param>
        /// <param name="json">The request body, sent as application/json; null sends no body.</param>
        /// <param name="userAgent">The User-Agent header to send; null sends none.</param>
        /// <returns>The observation: status, body and, when the response names one, the media type.</returns>
        public Result PostJson(string path, string json, string userAgent = null)
        {
            try
            {
                var request = new HttpRequestMessage(HttpMethod.Post, _baseUrl + path)
                {
                    Content = json == null ? null : new StringContent(json, System.Text.Encoding.UTF8, "application/json")
                };
                if (userAgent != null)
                {
                    request.Headers.TryAddWithoutValidation("User-Agent", userAgent);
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
                    Optional<string>(parameters, "email"),
                    Optional<string>(parameters, "url"),
                    Optional<string>(parameters, "body"),
                    Optional<string>(parameters, "userId"));
                return new Result(true, new Dictionary<string, object> { ["commentId"] = id });
            }
            if (_host != null && action == GetStoredCommentsAction)
            {
                return new Result(true, new Dictionary<string, object> { ["comments"] = _host.GetStoredComments((Guid)parameters["postId"]) });
            }
            if (_host != null && action == SetCommentsApproveAction)
            {
                return new Result(true, new Dictionary<string, object> { ["previousApprove"] = _host.SetCommentsApprove((bool)parameters["approve"]) });
            }
            if (_host != null && action == GetPostCommentCountAction)
            {
                return new Result(true, new Dictionary<string, object> { ["commentCount"] = _host.GetPostCommentCount((Guid)parameters["postId"]) });
            }
            if (_host != null && action == RegisterCommentHookAction)
            {
                _host.RegisterCommentValidationHook((bool)parameters["reject"]);
                return new Result(true, new Dictionary<string, object>());
            }
            if (_host != null && action == GetValidatedCommentAction)
            {
                var seen = _host.GetValidatedComment();
                return new Result(true, new Dictionary<string, object>
                {
                    ["seen"] = seen.Seen,
                    ["ipAddress"] = seen.IpAddress,
                    ["userAgent"] = seen.UserAgent
                });
            }
            if (_host != null && action == SubmitCommentOnPostPageAction)
            {
                return new Result(true, new Dictionary<string, object>
                {
                    ["result"] = _host.SubmitCommentOnPostPage(
                        (Guid)parameters["postId"],
                        (string)parameters["author"],
                        (string)parameters["email"],
                        (string)parameters["url"],
                        (string)parameters["body"])
                });
            }
            if (_host != null && action == ManagerSaveCommentAction)
            {
                return new Result(true, new Dictionary<string, object>
                {
                    ["error"] = _host.ManagerSaveComment((Guid)parameters["postId"], (string)parameters["author"])
                });
            }
            if (_host != null && action == CountCommentsAction)
            {
                return new Result(true, new Dictionary<string, object> { ["count"] = _host.CountComments((Guid)parameters["postId"]) });
            }
            if (_host != null && action == SetCommentsPageSizeAction)
            {
                var previous = _host.SetCommentsPageSize((int)parameters["pageSize"]);
                return new Result(true, new Dictionary<string, object> { ["previousPageSize"] = previous });
            }
            return new Result(false, new Dictionary<string, object> { ["error"] = "HttpDriver has no action " + action });
        }

        private static T Optional<T>(IReadOnlyDictionary<string, object> parameters, string key) =>
            parameters.TryGetValue(key, out var value) && value != null ? (T)value : default;
    }
}
