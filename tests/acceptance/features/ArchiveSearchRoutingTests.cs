using Piranha.Acceptance.Drivers;
using Piranha.Acceptance.Dsl;
using Xunit;

namespace Piranha.Acceptance.Features
{
    /// <summary>
    /// Search URLs under a blog archive (AC-011 to AC-014), all in-process through the site-routing host:
    /// a request routing leaves unrouted is answered 404, a routed one echoes its route.
    /// </summary>
    public class ArchiveSearchRoutingTests
    {
        private const int NotFound = 404;
        private const int Ok = 200;
        private const string SearchText = "rust";
        private const string SearchQuery = "?q=" + SearchText;

        private readonly AcceptanceDsl _dsl = new AcceptanceDsl(new LibraryDriver());

        private static ArchiveSpec ArchiveWithPostHelloCategoryTravelAndTagHoliday() =>
            new ArchiveSpec(published: 2, category: "Travel", tag: "Holiday", postSlug: "hello");

        // AC-011
        // aura-scenario: Scenario: Search URLs route to the archive page with the search
        [Fact]
        public void ArchiveRequest_Search_RoutesAsTheArchiveWithTheSearchText()
        {
            var answer = _dsl.ArchiveRequestAnswer(ArchiveWithPostHelloCategoryTravelAndTagHoliday(), "search" + SearchQuery);

            Assert.True(answer.Status == Ok, "Expected /search" + SearchQuery + " to route but got " + answer.Status + ": " + answer.Body);
            Assert.True(answer.RoutedAsArchive, "/search was not routed as the archive: " + answer.Body);
            Assert.True(answer.IsSearchRoute, "/search lost the search flag: " + answer.Body);
            Assert.Equal(SearchText, answer.Query["q"]);
        }

        // AC-011
        // aura-scenario: Scenario: Search URLs route to the archive page with the search
        [Fact]
        public void ArchiveRequest_SearchPage2_RoutesWithThePageAndTheSearchText()
        {
            var answer = _dsl.ArchiveRequestAnswer(ArchiveWithPostHelloCategoryTravelAndTagHoliday(), "search/page/2" + SearchQuery);

            Assert.True(answer.Status == Ok, "Expected /search/page/2" + SearchQuery + " to route but got " + answer.Status + ": " + answer.Body);
            Assert.True(answer.RoutedAsArchive, "/search/page/2 was not routed as the archive: " + answer.Body);
            Assert.True(answer.IsSearchRoute, "/search/page/2 lost the search flag: " + answer.Body);
            Assert.Equal("2", answer.Query["page"]);
            Assert.Equal("2", answer.Query["pagenum"]);
            Assert.Equal(SearchText, answer.Query["q"]);
        }

        // AC-012
        // aura-scenario: Scenario: Search cannot be combined with category, tag, year or month
        [Theory]
        [InlineData("search/category/travel")]
        [InlineData("category/travel/search")]
        [InlineData("2024/search")]
        [InlineData("search/2024/3")]
        public void ArchiveRequest_SearchCombinedWithAFilter_Answers404(string relativePath)
        {
            var answer = _dsl.ArchiveRequestAnswer(ArchiveWithPostHelloCategoryTravelAndTagHoliday(), relativePath + SearchQuery);

            Assert.True(answer.Status == NotFound, "Expected 404 for /" + relativePath + SearchQuery + " but got " + answer.Status + ": " + answer.Body);
        }

        // AC-013
        // aura-scenario: Scenario: A post slugged search keeps its URL
        [Fact]
        public void ArchiveRequest_PostSluggedSearch_ShowsThePost()
        {
            var spec = new ArchiveSpec(published: 2, postSlug: "search");

            var answer = _dsl.ArchiveRequestAnswer(spec, "search");

            Assert.Equal(Ok, answer.Status);
            Assert.StartsWith("/post?id=", answer.Body);
            Assert.False(answer.IsSearchRoute, "The post was routed as a search: " + answer.Body);
        }

        // AC-014
        // aura-scenario: Scenario: Existing archive URLs are unchanged and unknown segments still answer 404
        [Theory]
        [InlineData("", "/archive?id=")]
        [InlineData("2024", "/archive?id=")]
        [InlineData("2024/3", "/archive?id=")]
        [InlineData("category/travel", "/archive?id=")]
        [InlineData("tag/holiday", "/archive?id=")]
        [InlineData("page/2", "/archive?id=")]
        [InlineData("hello", "/post?id=")]
        public void ArchiveRequest_ExistingForm_RoutesAsBefore(string relativePath, string expectedRoutePrefix)
        {
            var answer = _dsl.ArchiveRequestAnswer(ArchiveWithPostHelloCategoryTravelAndTagHoliday(), relativePath);

            Assert.Equal(Ok, answer.Status);
            Assert.StartsWith(expectedRoutePrefix, answer.Body);
            Assert.False(answer.IsSearchRoute, "/" + relativePath + " was routed as a search: " + answer.Body);
        }

        // AC-014
        // aura-scenario: Scenario: Existing archive URLs are unchanged and unknown segments still answer 404
        [Theory]
        [InlineData("", "/archive?id=")]
        [InlineData("category/travel", "/archive?id=")]
        [InlineData("tag/holiday", "/archive?id=")]
        [InlineData("2024", "/archive?id=")]
        [InlineData("page/2", "/archive?id=")]
        public void ArchiveRequest_ExistingFormWithAClientSuppliedSearchParameter_IsNotASearch(string relativePath, string expectedRoutePrefix)
        {
            var path = (relativePath.Length == 0 ? string.Empty : relativePath) + "?search=true&q=" + SearchText;

            var answer = _dsl.ArchiveRequestAnswer(ArchiveWithPostHelloCategoryTravelAndTagHoliday(), path);

            Assert.Equal(Ok, answer.Status);
            Assert.True(answer.RoutedAsArchive, "/" + relativePath + " was not routed as the archive: " + answer.Body);
            Assert.False(answer.IsSearchRoute, "/" + relativePath + " was routed as a search by a client parameter: " + answer.Body);
        }

        // AC-014
        // aura-scenario: Scenario: Existing archive URLs are unchanged and unknown segments still answer 404
        [Fact]
        public void ArchiveRequest_Rss_ReturnsTheFeed()
        {
            var answer = _dsl.ArchiveRequestAnswer(ArchiveWithPostHelloCategoryTravelAndTagHoliday(), "rss");

            Assert.Equal(Ok, answer.Status);
            Assert.True(answer.IsFeed, "The /rss address was not served as a feed: " + answer.Body);
        }

        // AC-014
        // aura-scenario: Scenario: Existing archive URLs are unchanged and unknown segments still answer 404
        [Theory]
        [InlineData("no-such-segment")]
        [InlineData("search/no-such-segment" + SearchQuery)]
        public void ArchiveRequest_UnknownSegment_StillAnswers404(string relativePath)
        {
            var answer = _dsl.ArchiveRequestAnswer(ArchiveWithPostHelloCategoryTravelAndTagHoliday(), relativePath);

            Assert.True(answer.Status == NotFound, "Expected 404 for /" + relativePath + " but got " + answer.Status + ": " + answer.Body);
        }
    }
}
