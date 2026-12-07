using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using Piranha.Acceptance.Drivers;

namespace Piranha.Acceptance.Dsl
{
    /// <summary>
    /// Layer 2: the internal DSL. Domain vocabulary only; it never imports a
    /// transport, so every call to the SUT goes through a driver.
    /// </summary>
    public sealed class AcceptanceDsl
    {
        private const string CalculateAction = "Piranha.Models.ReadingTime.Calculate";
        private const string SearchFieldName = "q";

        private readonly IAcceptanceDriver _driver;
        private readonly IAcceptanceDriver _httpDriver;

        /// <summary>Creates the DSL over a library driver, with the default HTTP driver for the running site.</summary>
        /// <param name="driver">The driver that reaches the core library.</param>
        public AcceptanceDsl(IAcceptanceDriver driver)
            : this(driver, new HttpDriver())
        {
        }

        /// <summary>Creates the DSL over a library driver and a driver for the running site.</summary>
        /// <param name="driver">The driver that reaches the core library.</param>
        /// <param name="httpDriver">The driver that reaches the running site.</param>
        public AcceptanceDsl(IAcceptanceDriver driver, IAcceptanceDriver httpDriver)
        {
            _driver = driver;
            _httpDriver = httpDriver;
        }

        /// <summary>Whether a public type of the SUT assembly resolves (bootstrap smoke).</summary>
        /// <param name="typeName">The full type name.</param>
        /// <returns>True when the type resolves.</returns>
        // AC-000: bootstrap smoke
        public bool ExposesPublicApi(string typeName) => _driver.Fetch(typeName).Ok;

        /// <summary>The reading time, in minutes, of a post whose single text block holds the given number of words.</summary>
        /// <param name="words">The number of words in the post's text block.</param>
        /// <returns>The reading time in whole minutes.</returns>
        // AC-001
        public int ReadingTimeOfPostWithWords(int words) =>
            ReadingTimeOf(new[] { Block(LibraryDriver.TextKind, Words(words)) });

        /// <summary>The reading time, in minutes, of a post that has no blocks.</summary>
        /// <returns>The reading time in whole minutes.</returns>
        // AC-002
        public int ReadingTimeOfPostWithNoBlocks() => ReadingTimeOf(new KeyValuePair<string, string>[0]);

        /// <summary>The reading time, in minutes, of a post whose single HTML block wraps the given number of words in tags and attributes.</summary>
        /// <param name="words">The number of words in the HTML block.</param>
        /// <returns>The reading time in whole minutes.</returns>
        // AC-003
        public int ReadingTimeOfHtmlBlockWithWords(int words) =>
            ReadingTimeOf(new[] { Block(LibraryDriver.HtmlKind, Wrapped(words)) });

        /// <summary>
        /// Opens the first post of the seeded archive and reads the minutes its header shows
        /// beside the published date, with the minutes the helper computes for that post's own text.
        /// </summary>
        /// <returns>The minutes shown (0 when the header shows none) and the minutes expected.</returns>
        // AC-004
        public (int Shown, int Expected) PostPageShowsReadingTime()
        {
            var permalink = Regex.Match(Page("/blog"), "<article>.*?<a href=\"(/blog/[^\"]+)\"", RegexOptions.Singleline);
            if (!permalink.Success)
            {
                throw new InvalidOperationException("The archive lists no post to open");
            }
            var html = Page(permalink.Groups[1].Value);
            var meta = Regex.Match(html, "<p class=\"post-meta\">(.*?)</p>", RegexOptions.Singleline);
            return (MinutesIn(meta.Value), ExpectedMinutesOf(html));
        }

        /// <summary>
        /// Opens the post page of the given slug on the running site and reads its related-posts
        /// section: the section itself, its "Related posts" heading, and each listed post.
        /// </summary>
        /// <param name="postSlug">The slug of the post under /blog.</param>
        /// <returns>What the page shows of related posts.</returns>
        // AC-009
        // AC-010
        public RelatedPostsPageOutcome PostPageRelatedPosts(string postSlug)
        {
            var html = Page("/blog/" + postSlug);
            var section = Regex.Match(
                html, "<section[^>]*class=\"[^\"]*\\brelated-posts\\b[^\"]*\"[^>]*>(.*?)</section>", RegexOptions.Singleline);
            if (!section.Success)
            {
                return new RelatedPostsPageOutcome(false, false, new List<RelatedPostItem>());
            }
            var inner = section.Groups[1].Value;
            var heading = Regex.IsMatch(inner, @"<h2[^>]*>\s*Related posts\s*</h2>");
            var items = Regex.Split(inner, "<li[^>]*>").Skip(1).Select(part =>
            {
                var link = Regex.Match(part, "<a[^>]*href=\"([^\"]*)\"[^>]*>(.*?)</a>", RegexOptions.Singleline);
                var rest = link.Success ? part.Remove(link.Index, link.Length) : part;
                rest = Regex.Replace(rest, "</li>.*", string.Empty, RegexOptions.Singleline);
                var date = Regex.Replace(rest, "<[^>]+>", " ");
                return new RelatedPostItem(
                    link.Success ? WebUtility.HtmlDecode(Regex.Replace(link.Groups[2].Value, "<[^>]+>", string.Empty)).Trim() : string.Empty,
                    link.Success ? link.Groups[1].Value : string.Empty,
                    Regex.Replace(WebUtility.HtmlDecode(date), @"\s+", " ").Trim());
            }).ToList();
            return new RelatedPostsPageOutcome(true, heading, items);
        }

        /// <summary>
        /// Opens the search result page of an archive on the running site and reads what it shows:
        /// the search form, the result heading with the shown text and number, the post cards,
        /// the no-match message and the pager links. The result page is expected to carry the
        /// heading as the first h2 of the main element, and the pager as page-link anchors.
        /// </summary>
        /// <param name="archivePath">The site-relative archive path, e.g. /blog.</param>
        /// <param name="rawQuery">The raw query string without the question mark, e.g. q=a%20b; empty for none.</param>
        /// <param name="page">The result page to open through /search/page/n, or null for the first.</param>
        /// <returns>The status and what the page shows.</returns>
        // AC-006
        // AC-015
        // AC-016
        // AC-017
        public ArchiveSearchPageOutcome ArchiveSearchPage(string archivePath, string rawQuery, int? page = null)
        {
            var path = archivePath + "/search" + (page.HasValue ? "/page/" + page.Value : string.Empty) +
                (string.IsNullOrEmpty(rawQuery) ? string.Empty : "?" + rawQuery);
            var result = _httpDriver.Fetch(path);
            if (!result.Observation.TryGetValue(HttpDriver.StatusKey, out var status))
            {
                throw new InvalidOperationException(
                    "Page " + path + " could not be read: " +
                    (result.Observation.TryGetValue("error", out var e) ? e : "no response"));
            }
            var html = (string)result.Observation[HttpDriver.BodyKey];
            var main = Regex.Match(html, "<main[^>]*>(.*)</main>", RegexOptions.Singleline);
            var content = main.Success ? main.Groups[1].Value : html;

            var form = Regex.Match(html, @"<form\b[^>]*>.*?</form>", RegexOptions.Singleline);
            var formTag = form.Success ? Regex.Match(form.Value, @"<form\b[^>]*>").Value : string.Empty;
            var field = form.Success
                ? Regex.Matches(form.Value, @"<input\b[^>]*>").Cast<Match>()
                    .Select(m => m.Value).FirstOrDefault(t => AttributeOf(t, "name") == SearchFieldName)
                : null;
            var submit = form.Success &&
                Regex.IsMatch(form.Value, "<button\\b[^>]*type=\"submit\"|<input\\b[^>]*type=\"submit\"", RegexOptions.IgnoreCase);

            var heading = Regex.Match(content, "<h2[^>]*>(.*?)</h2>", RegexOptions.Singleline);
            var headingHtml = heading.Success ? heading.Groups[1].Value : string.Empty;
            var headingText = Regex.Replace(WebUtility.HtmlDecode(Regex.Replace(headingHtml, "<[^>]+>", " ")), @"\s+", " ").Trim();
            var count = Regex.Match(headingText, @"\d+");
            var hrefs = Regex.Matches(content, "<a\\b[^>]*class=\"[^\"]*\\bpage-link\\b[^\"]*\"[^>]*>").Cast<Match>()
                .Select(m => AttributeOf(m.Value, "href")).ToList();

            return new ArchiveSearchPageOutcome(
                (int)status,
                html,
                new ArchiveSearchForm(
                    form.Success,
                    form.Success && AttributeOf(formTag, "method").Equals("get", StringComparison.OrdinalIgnoreCase),
                    AttributeOf(formTag, "action"),
                    field != null,
                    field == null ? string.Empty : AttributeOf(field, "value"),
                    submit),
                headingHtml,
                headingText,
                count.Success ? int.Parse(count.Value) : (int?)null,
                Regex.Matches(content, @"<article\b").Count,
                Regex.IsMatch(content, "No posts matched", RegexOptions.IgnoreCase),
                hrefs,
                Regex.Matches(content, @"<article\b.*?<h3[^>]*>(.*?)</h3>", RegexOptions.Singleline).Cast<Match>()
                    .Select(m => WebUtility.HtmlDecode(m.Groups[1].Value).Trim()).ToList());
        }

        private static string AttributeOf(string tag, string name)
        {
            var m = Regex.Match(tag, "\\s" + name + "=\"([^\"]*)\"", RegexOptions.IgnoreCase);
            return m.Success ? m.Groups[1].Value : string.Empty;
        }

        /// <summary>
        /// Opens the archive and, for every post listed, reads the "N min read" its card shows,
        /// with the minutes the helper computes for the text of that post's own page.
        /// </summary>
        /// <returns>One entry per listed post: the minutes shown (0 when none) and the minutes expected.</returns>
        // AC-005
        public IReadOnlyList<(int Shown, int Expected)> ArchiveShowsReadingTimePerPost()
        {
            var articles = Regex.Split(Page("/blog"), "<article>").Skip(1).ToList();
            return articles.Select(a =>
            {
                var link = Regex.Match(a, "<a href=\"(/blog/[^\"]+)\"");
                if (!link.Success)
                {
                    throw new InvalidOperationException("An archive card links to no post");
                }
                return (MinutesIn(a), ExpectedMinutesOf(Page(link.Groups[1].Value)));
            }).ToList();
        }

        /// <summary>
        /// Seeds an archive as described, then asks the post list endpoint for one page of it.
        /// Paging values left out are not sent, so the endpoint's defaults apply.
        /// </summary>
        /// <param name="archive">The archive to seed.</param>
        /// <param name="index">The zero-based page, or null to leave it out.</param>
        /// <param name="pageSize">The page length, or null to leave it out.</param>
        /// <returns>What the endpoint answered, with the titles of the seeded published posts, newest first.</returns>
        // AC-001
        // AC-002
        // AC-005
        public PostListOutcome PostListPage(ArchiveSpec archive, int? index = null, int? pageSize = null)
        {
            using (var host = HttpDriver.InProcess())
            {
                var published = Seed(host, archive, out var archiveId);
                var query = new List<string>();
                if (index.HasValue)
                {
                    query.Add("index=" + index.Value);
                }
                if (pageSize.HasValue)
                {
                    query.Add("pageSize=" + pageSize.Value);
                }
                var path = "/api/post/list/" + archiveId + (query.Count > 0 ? "?" + string.Join("&", query) : string.Empty);
                var result = host.Fetch(path);
                var status = (int)result.Observation[HttpDriver.StatusKey];
                var body = result.Observation.TryGetValue(HttpDriver.BodyKey, out var b) ? (string)b : string.Empty;
                return new PostListOutcome(status, status == 200 ? ParseEntries(body) : new ListedPost[0], published);
            }
        }

        /// <summary>
        /// Seeds an archive holding one published post with content blocks, lists it,
        /// and reads the fields of the single entry returned.
        /// </summary>
        /// <returns>The status and the one listed entry (null when none was listed).</returns>
        // AC-003
        public (int Status, ListedPost Entry) PostListEntryFields()
        {
            var outcome = PostListPage(new ArchiveSpec(published: 1, drafts: 0, withBlocks: true));
            return (outcome.Status, outcome.Posts.FirstOrDefault());
        }

        /// <summary>The status the post list endpoint answers for an archive id that no archive has.</summary>
        /// <returns>The HTTP status code.</returns>
        // AC-004
        public int PostListStatusForUnknownArchive()
        {
            using (var host = HttpDriver.InProcess())
            {
                return (int)host.Fetch("/api/post/list/" + Guid.NewGuid()).Observation[HttpDriver.StatusKey];
            }
        }

        /// <summary>
        /// The status the post list endpoint answers an existing archive for a caller, under the given access configuration.
        /// </summary>
        /// <param name="anonymousAllowed">Whether the Web API allows anonymous access.</param>
        /// <param name="callerHasPermission">Whether the caller holds the post API permission.</param>
        /// <returns>The status and the number of entries listed.</returns>
        // AC-006
        public (int Status, int Listed) PostListStatusForCaller(bool anonymousAllowed, bool callerHasPermission)
        {
            using (var host = HttpDriver.InProcess(anonymousAllowed, callerHasPermission))
            {
                Seed(host, new ArchiveSpec(published: 2, drafts: 0), out var archiveId);
                var result = host.Fetch("/api/post/list/" + archiveId);
                var status = (int)result.Observation[HttpDriver.StatusKey];
                var listed = status == 200 ? ParseEntries((string)result.Observation[HttpDriver.BodyKey]).Count : 0;
                return (status, listed);
            }
        }

        /// <summary>
        /// Seeds the posts of the spec, then asks the related posts endpoint for the titles related to the spec's subject post.
        /// </summary>
        /// <param name="spec">The posts to seed.</param>
        /// <param name="take">The maximum number of related posts to ask for, or null to leave it out.</param>
        /// <returns>The status and the related post titles in the order returned.</returns>
        // AC-001
        // AC-002
        // AC-003
        // AC-004
        // AC-005
        public RelatedPostsOutcome RelatedPostTitles(RelatedPostsSpec spec, int? take = null) =>
            RelatedPosts(spec, take);

        /// <summary>
        /// Seeds the posts of the spec, then asks the related posts endpoint for the subject post and reads the raw entries.
        /// </summary>
        /// <param name="spec">The posts to seed.</param>
        /// <returns>The status, the titles and the property names present on each returned entry.</returns>
        // AC-006
        public RelatedPostsOutcome RelatedPostsAsInfo(RelatedPostsSpec spec) => RelatedPosts(spec, null);

        /// <summary>The status the related posts endpoint answers for a post id that no post has.</summary>
        /// <returns>The HTTP status code.</returns>
        // AC-007
        public int RelatedPostsStatusForUnknownPost()
        {
            using (var host = HttpDriver.InProcess())
            {
                return (int)host.Fetch("/api/post/related/" + Guid.NewGuid()).Observation[HttpDriver.StatusKey];
            }
        }

        /// <summary>
        /// The status the related posts endpoint answers for an existing post and a caller, under the given access configuration.
        /// </summary>
        /// <param name="anonymousAllowed">Whether the Web API allows anonymous access.</param>
        /// <param name="callerHasPermission">Whether the caller holds the post API permission.</param>
        /// <returns>The status and the number of related posts returned.</returns>
        // AC-008
        public (int Status, int Related) RelatedPostsStatusForCaller(bool anonymousAllowed, bool callerHasPermission)
        {
            using (var host = HttpDriver.InProcess(anonymousAllowed, callerHasPermission))
            {
                var spec = new RelatedPostsSpec(
                    RelatedPostSeed.Published("Subject", new DateTime(2001, 1, 1), "Category X", "Tag A"),
                    RelatedPostSeed.Published("Sharer one", new DateTime(2002, 1, 1), "Category X", "Tag A"),
                    RelatedPostSeed.Published("Sharer two", new DateTime(2003, 1, 1), "Category X"));
                var outcome = FetchRelated(host, spec, null);
                return (outcome.Status, outcome.Titles.Count);
            }
        }

