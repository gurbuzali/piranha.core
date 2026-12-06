using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Piranha.AspNetCore;
using Piranha.AspNetCore.Models;
using Piranha.AspNetCore.Services;
using Piranha.AttributeBuilder;
using Piranha.AspNetCore.Http;
using Piranha.Data.EF.SQLite;
using Piranha.Extend.Blocks;
using Piranha.Models;
using Piranha.Security;
using Piranha.WebApi;

namespace Piranha.Acceptance.Drivers
{
    /// <summary>
    /// An archive page type used to seed blog archives through the host.
    /// </summary>
    [PageType(Title = "Acceptance archive", IsArchive = true)]
    public class AcceptanceArchive : Page<AcceptanceArchive>
    {
    }

    /// <summary>
    /// A post type used to seed posts through the host.
    /// </summary>
    [PostType(Title = "Acceptance post")]
    public class AcceptancePost : Post<AcceptancePost>
    {
    }

    /// <summary>
    /// Layer 3 helper: an in-process ASP.NET Core test server that hosts Piranha
    /// and its Web API over SQLite, so the Web API endpoints can be driven without
    /// a running site. Piranha keeps its content types, its migrations and the
    /// Web API's anonymous-access switch in static state, so one database file is
    /// shared by every host of the process (tests seed archives with their own
    /// ids) and only one host is alive at a time: creating a host waits until the
    /// previous one is disposed.
    /// </summary>
    public sealed class WebApiTestHost : IDisposable
    {
        private static readonly SemaphoreSlim HostLock = new SemaphoreSlim(1, 1);
        private static readonly object InitLock = new object();
        private static readonly string DatabaseFile =
            Path.Combine(Path.GetTempPath(), "piranha-acceptance-" + Guid.NewGuid().ToString("N") + ".db");
        private static bool _initialized;

        private readonly TestServer _server;
        private readonly Caller _caller;

        /// <summary>The IP address every request of the host appears to come from.</summary>
        public const string KnownRemoteAddress = "203.0.113.7";

        private string _hookIpAddress;
        private string _hookUserAgent;
        private bool _hookSeen;

        /// <summary>The base address used when none is given.</summary>
        public const string DefaultBaseAddress = "http://localhost";

        /// <summary>A published date far in the past; add days to order posts. Never relative to the wall clock.</summary>
        public static readonly DateTime FarPast = new DateTime(2000, 1, 1, 12, 0, 0);

        /// <summary>A published date far in the future, so a post stays unpublished-yet.</summary>
        public static readonly DateTime FarFuture = new DateTime(2999, 1, 1, 12, 0, 0);

        private WebApiTestHost(TestServer server, Caller caller, string baseAddress)
        {
            _server = server;
            _caller = caller;
            BaseAddress = baseAddress;
            server.BaseAddress = new Uri(baseAddress + "/");
            Client = server.CreateClient();
        }

        /// <summary>Gets the address (scheme and host, no trailing slash) the host answers on.</summary>
        public string BaseAddress { get; }

        /// <summary>Gets the client that calls the host over the in-memory pipe.</summary>
        public HttpClient Client { get; }

        /// <summary>The line the echo adds when the routing middleware marked the request as a search route.</summary>
        public const string SearchRouteEcho = "#search-route";

