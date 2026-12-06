using Piranha.Acceptance.Drivers;
using Piranha.Acceptance.Dsl;
using Xunit;

namespace Piranha.Acceptance.Features
{
    /// <summary>
    /// The search URLs of a blog archive (AC-011 to AC-014), all in-process through the site-routing host:
    /// a request routing leaves unrouted is answered 404, a routed one echoes its route.
    /// </summary>
    public class ArchiveSearchRoutingTests
    {
        private const int ExpectedNotFound = 404;
        private const int ExpectedOk = 200;
        private const string SearchedText = "rust";
        private const string SearchSlug = "search";

        private readonly AcceptanceDsl _dsl = new AcceptanceDsl(new LibraryDriver());

        private static ArchiveSpec ArchiveWithPostHelloCategoryTravelAndTagHoliday() =>
            new ArchiveSpec(published: 2, category: "Travel", tag: "Holiday", postSlug: "hello");

        // AC-011
        // aura-scenario: Scenario: Search URLs route to the archive page with the search
        // aura-scenario: 874b5bb7-d935-4e85-8704-e20d3feb2585
        [Fact]
        public void ArchiveRequest_SearchWithText_RoutesToTheArchiveAsASearchKeepingTheText()
        {
            var answer = _dsl.ArchiveRequestAnswer(ArchiveWithPostHelloCategoryTravelAndTagHoliday(), "search?q=" + SearchedText);

            Assert.True(answer.Status == ExpectedOk, "Expected 200 but got " + answer.Status + ": " + answer.Body);
            Assert.True(answer.RoutedAsArchive, "/search?q=" + SearchedText + " was not routed as the archive: " + answer.Body);
            Assert.Equal("true", answer.Query["search"]);
            Assert.Equal(SearchedText, answer.Query["q"]);
        }

        // AC-011
        // aura-scenario: 8f1d4b95-85d1-4cbd-b30e-b1991f127bf7
        [Fact]
        public void ArchiveRequest_SearchPageTwo_RoutesToTheSecondPageOfTheSearch()
        {
            var answer = _dsl.ArchiveRequestAnswer(ArchiveWithPostHelloCategoryTravelAndTagHoliday(), "search/page/2?q=" + SearchedText);

            Assert.True(answer.Status == ExpectedOk, "Expected 200 but got " + answer.Status + ": " + answer.Body);
            Assert.True(answer.RoutedAsArchive, "/search/page/2 was not routed as the archive: " + answer.Body);
            Assert.Equal("true", answer.Query["search"]);
            Assert.Equal("2", answer.Query["page"]);
            Assert.Equal("2", answer.Query["pagenum"]);
            Assert.Equal(SearchedText, answer.Query["q"]);
        }

        // AC-012
        // aura-scenario: Scenario: Search cannot be combined with category, tag, year or month
        // aura-scenario: 38ac689f-9bc9-45a8-8c58-1d5c594bc8b0
        [Theory]
        [InlineData("search/category/travel?q=rust")]
        [InlineData("category/travel/search?q=rust")]
        [InlineData("tag/holiday/search?q=rust")]
        [InlineData("2024/search?q=rust")]
        [InlineData("search/2024/5?q=rust")]
        public void ArchiveRequest_SearchCombinedWithAnotherFilter_Answers404(string relativePath)
        {
            var answer = _dsl.ArchiveRequestAnswer(ArchiveWithPostHelloCategoryTravelAndTagHoliday(), relativePath);

            Assert.True(answer.Status == ExpectedNotFound, "Expected 404 for /" + relativePath + " but got " + answer.Status + ": " + answer.Body);
        }

        // AC-013
        // aura-scenario: Scenario: A post slugged search keeps its URL
        // aura-scenario: 8ec88123-5a66-41ad-93ae-2c43b270b9af
        [Fact]
        public void ArchiveRequest_PostSluggedSearch_ShowsThePostNotTheSearch()
        {
            var archive = new ArchiveSpec(published: 2, postSlug: SearchSlug);

            var answer = _dsl.ArchiveRequestAnswer(archive, SearchSlug);

            Assert.Equal(ExpectedOk, answer.Status);
            Assert.StartsWith("/post?id=", answer.Body);
            Assert.False(answer.Query.ContainsKey("search"), "The post was routed as a search: " + answer.Body);
        }

        // AC-014
        // aura-scenario: Scenario: Existing archive URLs are unchanged and unknown segments still answer 404
        // aura-scenario: fe876a63-7d07-454b-a844-21f4ceaf4fb6
        [Theory]
        [InlineData("", "")]
        [InlineData("2024", "year")]
        [InlineData("2024/3", "year,month")]
        [InlineData("category/travel", "category")]
        [InlineData("tag/holiday", "tag")]
        [InlineData("page/2", "page,pagenum")]
        public void ArchiveRequest_ExistingArchiveForm_StillRoutesAsTheArchiveWithoutASearch(string relativePath, string expectedParameters)
        {
            var answer = _dsl.ArchiveRequestAnswer(ArchiveWithPostHelloCategoryTravelAndTagHoliday(), relativePath);

            Assert.Equal(ExpectedOk, answer.Status);
            Assert.True(answer.RoutedAsArchive, "/" + relativePath + " was not routed as the archive: " + answer.Body);
            Assert.False(answer.Query.ContainsKey("search"), "/" + relativePath + " was routed as a search: " + answer.Body);
            foreach (var parameter in expectedParameters.Split(',', System.StringSplitOptions.RemoveEmptyEntries))
            {
                Assert.True(answer.Query.ContainsKey(parameter), "/" + relativePath + " lost the " + parameter + " filter: " + answer.Body);
            }
        }

        // AC-014
        // aura-scenario: 91482094-7bdd-4510-b074-c6c76528c210
        [Fact]
        public void ArchiveRequest_PostSlugAndRss_StillRouteAsThePostAndTheFeed()
        {
            var post = _dsl.ArchiveRequestAnswer(ArchiveWithPostHelloCategoryTravelAndTagHoliday(), "hello");
            var feed = _dsl.ArchiveRequestAnswer(ArchiveWithPostHelloCategoryTravelAndTagHoliday(), "rss");

            Assert.Equal(ExpectedOk, post.Status);
            Assert.StartsWith("/post?id=", post.Body);
            Assert.Equal(ExpectedOk, feed.Status);
            Assert.True(feed.IsFeed, "The /rss address was not served as a feed: " + feed.Body);
        }

        // AC-014
        // aura-scenario: 91482094-7bdd-4510-b074-c6c76528c210
        [Theory]
        [InlineData("no-such-segment")]
        [InlineData("search/no-such-segment?q=rust")]
        public void ArchiveRequest_UnknownSegment_StillAnswers404(string relativePath)
        {
            var answer = _dsl.ArchiveRequestAnswer(ArchiveWithPostHelloCategoryTravelAndTagHoliday(), relativePath);

            Assert.True(answer.Status == ExpectedNotFound, "Expected 404 for /" + relativePath + " but got " + answer.Status + ": " + answer.Body);
        }
    }
}