        /// <summary>
        /// Seeds the posts of the spec, then searches the spec's first archive through the search endpoint.
        /// </summary>
        /// <param name="archive">The posts to seed; the first archive is the one searched.</param>
        /// <param name="text">The search text, or null to leave <c>q</c> out.</param>
        /// <param name="index">The zero-based page, or null to leave it out.</param>
        /// <param name="pageSize">The page length, or null to leave it out.</param>
        /// <returns>The status, the total of matches, the titles of the page in the order returned and whether any returned post carries blocks.</returns>
        // AC-001
        // AC-002
        // AC-003
        // AC-004
        // AC-005
        // AC-007
        // AC-008
        // AC-018
        public SearchOutcome SearchArchivePosts(SearchSpec archive, string text, int? index = null, int? pageSize = null)
        {
            using (var host = HttpDriver.InProcess())
            {
                var seeded = SeedSearch(host, archive);
                var query = new List<string>();
                if (text != null)
                {
                    query.Add("q=" + Uri.EscapeDataString(text));
                }
                if (index.HasValue)
                {
                    query.Add("index=" + index.Value);
                }
                if (pageSize.HasValue)
                {
                    query.Add("pageSize=" + pageSize.Value);
                }
                var path = "/api/post/search/" + seeded.ArchiveId + (query.Count > 0 ? "?" + string.Join("&", query) : string.Empty);
                var result = host.Fetch(path);
                var status = (int)result.Observation[HttpDriver.StatusKey];
                var body = result.Observation.TryGetValue(HttpDriver.BodyKey, out var b) ? (string)b : string.Empty;
                if (status != 200)
                {
                    return new SearchOutcome(status, 0, new string[0], false);
                }
                using (var doc = JsonDocument.Parse(body))
                {
                    var total = doc.RootElement.EnumerateObject().First(p => p.Name.ToLowerInvariant() == "total").Value.GetInt32();
                    var posts = doc.RootElement.EnumerateObject().First(p => p.Name.ToLowerInvariant() == "posts").Value.EnumerateArray().ToList();
                    var titles = posts
                        .Select(e => e.EnumerateObject().First(p => p.Name.ToLowerInvariant() == "title").Value.GetString())
                        .ToList();
                    var anyBlocks = posts.Any(e => e.EnumerateObject().Any(p =>
                        p.Name.ToLowerInvariant() == "blocks" &&
                        p.Value.ValueKind != JsonValueKind.Null &&
                        !(p.Value.ValueKind == JsonValueKind.Array && p.Value.GetArrayLength() == 0)));
                    return new SearchOutcome(status, total, titles, anyBlocks);
                }
            }
        }

        /// <summary>
        /// Seeds the posts of the spec, then requests the given path and query of the Web API as written.
        /// The tokens <c>{archiveId}</c> (the spec's first archive) and <c>{postId}</c> (its first post, an id no archive has) are replaced by ids.
        /// </summary>
        /// <param name="archive">The posts to seed.</param>
        /// <param name="rawPathAndQuery">The path and query, e.g. /api/post/search/{archiveId}?q=a.</param>
        /// <returns>The HTTP status code.</returns>
        // AC-009
        public int SearchStatusForRequest(SearchSpec archive, string rawPathAndQuery)
        {
            using (var host = HttpDriver.InProcess())
            {
                var seeded = SeedSearch(host, archive);
                var path = rawPathAndQuery
                    .Replace("{archiveId}", seeded.ArchiveId.ToString())
                    .Replace("{postId}", seeded.FirstPostId.ToString());
                return (int)host.Fetch(path).Observation[HttpDriver.StatusKey];
            }
        }

        /// <summary>
        /// The statuses the search endpoint and the post list endpoint answer the same caller for an existing archive, under the given access configuration.
        /// </summary>
        /// <param name="anonymousAllowed">Whether the Web API allows anonymous access.</param>
        /// <param name="callerHasPermission">Whether the caller holds the post API permission.</param>
        /// <returns>The status of <c>search/</c> and of <c>list/</c>.</returns>
        // AC-010
        public (int Search, int List) SearchStatusForCaller(bool anonymousAllowed, bool callerHasPermission)
        {
            using (var host = HttpDriver.InProcess(anonymousAllowed, callerHasPermission))
            {
                var seeded = SeedSearch(host, new SearchSpec(
                    RelatedPostSeed.Published("Rust one", new DateTime(2001, 1, 1), "News"),
                    RelatedPostSeed.Published("Rust two", new DateTime(2002, 1, 1), "News")));
                var search = host.Fetch("/api/post/search/" + seeded.ArchiveId + "?q=rust");
                var list = host.Fetch("/api/post/list/" + seeded.ArchiveId);
                return ((int)search.Observation[HttpDriver.StatusKey], (int)list.Observation[HttpDriver.StatusKey]);
            }
        }

        /// <summary>
        /// Seeds a published control post and the given post (or none), then calls both comment endpoints for the given post's id
        /// (an id no post has when <paramref name="post"/> is null) and for the control post.
        /// </summary>
        /// <param name="post">The post the endpoints are asked about, or null for an unknown id.</param>
        /// <returns>The status of GET and POST for the post, and of GET and POST for the visible control post, and how many comments
        /// (approved or held) are stored for each afterwards.</returns>
        // AC-006
        public PostCommentsAccessOutcome PostCommentsStatusForPost(RelatedPostSeed post)
        {
            using (var host = HttpDriver.InProcess(allowAnonymousAccess: true, callerHasPermission: true))
            {
                var archiveId = (Guid)host.Exec(
                    HttpDriver.CreateArchiveAction,
                    new Dictionary<string, object> { ["title"] = "Access archive " + Guid.NewGuid().ToString("N") }).Observation["archiveId"];
                var controlId = SeedAccessPost(host, archiveId, RelatedPostSeed.Published("Control post", new DateTime(2001, 1, 1), "Access"));
                var targetId = post == null ? Guid.NewGuid() : SeedAccessPost(host, archiveId, post);
                var control = CommentEndpointStatuses(host, controlId);
                var target = CommentEndpointStatuses(host, targetId);
                return new PostCommentsAccessOutcome(
                    target.Get, target.Post, control.Get, control.Post,
                    StoredCommentCount(host, targetId), StoredCommentCount(host, controlId));
            }
        }

        /// <summary>
        /// Seeds a published post, then calls both comment endpoints and the post list endpoint as a caller under the given access configuration.
        /// </summary>
        /// <param name="anonymousAllowed">Whether the Web API allows anonymous access.</param>
        /// <param name="callerHasPermission">Whether the caller holds the post API permission.</param>
        /// <returns>The statuses of the comments GET, the comments POST and of <c>list/</c>.</returns>
        // AC-017
        public (int CommentsGet, int CommentsPost, int List) PostCommentsStatusForCaller(bool anonymousAllowed, bool callerHasPermission)
        {
            using (var host = HttpDriver.InProcess(anonymousAllowed, callerHasPermission))
            {
                var archiveId = (Guid)host.Exec(
                    HttpDriver.CreateArchiveAction,
                    new Dictionary<string, object> { ["title"] = "Access archive " + Guid.NewGuid().ToString("N") }).Observation["archiveId"];
                var postId = SeedAccessPost(host, archiveId, RelatedPostSeed.Published("Visible post", new DateTime(2001, 1, 1), "Access"));
                var statuses = CommentEndpointStatuses(host, postId);
                var list = host.Fetch("/api/post/list/" + archiveId);
                return (statuses.Get, statuses.Post, (int)list.Observation[HttpDriver.StatusKey]);
            }
        }

        /// <summary>The routes of the post API that exist besides the comment endpoints.</summary>
        public static readonly string[] PostApiRoutes =
        {
            "{id}", "{archiveId}/{slug}", "info/{id}", "info/{archiveId}/{slug}", "list/{archiveId}", "search/{archiveId}", "related/{id}"
        };

        /// <summary>Seeds a published post in an archive and returns the raw body the list route answers for it.</summary>
        /// <param name="spec">The post to seed.</param>
        /// <returns>The response body of <c>list/{archiveId}</c>.</returns>
        // AC-010
        public string PostApiListRouteBody(RelatedPostSeed spec)
        {
            using (var host = HttpDriver.InProcess())
            {
                var archiveId = (Guid)host.Exec(
                    HttpDriver.CreateArchiveAction,
                    new Dictionary<string, object> { ["title"] = "Routes archive " + Guid.NewGuid().ToString("N") }).Observation["archiveId"];
                SeedAccessPost(host, archiveId, spec);
                var list = host.Fetch("/api/post/list/" + archiveId);
                return list.Observation.TryGetValue(HttpDriver.BodyKey, out var body) ? (string)body : string.Empty;
            }
        }

        /// <summary>Seeds a published post (slug <c>route-post</c>) in an archive and requests each existing post API route for it.</summary>
        /// <param name="spec">The post to seed; it needs a slug.</param>
        /// <returns>The status each route of <see cref="PostApiRoutes"/> answered.</returns>
        // AC-016
        public IReadOnlyDictionary<string, int> PostApiRouteStatuses(RelatedPostSeed spec)
        {
            using (var host = HttpDriver.InProcess())
            {
                var archiveId = (Guid)host.Exec(
                    HttpDriver.CreateArchiveAction,
                    new Dictionary<string, object> { ["title"] = "Routes archive " + Guid.NewGuid().ToString("N") }).Observation["archiveId"];
                var postId = SeedAccessPost(host, archiveId, spec);
                var statuses = new Dictionary<string, int>();
                foreach (var route in PostApiRoutes)
                {
                    var path = "/api/post/" + route
                        .Replace("{id}", postId.ToString())
                        .Replace("{archiveId}", archiveId.ToString())
                        .Replace("{slug}", spec.Slug)
                        + (route.StartsWith("search/") ? "?q=route" : string.Empty);
                    statuses[route] = (int)host.Fetch(path).Observation[HttpDriver.StatusKey];
                }
                return statuses;
            }
        }

        /// <summary>
        /// Seeds the posts of the spec, then asks the adjacent posts endpoint for the spec's subject (or the post titled <paramref name="ofTitle"/>).
        /// </summary>
        /// <param name="spec">The posts to seed.</param>
        /// <param name="ofTitle">The title of the post to ask about; null asks about the subject.</param>
        /// <returns>The status and the previous and next post as returned.</returns>
        // AC-001
        // AC-002
        // AC-003
        // AC-005
        // AC-007
        public AdjacentPostsOutcome AdjacentPosts(AdjacentPostsSpec spec, string ofTitle = null)
        {
            using (var host = HttpDriver.InProcess())
            {
                var ids = SeedAdjacent(host, spec);
                return FetchAdjacent(host, ids[ofTitle ?? spec.Subject.Title]);
            }
        }

        /// <summary>
        /// Seeds the posts of the spec, finds the post that has no previous and the one that has no next, then walks from the
        /// first through each next neighbour and from the last through each previous neighbour, never visiting a post twice.
        /// Both walks run on the same seeded posts.
        /// </summary>
        /// <param name="spec">The posts to seed.</param>
        /// <returns>The titles visited going forward from the post without a previous, and going backward from the post without a next.</returns>
        // AC-004
        public (IReadOnlyList<string> Forward, IReadOnlyList<string> Backward) AdjacentPostsWalks(AdjacentPostsSpec spec)
        {
            using (var host = HttpDriver.InProcess())
            {
                var ids = SeedAdjacent(host, spec);
                var outcomes = ids.ToDictionary(pair => pair.Key, pair => FetchAdjacent(host, pair.Value));
                IReadOnlyList<string> Walk(string start, bool forward)
                {
                    var visited = new List<string> { start };
                    while (visited.Count <= ids.Count + 1)
                    {
                        var title = forward ? outcomes[visited[visited.Count - 1]].NextTitle : outcomes[visited[visited.Count - 1]].PreviousTitle;
                        if (title == null || !ids.ContainsKey(title))
                        {
                            break;
                        }
                        visited.Add(title);
                    }
                    return visited;
                }
                var first = outcomes.Where(o => o.Value.PreviousTitle == null).Select(o => o.Key).FirstOrDefault();
                var last = outcomes.Where(o => o.Value.NextTitle == null).Select(o => o.Key).FirstOrDefault();
                if (first == null || last == null)
                {
                    // Every post has both neighbours (or the endpoint is missing): report no walk.
                    return (new string[0], new string[0]);
                }
                return (Walk(first, true), Walk(last, false));
            }
        }

        /// <summary>
        /// Seeds the posts of the spec, then asks the adjacent posts endpoint about the subject as a caller who holds the
        /// <see cref="WebApiTestHost.MembersPermission"/> public permission or not.
        /// </summary>
        /// <param name="spec">The posts to seed.</param>
        /// <param name="callerHasPermission">Whether the caller holds the members permission.</param>
        /// <returns>The status and the previous and next post as returned.</returns>
        // AC-006
        public AdjacentPostsOutcome AdjacentPostsAsCaller(AdjacentPostsSpec spec, bool callerHasPermission)
        {
            using (var host = HttpDriver.InProcess(callerHoldsMembersPermission: callerHasPermission))
            {
                var ids = SeedAdjacent(host, spec);
                return FetchAdjacent(host, ids[spec.Subject.Title]);
            }
        }

        /// <summary>
        /// The status the adjacent posts endpoint answers for a post (an id no post has when <paramref name="post"/> is null)
        /// and for a visible control post that sits between two published posts.
        /// </summary>
        /// <param name="post">The post asked about, or null for an unknown id.</param>
        /// <returns>The status for the post and for the control post.</returns>
        // AC-008
        public (int Status, int ControlStatus) AdjacentPostsStatusForPost(RelatedPostSeed post)
        {
            using (var host = HttpDriver.InProcess())
            {
                var archiveId = (Guid)host.Exec(
                    HttpDriver.CreateArchiveAction,
                    new Dictionary<string, object> { ["title"] = "Adjacent archive " + Guid.NewGuid().ToString("N") }).Observation["archiveId"];
                SeedAccessPost(host, archiveId, RelatedPostSeed.Published("Older control", new DateTime(2000, 6, 1), "Access"));
                var controlId = SeedAccessPost(host, archiveId, RelatedPostSeed.Published("Control post", new DateTime(2001, 1, 1), "Access"));
                SeedAccessPost(host, archiveId, RelatedPostSeed.Published("Newer control", new DateTime(2002, 6, 1), "Access"));
                var targetId = post == null ? Guid.NewGuid() : SeedAccessPost(host, archiveId, post);
                return (FetchAdjacent(host, targetId).Status, FetchAdjacent(host, controlId).Status);
            }
        }

        /// <summary>
        /// The status the adjacent posts endpoint answers for an existing post and a caller, under the given access configuration.
        /// </summary>
        /// <param name="anonymousAllowed">Whether the Web API allows anonymous access.</param>
        /// <param name="callerHasPermission">Whether the caller holds the post API permission.</param>
        /// <returns>The status and the number of neighbours returned (0 to 2).</returns>
        // AC-009
        public (int Status, int Neighbours) AdjacentPostsStatusForCaller(bool anonymousAllowed, bool callerHasPermission)
        {
            using (var host = HttpDriver.InProcess(anonymousAllowed, callerHasPermission))
            {
                var spec = new AdjacentPostsSpec(
                    RelatedPostSeed.Published("Middle", new DateTime(2001, 1, 2), "Access"),
                    RelatedPostSeed.Published("Older", new DateTime(2001, 1, 1), "Access"),
                    RelatedPostSeed.Published("Newer", new DateTime(2001, 1, 3), "Access"));
                var outcome = FetchAdjacent(host, SeedAdjacent(host, spec)[spec.Subject.Title]);
                return (outcome.Status, (outcome.PreviousTitle == null ? 0 : 1) + (outcome.NextTitle == null ? 0 : 1));
            }
        }