        /// <summary>
        /// Starts a host.
        /// </summary>
        /// <param name="allowAnonymousAccess">Whether the Web API serves callers without the API permission.</param>
        /// <param name="callerHasPermission">Whether the calling user holds the post API permission.</param>
        /// <param name="siteRouting">Whether Piranha's RoutingMiddleware serves the site's pages (archives) as well; off by default.</param>
        /// <param name="baseAddress">The scheme and host requests are made to, e.g. https://example.org.</param>
        /// <param name="routingOptions">Configures the RoutingMiddleware options (e.g. UseFeedRouting); null keeps the defaults.</param>
        /// <param name="echoRoutedRequest">Whether a request the routing middleware did not answer is answered with the routed path and query as plain text (e.g. /post?id=..), so the route chosen is observable; needs <paramref name="siteRouting"/>.</param>
        /// <returns>The running host; dispose it to release it.</returns>
        public static WebApiTestHost Start(
            bool allowAnonymousAccess = true,
            bool callerHasPermission = false,
            bool siteRouting = false,
            string baseAddress = DefaultBaseAddress,
            Action<RoutingOptions> routingOptions = null,
            bool echoRoutedRequest = false)
        {
            HostLock.Wait();
            try
            {
                var caller = new Caller { HasPermission = callerHasPermission };
                var builder = new WebHostBuilder()
                    .ConfigureLogging(l => l.ClearProviders())
                    .ConfigureServices(services =>
                    {
                        services.AddSingleton(caller);
                        services.AddPiranhaEF<SQLiteDb>(db => db.UseSqlite("Filename=" + DatabaseFile));
                        services.AddPiranha();
                        services.AddMemoryCache();
                        services.AddAuthorization(o => o.AddPolicy(MembersPermission, p => p.RequireClaim(MembersPermission)));
                        services.AddPiranhaApi(o => o.AllowAnonymousAccess = allowAnonymousAccess);
                        services.AddAuthentication(CallerAuthHandler.Scheme)
                            .AddScheme<AuthenticationSchemeOptions, CallerAuthHandler>(CallerAuthHandler.Scheme, null);
                        services.AddControllers().AddApplicationPart(typeof(PostApiController).Assembly);
                        if (siteRouting)
                        {
                            services.AddScoped<IApplicationService, ApplicationService>();
                            if (routingOptions != null)
                            {
                                services.Configure(routingOptions);
                            }
                        }
                    })
                    .Configure(app =>
                    {
                        app.Use((context, next) =>
                        {
                            context.Connection.RemoteIpAddress = IPAddress.Parse(KnownRemoteAddress);
                            return next();
                        });
                        if (siteRouting)
                        {
                            const string OriginalPath = "acceptance.originalPath";
                            const string SearchRouteMarker = "\n" + SearchRouteEcho;
                            app.Use(async (context, next) =>
                            {
                                context.Items[OriginalPath] = context.Request.Path.Value;
                                await next();
                            });
                            app.UseMiddleware<RoutingMiddleware>();
                            if (echoRoutedRequest)
                            {
                                app.Run(async context =>
                                {
                                    // A request routing left untouched was not routed anywhere: like any host
                                    // with nothing left to serve it, answer 404 (and still show the path).
                                    var routed = !string.Equals((string)context.Items[OriginalPath], context.Request.Path.Value, StringComparison.Ordinal);
                                    context.Response.StatusCode = routed ? 200 : 404;
                                    context.Response.ContentType = "text/plain";
                                    // The search mode is an HttpContext item, not a query value: show it as its own marker.
                                    var searchRoute = context.Items[RoutingMiddleware.SearchRouteItemKey] is true ? SearchRouteMarker : string.Empty;
                                    await context.Response.WriteAsync(context.Request.Path + context.Request.QueryString.ToString() + searchRoute);
                                });
                            }
                        }
                        app.UseRouting();
                        app.UseAuthentication();
                        app.UseAuthorization();
                        app.UseEndpoints(e => e.MapControllers());
                    });
                var server = new TestServer(builder);
                EnsureInitialized(server);
                return new WebApiTestHost(server, caller, (baseAddress ?? DefaultBaseAddress).TrimEnd('/'));
            }
            catch
            {
                HostLock.Release();
                throw;
            }
        }

        /// <summary>
        /// Creates an archive page.
        /// </summary>
        /// <param name="title">The archive title.</param>
        /// <param name="slug">The archive slug; null lets Piranha derive it from the title. The database is shared by every host of the process, so use a unique slug.</param>
        /// <param name="published">Whether the archive is published; false leaves it a draft.</param>
        /// <param name="permission">A public permission the archive requires, or null for none.</param>
        /// <returns>The archive id.</returns>
        public Guid CreateArchive(string title, string slug = null, bool published = true, string permission = null)
        {
            using (var scope = _server.Services.CreateScope())
            {
                var api = scope.ServiceProvider.GetRequiredService<IApi>();
                var site = api.Sites.GetDefaultAsync().GetAwaiter().GetResult();
                var page = AcceptanceArchive.CreateAsync(api).GetAwaiter().GetResult();
                page.Id = Guid.NewGuid();
                page.SiteId = site.Id;
                page.Title = title;
                page.Slug = slug;
                page.Published = published ? FarPast : (DateTime?)null;
                if (permission != null)
                {
                    page.Permissions.Add(permission);
                }
                api.Pages.SaveAsync(page).GetAwaiter().GetResult();
                return page.Id;
            }
        }

