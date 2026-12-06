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
        /// Seeds a published post with the comments of the spec, then lists its comments through the comments endpoint.
        /// The configured comments page size is set to the spec's value for the call and restored afterwards.
        /// </summary>
        /// <param name="spec">The post and its stored comments.</param>
        /// <param name="index">The zero-based page, or null to leave it out.</param>
        /// <param name="pageSize">The page length, or null to leave it out (the configured page size applies).</param>
        /// <returns>The status, the total of approved comments, and the comments of the page in the order returned.</returns>
        // AC-001
        // AC-002
        // AC-003
        // AC-004
        // AC-005
        // AC-012
        public PostCommentsOutcome PostComments(PostCommentsSpec spec, int? index = null, int? pageSize = null)
        {
            using (var host = HttpDriver.InProcess())
            {
                var postId = SeedPostWithComments(host, spec);
                var previousPageSize = (int)host.Exec(
                    HttpDriver.SetCommentsPageSizeAction,
                    new Dictionary<string, object> { ["pageSize"] = spec.CommentsPageSize }).Observation["previousPageSize"];
                try
                {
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
                    return status == 200 ? ParseCommentList(postId, body) : new PostCommentsOutcome(status, postId, 0, new ListedComment[0]);
                }
                finally
                {
                    host.Exec(HttpDriver.SetCommentsPageSizeAction, new Dictionary<string, object> { ["pageSize"] = previousPageSize });
                }
            }
        }

        /// <summary>
        /// Seeds the comment target of the spec, then lists its comments and submits a valid comment to it through the comments endpoint.
        /// </summary>
        /// <param name="spec">The post the comment calls address (or an id no post has).</param>
        /// <returns>The status of the list call, the status of the submit call and the number of comments stored on the target afterwards.</returns>
        // AC-006
        public PostCommentsAccessOutcome PostCommentsStatusForPost(CommentTargetSpec spec)
        {
            using (var host = HttpDriver.InProcess())
            {
                var postId = SeedCommentTarget(host, spec, out _);
                var list = host.Fetch("/api/post/comments/" + postId);
                var submit = host.PostJson("/api/post/comments/" + postId, ValidCommentJson);
                var stored = (int)host.Exec(HttpDriver.CountCommentsAction, new Dictionary<string, object> { ["postId"] = postId }).Observation["count"];
                return new PostCommentsAccessOutcome(
                    (int)list.Observation[HttpDriver.StatusKey],
                    (int)submit.Observation[HttpDriver.StatusKey],
                    stored);
            }
        }

        /// <summary>
        /// The statuses the comments endpoints and the post list endpoint answer a caller for a published post with one approved comment, under the given access configuration.
        /// </summary>
        /// <param name="anonymousAllowed">Whether the Web API allows anonymous access.</param>
        /// <param name="callerHasPermission">Whether the caller holds the post API permission.</param>
        /// <returns>The status of the comment list, of a comment submit and of the post list of the post's archive, and the number of comments the comment list returned.</returns>
        // AC-017
        public (int List, int Submit, int PostList, int Listed) PostCommentsStatusForCaller(bool anonymousAllowed, bool callerHasPermission)
        {
            using (var host = HttpDriver.InProcess(anonymousAllowed, callerHasPermission))
            {
                var postId = SeedCommentTarget(host, CommentTargetSpec.PublishedPostWithOneApprovedComment(), out var archiveId);
                var list = host.Fetch("/api/post/comments/" + postId);
                var submit = host.PostJson("/api/post/comments/" + postId, ValidCommentJson);
                var postList = host.Fetch("/api/post/list/" + archiveId);
                var status = (int)list.Observation[HttpDriver.StatusKey];
                var listed = status == 200 ? ParseCommentList(postId, (string)list.Observation[HttpDriver.BodyKey]).Comments.Count : 0;
                return (status, (int)submit.Observation[HttpDriver.StatusKey], (int)postList.Observation[HttpDriver.StatusKey], listed);
            }
        }

        /// <summary>
        /// Seeds a published post, then calls each existing read route of the post API for it.
        /// </summary>
        /// <param name="spec">The post to seed.</param>
        /// <returns>The status each route answered, by route name.</returns>
        // AC-016
        public PostApiRouteOutcome PostApiRouteStatuses(PostRoutesSpec spec)
        {
            using (var host = HttpDriver.InProcess())
            {
                var archiveId = (Guid)host.Exec(
                    HttpDriver.CreateArchiveAction,
                    new Dictionary<string, object> { ["title"] = "Archive " + Guid.NewGuid().ToString("N") }).Observation["archiveId"];
                var postId = (Guid)host.Exec(
                    HttpDriver.CreatePostAction,
                    new Dictionary<string, object>
                    {
                        ["archiveId"] = archiveId,
                        ["title"] = "Routed post",
                        ["published"] = new DateTime(2020, 1, 1, 12, 0, 0),
                        ["slug"] = spec.PostSlug,
                        ["category"] = "News",
                        ["tags"] = new[] { "Routing" }
                    }).Observation["postId"];
                var routes = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("get by id", "/api/post/" + postId),
                    new KeyValuePair<string, string>("get by slug", "/api/post/" + archiveId + "/" + spec.PostSlug),
                    new KeyValuePair<string, string>("info by id", "/api/post/info/" + postId),
                    new KeyValuePair<string, string>("info by slug", "/api/post/info/" + archiveId + "/" + spec.PostSlug),
                    new KeyValuePair<string, string>("list", "/api/post/list/" + archiveId),
                    new KeyValuePair<string, string>("search", "/api/post/search/" + archiveId + "?q=routed"),
                    new KeyValuePair<string, string>("related", "/api/post/related/" + postId)
                };
                return new PostApiRouteOutcome(routes
                    .Select(r => new KeyValuePair<string, int>(r.Key, (int)host.Fetch(r.Value).Observation[HttpDriver.StatusKey]))
                    .ToList());
            }
        }

        private const string ValidCommentJson = "{\"author\":\"Eve\",\"email\":\"eve@example.org\",\"body\":\"Nice post\"}";

        private static Guid SeedCommentTarget(HttpDriver host, CommentTargetSpec spec, out Guid archiveId)
        {
            archiveId = (Guid)host.Exec(
                HttpDriver.CreateArchiveAction,
                new Dictionary<string, object> { ["title"] = "Archive " + Guid.NewGuid().ToString("N") }).Observation["archiveId"];
            if (spec.Kind == CommentTargetKind.Unknown)
            {
                return Guid.NewGuid();
            }
            DateTime? published = new DateTime(2020, 1, 1, 12, 0, 0);
            if (spec.Kind == CommentTargetKind.Draft)
            {
                published = null;
            }
            else if (spec.Kind == CommentTargetKind.FutureDated)
            {
                published = WebApiTestHost.FarFuture;
            }
            var postId = (Guid)host.Exec(
                HttpDriver.CreatePostAction,
                new Dictionary<string, object>
                {
                    ["archiveId"] = archiveId,
                    ["title"] = "Commented post",
                    ["published"] = published,
                    ["permission"] = spec.Permission,
                    ["enableComments"] = true
                }).Observation["postId"];
            for (var i = 0; i < spec.ApprovedComments; i++)
            {
                host.Exec(
                    HttpDriver.CreateCommentAction,
                    new Dictionary<string, object>
                    {
                        ["postId"] = postId,
                        ["approved"] = true,
                        ["created"] = new DateTime(2001, 1, 1, 12, 0, 0),
                        ["author"] = "Alice"
                    });
            }
            return postId;
        }

        /// <summary>
        /// Seeds a post as the spec says, then submits the comment to it through POST api/post/comments/{postId} and reads back what the
        /// submit changed: the stored comments, the list total, the post's comment count and what the validation hook saw.
        /// </summary>
        /// <param name="spec">The post and the settings to submit under.</param>
        /// <param name="submission">The request body (and user agent) to send.</param>
        /// <returns>The status, the response comment (when the answer carries one) and the read-back state.</returns>
        // AC-007 AC-008 AC-009 AC-011 AC-012 AC-013
        public SubmitOutcome SubmitPostComment(SubmitSpec spec, CommentSubmission submission)
        {
            using (var host = HttpDriver.InProcess())
            {
                var previousApprove = (bool)host.Exec(
                    HttpDriver.SetCommentsApproveAction,
                    new Dictionary<string, object> { ["approve"] = !spec.HoldForApproval }).Observation["previousApprove"];
                try
                {
                    var postId = SeedSubmitTarget(host, spec);
                    var path = "/api/post/comments/" + postId;
                    var result = host.PostJson(path, submission.ToJson(), submission.UserAgent);
                    var status = (int)result.Observation[HttpDriver.StatusKey];
                    var body = result.Observation.TryGetValue(HttpDriver.BodyKey, out var b) ? (string)b : string.Empty;
                    ListedComment response = null;
                    if (status == 201)
                    {
                        using (var doc = JsonDocument.Parse(body))
                        {
                            response = ToListedComment(doc.RootElement);
                        }
                    }
                    var stored = (IReadOnlyList<WebApiTestHost.StoredComment>)host.Exec(
                        HttpDriver.GetStoredCommentsAction,
                        new Dictionary<string, object> { ["postId"] = postId }).Observation["comments"];
                    var commentCount = (int)host.Exec(
                        HttpDriver.GetPostCommentCountAction,
                        new Dictionary<string, object> { ["postId"] = postId }).Observation["commentCount"];
                    var list = host.Fetch(path);
                    var listTotal = (int)list.Observation[HttpDriver.StatusKey] == 200
                        ? ParseCommentList(postId, (string)list.Observation[HttpDriver.BodyKey]).Total
                        : -1;
                    var hook = host.Exec(HttpDriver.GetValidatedCommentAction, new Dictionary<string, object>()).Observation;
                    return new SubmitOutcome(
                        status,
                        body,
                        response,
                        postId,
                        stored,
                        commentCount,
                        listTotal,
                        (bool)hook["seen"],
                        (string)hook["ipAddress"],
                        (string)hook["userAgent"]);
                }
                finally
                {
                    host.Exec(HttpDriver.SetCommentsApproveAction, new Dictionary<string, object> { ["approve"] = previousApprove });
                }
            }
        }

        /// <summary>
        /// Seeds a post as the spec says, then saves a comment on it the way the manager does (SaveCommentAsync).
        /// </summary>
        /// <param name="spec">The post to seed (for example a draft, or one with comments disabled).</param>
        /// <returns>The error the save raised (null when it saved) and the comments stored on the post afterwards.</returns>
        // AC-014
        public ManagerSaveOutcome ManagerSavesComment(SubmitSpec spec)
        {
            using (var host = HttpDriver.InProcess())
            {
                var postId = SeedSubmitTarget(host, spec);
                var error = (string)host.Exec(
                    HttpDriver.ManagerSaveCommentAction,
                    new Dictionary<string, object> { ["postId"] = postId, ["author"] = "Manager" }).Observation["error"];
                var stored = (IReadOnlyList<WebApiTestHost.StoredComment>)host.Exec(
                    HttpDriver.GetStoredCommentsAction,
                    new Dictionary<string, object> { ["postId"] = postId }).Observation["comments"];
                return new ManagerSaveOutcome(error, stored);
            }
        }

        /// <summary>
        /// Seeds a post as the spec says, then posts the comment form of the post page to it through the real page model and
        /// shows the page again the way the redirect and a refresh would.
        /// </summary>
        /// <param name="spec">The post and the settings to submit under.</param>
        /// <param name="submission">The form fields to post.</param>
        /// <returns>What the handler answered, what was stored and what the pages showed.</returns>
        // AC-010 AC-015
        public WebApiTestHost.PageSubmitResult SubmitCommentOnPostPage(SubmitSpec spec, CommentSubmission submission)
        {
            using (var host = HttpDriver.InProcess())
            {
                var previousApprove = (bool)host.Exec(
                    HttpDriver.SetCommentsApproveAction,
                    new Dictionary<string, object> { ["approve"] = !spec.HoldForApproval }).Observation["previousApprove"];
                try
                {
                    var postId = SeedSubmitTarget(host, spec);
                    return (WebApiTestHost.PageSubmitResult)host.Exec(
                        HttpDriver.SubmitCommentOnPostPageAction,
                        new Dictionary<string, object>
                        {
                            ["postId"] = postId,
                            ["author"] = submission.Get("author"),
                            ["email"] = submission.Get("email"),
                            ["url"] = submission.Get("url"),
                            ["body"] = submission.Get("body")
                        }).Observation["result"];
                }
                finally
                {
                    host.Exec(HttpDriver.SetCommentsApproveAction, new Dictionary<string, object> { ["approve"] = previousApprove });
                }
            }
        }

        private static Guid SeedSubmitTarget(HttpDriver host, SubmitSpec spec)
        {
            var archiveId = (Guid)host.Exec(
                HttpDriver.CreateArchiveAction,
                new Dictionary<string, object> { ["title"] = "Archive " + Guid.NewGuid().ToString("N") }).Observation["archiveId"];
            var postId = (Guid)host.Exec(
                HttpDriver.CreatePostAction,
                new Dictionary<string, object>
                {
                    ["archiveId"] = archiveId,
                    ["title"] = "Submitted post",
                    ["published"] = spec.Published ? new DateTime(2020, 1, 1, 12, 0, 0) : (DateTime?)null,
                    ["enableComments"] = spec.CommentsEnabled,
                    ["closeCommentsAfterDays"] = spec.CloseCommentsAfterDays
                }).Observation["postId"];
            for (var i = 0; i < spec.ApprovedComments; i++)
            {
                host.Exec(
                    HttpDriver.CreateCommentAction,
                    new Dictionary<string, object>
                    {
                        ["postId"] = postId,
                        ["approved"] = true,
                        ["created"] = new DateTime(2001, 1, 1, 12, 0, 0).AddDays(i),
                        ["author"] = "Commenter " + i
                    });
            }
            if (spec.Hook != ValidationHook.None)
            {
                host.Exec(
                    HttpDriver.RegisterCommentHookAction,
                    new Dictionary<string, object> { ["reject"] = spec.Hook == ValidationHook.Rejecting });
            }
            return postId;
        }

        private static Guid SeedPostWithComments(HttpDriver host, PostCommentsSpec spec)
        {
            var archiveId = (Guid)host.Exec(
                HttpDriver.CreateArchiveAction,
                new Dictionary<string, object> { ["title"] = "Archive " + Guid.NewGuid().ToString("N") }).Observation["archiveId"];
            var postId = (Guid)host.Exec(
                HttpDriver.CreatePostAction,
                new Dictionary<string, object>
                {
                    ["archiveId"] = archiveId,
                    ["title"] = "Commented post",
                    ["published"] = new DateTime(2020, 1, 1, 12, 0, 0),
                    ["enableComments"] = spec.CommentsEnabled
                }).Observation["postId"];
            foreach (var comment in spec.Comments)
            {
                host.Exec(
                    HttpDriver.CreateCommentAction,
                    new Dictionary<string, object>
                    {
                        ["postId"] = postId,
                        ["approved"] = comment.Approved,
                        ["created"] = comment.Created,
                        ["author"] = comment.Author,
                        ["email"] = comment.Email,
                        ["url"] = comment.Url,
                        ["body"] = comment.Body,
                        ["userId"] = comment.UserId
                    });
            }
            return postId;
        }

        private static PostCommentsOutcome ParseCommentList(Guid postId, string json)
        {
            using (var doc = JsonDocument.Parse(json))
            {
                var root = doc.RootElement.EnumerateObject().ToDictionary(p => p.Name.ToLowerInvariant(), p => p.Value);
                var comments = root["comments"].EnumerateArray().Select(ToListedComment).ToList();
                return new PostCommentsOutcome(200, postId, root["total"].GetInt32(), comments);
            }
        }

        private static ListedComment ToListedComment(JsonElement e)
        {
            var fields = e.EnumerateObject().ToDictionary(p => p.Name.ToLowerInvariant(), p => p.Value);
            return new ListedComment(
                fields.TryGetValue("id", out var id) && id.ValueKind == JsonValueKind.String ? id.GetGuid() : (Guid?)null,
                fields.TryGetValue("author", out var author) ? author.GetString() : null,
                fields.TryGetValue("url", out var url) && url.ValueKind == JsonValueKind.String ? url.GetString() : null,
                fields.TryGetValue("body", out var body) ? body.GetString() : null,
                fields.TryGetValue("created", out var created) && created.ValueKind == JsonValueKind.String ? created.GetDateTime() : (DateTime?)null,
                fields.Keys.OrderBy(k => k, StringComparer.Ordinal).ToList());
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

    /// <summary>A comment stored on a post before the scenario runs.</summary>
    public sealed class CommentSeed
    {
        private CommentSeed(string author, bool approved, DateTime created)
        {
            Author = author;
            Approved = approved;
            Created = created;
        }

        /// <summary>Gets the author name.</summary>
        public string Author { get; }

        /// <summary>Gets whether the comment is approved (false: held for approval).</summary>
        public bool Approved { get; }

        /// <summary>Gets the created date.</summary>
        public DateTime Created { get; }

        /// <summary>Gets the email address, or null for a generated one.</summary>
        public string Email { get; private set; }

        /// <summary>Gets the website, or null for none.</summary>
        public string Url { get; private set; }

        /// <summary>Gets the text, or null for a generated one.</summary>
        public string Body { get; private set; }

        /// <summary>Gets the id of the commenting user, or null for a visitor.</summary>
        public string UserId { get; private set; }

        /// <summary>An approved comment.</summary>
        /// <param name="author">The author name.</param>
        /// <param name="created">The created date.</param>
        /// <returns>The seed.</returns>
        public static CommentSeed ApprovedOn(string author, DateTime created) => new CommentSeed(author, true, created);

        /// <summary>A comment held for approval.</summary>
        /// <param name="author">The author name.</param>
        /// <param name="created">The created date.</param>
        /// <returns>The seed.</returns>
        public static CommentSeed HeldOn(string author, DateTime created) => new CommentSeed(author, false, created);

        /// <summary>The same comment with the given email address, website, text and user id.</summary>
        /// <param name="email">The email address.</param>
        /// <param name="url">The website.</param>
        /// <param name="body">The comment text.</param>
        /// <param name="userId">The id of the commenting user.</param>
        /// <returns>The seed.</returns>
        public CommentSeed WithDetails(string email, string url, string body, string userId) =>
            new CommentSeed(Author, Approved, Created) { Email = email, Url = url, Body = body, UserId = userId };
    }

    /// <summary>A published post with stored comments, as the comments endpoint is asked about it.</summary>
    public sealed class PostCommentsSpec
    {
        /// <summary>Creates a spec.</summary>
        /// <param name="comments">The comments stored on the post.</param>
        public PostCommentsSpec(params CommentSeed[] comments)
        {
            Comments = comments;
        }

        /// <summary>Gets the stored comments.</summary>
        public IReadOnlyList<CommentSeed> Comments { get; }

        /// <summary>Gets whether comments are enabled on the post.</summary>
        public bool CommentsEnabled { get; private set; } = true;

        /// <summary>Gets the configured comments page size while the scenario runs.</summary>
        public int CommentsPageSize { get; private set; } = 10;

        /// <summary>A post with the given number of approved comments, one day apart from the first of January 2001.</summary>
        /// <param name="count">How many approved comments.</param>
        /// <returns>The spec.</returns>
        public static PostCommentsSpec WithApprovedComments(int count) =>
            new PostCommentsSpec(Enumerable.Range(1, count)
                .Select(i => CommentSeed.ApprovedOn("Commenter " + i.ToString("D2"), new DateTime(2001, 1, 1).AddDays(i)))
                .ToArray());

        /// <summary>The same post with comments disabled (its stored comments stay).</summary>
        /// <returns>The spec.</returns>
        public PostCommentsSpec WithCommentsDisabled() => new PostCommentsSpec(Comments.ToArray()) { CommentsEnabled = false, CommentsPageSize = CommentsPageSize };

        /// <summary>The same post under the given configured comments page size.</summary>
        /// <param name="pageSize">The CommentsPageSize setting.</param>
        /// <returns>The spec.</returns>
        public PostCommentsSpec UnderCommentsPageSize(int pageSize) => new PostCommentsSpec(Comments.ToArray()) { CommentsEnabled = CommentsEnabled, CommentsPageSize = pageSize };
    }

    /// <summary>A comment as the comments endpoint returned it.</summary>
    public sealed class ListedComment
    {
        /// <summary>Creates a listed comment.</summary>
        /// <param name="id">The comment id, when returned.</param>
        /// <param name="author">The author name.</param>
        /// <param name="url">The website.</param>
        /// <param name="body">The text.</param>
        /// <param name="created">The created date.</param>
        /// <param name="properties">The names of every property of the returned comment, lower-cased and sorted.</param>
        public ListedComment(Guid? id, string author, string url, string body, DateTime? created, IReadOnlyList<string> properties)
        {
            Id = id;
            Author = author;
            Url = url;
            Body = body;
            Created = created;
            Properties = properties;
        }

        /// <summary>Gets the comment id.</summary>
        public Guid? Id { get; }

        /// <summary>Gets the author name.</summary>
        public string Author { get; }

        /// <summary>Gets the website.</summary>
        public string Url { get; }

        /// <summary>Gets the text.</summary>
        public string Body { get; }

        /// <summary>Gets the created date.</summary>
        public DateTime? Created { get; }

        /// <summary>Gets the names of every property of the returned comment, lower-cased and sorted.</summary>
        public IReadOnlyList<string> Properties { get; }
    }

    /// <summary>What the comments endpoint answered for a post.</summary>
    public sealed class PostCommentsOutcome
    {
        /// <summary>Creates an outcome.</summary>
        /// <param name="status">The HTTP status code.</param>
        /// <param name="postId">The id of the post asked about.</param>
        /// <param name="total">The total of approved comments reported.</param>
        /// <param name="comments">The comments of the page, in the order returned.</param>
        public PostCommentsOutcome(int status, Guid postId, int total, IReadOnlyList<ListedComment> comments)
        {
            Status = status;
            PostId = postId;
            Total = total;
            Comments = comments;
        }

        /// <summary>Gets the HTTP status code.</summary>
        public int Status { get; }

        /// <summary>Gets the id of the post asked about.</summary>
        public Guid PostId { get; }

        /// <summary>Gets the total of approved comments reported.</summary>
        public int Total { get; }

        /// <summary>Gets the comments of the page, in the order returned.</summary>
        public IReadOnlyList<ListedComment> Comments { get; }

        /// <summary>Gets the authors of the page, in the order returned.</summary>
        public IReadOnlyList<string> Authors => Comments.Select(c => c.Author).ToList();
    }

    /// <summary>The kinds of post a comment call can address.</summary>
    public enum CommentTargetKind
    {
        /// <summary>An id no post has.</summary>
        Unknown,

        /// <summary>A post without a publish date.</summary>
        Draft,

        /// <summary>A post published in the future.</summary>
        FutureDated,

        /// <summary>A published post.</summary>
        Published
    }

    /// <summary>The post a comment call addresses.</summary>
    public sealed class CommentTargetSpec
    {
        private CommentTargetSpec(CommentTargetKind kind, string permission, int approvedComments)
        {
            Kind = kind;
            Permission = permission;
            ApprovedComments = approvedComments;
        }

        /// <summary>Gets the kind of post.</summary>
        public CommentTargetKind Kind { get; }

        /// <summary>Gets the public permission the post requires, or null for none.</summary>
        public string Permission { get; }

        /// <summary>Gets how many approved comments are stored on the post.</summary>
        public int ApprovedComments { get; }

        /// <summary>An id that belongs to no post.</summary>
        /// <returns>The spec.</returns>
        public static CommentTargetSpec UnknownPost() => new CommentTargetSpec(CommentTargetKind.Unknown, null, 0);

        /// <summary>A post that was never published.</summary>
        /// <returns>The spec.</returns>
        public static CommentTargetSpec DraftPost() => new CommentTargetSpec(CommentTargetKind.Draft, null, 0);

        /// <summary>A post dated in the future.</summary>
        /// <returns>The spec.</returns>
        public static CommentTargetSpec FutureDatedPost() => new CommentTargetSpec(CommentTargetKind.FutureDated, null, 0);

        /// <summary>A published post that requires a public permission no caller holds.</summary>
        /// <returns>The spec.</returns>
        public static CommentTargetSpec PostRestrictedToMembers() => new CommentTargetSpec(CommentTargetKind.Published, WebApiTestHost.MembersPermission, 0);

        /// <summary>A published post with comments open and one approved comment.</summary>
        /// <returns>The spec.</returns>
        public static CommentTargetSpec PublishedPostWithOneApprovedComment() => new CommentTargetSpec(CommentTargetKind.Published, null, 1);
    }

    /// <summary>What the comment endpoints answered for one target post.</summary>
    public sealed class PostCommentsAccessOutcome
    {
        /// <summary>Creates an outcome.</summary>
        /// <param name="listStatus">The status of the comment list call.</param>
        /// <param name="submitStatus">The status of the comment submit call.</param>
        /// <param name="storedComments">The number of comments stored on the target afterwards.</param>
        public PostCommentsAccessOutcome(int listStatus, int submitStatus, int storedComments)
        {
            ListStatus = listStatus;
            SubmitStatus = submitStatus;
            StoredComments = storedComments;
        }

        /// <summary>Gets the status of the comment list call.</summary>
        public int ListStatus { get; }

        /// <summary>Gets the status of the comment submit call.</summary>
        public int SubmitStatus { get; }

        /// <summary>Gets the number of comments stored on the target afterwards.</summary>
        public int StoredComments { get; }
    }

    /// <summary>The published post the existing post routes are called for.</summary>
    public sealed class PostRoutesSpec
    {
        private PostRoutesSpec(string postSlug)
        {
            PostSlug = postSlug;
        }

        /// <summary>Gets the slug of the seeded post.</summary>
        public string PostSlug { get; }

        /// <summary>A published post with the given slug.</summary>
        /// <param name="slug">The post slug.</param>
        /// <returns>The spec.</returns>
        public static PostRoutesSpec PublishedPost(string slug) => new PostRoutesSpec(slug);
    }

    /// <summary>The statuses the existing read routes of the post API answered.</summary>
    public sealed class PostApiRouteOutcome
    {
        /// <summary>Creates an outcome.</summary>
        /// <param name="statuses">The status each route answered, in call order.</param>
        public PostApiRouteOutcome(IReadOnlyList<KeyValuePair<string, int>> statuses)
        {
            Statuses = statuses;
        }

        /// <summary>Gets the status each route answered, in call order.</summary>
        public IReadOnlyList<KeyValuePair<string, int>> Statuses { get; }
    }

    /// <summary>A comment validation hook the post is submitted under.</summary>
    public enum ValidationHook
    {
        /// <summary>No hook is registered.</summary>
        None,

        /// <summary>A hook that records the comment it validates and accepts it.</summary>
        Recording,

        /// <summary>A hook that rejects every comment it validates.</summary>
        Rejecting
    }

    /// <summary>The post a comment is submitted to and the settings it is submitted under.</summary>
    public sealed class SubmitSpec
    {
        private SubmitSpec()
        {
        }

        /// <summary>Gets whether the post is published (otherwise a draft).</summary>
        public bool Published { get; private set; } = true;

        /// <summary>Gets whether comments are enabled on the post.</summary>
        public bool CommentsEnabled { get; private set; } = true;

        /// <summary>Gets the days after publishing that comments close, or null for never.</summary>
        public int? CloseCommentsAfterDays { get; private set; }

        /// <summary>Gets whether new comments are held for approval (the CommentsApprove setting, "approve by default", is off).</summary>
        public bool HoldForApproval { get; private set; }

        /// <summary>Gets how many approved comments the post already has.</summary>
        public int ApprovedComments { get; private set; }

        /// <summary>Gets the validation hook registered for the submit.</summary>
        public ValidationHook Hook { get; private set; }

        /// <summary>A published post with comments open and the CommentsApprove setting on (new comments are approved at once).</summary>
        /// <returns>The spec.</returns>
        public static SubmitSpec OpenPost() => new SubmitSpec();

        /// <summary>Holds new comments for approval (CommentsApprove off).</summary>
        /// <returns>The spec.</returns>
        public SubmitSpec HoldingNewComments() => Copy(s => s.HoldForApproval = true);

        /// <summary>Gives the post approved comments already.</summary>
        /// <param name="count">How many.</param>
        /// <returns>The spec.</returns>
        public SubmitSpec WithApprovedComments(int count) => Copy(s => s.ApprovedComments = count);

        /// <summary>Disables comments on the post.</summary>
        /// <returns>The spec.</returns>
        public SubmitSpec WithCommentsDisabled() => Copy(s => s.CommentsEnabled = false);

        /// <summary>Closes comments one day after the (long past) publish date.</summary>
        /// <returns>The spec.</returns>
        public SubmitSpec WithCommentsClosedAfterOneDay() => Copy(s => s.CloseCommentsAfterDays = 1);

        /// <summary>Makes the post a draft.</summary>
        /// <returns>The spec.</returns>
        public SubmitSpec AsDraft() => Copy(s => s.Published = false);

        /// <summary>Registers a comment validation hook.</summary>
        /// <param name="hook">The hook.</param>
        /// <returns>The spec.</returns>
        public SubmitSpec WithHook(ValidationHook hook) => Copy(s => s.Hook = hook);

        private SubmitSpec Copy(Action<SubmitSpec> change)
        {
            var copy = (SubmitSpec)MemberwiseClone();
            change(copy);
            return copy;
        }
    }

    /// <summary>The request a visitor sends to submit a comment.</summary>
    public sealed class CommentSubmission
    {
        private readonly Dictionary<string, object> _fields;

        private CommentSubmission(Dictionary<string, object> fields, string userAgent)
        {
            _fields = fields;
            UserAgent = userAgent;
        }

        /// <summary>Gets the User-Agent header the request carries, or null for none.</summary>
        public string UserAgent { get; }

        /// <summary>A valid submission: author, email, website and text.</summary>
        /// <returns>The submission.</returns>
        public static CommentSubmission Valid() => new CommentSubmission(
            new Dictionary<string, object>
            {
                ["author"] = "Eve",
                ["email"] = "eve@example.org",
                ["url"] = "https://eve.example.org",
                ["body"] = "Nice post"
            },
            null);

        /// <summary>The submission without a field.</summary>
        /// <param name="field">The JSON field name.</param>
        /// <returns>The submission.</returns>
        public CommentSubmission Without(string field)
        {
            var fields = new Dictionary<string, object>(_fields);
            fields.Remove(field);
            return new CommentSubmission(fields, UserAgent);
        }

        /// <summary>The submission with a field set (or added).</summary>
        /// <param name="field">The JSON field name.</param>
        /// <param name="value">The value.</param>
        /// <returns>The submission.</returns>
        public CommentSubmission With(string field, object value)
        {
            var fields = new Dictionary<string, object>(_fields) { [field] = value };
            return new CommentSubmission(fields, UserAgent);
        }

        /// <summary>The submission sent with a User-Agent header.</summary>
        /// <param name="userAgent">The header value.</param>
        /// <returns>The submission.</returns>
        public CommentSubmission SentFrom(string userAgent) => new CommentSubmission(_fields, userAgent);

        /// <summary>Gets the text of a field.</summary>
        /// <param name="field">The JSON field name.</param>
        /// <returns>The value, or null when the submission has none.</returns>
        public string Get(string field) => _fields.TryGetValue(field, out var value) ? value as string : null;

        /// <summary>Serializes the request body.</summary>
        /// <returns>The JSON.</returns>
        public string ToJson() => JsonSerializer.Serialize(_fields);
    }

    /// <summary>What a comment submit answered and what it changed.</summary>
    public sealed class SubmitOutcome
    {
        /// <summary>Creates an outcome.</summary>
        /// <param name="status">The HTTP status.</param>
        /// <param name="responseBody">The raw response body.</param>
        /// <param name="comment">The comment of a 201 answer, otherwise null.</param>
        /// <param name="postId">The post addressed.</param>
        /// <param name="stored">The comments stored on the post afterwards, approved or not.</param>
        /// <param name="commentCount">The comment count of the post afterwards.</param>
        /// <param name="listTotal">The total the comment list reports afterwards, or -1 when the list did not answer 200.</param>
        /// <param name="hookSeen">Whether the validation hook ran.</param>
        /// <param name="hookIpAddress">The IP address of the comment the hook validated.</param>
        /// <param name="hookUserAgent">The user agent of the comment the hook validated.</param>
        public SubmitOutcome(
            int status,
            string responseBody,
            ListedComment comment,
            Guid postId,
            IReadOnlyList<WebApiTestHost.StoredComment> stored,
            int commentCount,
            int listTotal,
            bool hookSeen,
            string hookIpAddress,
            string hookUserAgent)
        {
            Status = status;
            ResponseBody = responseBody;
            Comment = comment;
            PostId = postId;
            Stored = stored;
            CommentCount = commentCount;
            ListTotal = listTotal;
            HookSeen = hookSeen;
            HookIpAddress = hookIpAddress;
            HookUserAgent = hookUserAgent;
        }

        /// <summary>Gets the HTTP status.</summary>
        public int Status { get; }

        /// <summary>Gets the raw response body (empty when the answer has none).</summary>
        public string ResponseBody { get; }

        /// <summary>Gets the comment of a 201 answer, otherwise null.</summary>
        public ListedComment Comment { get; }

        /// <summary>Gets the post addressed.</summary>
        public Guid PostId { get; }

        /// <summary>Gets the comments stored on the post afterwards, approved or not.</summary>
        public IReadOnlyList<WebApiTestHost.StoredComment> Stored { get; }

        /// <summary>Gets the comment count of the post afterwards.</summary>
        public int CommentCount { get; }

        /// <summary>Gets the total the comment list reports afterwards, or -1 when the list did not answer 200.</summary>
        public int ListTotal { get; }

        /// <summary>Gets whether the validation hook ran.</summary>
        public bool HookSeen { get; }

        /// <summary>Gets the IP address of the comment the hook validated.</summary>
        public string HookIpAddress { get; }

        /// <summary>Gets the user agent of the comment the hook validated.</summary>
        public string HookUserAgent { get; }
    }

    /// <summary>What the manager's save of a comment did.</summary>
    public sealed class ManagerSaveOutcome
    {
        /// <summary>Creates an outcome.</summary>
        /// <param name="error">The error the save raised, or null.</param>
        /// <param name="stored">The comments stored on the post afterwards.</param>
        public ManagerSaveOutcome(string error, IReadOnlyList<WebApiTestHost.StoredComment> stored)
        {
            Error = error;
            Stored = stored;
        }

        /// <summary>Gets the error the save raised, or null when it saved.</summary>
        public string Error { get; }

        /// <summary>Gets the comments stored on the post afterwards.</summary>
        public IReadOnlyList<WebApiTestHost.StoredComment> Stored { get; }
    }
}