        /// <summary>
        /// Seeds the posts of the spec, then loads the subject through the real post page model and asks it for the
        /// previous and next post the page would link.
        /// </summary>
        /// <param name="spec">The posts to seed.</param>
        /// <param name="readerHoldsMembers">Whether the reader holds the members permission.</param>
        /// <returns>The titles of the previous and next post, null for none.</returns>
        // AC-011
        // AC-012
        public AdjacentPageResult AdjacentLinksOnPage(AdjacentPostsSpec spec, bool readerHoldsMembers = false)
        {
            using (var host = HttpDriver.InProcess())
            {
                var ids = SeedAdjacent(host, spec);
                return (AdjacentPageResult)host.Exec(
                    HttpDriver.AdjacentPostsOnPageAction,
                    new Dictionary<string, object> { ["postId"] = ids[spec.Subject.Title], ["readerHoldsMembers"] = readerHoldsMembers }).Observation["page"];
            }
        }

        /// <summary>Reads the archive of the running site and lists the slugs of its posts, newest first (the order the archive shows).</summary>
        /// <returns>The post slugs, newest first.</returns>
        // AC-011
        public IReadOnlyList<string> ArchivePostSlugsNewestFirst()
        {
            var slugs = new List<string>();
            for (var page = 1; page <= 20; page++)
            {
                var html = Page(page == 1 ? "/blog" : "/blog/page/" + page);
                var found = Regex.Matches(html, "<article>.*?<a href=\"/blog/([^\"/]+)\"", RegexOptions.Singleline)
                    .Cast<Match>().Select(m => m.Groups[1].Value).Where(slug => !slugs.Contains(slug)).ToList();
                if (found.Count == 0)
                {
                    break;
                }
                slugs.AddRange(found);
            }
            return slugs;
        }

        /// <summary>
        /// Opens the post page of the given slug on the running site and reads its previous/next navigation: the
        /// <c>adjacent-posts</c> block, its rel="prev" and rel="next" links with their titles, whether the block comes before the
        /// related-posts section, and the neighbours the archive order expects for that post, with the titles their own pages show.
        /// </summary>
        /// <param name="postSlug">The slug of the post under /blog.</param>
        /// <returns>What the page shows of the adjacent posts and what it should show.</returns>
        // AC-011
        public PostPageAdjacentOutcome PostPageAdjacentLinks(string postSlug)
        {
            var html = Page("/blog/" + postSlug);
            var nav = ReadAdjacentNav(html);
            var beforeRelated = true;
            if (nav.Present)
            {
                var related = Regex.Match(html, "<section[^>]*class=\"[^\"]*\\brelated-posts\\b");
                beforeRelated = related.Success && nav.Index < related.Index;
            }
            var relatedPresent = Regex.IsMatch(html, "<section[^>]*class=\"[^\"]*\\brelated-posts\\b");

            var slugs = ArchivePostSlugsNewestFirst().ToList();
            var at = slugs.IndexOf(postSlug);
            var expectedPrevious = at >= 0 && at + 1 < slugs.Count ? "/blog/" + slugs[at + 1] : null;
            var expectedNext = at > 0 ? "/blog/" + slugs[at - 1] : null;
            return new PostPageAdjacentOutcome(nav.Present, nav.Previous, nav.Next, beforeRelated, expectedPrevious, expectedNext)
            {
                RelatedPresent = relatedPresent,
                NavLinkCount = nav.LinkCount,
                // The title each neighbour's own page shows in its heading: what its link should read.
                ExpectedPreviousTitle = expectedPrevious == null ? null : HeadingOf(Page(expectedPrevious)),
                ExpectedNextTitle = expectedNext == null ? null : HeadingOf(Page(expectedNext))
            };
        }

        /// <summary>
        /// Seeds the posts of the spec, then renders the subject's post page in process through the real RazorWeb page
        /// (Pages/Post.cshtml with its layout, compiled into the site's build) at the permalink the routing middleware resolves,
        /// for a reader who holds the members permission or not, and reads its previous/next navigation.
        /// </summary>
        /// <param name="spec">The posts to seed.</param>
        /// <param name="readerHoldsMembers">Whether the reader holds the <see cref="WebApiTestHost.MembersPermission"/> public permission.</param>
        /// <returns>What the rendered page shows of the adjacent posts, with the permalink of every seeded post.</returns>
        // AC-011
        // AC-012
        public RenderedAdjacentPage AdjacentLinksOnRenderedPostPage(AdjacentPostsSpec spec, bool readerHoldsMembers = false)
        {
            using (var host = HttpDriver.InProcess(callerHoldsMembersPermission: readerHoldsMembers, renderSitePages: true))
            {
                var ids = SeedAdjacent(host, spec);
                var permalinks = ids.ToDictionary(
                    pair => pair.Key,
                    pair => (string)host.Exec(
                        HttpDriver.GetPostPermalinkAction,
                        new Dictionary<string, object> { ["postId"] = pair.Value }).Observation["permalink"]);
                var path = permalinks[spec.Subject.Title];
                var result = host.Fetch(path);
                var status = result.Observation.TryGetValue(HttpDriver.StatusKey, out var s) ? (int)s : 0;
                var html = result.Observation.TryGetValue(HttpDriver.BodyKey, out var b) ? (string)b : string.Empty;
                if (status != 200)
                {
                    throw new InvalidOperationException(
                        "The post page " + path + " answered " + status + ": " + (html.Length > 2000 ? html.Substring(0, 2000) : html));
                }
                var nav = ReadAdjacentNav(html);
                return new RenderedAdjacentPage(
                    HeadingOf(html),
                    nav.Present,
                    Regex.IsMatch(html, "\\badjacent-posts\\b"),
                    nav.Previous,
                    nav.Next,
                    nav.LinkCount,
                    permalinks);
            }
        }

        private static (bool Present, int Index, AdjacentLink Previous, AdjacentLink Next, int LinkCount) ReadAdjacentNav(string html)
        {
            var nav = Regex.Match(
                html, "<nav[^>]*class=\"[^\"]*\\badjacent-posts\\b[^\"]*\"[^>]*>(.*?)</nav>", RegexOptions.Singleline);
            if (!nav.Success)
            {
                return (false, -1, null, null, 0);
            }
            AdjacentLink previous = null, next = null;
            foreach (Match anchor in Regex.Matches(nav.Groups[1].Value, "<a\\b([^>]*)>(.*?)</a>", RegexOptions.Singleline))
            {
                var rel = Regex.Match(anchor.Groups[1].Value, "rel=\"([^\"]*)\"");
                var href = Regex.Match(anchor.Groups[1].Value, "href=\"([^\"]*)\"");
                // The link reads "&laquo; Title" or "Title &raquo;" (decoded to the arrow characters): the arrow is decoration, the rest is the neighbour's title.
                var text = WebUtility.HtmlDecode(Regex.Replace(anchor.Groups[2].Value, "<[^>]+>", " ")).Trim();
                var link = new AdjacentLink(
                    Regex.Replace(text, "^\u00AB\\s*|\\s*\u00BB$", string.Empty),
                    href.Success ? href.Groups[1].Value : string.Empty);
                if (rel.Success && rel.Groups[1].Value == "prev") { previous = link; }
                if (rel.Success && rel.Groups[1].Value == "next") { next = link; }
            }
            return (true, nav.Index, previous, next, Regex.Matches(nav.Groups[1].Value, "<a\\b[^>]*href=\"[^\"]+\"").Count);
        }

        private static string HeadingOf(string html)
        {
            var heading = Regex.Match(html, "<h1[^>]*>(.*?)</h1>", RegexOptions.Singleline);
            return heading.Success
                ? Regex.Replace(WebUtility.HtmlDecode(Regex.Replace(heading.Groups[1].Value, "<[^>]+>", " ")), @"\s+", " ").Trim()
                : null;
        }

        private static Dictionary<string, Guid> SeedAdjacent(HttpDriver host, AdjacentPostsSpec spec)
        {
            var archiveIds = new Dictionary<int, Guid>();
            var ids = new Dictionary<string, Guid>();
            foreach (var post in spec.Posts)
            {
                if (!archiveIds.TryGetValue(post.Archive, out var archiveId))
                {
                    archiveId = (Guid)host.Exec(
                        HttpDriver.CreateArchiveAction,
                        new Dictionary<string, object> { ["title"] = "Archive " + post.Archive + " " + Guid.NewGuid().ToString("N") }).Observation["archiveId"];
                    archiveIds[post.Archive] = archiveId;
                }
                ids[post.Title] = (Guid)host.Exec(
                    HttpDriver.CreatePostAction,
                    new Dictionary<string, object>
                    {
                        ["archiveId"] = archiveId,
                        ["title"] = post.Title,
                        ["published"] = post.PublishedAt,
                        ["blockText"] = spec.WithBlocks ? "Some text in a content block" : null,
                        ["category"] = post.Category,
                        ["permission"] = post.Permission,
                        ["tags"] = post.Tags.Count == 0 ? null : post.Tags.ToArray()
                    }).Observation["postId"];
            }
            return ids;
        }

        private static AdjacentPostsOutcome FetchAdjacent(HttpDriver host, Guid postId)
        {
            var result = host.Fetch("/api/post/adjacent/" + postId);
            var status = (int)result.Observation[HttpDriver.StatusKey];
            var body = result.Observation.TryGetValue(HttpDriver.BodyKey, out var b) ? (string)b : string.Empty;
            if (status != 200)
            {
                return new AdjacentPostsOutcome(status, null, null, null, null);
            }
            using (var doc = JsonDocument.Parse(body))
            {
                string[] PropertiesOf(JsonElement e) => e.ValueKind != JsonValueKind.Object ? null : e.EnumerateObject()
                    .Where(p => !(p.Name.ToLowerInvariant() == "blocks" && (p.Value.ValueKind == JsonValueKind.Null || (p.Value.ValueKind == JsonValueKind.Array && p.Value.GetArrayLength() == 0))))
                    .Select(p => p.Name.ToLowerInvariant()).ToArray();
                string TitleOf(JsonElement e) => e.ValueKind != JsonValueKind.Object ? null :
                    e.EnumerateObject().First(p => p.Name.ToLowerInvariant() == "title").Value.GetString();
                JsonElement Side(string name)
                {
                    foreach (var p in doc.RootElement.EnumerateObject())
                    {
                        if (p.Name.ToLowerInvariant() == name)
                        {
                            return p.Value.Clone();
                        }
                    }
                    return default;
                }
                var previous = Side("previous");
                var next = Side("next");
                return new AdjacentPostsOutcome(status, TitleOf(previous), TitleOf(next), PropertiesOf(previous), PropertiesOf(next));
            }
        }

        private static Guid SeedAccessPost(HttpDriver host, Guid archiveId, RelatedPostSeed post) =>
            (Guid)host.Exec(
                HttpDriver.CreatePostAction,
                new Dictionary<string, object>
                {
                    ["archiveId"] = archiveId,
                    ["title"] = post.Title,
                    ["published"] = post.PublishedAt,
                    ["category"] = post.Category,
                    ["permission"] = post.Permission,
                    ["slug"] = post.Slug
                }).Observation["postId"];

        private static int StoredCommentCount(HttpDriver host, Guid postId) =>
            ((IReadOnlyList<Piranha.Models.Comment>)host.Exec(
                HttpDriver.GetStoredCommentsAction,
                new Dictionary<string, object> { ["postId"] = postId }).Observation["comments"]).Count;

        private static (int Get, int Post) CommentEndpointStatuses(HttpDriver host, Guid postId)
        {
            var path = "/api/post/comments/" + postId;
            var get = (int)host.Fetch(path).Observation[HttpDriver.StatusKey];
            var post = (int)host.PostJson(path, "{\"author\":\"Ada\",\"email\":\"ada@example.org\",\"body\":\"Nice post\"}").Observation[HttpDriver.StatusKey];
            return (get, post);
        }

        /// <summary>
        /// Seeds a published post with the spec's comments, then lists its comments through
        /// <c>GET api/post/comments/{postId}</c> with the given paging.
        /// </summary>
        /// <param name="spec">The post and comments to seed.</param>
        /// <param name="index">The zero-based page, or null to leave it out.</param>
        /// <param name="pageSize">The page length, or null to leave it out.</param>
        /// <returns>The status, the total, the comments of the page in the order returned and the ids of the seeded comments in spec order.</returns>
        // AC-001
        // AC-002
        // AC-003
        // AC-004
        // AC-005
        public PostCommentsOutcome PostComments(PostCommentsSpec spec, int? index = null, int? pageSize = null)
        {
            using (var host = HttpDriver.InProcess())
            {
                var archive = host.Exec(
                    HttpDriver.CreateArchiveAction,
                    new Dictionary<string, object> { ["title"] = "Comments archive " + Guid.NewGuid().ToString("N") });
                var post = host.Exec(
                    HttpDriver.CreatePostAction,
                    new Dictionary<string, object>
                    {
                        ["archiveId"] = (Guid)archive.Observation["archiveId"],
                        ["title"] = "Commented post",
                        ["published"] = new DateTime(2001, 1, 1),
                        ["enableComments"] = spec.EnableComments,
                        ["closeCommentsAfterDays"] = spec.CloseCommentsAfterDays
                    });
                var postId = (Guid)post.Observation["postId"];
                var seededIds = new List<Guid>();
                foreach (var comment in spec.Comments)
                {
                    var created = host.Exec(
                        HttpDriver.CreateCommentAction,
                        new Dictionary<string, object>
                        {
                            ["postId"] = postId,
                            ["approved"] = comment.IsApproved,
                            ["created"] = comment.Created,
                            ["author"] = comment.Author,
                            ["body"] = comment.Body,
                            ["email"] = comment.Email,
                            ["url"] = comment.Url,
                            ["userId"] = comment.UserId,
                            ["ipAddress"] = comment.IpAddress,
                            ["userAgent"] = comment.UserAgent
                        });
                    seededIds.Add((Guid)created.Observation["commentId"]);
                }
                if (spec.PageSizeSetting.HasValue)
                {
                    host.Exec(HttpDriver.SetCommentsPageSizeAction, new Dictionary<string, object> { ["pageSize"] = spec.PageSizeSetting.Value });
                }
                var query = new List<string>();
                if (index.HasValue)
                {
                    query.Add("index=" + index.Value);
                }
                if (pageSize.HasValue)
                {
                    query.Add("pageSize=" + pageSize.Value);
                }
                var path = "/api/post/comments/" + postId + (query.Count > 0 ? "?" + string.Join("&", query) : string.Empty);
                var result = host.Fetch(path);
                var status = (int)result.Observation[HttpDriver.StatusKey];
                var body = result.Observation.TryGetValue(HttpDriver.BodyKey, out var b) ? (string)b : string.Empty;
                if (status != 200)
                {
                    return new PostCommentsOutcome(status, 0, new ListedComment[0], seededIds);
                }
                using (var doc = JsonDocument.Parse(body))
                {
                    var total = doc.RootElement.EnumerateObject().First(p => p.Name.ToLowerInvariant() == "total").Value.GetInt32();
                    var listed = doc.RootElement.EnumerateObject().First(p => p.Name.ToLowerInvariant() == "comments").Value.EnumerateArray()
                        .Select(ReadListedComment)
                        .ToList();
                    return new PostCommentsOutcome(status, total, listed, seededIds);
                }
            }
        }