        /// <summary>
        /// Gets the saved slug of an archive.
        /// </summary>
        /// <param name="archiveId">The archive id.</param>
        /// <returns>The slug, e.g. blog.</returns>
        public string GetArchiveSlug(Guid archiveId)
        {
            using (var scope = _server.Services.CreateScope())
            {
                var api = scope.ServiceProvider.GetRequiredService<IApi>();
                return api.Pages.GetByIdAsync<PageBase>(archiveId).GetAwaiter().GetResult().Slug;
            }
        }

        /// <summary>
        /// Gets the saved permalink (site-relative url) of an archive.
        /// </summary>
        /// <param name="archiveId">The archive id.</param>
        /// <returns>The permalink, e.g. /blog; append /rss for the feed.</returns>
        public string GetArchivePermalink(Guid archiveId)
        {
            using (var scope = _server.Services.CreateScope())
            {
                var api = scope.ServiceProvider.GetRequiredService<IApi>();
                return api.Pages.GetByIdAsync<PageBase>(archiveId).GetAwaiter().GetResult().Permalink;
            }
        }

        /// <summary>
        /// Creates a post in an archive.
        /// </summary>
        /// <param name="archiveId">The archive id.</param>
        /// <param name="title">The post title.</param>
        /// <param name="published">The published date: null for a draft, <see cref="FarFuture"/> for a future-dated post, otherwise a past date.</param>
        /// <param name="blockText">The text of a content block, or null for a post without blocks.</param>
        /// <param name="excerpt">The excerpt, or null for none.</param>
        /// <param name="category">The category title; null uses "Acceptance".</param>
        /// <param name="slug">The post slug; null lets Piranha derive it from the title.</param>
        /// <param name="tags">The tag titles of the post, or null for none.</param>
        /// <param name="permission">A public permission the post requires, or null for none.</param>
        /// <param name="enableComments">Whether comments are enabled on the post; null keeps Piranha's default.</param>
        /// <param name="closeCommentsAfterDays">Days after publishing that comments close; null keeps Piranha's default (0, never).</param>
        /// <returns>The post id.</returns>
        public Guid CreatePost(
            Guid archiveId,
            string title,
            DateTime? published,
            string blockText = null,
            string excerpt = null,
            string category = null,
            string slug = null,
            System.Collections.Generic.IEnumerable<string> tags = null,
            string permission = null,
            bool? enableComments = null,
            int? closeCommentsAfterDays = null)
        {
            using (var scope = _server.Services.CreateScope())
            {
                var api = scope.ServiceProvider.GetRequiredService<IApi>();
                var post = AcceptancePost.CreateAsync(api).GetAwaiter().GetResult();
                post.Id = Guid.NewGuid();
                post.BlogId = archiveId;
                post.Title = title;
                post.Slug = slug;
                post.Excerpt = excerpt;
                post.Category = new Taxonomy { Title = category ?? "Acceptance" };
                post.Published = published;
                if (enableComments.HasValue)
                {
                    post.EnableComments = enableComments.Value;
                }
                if (closeCommentsAfterDays.HasValue)
                {
                    post.CloseCommentsAfterDays = closeCommentsAfterDays.Value;
                }
                if (tags != null)
                {
                    foreach (var tag in tags)
                    {
                        post.Tags.Add(new Taxonomy { Title = tag });
                    }
                }
                if (permission != null)
                {
                    post.Permissions.Add(permission);
                }
                if (blockText != null)
                {
                    post.Blocks.Add(new TextBlock { Body = blockText });
                }
                api.Posts.SaveAsync(post).GetAwaiter().GetResult();
                return post.Id;
            }
        }

        /// <summary>
        /// Stores a comment on a post exactly as given (its created date and approval included), without the
        /// rules a visitor's submit goes through.
        /// </summary>
        /// <param name="postId">The post id.</param>
        /// <param name="approved">Whether the comment is approved; false holds it for approval.</param>
        /// <param name="created">The created date (use a fixed past date, never the wall clock).</param>
        /// <param name="author">The author name.</param>
        /// <param name="email">The commenter's email address; null uses a generated one.</param>
        /// <param name="url">The commenter's website, or null for none.</param>
        /// <param name="body">The comment text; null uses a generated one.</param>
        /// <param name="userId">The id of the commenting user, or null for an anonymous visitor.</param>
        /// <returns>The comment id.</returns>
        public Guid CreateComment(
            Guid postId,
            bool approved,
            DateTime created,
            string author,
            string email = null,
            string url = null,
            string body = null,
            string userId = null)
        {
            using (var scope = _server.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<IDb>();
                var comment = new Piranha.Data.PostComment
                {
                    Id = Guid.NewGuid(),
                    PostId = postId,
                    Author = author,
                    Email = email ?? author.Replace(' ', '.').ToLowerInvariant() + "@example.org",
                    Url = url,
                    Body = body ?? "Comment by " + author,
                    IsApproved = approved,
                    Created = created,
                    UserId = userId
                };
                db.PostComments.Add(comment);
                db.SaveChanges();
                return comment.Id;
            }
        }

