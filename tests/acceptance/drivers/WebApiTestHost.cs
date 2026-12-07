using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text.Encodings.Web;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Razor.Hosting;
using PageContext = Microsoft.AspNetCore.Mvc.RazorPages.PageContext;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Piranha.AspNetCore.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Piranha.AspNetCore;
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

    /// <summary>The previous and next post titles the post page model offers for a post (null for none).</summary>
    public sealed class AdjacentPageResult
    {
        /// <summary>Creates a result.</summary>
        public AdjacentPageResult(string previousTitle, string nextTitle)
        {
            PreviousTitle = previousTitle;
            NextTitle = nextTitle;
        }

        /// <summary>Gets the title of the previous post, or null.</summary>
        public string PreviousTitle { get; }

        /// <summary>Gets the title of the next post, or null.</summary>
        public string NextTitle { get; }
    }

    /// <summary>What the post page model did for a comment submit and the page views after it.</summary>
    public sealed class PageCommentResult
    {
        /// <summary>Creates a result.</summary>
        public PageCommentResult(int status, int storedCount, bool heldOnFirstView, bool heldOnSecondView)
        {
            Status = status;
            StoredCount = storedCount;
            HeldOnFirstView = heldOnFirstView;
            HeldOnSecondView = heldOnSecondView;
        }

        /// <summary>Gets the status of the submit: 302 for the redirect, 403 for a refusal.</summary>
        public int Status { get; }

        /// <summary>Gets how many comments are stored for the post, approved or not.</summary>
        public int StoredCount { get; }

        /// <summary>Gets IsCommentHeld on the first page view after the submit.</summary>
        public bool HeldOnFirstView { get; }

        /// <summary>Gets IsCommentHeld on the next page view.</summary>
        public bool HeldOnSecondView { get; }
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

        /// <summary>
        /// The RazorWeb example site's assembly, which carries its compiled Razor views. It is loaded from the site's own build output
        /// (examples/RazorWeb/bin/&lt;configuration&gt;/&lt;framework&gt; of this test run), which the solution build and <c>aura sut start razorweb</c>
        /// produce; the acceptance project does not reference the site. Loading fails when that build is missing, or when a view's source
        /// no longer matches the checksum compiled into it, so a stale build can never render an old page.
        /// </summary>
        private static readonly Lazy<Assembly> SitePagesAssembly = new Lazy<Assembly>(LoadSitePages);

        private static bool _sitePostTypeBuilt;

        private readonly TestServer _server;
        private readonly Caller _caller;
        private readonly Type _postType;

        /// <summary>The base address used when none is given.</summary>
        public const string DefaultBaseAddress = "http://localhost";

        /// <summary>A published date far in the past; add days to order posts. Never relative to the wall clock.</summary>
        public static readonly DateTime FarPast = new DateTime(2000, 1, 1, 12, 0, 0);

        /// <summary>A published date far in the future, so a post stays unpublished-yet.</summary>
        public static readonly DateTime FarFuture = new DateTime(2999, 1, 1, 12, 0, 0);

        private WebApiTestHost(TestServer server, Caller caller, string baseAddress, Type postType)
        {
            _server = server;
            _caller = caller;
            _postType = postType;
            BaseAddress = baseAddress;
            server.BaseAddress = new Uri(baseAddress + "/");
            Client = server.CreateClient();
        }

        /// <summary>Gets the address (scheme and host, no trailing slash) the host answers on.</summary>
        public string BaseAddress { get; }

        /// <summary>Gets the client that calls the host over the in-memory pipe.</summary>
        public HttpClient Client { get; }

        /// <summary>Request header that sets the remote IP address the host sees for the request (the test server has no network layer).</summary>
        public const string RemoteIpHeader = "X-Acceptance-Remote-Ip";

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
        /// <param name="callerHoldsMembersPermission">Whether the calling user holds the <see cref="MembersPermission"/> public permission.</param>
        /// <param name="renderSitePages">Whether the host also renders the RazorWeb example's compiled Razor pages (e.g. Pages/Post.cshtml) for the
        /// permalinks the routing middleware resolves; turns <paramref name="siteRouting"/> on. See <see cref="SitePagesAssembly"/>.</param>
        /// <returns>The running host; dispose it to release it.</returns>
        public static WebApiTestHost Start(
            bool allowAnonymousAccess = true,
            bool callerHasPermission = false,
            bool siteRouting = false,
            string baseAddress = DefaultBaseAddress,
            Action<RoutingOptions> routingOptions = null,
            bool echoRoutedRequest = false,
            bool callerHoldsMembersPermission = false,
            bool renderSitePages = false)
        {
            // Load (and check) the site's pages before taking the host lock, so a missing build fails without holding it.
            var sitePages = renderSitePages ? SitePagesAssembly.Value : null;
            siteRouting = siteRouting || renderSitePages;
            HostLock.Wait();
            try
            {
                var caller = new Caller { HasPermission = callerHasPermission, HoldsMembers = callerHoldsMembersPermission };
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
                        // The page model helper (AC-010, AC-015) loads posts through the site's model loader.
                        services.TryAddScoped<IApplicationService, ApplicationService>();
                        services.TryAddScoped<IModelLoader, ModelLoader>();
                        services.AddControllers().AddApplicationPart(typeof(PostApiController).Assembly);
                        if (siteRouting)
                        {
                            services.AddScoped<IApplicationService, ApplicationService>();
                            if (routingOptions != null)
                            {
                                services.Configure(routingOptions);
                            }
                        }
                        if (sitePages != null)
                        {
                            // The real views of the example site, compiled into its assembly: the page, its layout and its display templates.
                            services.AddRazorPages().ConfigureApplicationPartManager(manager =>
                            {
                                foreach (var part in ApplicationPartFactory.GetApplicationPartFactory(sitePages).GetApplicationParts(sitePages))
                                {
                                    manager.ApplicationParts.Add(part);
                                }
                            });
                        }
                    })
                    .Configure(app =>
                    {
                        // The in-memory pipe has no network layer: a request may name the address it comes from.
                        app.Use(async (context, next) =>
                        {
                            if (context.Request.Headers.TryGetValue(RemoteIpHeader, out var remoteIp) && IPAddress.TryParse(remoteIp.ToString(), out var address))
                            {
                                context.Connection.RemoteIpAddress = address;
                            }
                            await next();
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
                        app.UseEndpoints(e =>
                        {
                            e.MapControllers();
                            if (sitePages != null)
                            {
                                e.MapRazorPages();
                            }
                        });
                    });
                var server = new TestServer(builder);
                EnsureInitialized(server);
                var postType = typeof(AcceptancePost);
                if (sitePages != null)
                {
                    // The site's post page is a SinglePostWithComments<StandardPost>: it loads only posts of the site's StandardPost type.
                    postType = sitePages.GetType("RazorWeb.Models.StandardPost", throwOnError: true);
                    EnsureSitePostType(server, postType);
                }
                return new WebApiTestHost(server, caller, (baseAddress ?? DefaultBaseAddress).TrimEnd('/'), postType);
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
        /// Gets the permalink (site-relative url) of a post, as the site links it.
        /// </summary>
        /// <param name="postId">The post id.</param>
        /// <returns>The permalink, e.g. /blog/my-post.</returns>
        public string GetPostPermalink(Guid postId)
        {
            using (var scope = _server.Services.CreateScope())
            {
                var api = scope.ServiceProvider.GetRequiredService<IApi>();
                return api.Posts.GetByIdAsync<PostInfo>(postId).GetAwaiter().GetResult().Permalink;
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
        /// <param name="enableComments">Whether comments are enabled; null keeps the default.</param>
        /// <param name="closeCommentsAfterDays">Days after publication when comments close; null keeps the default (never).</param>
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
                Action<PostBase> fill = post => FillPost(
                    post, archiveId, title, published, blockText, excerpt, category, slug, tags, permission, enableComments, closeCommentsAfterDays);
                if (_postType == typeof(AcceptancePost))
                {
                    return CreatePostOf<AcceptancePost>(api, fill);
                }
                // A host that renders the site's pages seeds the site's own post type: its post page loads only posts of that type.
                var create = typeof(WebApiTestHost).GetMethod(nameof(CreatePostOf), BindingFlags.NonPublic | BindingFlags.Static).MakeGenericMethod(_postType);
                try
                {
                    return (Guid)create.Invoke(null, new object[] { api, fill });
                }
                catch (TargetInvocationException ex) when (ex.InnerException != null)
                {
                    System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(ex.InnerException).Throw();
                    throw;
                }
            }
        }

        private static Guid CreatePostOf<TPost>(IApi api, Action<PostBase> fill) where TPost : Post<TPost>
        {
            var post = Post<TPost>.CreateAsync(api).GetAwaiter().GetResult();
            fill(post);
            api.Posts.SaveAsync(post).GetAwaiter().GetResult();
            return post.Id;
        }

        private static void FillPost(
            PostBase post,
            Guid archiveId,
            string title,
            DateTime? published,
            string blockText,
            string excerpt,
            string category,
            string slug,
            System.Collections.Generic.IEnumerable<string> tags,
            string permission,
            bool? enableComments,
            int? closeCommentsAfterDays)
        {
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
        }

        /// <summary>
        /// Stores a comment on a post exactly as given (through the manager path, so no approval rule applies).
        /// </summary>
        /// <param name="postId">The post id.</param>
        /// <param name="approved">Whether the comment is approved.</param>
        /// <param name="created">The creation date; use a fixed past date.</param>
        /// <param name="author">The author name.</param>
        /// <param name="body">The comment text; null derives one from the author.</param>
        /// <param name="email">The email address; null uses a default one.</param>
        /// <param name="url">The author's url, or null for none.</param>
        /// <param name="userId">The user id, or null for none.</param>
        /// <param name="ipAddress">The IP address, or null for none.</param>
        /// <param name="userAgent">The user agent, or null for none.</param>
        /// <returns>The comment id.</returns>
        public Guid CreateComment(
            Guid postId,
            bool approved,
            DateTime created,
            string author,
            string body = null,
            string email = null,
            string url = null,
            string userId = null,
            string ipAddress = null,
            string userAgent = null)
        {
            using (var scope = _server.Services.CreateScope())
            {
                var api = scope.ServiceProvider.GetRequiredService<IApi>();
                var comment = new PostComment
                {
                    Id = Guid.NewGuid(),
                    ContentId = postId,
                    IsApproved = approved,
                    Created = created,
                    Author = author,
                    Body = body ?? "Comment by " + author,
                    Email = email ?? "commenter@example.org",
                    Url = url,
                    UserId = userId,
                    IpAddress = ipAddress,
                    UserAgent = userAgent
                };
                api.Posts.SaveCommentAsync(postId, comment).GetAwaiter().GetResult();
                return comment.Id;
            }
        }

        /// <summary>
        /// Sets the CommentsPageSize setting. The setting lives in the shared database, so a test that depends on it sets it itself.
        /// </summary>
        /// <param name="pageSize">The default comment page size.</param>
        public void SetCommentsPageSize(int pageSize)
        {
            using (var scope = _server.Services.CreateScope())
            {
                var api = scope.ServiceProvider.GetRequiredService<IApi>();
                using (var config = new Config(api))
                {
                    config.CommentsPageSize = pageSize;
                }
            }
        }

        /// <summary>
        /// Sets the CommentsApprove setting (true: new comments are approved, false: they are held). The setting lives in the shared database, so a test that depends on it sets it itself and restores it.
        /// </summary>
        /// <param name="approve">The setting value.</param>
        public void SetCommentsApprove(bool approve)
        {
            using (var scope = _server.Services.CreateScope())
            {
                var api = scope.ServiceProvider.GetRequiredService<IApi>();
                using (var config = new Config(api))
                {
                    config.CommentsApprove = approve;
                }
            }
        }

        /// <summary>
        /// Gets every comment stored for a post, approved or not (IP address and user agent are not stored).
        /// </summary>
        /// <param name="postId">The post id.</param>
        /// <returns>The stored comments, newest first.</returns>
        public IReadOnlyList<Comment> GetStoredComments(Guid postId)
        {
            using (var scope = _server.Services.CreateScope())
            {
                var api = scope.ServiceProvider.GetRequiredService<IApi>();
                return new List<Comment>(api.Posts.GetAllCommentsAsync(postId, false, 0, 10000).GetAwaiter().GetResult());
            }
        }

        /// <summary>
        /// Drives the real <c>SinglePostWithComments&lt;AcceptancePost&gt;</c> page model over the host's services: a comment is submitted
        /// through <c>OnPostSaveComment</c> and the page is then viewed twice through <c>OnGet</c> (each request gets its own page model and
        /// context, sharing one in-memory TempData store like a browser following the redirect).
        /// </summary>
        /// <param name="postId">The post id.</param>
        /// <param name="author">The comment author.</param>
        /// <param name="email">The comment email.</param>
        /// <param name="body">The comment body.</param>
        /// <param name="remoteIpAddress">The IP address the request comes from.</param>
        /// <param name="userAgent">The User-Agent header.</param>
        /// <returns>The submit status, the stored comment count and the held flag of the first and second view.</returns>
        public PageCommentResult SubmitCommentOnPage(Guid postId, string author, string email, string body, string remoteIpAddress, string userAgent)
        {
            var tempData = new InMemoryTempData();
            var status = 0;
            try
            {
                using (var scope = _server.Services.CreateScope())
                {
                    var model = CreatePageModel(scope.ServiceProvider, tempData, remoteIpAddress, userAgent);
                    model.CommentAuthor = author;
                    model.CommentEmail = email;
                    model.CommentBody = body;
                    status = StatusOf(model.OnPostSaveComment(postId).GetAwaiter().GetResult());
                    tempData.Save();
                }
            }
            catch (Exception)
            {
                // A handler that throws would answer 500 on the site.
                status = 500;
            }

            var held = new bool[2];
            for (var i = 0; i < held.Length; i++)
            {
                using (var scope = _server.Services.CreateScope())
                {
                    var model = CreatePageModel(scope.ServiceProvider, tempData, remoteIpAddress, userAgent);
                    model.OnGet(postId).GetAwaiter().GetResult();
                    held[i] = ReadIsCommentHeld(model);
                    tempData.Save();
                }
            }
            return new PageCommentResult(status, GetStoredComments(postId).Count, held[0], held[1]);
        }

        /// <summary>
        /// Drives the real <c>SinglePost&lt;AcceptancePost&gt;</c> page model over the host's services: the page is loaded through <c>OnGet</c>
        /// for a reader who holds the members permission or not, then <c>GetAdjacentPostsAsync</c> is asked for the previous and next post.
        /// The method is bound by reflection so the acceptance project compiles before it exists: a scenario then fails for the missing method.
        /// </summary>
        /// <param name="postId">The post id.</param>
        /// <param name="readerHoldsMembers">Whether the reader holds <see cref="MembersPermission"/>.</param>
        /// <returns>The titles of the previous and next post offered, null for a missing one.</returns>
        public AdjacentPageResult AdjacentPostsOnPage(Guid postId, bool readerHoldsMembers)
        {
            using (var scope = _server.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                var identity = new ClaimsIdentity("AcceptanceReader");
                identity.AddClaim(new Claim(ClaimTypes.Name, "acceptance-reader"));
                if (readerHoldsMembers)
                {
                    identity.AddClaim(new Claim(MembersPermission, MembersPermission));
                }
                var context = new DefaultHttpContext { RequestServices = services, User = new ClaimsPrincipal(identity) };
                var model = new SinglePost<AcceptancePost>(
                    services.GetRequiredService<IApi>(),
                    services.GetRequiredService<IModelLoader>())
                {
                    PageContext = new PageContext { HttpContext = context }
                };
                model.OnGet(postId).GetAwaiter().GetResult();

                var method = model.GetType().GetMethod("GetAdjacentPostsAsync", Type.EmptyTypes);
                if (method == null)
                {
                    throw new InvalidOperationException("SinglePost<T>.GetAdjacentPostsAsync does not exist yet");
                }
                var task = (Task)method.Invoke(model, null);
                task.GetAwaiter().GetResult();
                var adjacent = task.GetType().GetProperty("Result").GetValue(task);
                return new AdjacentPageResult(TitleOf(adjacent, "Previous"), TitleOf(adjacent, "Next"));
            }
        }

        private static string TitleOf(object adjacent, string side)
        {
            var neighbour = adjacent.GetType().GetProperty(side).GetValue(adjacent);
            return neighbour == null ? null : (string)neighbour.GetType().GetProperty("Title").GetValue(neighbour);
        }

        private static SinglePostWithComments<AcceptancePost> CreatePageModel(IServiceProvider services, ITempDataDictionary tempData, string remoteIpAddress, string userAgent)
        {
            var context = new DefaultHttpContext { RequestServices = services };
            if (remoteIpAddress != null)
            {
                context.Connection.RemoteIpAddress = IPAddress.Parse(remoteIpAddress);
            }
            if (userAgent != null)
            {
                context.Request.Headers["User-Agent"] = userAgent;
            }
            return new SinglePostWithComments<AcceptancePost>(
                services.GetRequiredService<IApi>(),
                services.GetRequiredService<IModelLoader>())
            {
                PageContext = new PageContext { HttpContext = context },
                TempData = tempData
            };
        }

        private static int StatusOf(IActionResult result)
        {
            switch (result)
            {
                case IStatusCodeActionResult withStatus when withStatus.StatusCode.HasValue:
                    return withStatus.StatusCode.Value;
                case RedirectResult _:
                    return 302;
                default:
                    return 200;
            }
        }

        // IsCommentHeld is read by reflection because the property does not exist until task bd-hcm; it becomes a direct read (model.IsCommentHeld) after that task.
        private static bool ReadIsCommentHeld(SinglePostWithComments<AcceptancePost> model)
        {
            var property = model.GetType().GetProperty("IsCommentHeld");
            return property != null && (bool)property.GetValue(model);
        }

        // Behaves like the framework's TempData: a value that was read is dropped when the request ends (Save), one never read survives.
        private sealed class InMemoryTempData : Dictionary<string, object>, ITempDataDictionary
        {
            private readonly HashSet<string> _read = new HashSet<string>();

            public void Keep() => _read.Clear();
            public void Keep(string key) => _read.Remove(key);
            public void Load() { }
            public void Save()
            {
                foreach (var key in _read)
                {
                    Remove(key);
                }
                _read.Clear();
            }
            public object Peek(string key) => TryGetValue(key, out var v) ? v : null;
            public new object this[string key]
            {
                get
                {
                    if (TryGetValue(key, out var v))
                    {
                        _read.Add(key);
                        return v;
                    }
                    return null;
                }
                set
                {
                    base[key] = value;
                    _read.Remove(key);
                }
            }
        }

        /// <summary>
        /// Gets the CommentCount of a post as the post model reports it.
        /// </summary>
        /// <param name="postId">The post id.</param>
        /// <returns>The number of approved comments the post counts.</returns>
        public int GetCommentCount(Guid postId)
        {
            using (var scope = _server.Services.CreateScope())
            {
                var api = scope.ServiceProvider.GetRequiredService<IApi>();
                return api.Posts.GetByIdAsync<PostInfo>(postId).GetAwaiter().GetResult().CommentCount;
            }
        }

        /// <summary>
        /// Registers comment hooks. Hooks are process-wide static state: dispose the result (it clears every comment hook) before the host is disposed.
        /// </summary>
        /// <param name="onValidate">Runs in the validation step of a verified save (may throw to reject the comment), or null.</param>
        /// <param name="onAfterSave">Runs after a comment is saved, or null.</param>
        /// <returns>The registration; dispose it to clear the comment hooks.</returns>
        public IDisposable RegisterCommentHooks(Action<Comment> onValidate, Action<Comment> onAfterSave)
        {
            if (onValidate != null)
            {
                App.Hooks.Comments.RegisterOnValidate(c => onValidate(c));
            }
            if (onAfterSave != null)
            {
                App.Hooks.Comments.RegisterOnAfterSave(c => onAfterSave(c));
            }
            return new CommentHooksRegistration();
        }

        private sealed class CommentHooksRegistration : IDisposable
        {
            public void Dispose() => App.Hooks.Comments.Clear();
        }

        /// <summary>Stops the host and lets the next one start.</summary>
        public void Dispose()
        {
            Client.Dispose();
            _server.Dispose();
            HostLock.Release();
        }

        private static Assembly LoadSitePages()
        {
            // The test runs from tests/acceptance/bin/<configuration>/<framework>/: the site is built to the same configuration and framework.
            var output = new DirectoryInfo(AppContext.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
            var framework = output.Name;
            var configuration = output.Parent?.Name;
            var root = output;
            while (root != null && !File.Exists(Path.Combine(root.FullName, "Piranha.sln")))
            {
                root = root.Parent;
            }
            if (root == null || configuration == null)
            {
                throw new InvalidOperationException("The repository root (Piranha.sln) was not found above " + output.FullName);
            }
            var siteRoot = Path.Combine(root.FullName, "examples", "RazorWeb");
            var file = Path.Combine(siteRoot, "bin", configuration, framework, "RazorWeb.dll");
            if (!File.Exists(file))
            {
                throw new InvalidOperationException(
                    "The RazorWeb site is not built at " + file + ": build examples/RazorWeb (" + configuration + ", " + framework + ") first");
            }
            var assembly = Assembly.LoadFrom(file);

            var stale = new List<string>();
            foreach (var item in new RazorCompiledItemLoader().LoadItems(assembly))
            {
                foreach (var checksum in item.Type.GetCustomAttributes<RazorSourceChecksumAttribute>())
                {
                    var source = Path.Combine(siteRoot, checksum.Identifier.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
                    if (!File.Exists(source))
                    {
                        continue;
                    }
                    byte[] hash;
                    using (var algorithm = checksum.ChecksumAlgorithm == "SHA1" ? (HashAlgorithm)SHA1.Create() : SHA256.Create())
                    {
                        hash = algorithm.ComputeHash(File.ReadAllBytes(source));
                    }
                    if (!string.Equals(Convert.ToHexString(hash), checksum.Checksum, StringComparison.OrdinalIgnoreCase))
                    {
                        stale.Add(checksum.Identifier);
                    }
                }
            }
            if (stale.Count > 0)
            {
                throw new InvalidOperationException(
                    "The RazorWeb build at " + file + " is older than its views (" + string.Join(", ", stale) + "): rebuild examples/RazorWeb");
            }
            return assembly;
        }

        private static void EnsureSitePostType(TestServer server, Type postType)
        {
            lock (InitLock)
            {
                if (_sitePostTypeBuilt)
                {
                    return;
                }
                using (var scope = server.Services.CreateScope())
                {
                    new ContentTypeBuilder(scope.ServiceProvider.GetRequiredService<IApi>()).AddType(postType).Build();
                }
                _sitePostTypeBuilt = true;
            }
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

            public bool HoldsMembers { get; set; }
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
                if (_caller.HoldsMembers)
                {
                    identity.AddClaim(new Claim(MembersPermission, MembersPermission));
                }
                var ticket = new AuthenticationTicket(new ClaimsPrincipal(identity), Scheme);
                return Task.FromResult(AuthenticateResult.Success(ticket));
            }
        }
    }
}