        /// <summary>
        /// Seeds a published post (as the spec says) with the spec's comments, applies the spec's CommentsApprove setting and hooks,
        /// submits the comment through <c>POST api/post/comments/{postId}</c> and reads back what the submit left behind.
        /// The setting and the hooks are process-wide: they are restored before the host is released.
        /// </summary>
        /// <param name="spec">The post, its comments, the CommentsApprove setting and the hook to start from.</param>
        /// <param name="submission">The comment to submit.</param>
        /// <returns>The answer, what is stored, the list total, the post's CommentCount and what the saved comment carried.</returns>
        // AC-003
        // AC-007
        // AC-008
        // AC-009
        // AC-011
        // AC-012
        // AC-013
        public CommentSubmitOutcome SubmitPostComment(PostCommentsSpec spec, CommentSubmission submission)
        {
            using (var host = HttpDriver.InProcess())
            {
                try
                {
                    var seeded = SeedCommentsPost(host, spec);
                    host.Exec(HttpDriver.SetCommentsApproveAction, new Dictionary<string, object> { ["approve"] = spec.ApproveSetting });

                    var saved = new List<Piranha.Models.Comment>();
                    Action<Piranha.Models.Comment> reject = null;
                    if (spec.RejectsInValidationHook)
                    {
                        reject = c => throw new System.ComponentModel.DataAnnotations.ValidationException("Rejected by the acceptance hook");
                    }
                    host.Exec(
                        HttpDriver.RegisterCommentHooksAction,
                        new Dictionary<string, object>
                        {
                            ["onValidate"] = reject,
                            ["onAfterSave"] = (Action<Piranha.Models.Comment>)(c => saved.Add(c))
                        });

                    var otherArchive = host.Exec(HttpDriver.CreateArchiveAction, new Dictionary<string, object> { ["title"] = "Other comments archive " + Guid.NewGuid().ToString("N") });
                    var otherPostId = (Guid)host.Exec(
                        HttpDriver.CreatePostAction,
                        new Dictionary<string, object>
                        {
                            ["archiveId"] = (Guid)otherArchive.Observation["archiveId"],
                            ["title"] = "Other post",
                            ["published"] = new DateTime(2001, 1, 1)
                        }).Observation["postId"];

                    var headers = new Dictionary<string, string>();
                    if (submission.RemoteIpAddress != null)
                    {
                        headers[WebApiTestHost.RemoteIpHeader] = submission.RemoteIpAddress;
                    }
                    if (submission.UserAgent != null)
                    {
                        headers["User-Agent"] = submission.UserAgent;
                    }

                    // The service stamps comments with the local wall clock, so the submit time is the one thing that cannot be a fixed date.
                    var before = DateTime.Now;
                    var result = host.PostJson("/api/post/comments/" + seeded.PostId, submission.ToJson(otherPostId), headers);
                    var after = DateTime.Now;

                    var status = (int)result.Observation[HttpDriver.StatusKey];
                    var body = result.Observation.TryGetValue(HttpDriver.BodyKey, out var b) ? (string)b : string.Empty;
                    ListedComment response = null;
                    if (status == 201)
                    {
                        using (var doc = JsonDocument.Parse(body))
                        {
                            response = ReadListedComment(doc.RootElement);
                        }
                    }

                    var stored = ((IReadOnlyList<Piranha.Models.Comment>)host.Exec(
                            HttpDriver.GetStoredCommentsAction,
                            new Dictionary<string, object> { ["postId"] = seeded.PostId }).Observation["comments"])
                        .Select(c => new StoredComment(c.Id, c.ContentId, c.Author, c.Email, c.Url, c.Body, c.Created, c.IsApproved, c.UserId))
                        .ToList();
                    var storedOnOtherPost = ((IReadOnlyList<Piranha.Models.Comment>)host.Exec(
                            HttpDriver.GetStoredCommentsAction,
                            new Dictionary<string, object> { ["postId"] = otherPostId }).Observation["comments"]).Count;
                    var commentCount = (int)host.Exec(
                        HttpDriver.GetCommentCountAction,
                        new Dictionary<string, object> { ["postId"] = seeded.PostId }).Observation["commentCount"];

                    var listResult = host.Fetch("/api/post/comments/" + seeded.PostId);
                    var listTotal = -1;
                    if ((int)listResult.Observation[HttpDriver.StatusKey] == 200)
                    {
                        using (var doc = JsonDocument.Parse((string)listResult.Observation[HttpDriver.BodyKey]))
                        {
                            listTotal = doc.RootElement.EnumerateObject().First(p => p.Name.ToLowerInvariant() == "total").Value.GetInt32();
                        }
                    }

                    var savedComment = saved.LastOrDefault();
                    return new CommentSubmitOutcome(
                        status, body, response, seeded.PostId, otherPostId, stored, storedOnOtherPost, listTotal, commentCount,
                        savedComment?.IpAddress, savedComment?.UserAgent, saved.Count, before, after);
                }
                finally
                {
                    host.Exec(HttpDriver.ClearCommentHooksAction, new Dictionary<string, object>());
                    host.Exec(HttpDriver.SetCommentsApproveAction, new Dictionary<string, object> { ["approve"] = true });
                }
            }
        }

        /// <summary>
        /// Seeds the spec's post (published on a fixed past date unless the spec says draft), applies the spec's CommentsApprove setting,
        /// submits the comment through the real post page model (<c>OnPostSaveComment</c>) and views the page twice (<c>OnGet</c>).
        /// The setting is restored before the host is released.
        /// </summary>
        /// <param name="spec">The post and the CommentsApprove setting to start from.</param>
        /// <param name="submission">The comment to submit (author, email and body fields).</param>
        /// <returns>The submit status, the stored comment count and the held notice flag on the first and the second view.</returns>
        // AC-010
        // AC-015
        public PageCommentOutcome SubmitCommentOnPostPage(PostCommentsSpec spec, CommentSubmission submission)
        {
            using (var host = HttpDriver.InProcess())
            {
                try
                {
                    var seeded = SeedCommentsPost(host, spec);
                    host.Exec(HttpDriver.SetCommentsApproveAction, new Dictionary<string, object> { ["approve"] = spec.ApproveSetting });
                    var page = (PageCommentResult)host.Exec(
                        HttpDriver.SubmitPageCommentAction,
                        new Dictionary<string, object>
                        {
                            ["postId"] = seeded.PostId,
                            ["author"] = submission.FieldText("author"),
                            ["email"] = submission.FieldText("email"),
                            ["body"] = submission.FieldText("body"),
                            ["remoteIpAddress"] = submission.RemoteIpAddress,
                            ["userAgent"] = submission.UserAgent
                        }).Observation["page"];
                    return new PageCommentOutcome(page.Status, page.StoredCount, page.HeldOnFirstView, page.HeldOnSecondView);
                }
                finally
                {
                    host.Exec(HttpDriver.SetCommentsApproveAction, new Dictionary<string, object> { ["approve"] = true });
                }
            }
        }

        /// <summary>
        /// Seeds the spec's post and has the manager save a comment on it through <c>IPostService.SaveCommentAsync</c>
        /// (no endpoint, no approval rule, no openness rule), then reads the stored comments back.
        /// </summary>
        /// <param name="spec">The post to start from, e.g. a draft or one with comments disabled.</param>
        /// <returns>The id the manager saved under and the comments stored for the post.</returns>
        // AC-014
        public ManagerCommentOutcome ManagerSavesComment(PostCommentsSpec spec)
        {
            using (var host = HttpDriver.InProcess())
            {
                var seeded = SeedCommentsPost(host, spec);
                var commentId = (Guid)host.Exec(
                    HttpDriver.CreateCommentAction,
                    new Dictionary<string, object>
                    {
                        ["postId"] = seeded.PostId,
                        ["approved"] = true,
                        ["created"] = new DateTime(2001, 1, 2),
                        ["author"] = "Manager comment"
                    }).Observation["commentId"];
                var stored = ((IReadOnlyList<Piranha.Models.Comment>)host.Exec(
                        HttpDriver.GetStoredCommentsAction,
                        new Dictionary<string, object> { ["postId"] = seeded.PostId }).Observation["comments"])
                    .Select(c => new StoredComment(c.Id, c.ContentId, c.Author, c.Email, c.Url, c.Body, c.Created, c.IsApproved, c.UserId))
                    .ToList();
                return new ManagerCommentOutcome(commentId, stored);
            }
        }

        private static (Guid PostId, IReadOnlyList<Guid> SeededIds) SeedCommentsPost(HttpDriver host, PostCommentsSpec spec)
        {
            var archive = host.Exec(
                HttpDriver.CreateArchiveAction,
                new Dictionary<string, object> { ["title"] = "Comments archive " + Guid.NewGuid().ToString("N") });
            var post = host.Exec(
                HttpDriver.CreatePostAction,
                new Dictionary<string, object>
                {
                    ["archiveId"] = (Guid)archive.Observation["archiveId"],
                    ["title"] = "Commented post",
                    ["published"] = spec.IsDraft ? null : (object)new DateTime(2001, 1, 1),
                    ["enableComments"] = spec.EnableComments,
                    ["closeCommentsAfterDays"] = spec.CloseCommentsAfterDays
                });
            var postId = (Guid)post.Observation["postId"];
            var seededIds = new List<Guid>();
            foreach (var comment in spec.Comments)
            {
                var created = host.Exec(
                    HttpDriver.CreateCommentAction,
                    new Dictionary<string, object>
                    {
                        ["postId"] = postId,
                        ["approved"] = comment.IsApproved,
                        ["created"] = comment.Created,
                        ["author"] = comment.Author,
                        ["body"] = comment.Body,
                        ["email"] = comment.Email,
                        ["url"] = comment.Url,
                        ["userId"] = comment.UserId,
                        ["ipAddress"] = comment.IpAddress,
                        ["userAgent"] = comment.UserAgent
                    });
                seededIds.Add((Guid)created.Observation["commentId"]);
            }
            return (postId, seededIds);
        }