        /// <summary>Counts every comment stored on a post, approved or not.</summary>
        /// <param name="postId">The post id (an unknown id has none).</param>
        /// <returns>The number of stored comments.</returns>
        public int CountComments(Guid postId)
        {
            using (var scope = _server.Services.CreateScope())
            {
                return scope.ServiceProvider.GetRequiredService<IDb>().PostComments.Count(c => c.PostId == postId);
            }
        }

        /// <summary>
        /// Sets the configured page size for comments (the CommentsPageSize parameter). The parameter lives in the
        /// shared database, so restore the returned value before the host is disposed.
        /// </summary>
        /// <param name="pageSize">The page size to set.</param>
        /// <returns>The page size that was configured before.</returns>
        public int SetCommentsPageSize(int pageSize)
        {
            using (var scope = _server.Services.CreateScope())
            {
                var config = new Config(scope.ServiceProvider.GetRequiredService<IApi>().Params);
                var previous = config.CommentsPageSize;
                config.CommentsPageSize = pageSize;
                return previous;
            }
        }

        /// <summary>A comment as stored, read back from the database.</summary>
        public sealed class StoredComment
        {
            /// <summary>Gets or sets the comment id.</summary>
            public Guid Id { get; set; }

            /// <summary>Gets or sets the id of the post the comment belongs to.</summary>
            public Guid PostId { get; set; }

            /// <summary>Gets or sets the author.</summary>
            public string Author { get; set; }

            /// <summary>Gets or sets the email address.</summary>
            public string Email { get; set; }

            /// <summary>Gets or sets the website.</summary>
            public string Url { get; set; }

            /// <summary>Gets or sets the text.</summary>
            public string Body { get; set; }

            /// <summary>Gets or sets whether the comment is approved.</summary>
            public bool IsApproved { get; set; }

            /// <summary>Gets or sets the created date.</summary>
            public DateTime Created { get; set; }

            /// <summary>Gets or sets the id of the commenting user.</summary>
            public string UserId { get; set; }
        }

        /// <summary>Reads every comment stored on a post, approved or not, oldest first.</summary>
        /// <param name="postId">The post id.</param>
        /// <returns>The stored comments.</returns>
        public IReadOnlyList<StoredComment> GetStoredComments(Guid postId)
        {
            using (var scope = _server.Services.CreateScope())
            {
                return scope.ServiceProvider.GetRequiredService<IDb>().PostComments
                    .Where(c => c.PostId == postId)
                    .OrderBy(c => c.Created)
                    .AsEnumerable()
                    .Select(c => new StoredComment
                    {
                        Id = c.Id,
                        PostId = c.PostId,
                        Author = c.Author,
                        Email = c.Email,
                        Url = c.Url,
                        Body = c.Body,
                        IsApproved = c.IsApproved,
                        Created = c.Created,
                        UserId = c.UserId
                    })
                    .ToList();
            }
        }

        /// <summary>Sets whether new visitor comments are held for approval (the CommentsApprove setting).</summary>
        /// <param name="approve">True holds new comments until approved.</param>
        /// <returns>The value that was configured before.</returns>
        public bool SetCommentsApprove(bool approve)
        {
            using (var scope = _server.Services.CreateScope())
            {
                var config = new Config(scope.ServiceProvider.GetRequiredService<IApi>().Params);
                var previous = config.CommentsApprove;
                config.CommentsApprove = approve;
                return previous;
            }
        }

        /// <summary>Reads the comment count of a post through the post service, as a page would show it.</summary>
        /// <param name="postId">The post id.</param>
        /// <returns>The comment count of the post.</returns>
        public int GetPostCommentCount(Guid postId)
        {
            using (var scope = _server.Services.CreateScope())
            {
                var api = scope.ServiceProvider.GetRequiredService<IApi>();
                return api.Posts.GetByIdAsync<PostInfo>(postId).GetAwaiter().GetResult().CommentCount;
            }
        }