        private static ListedComment ReadListedComment(JsonElement element)
        {
            var properties = element.EnumerateObject().ToDictionary(p => p.Name.ToLowerInvariant(), p => p.Value);
            string Text(string name) =>
                properties.TryGetValue(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;
            return new ListedComment(
                properties.TryGetValue("id", out var id) ? id.GetGuid() : Guid.Empty,
                Text("author"),
                Text("url"),
                Text("body"),
                properties.TryGetValue("created", out var created) ? created.GetDateTime() : DateTime.MinValue,
                properties.Keys.OrderBy(k => k, StringComparer.Ordinal).ToList());
        }

        private static SeededSearch SeedSearch(HttpDriver host, SearchSpec spec)
        {
            var archiveIds = new Dictionary<int, Guid>();
            Guid ArchiveOf(int number)
            {
                if (!archiveIds.TryGetValue(number, out var id))
                {
                    var created = host.Exec(
                        HttpDriver.CreateArchiveAction,
                        new Dictionary<string, object> { ["title"] = "Search archive " + number + " " + Guid.NewGuid().ToString("N") });
                    id = (Guid)created.Observation["archiveId"];
                    archiveIds[number] = id;
                }
                return id;
            }

            var firstArchive = ArchiveOf(1);
            var firstPost = Guid.Empty;
            foreach (var post in spec.Posts)
            {
                var created = host.Exec(
                    HttpDriver.CreatePostAction,
                    new Dictionary<string, object>
                    {
                        ["archiveId"] = ArchiveOf(post.Archive),
                        ["title"] = post.Title,
                        ["published"] = post.PublishedAt,
                        ["blockText"] = spec.WithBlocks ? "Some text in a content block" : null,
                        ["excerpt"] = post.Excerpt,
                        ["category"] = post.Category,
                        ["tags"] = post.Tags.Count == 0 ? null : post.Tags.ToArray(),
                        ["permission"] = post.Permission,
                        ["slug"] = post.Slug
                    });
                if (firstPost == Guid.Empty)
                {
                    firstPost = (Guid)created.Observation["postId"];
                }
            }
            return new SeededSearch(firstArchive, firstPost);
        }

        private static RelatedPostsOutcome RelatedPosts(RelatedPostsSpec spec, int? take)
        {
            using (var host = HttpDriver.InProcess())
            {
                return FetchRelated(host, spec, take);
            }
        }

        private static RelatedPostsOutcome FetchRelated(HttpDriver host, RelatedPostsSpec spec, int? take)
        {
            var archiveIds = new Dictionary<int, Guid>();
            Guid ArchiveOf(int number)
            {
                if (!archiveIds.TryGetValue(number, out var id))
                {
                    var created = host.Exec(
                        HttpDriver.CreateArchiveAction,
                        new Dictionary<string, object> { ["title"] = "Archive " + number + " " + Guid.NewGuid().ToString("N") });
                    id = (Guid)created.Observation["archiveId"];
                    archiveIds[number] = id;
                }
                return id;
            }

            var subjectId = Guid.Empty;
            foreach (var post in new[] { spec.Subject }.Concat(spec.Others))
            {
                var created = host.Exec(
                    HttpDriver.CreatePostAction,
                    new Dictionary<string, object>
                    {
                        ["archiveId"] = ArchiveOf(post.Archive),
                        ["title"] = post.Title,
                        ["published"] = post.PublishedAt,
                        ["blockText"] = spec.WithBlocks ? "Some text in a content block" : null,
                        ["category"] = post.Category,
                        ["tags"] = post.Tags.Count == 0 ? null : post.Tags.ToArray()
                    });
                if (post == spec.Subject)
                {
                    subjectId = (Guid)created.Observation["postId"];
                }
            }

            var result = host.Fetch("/api/post/related/" + subjectId + (take.HasValue ? "?take=" + take.Value : string.Empty));
            var status = (int)result.Observation[HttpDriver.StatusKey];
            var body = result.Observation.TryGetValue(HttpDriver.BodyKey, out var b) ? (string)b : string.Empty;
            if (status != 200)
            {
                return new RelatedPostsOutcome(status, new string[0], new string[0][]);
            }
            using (var doc = JsonDocument.Parse(body))
            {
                var entries = doc.RootElement.EnumerateArray().ToList();
                var titles = entries
                    .Select(e => e.EnumerateObject().First(p => p.Name.ToLowerInvariant() == "title").Value.GetString())
                    .ToList();
                var properties = entries
                    .Select(e => e.EnumerateObject()
                        .Where(p => !(p.Name.ToLowerInvariant() == "blocks" && (p.Value.ValueKind == JsonValueKind.Null || (p.Value.ValueKind == JsonValueKind.Array && p.Value.GetArrayLength() == 0))))
                        .Select(p => p.Name.ToLowerInvariant()).ToArray())
                    .ToArray();
                return new RelatedPostsOutcome(status, titles, properties);
            }
        }

        /// <summary>
        /// Seeds an archive as described, served at the given address, then requests its feed at <c>&lt;archive-url&gt;/rss</c>.
        /// </summary>
        /// <param name="archive">The archive to seed.</param>
        /// <param name="baseAddress">The scheme and host the site is served at, e.g. https://example.org.</param>
        /// <returns>What the feed address answered, with the archive it belongs to.</returns>
        // AC-001
        // AC-005
        // AC-007
        public FeedOutcome ArchiveFeed(ArchiveSpec archive, string baseAddress = WebApiTestHost.DefaultBaseAddress)
        {
            using (var host = HttpDriver.InProcess(siteRouting: true, baseAddress: baseAddress))
            {
                var seeded = SeedArchive(host, archive, "feed-" + Guid.NewGuid().ToString("N"));
                var result = host.Fetch(seeded.Permalink + "/rss");
                var status = (int)result.Observation[HttpDriver.StatusKey];
                var body = result.Observation.TryGetValue(HttpDriver.BodyKey, out var b) ? (string)b : string.Empty;
                var contentType = result.Observation.TryGetValue(HttpDriver.ContentTypeKey, out var c) ? (string)c : null;
                return new FeedOutcome(status, contentType, ParseXml(body), baseAddress.TrimEnd('/') + seeded.Permalink, seeded);
            }
        }

        /// <summary>Seeds an archive as described and reads the items of its feed.</summary>
        /// <param name="archive">The archive to seed.</param>
        /// <returns>The status and the feed items, with the titles of the seeded published posts, newest first.</returns>
        // AC-002
        // AC-003
        // AC-004
        public FeedItemsOutcome ArchiveFeedItems(ArchiveSpec archive)
        {
            var feed = ArchiveFeed(archive);
            return new FeedItemsOutcome(feed.Status, feed.Items, feed.Archive, feed.ArchiveUrl);
        }

        /// <summary>Seeds an archive with a published post and requests its /rss address while the site's feed routing is switched off.</summary>
        /// <returns>What the address answered; routing was echoed, so the target shows where the request went instead.</returns>
        // AC-001
        public RoutedOutcome ArchiveRssWithFeedRoutingOff()
        {
            using (var host = HttpDriver.InProcess(
                siteRouting: true,
                routingOptions: o => o.UseFeedRouting = false,
                echoRoutedRequest: true))
            {
                var seeded = SeedArchive(host, new ArchiveSpec(published: 1), "feed-off-" + Guid.NewGuid().ToString("N"));
                return Request(host, seeded.Permalink + "/rss", seeded.Id, null);
            }
        }

        /// <summary>Seeds an archive holding a published post whose slug is rss and requests the /rss address.</summary>
        /// <returns>What the address answered, with the id of the post named rss.</returns>
        // AC-001
        public RoutedOutcome ArchiveRssAddressOfPostNamedRss()
        {
            using (var host = HttpDriver.InProcess(siteRouting: true, echoRoutedRequest: true))
            {
                var seeded = SeedArchive(host, new ArchiveSpec(published: 1), "post-rss-" + Guid.NewGuid().ToString("N"));
                var created = host.Exec(
                    HttpDriver.CreatePostAction,
                    new Dictionary<string, object>
                    {
                        ["archiveId"] = seeded.Id,
                        ["title"] = "A post named rss",
                        ["published"] = new DateTime(2021, 1, 1, 12, 0, 0),
                        ["slug"] = "rss"
                    }).Observation;
                return Request(host, seeded.Permalink + "/rss", seeded.Id, (Guid)created["postId"]);
            }
        }

        /// <summary>Seeds an archive that is not published, with a published post, and requests its /rss address as a draft preview.</summary>
        /// <returns>What the address answered, with the seeded archive.</returns>
        // AC-001
        public FeedOutcome UnpublishedArchiveFeedAsDraft()
        {
            return RestrictedArchiveFeed(published: false, permission: null, query: "?draft=true");
        }

        /// <summary>Seeds a published archive that requires a permission, with a published post, and requests its /rss address anonymously.</summary>
        /// <returns>What the address answered, with the seeded archive.</returns>
        // AC-001
        public FeedOutcome PermissionRestrictedArchiveFeed()
        {
            return RestrictedArchiveFeed(published: true, permission: WebApiTestHost.MembersPermission, query: "");
        }

        /// <summary>
        /// Seeds an archive as described and requests <c>&lt;archive-url&gt;/&lt;relativePath&gt;</c> on the site-routing host,
        /// which echoes the path and query the request was routed to.
        /// </summary>
        /// <param name="archive">The archive to seed.</param>
        /// <param name="relativePath">The path below the archive url, e.g. no-such-post or 2024/3/category/travel; empty for the archive itself.</param>
        /// <returns>The status (404 when routing left the request unrouted) and the echoed route.</returns>
        // AC-001
        // AC-002
        // AC-003
        // AC-004
        public RoutedOutcome ArchiveRequestAnswer(ArchiveSpec archive, string relativePath)
        {
            using (var host = HttpDriver.InProcess(siteRouting: true, echoRoutedRequest: true))
            {
                var seeded = SeedArchive(host, archive, "unknown-" + Guid.NewGuid().ToString("N"));
                var target = seeded.Permalink + (string.IsNullOrEmpty(relativePath) ? string.Empty : "/" + relativePath);
                return Request(host, target, seeded.Id, null);
            }
        }

        private FeedOutcome RestrictedArchiveFeed(bool published, string permission, string query)
        {
            using (var host = HttpDriver.InProcess(siteRouting: true))
            {
                var parameters = new Dictionary<string, object>
                {
                    ["title"] = "Archive " + Guid.NewGuid().ToString("N"),
                    ["slug"] = "restricted-" + Guid.NewGuid().ToString("N"),
                    ["published"] = published,
                    ["permission"] = permission
                };
                var created = host.Exec(HttpDriver.CreateArchiveAction, parameters).Observation;
                var archiveId = (Guid)created["archiveId"];
                var permalink = (string)created["archivePermalink"];
                host.Exec(
                    HttpDriver.CreatePostAction,
                    new Dictionary<string, object>
                    {
                        ["archiveId"] = archiveId,
                        ["title"] = "Restricted post " + Guid.NewGuid().ToString("N"),
                        ["published"] = new DateTime(2021, 1, 1, 12, 0, 0)
                    });
                var seeded = new SeededArchive(archiveId, (string)parameters["title"], permalink, new List<(string Title, DateTime Date)>());
                var result = host.Fetch(permalink + "/rss" + query);
                var status = (int)result.Observation[HttpDriver.StatusKey];
                var body = result.Observation.TryGetValue(HttpDriver.BodyKey, out var b) ? (string)b : string.Empty;
                var contentType = result.Observation.TryGetValue(HttpDriver.ContentTypeKey, out var c) ? (string)c : null;
                return new FeedOutcome(status, contentType, ParseXml(body), WebApiTestHost.DefaultBaseAddress + permalink, seeded, body);
            }
        }

        private static RoutedOutcome Request(HttpDriver host, string target, Guid archiveId, Guid? postId)
        {
            var result = host.Fetch(target);
            var body = result.Observation.TryGetValue(HttpDriver.BodyKey, out var b) ? (string)b : string.Empty;
            var contentType = result.Observation.TryGetValue(HttpDriver.ContentTypeKey, out var c) ? (string)c : null;
            return new RoutedOutcome(
                (int)result.Observation[HttpDriver.StatusKey], contentType, body, ParseXml(body), archiveId, postId);
        }

        /// <summary>Opens the RazorWeb blog archive page and reads the address of the RSS feed its head advertises.</summary>
        /// <returns>The href of the head link of type application/rss+xml, or null when the head has none.</returns>
        // AC-006
        public string ArchiveAdvertisesFeed()
        {
            var head = Regex.Match(Page("/blog"), "<head\\b.*?</head>", RegexOptions.Singleline | RegexOptions.IgnoreCase);
            foreach (Match link in Regex.Matches(head.Value, "<link\\b[^>]*>", RegexOptions.IgnoreCase))
            {
                if (Regex.IsMatch(link.Value, "type\\s*=\\s*[\"']application/rss\\+xml[\"']", RegexOptions.IgnoreCase))
                {
                    var href = Regex.Match(link.Value, "href\\s*=\\s*[\"']([^\"']*)[\"']", RegexOptions.IgnoreCase);
                    return href.Success ? href.Groups[1].Value : string.Empty;
                }
            }
            return null;
        }

        private static XDocument ParseXml(string body)
        {
            try
            {
                return XDocument.Parse(body);
            }
            catch (XmlException)
            {
                return null;
            }
        }

        private static IReadOnlyList<string> Seed(HttpDriver host, ArchiveSpec archive, out Guid archiveId)
        {
            var seeded = SeedArchive(host, archive, null);
            archiveId = seeded.Id;
            return seeded.PublishedNewestFirst;
        }

        private static SeededArchive SeedArchive(HttpDriver host, ArchiveSpec archive, string slug)
        {
            var title = "Archive " + Guid.NewGuid().ToString("N");
            var parameters = new Dictionary<string, object> { ["title"] = title };
            if (slug != null)
            {
                parameters["slug"] = slug;
            }
            var created = host.Exec(HttpDriver.CreateArchiveAction, parameters).Observation;
            var archiveId = (Guid)created["archiveId"];
            var first = new DateTime(2020, 1, 1, 12, 0, 0);
            var published = new List<(string Title, DateTime Date)>();
            for (var i = 1; i <= archive.Published; i++)
            {
                var postTitle = "Published post " + i.ToString("00");
                var date = first.AddDays(i);
                CreatePost(host, archiveId, postTitle, date, archive, i == 1 ? archive.PostSlug : null);
                published.Add((postTitle, date));
            }
            for (var i = 1; i <= archive.Drafts; i++)
            {
                CreatePost(host, archiveId, "Draft post " + i.ToString("00"), null, archive);
            }
            for (var i = 1; i <= archive.FutureDated; i++)
            {
                CreatePost(host, archiveId, "Future post " + i.ToString("00"), WebApiTestHost.FarFuture.AddDays(i), archive);
            }
            return new SeededArchive(
                archiveId,
                title,
                (string)created["archivePermalink"],
                published.OrderByDescending(p => p.Date).Select(p => (p.Title, p.Date)).ToList());
        }

        private static void CreatePost(HttpDriver host, Guid archiveId, string title, DateTime? published, ArchiveSpec archive, string slug = null)
        {
            host.Exec(
                HttpDriver.CreatePostAction,
                new Dictionary<string, object>
                {
                    ["archiveId"] = archiveId,
                    ["title"] = title,
                    ["published"] = published,
                    ["blockText"] = archive.WithBlocks ? "Some text in a content block" : null,
                    ["excerpt"] = archive.Excerpt,
                    ["category"] = archive.Category,
                    ["slug"] = slug,
                    ["tags"] = archive.Tag == null ? null : new[] { archive.Tag }
                });
        }

        private static IReadOnlyList<ListedPost> ParseEntries(string json)
        {
            using (var doc = JsonDocument.Parse(json))
            {
                return doc.RootElement.EnumerateArray().Select(e =>
                {
                    var fields = e.EnumerateObject().ToDictionary(p => p.Name.ToLowerInvariant(), p => p.Value);
                    return new ListedPost(
                        fields.TryGetValue("title", out var t) ? t.GetString() : null,
                        fields.TryGetValue("slug", out var s) ? s.GetString() : null,
                        fields.TryGetValue("published", out var d) && d.ValueKind == JsonValueKind.String ? d.GetDateTime() : (DateTime?)null,
                        fields.TryGetValue("blocks", out var blocks) && blocks.ValueKind == JsonValueKind.Array && blocks.GetArrayLength() > 0);
                }).ToList();
            }
        }

        private int ExpectedMinutesOf(string pageHtml)
        {
            var main = Regex.Match(pageHtml, "<main>(.*?)</main>", RegexOptions.Singleline);
            if (!main.Success)
            {
                throw new InvalidOperationException("The post page has no <main> content to count");
            }
            // The post's blocks come first; the comment section after them is not post content.
            var content = main.Groups[1].Value;
            var comments = content.IndexOf("id=\"comments\"", StringComparison.Ordinal);
            if (comments >= 0)
            {
                content = content.Substring(0, comments);
            }
            return ReadingTimeOf(new[] { Block(LibraryDriver.HtmlKind, content) });
        }

        private string Page(string path)
        {
            var result = _httpDriver.Fetch(path);
            if (!result.Ok)
            {
                throw new InvalidOperationException(
                    "Page " + path + " could not be read: " +
                    (result.Observation.TryGetValue("error", out var e) ? e : "HTTP " + result.Observation[HttpDriver.StatusKey]));
            }
            return (string)result.Observation[HttpDriver.BodyKey];
        }

        private static int MinutesIn(string html)
        {
            var m = Regex.Match(html, @"(\d+)\s*min read");
            return m.Success ? int.Parse(m.Groups[1].Value) : 0;
        }

        private int ReadingTimeOf(IEnumerable<KeyValuePair<string, string>> blocks)
        {
            var result = _driver.Exec(
                CalculateAction,
                new Dictionary<string, object> { ["blocks"] = blocks.ToList() });
            if (!result.Ok)
            {
                throw new InvalidOperationException(
                    "Reading time could not be calculated: " + result.Observation["error"]);
            }
            return (int)result.Observation["value"];
        }

        private static KeyValuePair<string, string> Block(string kind, string text) =>
            new KeyValuePair<string, string>(kind, text);

        private static string Words(int count) => string.Join(" ", Enumerable.Repeat("word", count));

        private static string Wrapped(int count) =>
            "<div class=\"intro\">" +
            string.Join(" ", Enumerable.Repeat("<p class=\"lead\" id=\"p\"><b>word</b></p>", count)) +
            "</div>";
    }

    /// <summary>The archive a post list scenario starts from.</summary>
    public sealed class ArchiveSpec
    {
        /// <summary>Creates an archive description.</summary>
        /// <param name="published">How many published posts it holds.</param>
        /// <param name="drafts">How many draft posts it holds.</param>
        /// <param name="withBlocks">Whether every post carries a content block.</param>
        /// <param name="futureDated">How many posts it holds that are published with a date still to come.</param>
        /// <param name="excerpt">The excerpt every post carries, or null for none.</param>
        /// <param name="category">The category every post is filed under, or null for the default.</param>
        /// <param name="tag">The tag every post carries, or null for none.</param>
        /// <param name="postSlug">The slug of the first published post, or null to derive it from its title.</param>
        public ArchiveSpec(
            int published,
            int drafts = 0,
            bool withBlocks = false,
            int futureDated = 0,
            string excerpt = null,
            string category = null,
            string tag = null,
            string postSlug = null)
        {
            Published = published;
            Drafts = drafts;
            WithBlocks = withBlocks;
            FutureDated = futureDated;
            Excerpt = excerpt;
            Category = category;
            Tag = tag;
            PostSlug = postSlug;
        }

        /// <summary>Gets the number of published posts.</summary>
        public int Published { get; }

        /// <summary>Gets the number of draft posts.</summary>
        public int Drafts { get; }

        /// <summary>Gets whether the posts carry content blocks.</summary>
        public bool WithBlocks { get; }

        /// <summary>Gets the number of posts dated in the future.</summary>
        public int FutureDated { get; }

        /// <summary>Gets the excerpt every post carries, or null for none.</summary>
        public string Excerpt { get; }

        /// <summary>Gets the category every post is filed under, or null for the default.</summary>
        public string Category { get; }

        /// <summary>Gets the tag every post carries, or null for none.</summary>
        public string Tag { get; }

        /// <summary>Gets the slug of the first published post, or null to derive it from its title.</summary>
        public string PostSlug { get; }
    }

    /// <summary>One post seeded for a related posts scenario.</summary>
    public sealed class RelatedPostSeed
    {
        private RelatedPostSeed(string title, DateTime? publishedAt, string category, IEnumerable<string> tags, int archive, string excerpt = null, string permission = null, string slug = null)
        {
            Title = title;
            PublishedAt = publishedAt;
            Category = category;
            Tags = tags.ToList();
            Archive = archive;
            Excerpt = excerpt;
            Permission = permission;
            Slug = slug;
        }

        /// <summary>Gets the title.</summary>
        public string Title { get; }

        /// <summary>Gets the publication date, or null for a draft.</summary>
        public DateTime? PublishedAt { get; }

        /// <summary>Gets the category title.</summary>
        public string Category { get; }

        /// <summary>Gets the tag titles.</summary>
        public IReadOnlyList<string> Tags { get; }

        /// <summary>Gets the number of the archive the post lives in (1 is the subject's archive).</summary>
        public int Archive { get; }

        /// <summary>Gets the excerpt, or null for none.</summary>
        public string Excerpt { get; }

        /// <summary>Gets the public permission the post requires, or null for none.</summary>
        public string Permission { get; }

        /// <summary>Gets the slug, or null to derive it from the title.</summary>
        public string Slug { get; }

        /// <summary>A post published on the given date.</summary>
        /// <param name="title">The title.</param>
        /// <param name="date">The publication date.</param>
        /// <param name="category">The category title.</param>
        /// <param name="tags">The tag titles.</param>
        /// <returns>The seed.</returns>
        public static RelatedPostSeed Published(string title, DateTime date, string category, params string[] tags) =>
            new RelatedPostSeed(title, date, category, tags, 1);

        /// <summary>A draft post.</summary>
        /// <param name="title">The title.</param>
        /// <param name="category">The category title.</param>
        /// <param name="tags">The tag titles.</param>
        /// <returns>The seed.</returns>
        public static RelatedPostSeed Draft(string title, string category, params string[] tags) =>
            new RelatedPostSeed(title, null, category, tags, 1);

        /// <summary>A post published with a date still to come.</summary>
        /// <param name="title">The title.</param>
        /// <param name="category">The category title.</param>
        /// <param name="tags">The tag titles.</param>
        /// <returns>The seed.</returns>
        public static RelatedPostSeed FutureDated(string title, string category, params string[] tags) =>
            new RelatedPostSeed(title, WebApiTestHost.FarFuture, category, tags, 1);

        /// <summary>The same post, living in another archive.</summary>
        /// <param name="archive">The archive number.</param>
        /// <returns>The moved seed.</returns>
        public RelatedPostSeed InArchive(int archive) => new RelatedPostSeed(Title, PublishedAt, Category, Tags, archive, Excerpt, Permission, Slug);