        /// <summary>
        /// Registers a comment validation hook that records the comment it sees (its IP address and user agent) and,
        /// when asked, rejects it. The hook is removed when the host is disposed.
        /// </summary>
        /// <param name="reject">Whether the hook rejects every comment it validates.</param>
        public void RegisterCommentValidationHook(bool reject)
        {
            App.Hooks.Comments.RegisterOnValidate(comment =>
            {
                _hookIpAddress = comment.IpAddress;
                _hookUserAgent = comment.UserAgent;
                _hookSeen = true;
                if (reject)
                {
                    throw new ValidationException("Rejected by the acceptance validation hook");
                }
            });
        }

        /// <summary>Gets what the registered validation hook saw last.</summary>
        /// <returns>Whether the hook ran, and the IP address and user agent of the comment it validated.</returns>
        public (bool Seen, string IpAddress, string UserAgent) GetValidatedComment() => (_hookSeen, _hookIpAddress, _hookUserAgent);

        /// <summary>Saves a comment the way the manager does (SaveCommentAsync): without the visitor rules or hooks.</summary>
        /// <param name="postId">The post id.</param>
        /// <param name="author">The author name.</param>
        /// <returns>The error message when the save was refused, otherwise null.</returns>
        public string ManagerSaveComment(Guid postId, string author)
        {
            using (var scope = _server.Services.CreateScope())
            {
                var api = scope.ServiceProvider.GetRequiredService<IApi>();
                try
                {
                    api.Posts.SaveCommentAsync(postId, new PostComment
                    {
                        Author = author,
                        Email = "manager@example.org",
                        Body = "Saved by the manager"
                    }).GetAwaiter().GetResult();
                    return null;
                }
                catch (Exception ex)
                {
                    return ex.GetType().Name + ": " + ex.Message;
                }
            }
        }

        /// <summary>What a visitor's comment form post on the post page did, as the page would show it.</summary>
        public sealed class PageSubmitResult
        {
            /// <summary>Gets or sets the status of the handler's answer (a redirect is 302); -1 when the handler threw.</summary>
            public int Status { get; set; }

            /// <summary>Gets or sets the type of the exception the handler threw, or null.</summary>
            public string Error { get; set; }

            /// <summary>Gets or sets the number of comments stored on the post afterwards, approved or not.</summary>
            public int StoredComments { get; set; }

            /// <summary>Gets or sets whether the page model exposes the held-comment flag (IsCommentHeld).</summary>
            public bool FlagExposed { get; set; }

            /// <summary>Gets or sets the flag on the page shown right after the redirect.</summary>
            public bool HeldAfterRedirect { get; set; }

            /// <summary>Gets or sets the flag on the page shown once more (a refresh).</summary>
            public bool HeldAfterRefresh { get; set; }

            /// <summary>Gets or sets the number of comments the page after the redirect lists.</summary>
            public int CommentsShown { get; set; }
        }

        private sealed class InMemoryTempDataProvider : ITempDataProvider
        {
            private IDictionary<string, object> _saved = new Dictionary<string, object>();

            public IDictionary<string, object> LoadTempData(HttpContext context)
            {
                var loaded = _saved;
                _saved = new Dictionary<string, object>();
                return loaded;
            }

            public void SaveTempData(HttpContext context, IDictionary<string, object> values)
            {
                _saved = new Dictionary<string, object>(values);
            }
        }

        /// <summary>
        /// Posts the comment form of the post page: runs the real SinglePostWithComments page model over the host's services
        /// (OnPostSaveComment), then shows the page twice the way a redirect and a refresh would (OnGet), with TempData kept
        /// between the requests. Only the HTTP context and the TempData store are stand-ins.
        /// </summary>
        /// <param name="postId">The post id.</param>
        /// <param name="author">The comment author.</param>
        /// <param name="email">The comment email address.</param>
        /// <param name="url">The comment website.</param>
        /// <param name="body">The comment text.</param>
        /// <returns>What the handler answered and what the pages showed.</returns>
        public PageSubmitResult SubmitCommentOnPostPage(Guid postId, string author, string email, string url, string body)
        {
            var tempData = new InMemoryTempDataProvider();
            var result = new PageSubmitResult();
            var flag = typeof(SinglePostWithComments<AcceptancePost>).GetProperty("IsCommentHeld");
            result.FlagExposed = flag != null;

            using (var scope = _server.Services.CreateScope())
            {
                var api = scope.ServiceProvider.GetRequiredService<IApi>();
                var loader = new ModelLoader(api, scope.ServiceProvider.GetRequiredService<IAuthorizationService>(), new ApplicationService(api));

                SinglePostWithComments<AcceptancePost> NewPage(bool submitted)
                {
                    var http = new DefaultHttpContext { RequestServices = scope.ServiceProvider };
                    http.Connection.RemoteIpAddress = IPAddress.Parse(KnownRemoteAddress);
                    http.Request.Headers["User-Agent"] = "AcceptancePage/1.0";
                    var page = new SinglePostWithComments<AcceptancePost>(api, loader)
                    {
                        PageContext = new Microsoft.AspNetCore.Mvc.RazorPages.PageContext { HttpContext = http },
                        TempData = new TempDataDictionary(http, tempData)
                    };
                    if (submitted)
                    {
                        page.CommentAuthor = author;
                        page.CommentEmail = email;
                        page.CommentUrl = url;
                        page.CommentBody = body;
                    }
                    return page;
                }

                try
                {
                    var submit = NewPage(true);
                    var answer = submit.OnPostSaveComment(postId).GetAwaiter().GetResult();
                    submit.TempData.Save();
                    result.Status = answer is RedirectResult ? 302 : answer is IStatusCodeActionResult sc ? sc.StatusCode ?? 200 : 200;
                }
                catch (Exception ex)
                {
                    result.Status = -1;
                    result.Error = ex.GetType().Name;
                }

                result.StoredComments = CountComments(postId);

                var shown = NewPage(false);
                shown.OnGet(postId).GetAwaiter().GetResult();
                shown.TempData.Save();
                result.CommentsShown = shown.Comments.Count();
                result.HeldAfterRedirect = flag != null && (bool)flag.GetValue(shown);

                var refreshed = NewPage(false);
                refreshed.OnGet(postId).GetAwaiter().GetResult();
                refreshed.TempData.Save();
                result.HeldAfterRefresh = flag != null && (bool)flag.GetValue(refreshed);
            }
            return result;
        }

        /// <summary>Stops the host and lets the next one start.</summary>
        public void Dispose()
        {
            App.Hooks.Comments.Clear();
            Client.Dispose();
            _server.Dispose();
            HostLock.Release();
        }

        private static void EnsureInitialized(TestServer server)
        {
            lock (InitLock)
            {
                if (_initialized)
                {
                    return;
                }
                using (var scope = server.Services.CreateScope())
                {
                    var api = scope.ServiceProvider.GetRequiredService<IApi>();
                    App.Init(api);
                    App.Permissions["Acceptance"].Add(new PermissionItem { Name = MembersPermission, Title = "Acceptance members" });
                    new ContentTypeBuilder(api)
                        .AddType(typeof(AcceptanceArchive))
                        .AddType(typeof(AcceptancePost))
                        .Build();
                    if (api.Sites.GetDefaultAsync().GetAwaiter().GetResult() == null)
                    {
                        api.Sites.SaveAsync(new Site
                        {
                            Id = Guid.NewGuid(),
                            Title = "Acceptance site",
                            InternalId = "AcceptanceSite",
                            IsDefault = true
                        }).GetAwaiter().GetResult();
                    }
                }
                _initialized = true;
            }
        }

        /// <summary>A public permission that no caller holds, for archives that are restricted.</summary>
        public const string MembersPermission = "AcceptanceMembers";

        private sealed class Caller
        {
            public bool HasPermission { get; set; }
        }

        private sealed class CallerAuthHandler : AuthenticationHandler<AuthenticationSchemeOptions>
        {
            public new const string Scheme = "AcceptanceCaller";

            private readonly Caller _caller;

            public CallerAuthHandler(
                IOptionsMonitor<AuthenticationSchemeOptions> options,
                ILoggerFactory logger,
                UrlEncoder encoder,
                Caller caller)
                : base(options, logger, encoder)
            {
                _caller = caller;
            }

            protected override Task<AuthenticateResult> HandleAuthenticateAsync()
            {
                var identity = new ClaimsIdentity(Scheme);
                identity.AddClaim(new Claim(ClaimTypes.Name, "acceptance-caller"));
                if (_caller.HasPermission)
                {
                    identity.AddClaim(new Claim(Permissions.Posts, Permissions.Posts));
                }
                var ticket = new AuthenticationTicket(new ClaimsPrincipal(identity), Scheme);
                return Task.FromResult(AuthenticateResult.Success(ticket));
            }
        }
    }
}