        /// <summary>The same post with an excerpt.</summary>
        /// <param name="excerpt">The excerpt.</param>
        /// <returns>The seed with the excerpt.</returns>
        public RelatedPostSeed WithExcerpt(string excerpt) => new RelatedPostSeed(Title, PublishedAt, Category, Tags, Archive, excerpt, Permission, Slug);

        /// <summary>The same post requiring a public permission.</summary>
        /// <param name="permission">The permission, e.g. <see cref="WebApiTestHost.MembersPermission"/>.</param>
        /// <returns>The seed with the permission.</returns>
        public RelatedPostSeed WithPermission(string permission) => new RelatedPostSeed(Title, PublishedAt, Category, Tags, Archive, Excerpt, permission, Slug);

        /// <summary>The same post published at an exact date and time (use a fixed past value), so posts can share a date.</summary>
        /// <param name="publishedAt">The exact publication date and time.</param>
        /// <returns>The seed with the exact publication time.</returns>
        public RelatedPostSeed PublishedAtExactly(DateTime publishedAt) => new RelatedPostSeed(Title, publishedAt, Category, Tags, Archive, Excerpt, Permission, Slug);

        /// <summary>The same post with an explicit slug.</summary>
        /// <param name="slug">The slug.</param>
        /// <returns>The seed with the slug.</returns>
        public RelatedPostSeed WithSlug(string slug) => new RelatedPostSeed(Title, PublishedAt, Category, Tags, Archive, Excerpt, Permission, slug);
    }

    /// <summary>The posts a related posts scenario starts from: the subject and the other posts.</summary>
    public sealed class RelatedPostsSpec
    {
        /// <summary>Creates a spec.</summary>
        /// <param name="subject">The post related posts are asked for.</param>
        /// <param name="others">The other posts to seed.</param>
        public RelatedPostsSpec(RelatedPostSeed subject, params RelatedPostSeed[] others)
        {
            Subject = subject;
            Others = others;
        }

        /// <summary>Gets the post related posts are asked for.</summary>
        public RelatedPostSeed Subject { get; }

        /// <summary>Gets the other seeded posts.</summary>
        public IReadOnlyList<RelatedPostSeed> Others { get; }

        /// <summary>Gets whether every post carries a content block.</summary>
        public bool WithBlocks { get; private set; }

        /// <summary>The same spec with a content block on every post.</summary>
        /// <returns>The spec.</returns>
        public RelatedPostsSpec WithContentBlocks() =>
            new RelatedPostsSpec(Subject, Others.ToArray()) { WithBlocks = true };
    }

    /// <summary>What the related posts endpoint answered.</summary>
    public sealed class RelatedPostsOutcome
    {
        /// <summary>Creates an outcome.</summary>
        /// <param name="status">The HTTP status.</param>
        /// <param name="titles">The titles in the order returned.</param>
        /// <param name="entryProperties">The lower-cased property names of each returned entry.</param>
        public RelatedPostsOutcome(int status, IReadOnlyList<string> titles, IReadOnlyList<string[]> entryProperties)
        {
            Status = status;
            Titles = titles;
            EntryProperties = entryProperties;
        }

        /// <summary>Gets the HTTP status.</summary>
        public int Status { get; }

        /// <summary>Gets the related post titles in the order returned.</summary>
        public IReadOnlyList<string> Titles { get; }

        /// <summary>Gets the property names present on each returned entry.</summary>
        public IReadOnlyList<string[]> EntryProperties { get; }
    }

    /// <summary>The posts a search scenario starts from; the posts of archive 1 are the ones searched.</summary>
    public sealed class SearchSpec
    {
        /// <summary>Creates a spec.</summary>
        /// <param name="posts">The posts to seed; <see cref="RelatedPostSeed.InArchive"/> moves one to another archive.</param>
        public SearchSpec(params RelatedPostSeed[] posts)
        {
            Posts = posts;
        }

        /// <summary>Gets the seeded posts.</summary>
        public IReadOnlyList<RelatedPostSeed> Posts { get; }

        /// <summary>Gets whether every post carries a content block.</summary>
        public bool WithBlocks { get; private set; }

        /// <summary>The same spec with a content block on every post.</summary>
        /// <returns>The spec.</returns>
        public SearchSpec WithContentBlocks() => new SearchSpec(Posts.ToArray()) { WithBlocks = true };
    }

    /// <summary>The ids a search scenario seeded.</summary>
    public sealed class SeededSearch
    {
        /// <summary>Creates the record.</summary>
        /// <param name="archiveId">The id of the searched archive.</param>
        /// <param name="firstPostId">The id of the first seeded post.</param>
        public SeededSearch(Guid archiveId, Guid firstPostId)
        {
            ArchiveId = archiveId;
            FirstPostId = firstPostId;
        }

        /// <summary>Gets the id of the searched archive.</summary>
        public Guid ArchiveId { get; }

        /// <summary>Gets the id of the first seeded post.</summary>
        public Guid FirstPostId { get; }
    }

    /// <summary>What the search endpoint answered.</summary>
    public sealed class SearchOutcome
    {
        /// <summary>Creates an outcome.</summary>
        /// <param name="status">The HTTP status.</param>
        /// <param name="total">The total number of matches.</param>
        /// <param name="titles">The titles of the page in the order returned.</param>
        /// <param name="anyPostHasBlocks">Whether any returned post carries block content.</param>
        public SearchOutcome(int status, int total, IReadOnlyList<string> titles, bool anyPostHasBlocks)
        {
            Status = status;
            Total = total;
            Titles = titles;
            AnyPostHasBlocks = anyPostHasBlocks;
        }

        /// <summary>Gets the HTTP status.</summary>
        public int Status { get; }

        /// <summary>Gets the total number of matches.</summary>
        public int Total { get; }

        /// <summary>Gets the titles of the page in the order returned.</summary>
        public IReadOnlyList<string> Titles { get; }

        /// <summary>Gets whether any returned post carries block content.</summary>
        public bool AnyPostHasBlocks { get; }
    }

    /// <summary>A comment to seed on the post of a comments scenario.</summary>
    public sealed class CommentSeed
    {
        private CommentSeed(string author, DateTime created, bool isApproved)
        {
            Author = author;
            Created = created;
            IsApproved = isApproved;
        }

        /// <summary>Gets the author name.</summary>
        public string Author { get; private set; }

        /// <summary>Gets the creation date.</summary>
        public DateTime Created { get; private set; }

        /// <summary>Gets whether the comment is approved.</summary>
        public bool IsApproved { get; private set; }

        /// <summary>Gets the comment text, or null for a default.</summary>
        public string Body { get; private set; }

        /// <summary>Gets the email address, or null for a default.</summary>
        public string Email { get; private set; }

        /// <summary>Gets the author url, or null for none.</summary>
        public string Url { get; private set; }

        /// <summary>Gets the user id, or null for none.</summary>
        public string UserId { get; private set; }

        /// <summary>Gets the IP address, or null for none.</summary>
        public string IpAddress { get; private set; }

        /// <summary>Gets the user agent, or null for none.</summary>
        public string UserAgent { get; private set; }

        /// <summary>An approved comment.</summary>
        /// <param name="author">The author name.</param>
        /// <param name="created">The creation date (a fixed past date).</param>
        /// <returns>The seed.</returns>
        public static CommentSeed Approved(string author, DateTime created) => new CommentSeed(author, created, true);

        /// <summary>A comment held for approval.</summary>
        /// <param name="author">The author name.</param>
        /// <param name="created">The creation date (a fixed past date).</param>
        /// <returns>The seed.</returns>
        public static CommentSeed Held(string author, DateTime created) => new CommentSeed(author, created, false);

        /// <summary>The same comment with a text and an author url.</summary>
        /// <param name="body">The comment text.</param>
        /// <param name="url">The author url.</param>
        /// <returns>The seed.</returns>
        public CommentSeed WithBodyAndUrl(string body, string url) => Copy(c => { c.Body = body; c.Url = url; });

        /// <summary>The same comment stored with the fields a response must never show.</summary>
        /// <param name="email">The email address.</param>
        /// <param name="userId">The user id.</param>
        /// <param name="ipAddress">The IP address.</param>
        /// <param name="userAgent">The user agent.</param>
        /// <returns>The seed.</returns>
        public CommentSeed WithPrivateFields(string email, string userId, string ipAddress, string userAgent) =>
            Copy(c => { c.Email = email; c.UserId = userId; c.IpAddress = ipAddress; c.UserAgent = userAgent; });

        private CommentSeed Copy(Action<CommentSeed> change)
        {
            var copy = (CommentSeed)MemberwiseClone();
            change(copy);
            return copy;
        }
    }

    /// <summary>The post and comments a comment list scenario starts from.</summary>
    public sealed class PostCommentsSpec
    {
        /// <summary>Creates a spec for a published post with comments open.</summary>
        /// <param name="comments">The comments to seed.</param>
        public PostCommentsSpec(params CommentSeed[] comments)
        {
            Comments = comments;
        }

        /// <summary>Gets the comments to seed.</summary>
        public IReadOnlyList<CommentSeed> Comments { get; }

        /// <summary>Gets whether the post has comments enabled.</summary>
        public bool EnableComments { get; private set; } = true;

        /// <summary>Gets the days after publication when comments close; 0 never.</summary>
        public int CloseCommentsAfterDays { get; private set; }

        /// <summary>Gets the CommentsPageSize setting to store, or null to leave it as is.</summary>
        public int? PageSizeSetting { get; private set; }

        /// <summary>Gets whether the post is a draft instead of published.</summary>
        public bool IsDraft { get; private set; }

        /// <summary>Gets the CommentsApprove setting a submit runs under (true: approved on arrival; the default).</summary>
        public bool ApproveSetting { get; private set; } = true;

        /// <summary>Gets whether a comment validation hook rejects every comment.</summary>
        public bool RejectsInValidationHook { get; private set; }

        /// <summary>The same spec with comments disabled on the post.</summary>
        /// <returns>The spec.</returns>
        public PostCommentsSpec WithCommentsDisabled() => Copy(s => s.EnableComments = false);

        /// <summary>The same spec with a CommentsPageSize setting.</summary>
        /// <param name="pageSize">The setting value.</param>
        /// <returns>The spec.</returns>
        public PostCommentsSpec WithPageSizeSetting(int pageSize) => Copy(s => s.PageSizeSetting = pageSize);

        /// <summary>The same spec with comments closing after a number of days (the post was published on a fixed past date).</summary>
        /// <param name="days">The days after publication when comments close.</param>
        /// <returns>The spec.</returns>
        public PostCommentsSpec WithCommentsClosedAfterDays(int days) => Copy(s => s.CloseCommentsAfterDays = days);

        /// <summary>The same spec with a draft post.</summary>
        /// <returns>The spec.</returns>
        public PostCommentsSpec AsDraft() => Copy(s => s.IsDraft = true);

        /// <summary>The same spec under a CommentsApprove setting.</summary>
        /// <param name="approve">True: new comments are approved; false: they are held for approval.</param>
        /// <returns>The spec.</returns>
        public PostCommentsSpec WithCommentsApprove(bool approve) => Copy(s => s.ApproveSetting = approve);

        /// <summary>The same spec with a comment validation hook that rejects every comment.</summary>
        /// <returns>The spec.</returns>
        public PostCommentsSpec WithRejectingValidationHook() => Copy(s => s.RejectsInValidationHook = true);

        private PostCommentsSpec Copy(Action<PostCommentsSpec> change)
        {
            var copy = (PostCommentsSpec)MemberwiseClone();
            change(copy);
            return copy;
        }
    }

    /// <summary>A comment as the visitor sends it to the submit endpoint.</summary>
    public sealed class CommentSubmission
    {
        /// <summary>The id a request body forges for a new comment.</summary>
        public static readonly Guid ForgedId = new Guid("11111111-2222-3333-4444-555555555555");

        /// <summary>The created date a request body forges.</summary>
        public static readonly DateTime ForgedCreated = new DateTime(2001, 1, 1, 0, 0, 0);

        /// <summary>The user id a request body forges.</summary>
        public const string ForgedUserId = "forged-user";

        private List<KeyValuePair<string, object>> _fields = new List<KeyValuePair<string, object>>();
        private bool _forgesServerOwnedFields;

        private CommentSubmission()
        {
        }

        /// <summary>Gets the IP address the request comes from, or null for none.</summary>
        public string RemoteIpAddress { get; private set; }

        /// <summary>Gets the User-Agent header, or null for the client default.</summary>
        public string UserAgent { get; private set; }

        /// <summary>Gets the text of a field of the submission, or null when it has none.</summary>
        /// <param name="name">The field name.</param>
        /// <returns>The text.</returns>
        public string FieldText(string name) => _fields.LastOrDefault(f => f.Key == name).Value?.ToString();

        /// <summary>The longest author, email and url the comment model allows.</summary>
        public const int MaxAuthorLength = 128;

        /// <summary>The longest email the comment model allows.</summary>
        public const int MaxEmailLength = 128;

        /// <summary>The longest url the comment model allows.</summary>
        public const int MaxUrlLength = 256;

        /// <summary>A valid submission: author, email, url and body.</summary>
        /// <returns>The submission.</returns>
        public static CommentSubmission Valid() =>
            new CommentSubmission()
                .With("author", "Ada")
                .With("email", "ada@example.org")
                .With("url", "https://example.org/ada")
                .With("body", "Nice post");

        /// <summary>The same submission with a field set (replacing it when present).</summary>
        /// <param name="name">The JSON field name.</param>
        /// <param name="value">The value.</param>
        /// <returns>The submission.</returns>
        public CommentSubmission With(string name, object value)
        {
            var copy = Copy();
            copy._fields.RemoveAll(f => f.Key == name);
            copy._fields.Add(new KeyValuePair<string, object>(name, value));
            return copy;
        }

        /// <summary>The same submission without a field.</summary>
        /// <param name="name">The JSON field name.</param>
        /// <returns>The submission.</returns>
        public CommentSubmission Without(string name)
        {
            var copy = Copy();
            copy._fields.RemoveAll(f => f.Key == name);
            return copy;
        }

        /// <summary>The same submission whose body also carries id, created, isApproved (true), userId and the contentId of another post.</summary>
        /// <returns>The submission.</returns>
        public CommentSubmission WithServerOwnedFields()
        {
            var copy = Copy();
            copy._forgesServerOwnedFields = true;
            return copy;
        }

        /// <summary>The same submission sent from an IP address with a user agent.</summary>
        /// <param name="ipAddress">The remote IP address.</param>
        /// <param name="userAgent">The User-Agent header.</param>
        /// <returns>The submission.</returns>
        public CommentSubmission From(string ipAddress, string userAgent)
        {
            var copy = Copy();
            copy.RemoteIpAddress = ipAddress;
            copy.UserAgent = userAgent;
            return copy;
        }

        /// <summary>Gets the JSON request body.</summary>
        /// <param name="otherPostId">The id of a post other than the addressed one, used as the forged contentId.</param>
        /// <returns>The JSON.</returns>
        public string ToJson(Guid otherPostId)
        {
            var body = new Dictionary<string, object>();
            foreach (var field in _fields)
            {
                body[field.Key] = field.Value;
            }
            if (_forgesServerOwnedFields)
            {
                body["id"] = ForgedId;
                body["created"] = ForgedCreated;
                body["isApproved"] = true;
                body["userId"] = ForgedUserId;
                body["contentId"] = otherPostId;
            }
            return JsonSerializer.Serialize(body);
        }

        private CommentSubmission Copy()
        {
            var copy = (CommentSubmission)MemberwiseClone();
            copy._fields = new List<KeyValuePair<string, object>>(_fields);
            return copy;
        }
    }

    /// <summary>A comment as stored for a post.</summary>
    public sealed class StoredComment
    {
        /// <summary>Creates a stored comment.</summary>
        public StoredComment(Guid id, Guid contentId, string author, string email, string url, string body, DateTime created, bool isApproved, string userId)
        {
            Id = id;
            ContentId = contentId;
            Author = author;
            Email = email;
            Url = url;
            Body = body;
            Created = created;
            IsApproved = isApproved;
            UserId = userId;
        }

        /// <summary>Gets the comment id.</summary>
        public Guid Id { get; }

        /// <summary>Gets the id of the post the comment belongs to.</summary>
        public Guid ContentId { get; }

        /// <summary>Gets the author name.</summary>
        public string Author { get; }

        /// <summary>Gets the email address.</summary>
        public string Email { get; }

        /// <summary>Gets the author url.</summary>
        public string Url { get; }

        /// <summary>Gets the comment text.</summary>
        public string Body { get; }

        /// <summary>Gets the creation date.</summary>
        public DateTime Created { get; }

        /// <summary>Gets whether the comment is approved.</summary>
        public bool IsApproved { get; }

        /// <summary>Gets the user id.</summary>
        public string UserId { get; }
    }

    /// <summary>What the post page did for a comment submit and the page views after it.</summary>
    public sealed class PageCommentOutcome
    {
        /// <summary>Creates an outcome.</summary>
        public PageCommentOutcome(int status, int storedCount, bool heldNoticeOnFirstView, bool heldNoticeOnSecondView)
        {
            Status = status;
            StoredCount = storedCount;
            HeldNoticeOnFirstView = heldNoticeOnFirstView;
            HeldNoticeOnSecondView = heldNoticeOnSecondView;
        }

        /// <summary>Gets the status the handler answered: 302 for the redirect, 403 for a refusal.</summary>
        public int Status { get; }

        /// <summary>Gets how many comments are stored for the post, approved or not.</summary>
        public int StoredCount { get; }

        /// <summary>Gets whether the page shows the held notice on the first view after the redirect.</summary>
        public bool HeldNoticeOnFirstView { get; }

        /// <summary>Gets whether the page shows the held notice on the next view.</summary>
        public bool HeldNoticeOnSecondView { get; }
    }

    /// <summary>What a comment submit answered and left behind.</summary>
    public sealed class CommentSubmitOutcome
    {
        /// <summary>Creates an outcome.</summary>
        public CommentSubmitOutcome(
            int status, string body, ListedComment response, Guid postId, Guid otherPostId, IReadOnlyList<StoredComment> stored,
            int storedOnOtherPost, int listTotal, int commentCount, string savedIpAddress, string savedUserAgent, int saveCount,
            DateTime submitStarted, DateTime submitFinished)
        {
            Status = status;
            Body = body;
            Response = response;
            PostId = postId;
            OtherPostId = otherPostId;
            Stored = stored;
            StoredOnOtherPost = storedOnOtherPost;
            ListTotal = listTotal;
            CommentCount = commentCount;
            SavedIpAddress = savedIpAddress;
            SavedUserAgent = savedUserAgent;
            SaveCount = saveCount;
            SubmitStarted = submitStarted;
            SubmitFinished = submitFinished;
        }

        /// <summary>Gets the HTTP status.</summary>
        public int Status { get; }

        /// <summary>Gets the raw response body.</summary>
        public string Body { get; }

        /// <summary>Gets the comment of a 201 response, or null.</summary>
        public ListedComment Response { get; }

        /// <summary>Gets the id of the post addressed.</summary>
        public Guid PostId { get; }

        /// <summary>Gets the id of another published post (the target of a forged contentId).</summary>
        public Guid OtherPostId { get; }

        /// <summary>Gets every comment stored for the addressed post, approved or not.</summary>
        public IReadOnlyList<StoredComment> Stored { get; }

        /// <summary>Gets how many comments are stored for the other post.</summary>
        public int StoredOnOtherPost { get; }

        /// <summary>Gets the total the list endpoint reports afterwards, or -1 when it did not answer 200.</summary>
        public int ListTotal { get; }

        /// <summary>Gets the post's CommentCount afterwards.</summary>
        public int CommentCount { get; }

        /// <summary>Gets the IP address the saved comment carried when it was saved (it is not persisted), or null when nothing was saved.</summary>
        public string SavedIpAddress { get; }

        /// <summary>Gets the user agent the saved comment carried when it was saved (it is not persisted), or null when nothing was saved.</summary>
        public string SavedUserAgent { get; }

        /// <summary>Gets how many comments the save hook saw.</summary>
        public int SaveCount { get; }

        /// <summary>Gets the local time just before the submit started.</summary>
        public DateTime SubmitStarted { get; }

        /// <summary>Gets the local time just after the submit finished.</summary>
        public DateTime SubmitFinished { get; }
    }

    /// <summary>What the manager's SaveCommentAsync left behind.</summary>
    public sealed class ManagerCommentOutcome
    {
        /// <summary>Creates an outcome.</summary>
        public ManagerCommentOutcome(Guid commentId, IReadOnlyList<StoredComment> stored)
        {
            CommentId = commentId;
            Stored = stored;
        }

        /// <summary>Gets the id the comment was saved under.</summary>
        public Guid CommentId { get; }

        /// <summary>Gets every comment stored for the post.</summary>
        public IReadOnlyList<StoredComment> Stored { get; }
    }

    /// <summary>One comment of a comment list response.</summary>
    public sealed class ListedComment
    {
        /// <summary>Creates a listed comment.</summary>
        /// <param name="id">The comment id.</param>
        /// <param name="author">The author name.</param>
        /// <param name="url">The author url.</param>
        /// <param name="body">The comment text.</param>
        /// <param name="created">The creation date.</param>
        /// <param name="properties">The lower-cased, ordered property names present on the entry.</param>
        public ListedComment(Guid id, string author, string url, string body, DateTime created, IReadOnlyList<string> properties)
        {
            Id = id;
            Author = author;
            Url = url;
            Body = body;
            Created = created;
            Properties = properties;
        }

        /// <summary>Gets the comment id.</summary>
        public Guid Id { get; }

        /// <summary>Gets the author name.</summary>
        public string Author { get; }

        /// <summary>Gets the author url.</summary>
        public string Url { get; }

        /// <summary>Gets the comment text.</summary>
        public string Body { get; }

        /// <summary>Gets the creation date.</summary>
        public DateTime Created { get; }

        /// <summary>Gets the lower-cased, ordered property names present on the entry.</summary>
        public IReadOnlyList<string> Properties { get; }
    }

    /// <summary>What the comment list endpoint answered.</summary>
    public sealed class PostCommentsOutcome
    {
        /// <summary>Creates an outcome.</summary>
        /// <param name="status">The HTTP status.</param>
        /// <param name="total">The total number of approved comments.</param>
        /// <param name="comments">The comments of the page in the order returned.</param>
        /// <param name="seededIds">The ids of the seeded comments in spec order.</param>
        public PostCommentsOutcome(int status, int total, IReadOnlyList<ListedComment> comments, IReadOnlyList<Guid> seededIds)
        {
            Status = status;
            Total = total;
            Comments = comments;
            SeededIds = seededIds;
        }

        /// <summary>Gets the HTTP status.</summary>
        public int Status { get; }

        /// <summary>Gets the total number of approved comments.</summary>
        public int Total { get; }

        /// <summary>Gets the comments of the page in the order returned.</summary>
        public IReadOnlyList<ListedComment> Comments { get; }

        /// <summary>Gets the ids of the seeded comments in spec order.</summary>
        public IReadOnlyList<Guid> SeededIds { get; }
    }

    /// <summary>One entry of a post list response.</summary>
    public sealed class ListedPost
    {
        /// <summary>Creates a listed entry.</summary>
        /// <param name="title">The post title.</param>
        /// <param name="slug">The post slug.</param>
        /// <param name="published">The published date.</param>
        /// <param name="hasBlocks">Whether the entry carries any block content (an empty blocks list is none).</param>
        public ListedPost(string title, string slug, DateTime? published, bool hasBlocks)
        {
            Title = title;
            Slug = slug;
            Published = published;
            HasBlocks = hasBlocks;
        }

        /// <summary>Gets the post title.</summary>
        public string Title { get; }

        /// <summary>Gets the post slug.</summary>
        public string Slug { get; }

        /// <summary>Gets the published date.</summary>
        public DateTime? Published { get; }

        /// <summary>Gets whether the entry carries any block content.</summary>
        public bool HasBlocks { get; }
    }

    /// <summary>What the post list endpoint answered for a seeded archive.</summary>
    public sealed class PostListOutcome
    {
        /// <summary>Creates an outcome.</summary>
        /// <param name="status">The HTTP status.</param>
        /// <param name="posts">The entries listed.</param>
        /// <param name="publishedNewestFirst">The titles of the published posts seeded, newest first.</param>
        public PostListOutcome(int status, IReadOnlyList<ListedPost> posts, IReadOnlyList<string> publishedNewestFirst)
        {
            Status = status;
            Posts = posts;
            PublishedNewestFirst = publishedNewestFirst;
        }

        /// <summary>Gets the HTTP status.</summary>
        public int Status { get; }

        /// <summary>Gets the entries listed.</summary>
        public IReadOnlyList<ListedPost> Posts { get; }

        /// <summary>Gets the titles of the seeded published posts, newest first.</summary>
        public IReadOnlyList<string> PublishedNewestFirst { get; }
    }

    /// <summary>An archive the feed scenarios seeded.</summary>
    public sealed class SeededArchive
    {
        /// <summary>Creates a seeded archive.</summary>
        /// <param name="id">The archive id.</param>
        /// <param name="title">The archive title.</param>
        /// <param name="permalink">The site-relative address of the archive, e.g. /feed-abc.</param>
        /// <param name="published">The seeded published posts (title and date), newest first.</param>
        public SeededArchive(Guid id, string title, string permalink, IReadOnlyList<(string Title, DateTime Date)> published)
        {
            Id = id;
            Title = title;
            Permalink = permalink;
            Published = published;
        }

        /// <summary>Gets the archive id.</summary>
        public Guid Id { get; }

        /// <summary>Gets the archive title.</summary>
        public string Title { get; }

        /// <summary>Gets the site-relative address of the archive.</summary>
        public string Permalink { get; }

        /// <summary>Gets the seeded published posts (title and date), newest first.</summary>
        public IReadOnlyList<(string Title, DateTime Date)> Published { get; }

        /// <summary>Gets the titles of the seeded published posts, newest first.</summary>
        public IReadOnlyList<string> PublishedNewestFirst => Published.Select(p => p.Title).ToList();

        /// <summary>Gets the site-relative address a post of this archive is expected at, derived from its title (e.g. /feed-abc/published-post-01).</summary>
        /// <param name="postTitle">The title of a seeded post.</param>
        /// <returns>The site-relative permalink.</returns>
        public string PostPermalink(string postTitle) => Permalink + "/" + postTitle.ToLowerInvariant().Replace(' ', '-');
    }

    /// <summary>One item of an RSS feed.</summary>
    public sealed class FeedItem
    {
        /// <summary>Creates a feed item.</summary>
        /// <param name="title">The item title.</param>
        /// <param name="link">The item link.</param>
        /// <param name="description">The item description.</param>
        /// <param name="published">The item publish date, or null when absent or unreadable.</param>
        /// <param name="category">The item category.</param>
        public FeedItem(string title, string link, string description, DateTimeOffset? published, string category)
        {
            Title = title;
            Link = link;
            Description = description;
            Published = published;
            Category = category;
        }

        /// <summary>Gets the item title.</summary>
        public string Title { get; }

        /// <summary>Gets the item link.</summary>
        public string Link { get; }

        /// <summary>Gets the item description.</summary>
        public string Description { get; }

        /// <summary>Gets the item publish date.</summary>
        public DateTimeOffset? Published { get; }

        /// <summary>Gets the item category.</summary>
        public string Category { get; }
    }

    /// <summary>What an archive's /rss address answered when the route taken is echoed.</summary>
    public sealed class RoutedOutcome
    {
        /// <summary>Creates an outcome.</summary>
        /// <param name="status">The HTTP status.</param>
        /// <param name="contentType">The response media type, or null.</param>
        /// <param name="body">The response body.</param>
        /// <param name="document">The body parsed as XML, or null when it is not XML.</param>
        /// <param name="archiveId">The archive that was requested.</param>
        /// <param name="postId">The post named rss, or null.</param>
        public RoutedOutcome(int status, string contentType, string body, XDocument document, Guid archiveId, Guid? postId)
        {
            Status = status;
            ContentType = contentType;
            Body = body;
            Document = document;
            ArchiveId = archiveId;
            PostId = postId;
        }

        /// <summary>Gets the HTTP status.</summary>
        public int Status { get; }

        /// <summary>Gets the response media type, or null.</summary>
        public string ContentType { get; }

        /// <summary>Gets the response body: the routed path and query when the request was not answered as a feed.</summary>
        public string Body { get; }

        /// <summary>Gets the body parsed as XML, or null when it is not XML.</summary>
        public XDocument Document { get; }

        /// <summary>Gets the archive that was requested.</summary>
        public Guid ArchiveId { get; }

        /// <summary>Gets the post named rss, or null.</summary>
        public Guid? PostId { get; }

        /// <summary>Gets whether the response is an RSS feed (RSS media type or an rss document).</summary>
        public bool IsFeed =>
            string.Equals(ContentType, "application/rss+xml", StringComparison.OrdinalIgnoreCase)
            || string.Equals(Document?.Root?.Name.LocalName, "rss", StringComparison.Ordinal);

        /// <summary>Gets the routed query parameters (empty when the echo carries none).</summary>
        public IReadOnlyDictionary<string, string> Query
        {
            get
            {
                var echoed = Body.Split('\n')[0];
                var at = echoed.IndexOf('?');
                return at < 0
                    ? new Dictionary<string, string>()
                    : echoed.Substring(at + 1).Split('&', StringSplitOptions.RemoveEmptyEntries)
                        .Select(p => p.Split('=', 2))
                        .GroupBy(p => p[0])
                        .ToDictionary(g => g.Key, g => g.Last().Length > 1 ? g.Last()[1] : string.Empty);
            }
        }

        /// <summary>Gets whether the routing middleware marked the request as a search (an item of the request, never a query value).</summary>
        public bool IsSearchRoute => Body.Contains("\n" + WebApiTestHost.SearchRouteEcho, StringComparison.Ordinal);

        /// <summary>Gets whether the request was routed as the archive page itself.</summary>
        public bool RoutedAsArchive =>
            Body.StartsWith("/archive?", StringComparison.Ordinal)
            && Query.TryGetValue("id", out var id) && id == ArchiveId.ToString();

        /// <summary>Gets whether the request was routed as the post named rss.</summary>
        public bool RoutedAsPost => PostId.HasValue && Body.StartsWith("/post?id=" + PostId.Value, StringComparison.Ordinal);
    }

    /// <summary>What an archive's feed address answered.</summary>
    public sealed class FeedOutcome
    {
        /// <summary>Creates an outcome.</summary>
        /// <param name="status">The HTTP status.</param>
        /// <param name="contentType">The response media type, or null.</param>
        /// <param name="document">The body parsed as XML, or null when it is not XML.</param>
        /// <param name="archiveUrl">The absolute address of the archive.</param>
        /// <param name="archive">The archive that was seeded.</param>
        /// <param name="body">The raw response body, or null.</param>
        public FeedOutcome(int status, string contentType, XDocument document, string archiveUrl, SeededArchive archive, string body = null)
        {
            Body = body ?? string.Empty;
            Status = status;
            ContentType = contentType;
            Document = document;
            ArchiveUrl = archiveUrl;
            Archive = archive;
        }

        /// <summary>Gets the raw response body.</summary>
        public string Body { get; }

        /// <summary>Gets the HTTP status.</summary>
        public int Status { get; }

        /// <summary>Gets the response media type, or null.</summary>
        public string ContentType { get; }

        /// <summary>Gets the body parsed as XML, or null when it is not XML.</summary>
        public XDocument Document { get; }

        /// <summary>Gets the absolute address of the archive the feed belongs to.</summary>
        public string ArchiveUrl { get; }

        /// <summary>Gets the archive that was seeded.</summary>
        public SeededArchive Archive { get; }

        /// <summary>Gets whether the document is an RSS 2.0 document (an rss root, version 2.0, holding a channel).</summary>
        public bool IsRss2 =>
            Document?.Root != null &&
            Document.Root.Name.LocalName == "rss" &&
            (string)Document.Root.Attribute("version") == "2.0" &&
            Channel != null;

        /// <summary>Gets the channel element, or null.</summary>
        public XElement Channel => Document?.Root?.Element("channel");

        /// <summary>Gets the channel title, or null.</summary>
        public string ChannelTitle => (string)Channel?.Element("title");

        /// <summary>Gets the channel link, or null.</summary>
        public string ChannelLink => (string)Channel?.Element("link");

        /// <summary>Gets the items of the feed in document order.</summary>
        public IReadOnlyList<FeedItem> Items =>
            Channel == null
                ? new FeedItem[0]
                : Channel.Elements("item").Select(i => new FeedItem(
                    (string)i.Element("title"),
                    (string)i.Element("link"),
                    (string)i.Element("description"),
                    DateTimeOffset.TryParse((string)i.Element("pubDate"), System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out var d) ? d : (DateTimeOffset?)null,
                    (string)i.Element("category"))).ToList();

        /// <summary>Gets every link the feed holds: the channel link, the item links and any link element's href.</summary>
        public IReadOnlyList<string> AllLinks =>
            Document == null
                ? new string[0]
                : Document.Descendants()
                    .Where(e => e.Name.LocalName == "link")
                    .Select(e => (string)e.Attribute("href") ?? e.Value)
                    .ToList();
    }

    /// <summary>The items an archive's feed listed.</summary>
    public sealed class FeedItemsOutcome
    {
        /// <summary>Creates an outcome.</summary>
        /// <param name="status">The HTTP status.</param>
        /// <param name="items">The items listed, in feed order.</param>
        /// <param name="archive">The archive that was seeded.</param>
        /// <param name="archiveUrl">The absolute address of the archive.</param>
        public FeedItemsOutcome(int status, IReadOnlyList<FeedItem> items, SeededArchive archive, string archiveUrl)
        {
            ArchiveUrl = archiveUrl;
            Status = status;
            Items = items;
            Archive = archive;
        }

        /// <summary>Gets the HTTP status.</summary>
        public int Status { get; }

        /// <summary>Gets the items listed, in feed order.</summary>
        public IReadOnlyList<FeedItem> Items { get; }

        /// <summary>Gets the archive that was seeded.</summary>
        public SeededArchive Archive { get; }

        /// <summary>Gets the absolute address of the archive.</summary>
        public string ArchiveUrl { get; }

        /// <summary>Gets the titles of the seeded published posts, newest first.</summary>
        public IReadOnlyList<string> PublishedNewestFirst => Archive.PublishedNewestFirst;

        /// <summary>Gets the absolute address a seeded post is expected at.</summary>
        /// <param name="postTitle">The title of a seeded post.</param>
        /// <returns>The absolute permalink.</returns>
        public string PostUrl(string postTitle) =>
            ArchiveUrl.Substring(0, ArchiveUrl.Length - Archive.Permalink.Length) + Archive.PostPermalink(postTitle);
    }

    /// <summary>One post listed in the related-posts section of a post page.</summary>
    public sealed class RelatedPostItem
    {
        /// <summary>Creates an item.</summary>
        /// <param name="title">The link text.</param>
        /// <param name="href">The link target.</param>
        /// <param name="date">The publish date text shown beside the link.</param>
        public RelatedPostItem(string title, string href, string date)
        {
            Title = title;
            Href = href;
            Date = date;
        }

        /// <summary>Gets the link text.</summary>
        public string Title { get; }

        /// <summary>Gets the link target.</summary>
        public string Href { get; }

        /// <summary>Gets the publish date text shown beside the link (empty when none).</summary>
        public string Date { get; }
    }

    /// <summary>What a post page shows of related posts.</summary>
    public sealed class RelatedPostsPageOutcome
    {
        /// <summary>Creates an outcome.</summary>
        /// <param name="sectionPresent">Whether the related-posts section is on the page.</param>
        /// <param name="headingPresent">Whether the section carries the "Related posts" heading.</param>
        /// <param name="items">The posts listed.</param>
        public RelatedPostsPageOutcome(bool sectionPresent, bool headingPresent, IReadOnlyList<RelatedPostItem> items)
        {
            SectionPresent = sectionPresent;
            HeadingPresent = headingPresent;
            Items = items;
        }

        /// <summary>Gets a value indicating whether the related-posts section is on the page.</summary>
        public bool SectionPresent { get; }

        /// <summary>Gets a value indicating whether the section carries the "Related posts" heading.</summary>
        public bool HeadingPresent { get; }

        /// <summary>Gets the posts listed.</summary>
        public IReadOnlyList<RelatedPostItem> Items { get; }
    }

    /// <summary>The search form found on an archive page.</summary>
    public sealed class ArchiveSearchForm
    {
        /// <summary>Creates a form description.</summary>
        /// <param name="present">Whether the page has a form.</param>
        /// <param name="isGet">Whether the form submits with GET.</param>
        /// <param name="action">The raw action attribute.</param>
        /// <param name="hasTextField">Whether the form has a text field named q.</param>
        /// <param name="fieldValue">The raw (still HTML-encoded) value attribute of that field.</param>
        /// <param name="hasSubmit">Whether the form has a submit button.</param>
        public ArchiveSearchForm(bool present, bool isGet, string action, bool hasTextField, string fieldValue, bool hasSubmit)
        {
            Present = present;
            IsGet = isGet;
            Action = action;
            HasTextField = hasTextField;
            FieldValue = fieldValue;
            HasSubmit = hasSubmit;
        }

        /// <summary>Gets a value indicating whether the page has a form.</summary>
        public bool Present { get; }

        /// <summary>Gets a value indicating whether the form submits with GET.</summary>
        public bool IsGet { get; }

        /// <summary>Gets the raw action attribute.</summary>
        public string Action { get; }

        /// <summary>Gets a value indicating whether the form has a text field named q.</summary>
        public bool HasTextField { get; }

        /// <summary>Gets the raw (still HTML-encoded) value attribute of the text field.</summary>
        public string FieldValue { get; }

        /// <summary>Gets a value indicating whether the form has a submit button.</summary>
        public bool HasSubmit { get; }
    }

    /// <summary>What an archive search page shows.</summary>
    public sealed class ArchiveSearchPageOutcome
    {
        /// <summary>Creates an outcome.</summary>
        /// <param name="status">The HTTP status.</param>
        /// <param name="body">The raw HTML.</param>
        /// <param name="form">The search form.</param>
        /// <param name="headingHtml">The raw inner HTML of the result heading (empty when none).</param>
        /// <param name="headingText">The decoded text of the result heading.</param>
        /// <param name="shownCount">The first number in the heading, or null.</param>
        /// <param name="cardCount">The number of post cards.</param>
        /// <param name="noMatchMessage">Whether the page says that no post matched.</param>
        /// <param name="pagerHrefs">The raw hrefs of the pager links.</param>
        /// <param name="cardTitles">The decoded titles of the post cards.</param>
        public ArchiveSearchPageOutcome(
            int status, string body, ArchiveSearchForm form, string headingHtml, string headingText,
            int? shownCount, int cardCount, bool noMatchMessage, IReadOnlyList<string> pagerHrefs,
            IReadOnlyList<string> cardTitles)
        {
            CardTitles = cardTitles;
            Status = status;
            Body = body;
            Form = form;
            HeadingHtml = headingHtml;
            HeadingText = headingText;
            ShownCount = shownCount;
            CardCount = cardCount;
            NoMatchMessage = noMatchMessage;
            PagerHrefs = pagerHrefs;
        }

        /// <summary>Gets the HTTP status.</summary>
        public int Status { get; }

        /// <summary>Gets the raw HTML.</summary>
        public string Body { get; }

        /// <summary>Gets the search form.</summary>
        public ArchiveSearchForm Form { get; }

        /// <summary>Gets the raw inner HTML of the result heading.</summary>
        public string HeadingHtml { get; }

        /// <summary>Gets the decoded text of the result heading.</summary>
        public string HeadingText { get; }

        /// <summary>Gets the first number in the heading, or null.</summary>
        public int? ShownCount { get; }

        /// <summary>Gets the number of post cards.</summary>
        public int CardCount { get; }

        /// <summary>Gets a value indicating whether the page says that no post matched.</summary>
        public bool NoMatchMessage { get; }

        /// <summary>Gets the raw hrefs of the pager links.</summary>
        public IReadOnlyList<string> PagerHrefs { get; }

        /// <summary>Gets the decoded titles of the post cards, in page order.</summary>
        public IReadOnlyList<string> CardTitles { get; }
    }

    /// <summary>What the comment endpoints answered for a post and for a visible control post.</summary>
    public sealed class PostCommentsAccessOutcome
    {
        /// <summary>Creates an outcome.</summary>
        /// <param name="get">The status of GET for the post.</param>
        /// <param name="post">The status of POST for the post.</param>
        /// <param name="controlGet">The status of GET for the control post.</param>
        /// <param name="controlPost">The status of POST for the control post.</param>
        /// <param name="stored">How many comments are stored for the post after the calls.</param>
        /// <param name="controlStored">How many comments are stored for the control post after the calls.</param>
        public PostCommentsAccessOutcome(int get, int post, int controlGet, int controlPost, int stored, int controlStored)
        {
            Stored = stored;
            ControlStored = controlStored;
            Get = get;
            Post = post;
            ControlGet = controlGet;
            ControlPost = controlPost;
        }

        /// <summary>Gets the status of GET for the post.</summary>
        public int Get { get; }

        /// <summary>Gets the status of POST for the post.</summary>
        public int Post { get; }

        /// <summary>Gets the status of GET for the visible control post.</summary>
        public int ControlGet { get; }

        /// <summary>Gets the status of POST for the visible control post.</summary>
        public int ControlPost { get; }

        /// <summary>Gets how many comments are stored for the post after the calls.</summary>
        public int Stored { get; }

        /// <summary>Gets how many comments are stored for the visible control post after the calls.</summary>
        public int ControlStored { get; }
    }

    /// <summary>The posts an adjacent posts scenario starts from: the subject and the other posts.</summary>
    public sealed class AdjacentPostsSpec
    {
        /// <summary>Creates a spec.</summary>
        /// <param name="subject">The post the neighbours are asked for.</param>
        /// <param name="others">The other posts to seed; titles must be unique.</param>
        public AdjacentPostsSpec(RelatedPostSeed subject, params RelatedPostSeed[] others)
        {
            Subject = subject;
            Posts = new[] { subject }.Concat(others).ToList();
        }

        /// <summary>Gets the post the neighbours are asked for.</summary>
        public RelatedPostSeed Subject { get; }

        /// <summary>Gets every seeded post, the subject first.</summary>
        public IReadOnlyList<RelatedPostSeed> Posts { get; }

        /// <summary>Gets whether every post carries a content block.</summary>
        public bool WithBlocks { get; private set; }

        /// <summary>The same spec with a content block on every post.</summary>
        /// <returns>The spec.</returns>
        public AdjacentPostsSpec WithContentBlocks() =>
            new AdjacentPostsSpec(Subject, Posts.Skip(1).ToArray()) { WithBlocks = true };
    }

    /// <summary>What the adjacent posts endpoint answered.</summary>
    public sealed class AdjacentPostsOutcome
    {
        /// <summary>Creates an outcome.</summary>
        public AdjacentPostsOutcome(int status, string previousTitle, string nextTitle, string[] previousProperties, string[] nextProperties)
        {
            Status = status;
            PreviousTitle = previousTitle;
            NextTitle = nextTitle;
            PreviousProperties = previousProperties;
            NextProperties = nextProperties;
        }

        /// <summary>Gets the HTTP status.</summary>
        public int Status { get; }

        /// <summary>Gets the title of the previous post, or null when it is missing or JSON null.</summary>
        public string PreviousTitle { get; }

        /// <summary>Gets the title of the next post, or null when it is missing or JSON null.</summary>
        public string NextTitle { get; }

        /// <summary>Gets the lower-cased property names of the previous post (empty blocks left out), or null.</summary>
        public string[] PreviousProperties { get; }

        /// <summary>Gets the lower-cased property names of the next post (empty blocks left out), or null.</summary>
        public string[] NextProperties { get; }
    }

    /// <summary>One previous/next link of a post page.</summary>
    public sealed class AdjacentLink
    {
        /// <summary>Creates a link.</summary>
        public AdjacentLink(string title, string href)
        {
            Title = title;
            Href = href;
        }

        /// <summary>Gets the link text without its decorative double-angle arrow (&amp;laquo; or &amp;raquo;): the title the link shows.</summary>
        public string Title { get; }

        /// <summary>Gets the link target.</summary>
        public string Href { get; }
    }

    /// <summary>What a post page shows of its adjacent posts, with the neighbours the archive order expects.</summary>
    public sealed class PostPageAdjacentOutcome
    {
        /// <summary>Creates an outcome.</summary>
        public PostPageAdjacentOutcome(bool navPresent, AdjacentLink previous, AdjacentLink next, bool beforeRelated, string expectedPreviousHref, string expectedNextHref)
        {
            NavPresent = navPresent;
            Previous = previous;
            Next = next;
            BeforeRelated = beforeRelated;
            ExpectedPreviousHref = expectedPreviousHref;
            ExpectedNextHref = expectedNextHref;
        }

        /// <summary>Gets whether the adjacent-posts block is on the page.</summary>
        public bool NavPresent { get; }

        /// <summary>Gets the rel="prev" link, or null.</summary>
        public AdjacentLink Previous { get; }

        /// <summary>Gets the rel="next" link, or null.</summary>
        public AdjacentLink Next { get; }

        /// <summary>Gets whether the block comes before the related-posts section (false when there is no such section or no block).</summary>
        public bool BeforeRelated { get; }

        /// <summary>Gets whether the related-posts section is on the page.</summary>
        public bool RelatedPresent { get; set; }

        /// <summary>Gets the number of links inside the adjacent-posts block.</summary>
        public int NavLinkCount { get; set; }

        /// <summary>Gets the permalink of the older neighbour in the archive order, or null.</summary>
        public string ExpectedPreviousHref { get; }

        /// <summary>Gets the permalink of the newer neighbour in the archive order, or null.</summary>
        public string ExpectedNextHref { get; }

        /// <summary>Gets the title the older neighbour's own page shows in its heading, or null when there is no older neighbour.</summary>
        public string ExpectedPreviousTitle { get; set; }

        /// <summary>Gets the title the newer neighbour's own page shows in its heading, or null when there is no newer neighbour.</summary>
        public string ExpectedNextTitle { get; set; }
    }

    /// <summary>What a post page rendered in process shows of its adjacent posts.</summary>
    public sealed class RenderedAdjacentPage
    {
        /// <summary>Creates a result.</summary>
        public RenderedAdjacentPage(
            string heading, bool navPresent, bool mentionsAdjacentPosts, AdjacentLink previous, AdjacentLink next, int navLinkCount,
            IReadOnlyDictionary<string, string> permalinks)
        {
            Heading = heading;
            NavPresent = navPresent;
            MentionsAdjacentPosts = mentionsAdjacentPosts;
            Previous = previous;
            Next = next;
            NavLinkCount = navLinkCount;
            Permalinks = permalinks;
        }

        /// <summary>Gets the page heading: the title of the post the page shows.</summary>
        public string Heading { get; }

        /// <summary>Gets whether the adjacent-posts block is on the page.</summary>
        public bool NavPresent { get; }

        /// <summary>Gets whether the page mentions adjacent-posts anywhere, block or not.</summary>
        public bool MentionsAdjacentPosts { get; }

        /// <summary>Gets the rel="prev" link, or null.</summary>
        public AdjacentLink Previous { get; }

        /// <summary>Gets the rel="next" link, or null.</summary>
        public AdjacentLink Next { get; }

        /// <summary>Gets the number of links inside the adjacent-posts block.</summary>
        public int NavLinkCount { get; }

        /// <summary>Gets the permalink of every seeded post, by title.</summary>
        public IReadOnlyDictionary<string, string> Permalinks { get; }
    }
}
