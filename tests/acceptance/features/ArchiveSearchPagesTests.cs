using Piranha.Acceptance.Drivers;
using Piranha.Acceptance.Dsl;
using Xunit;

namespace Piranha.Acceptance.Features
{
    /// <summary>
    /// The search view of the blog archive on the running RazorWeb site (AC-006, AC-015 to AC-017).
    /// Prerequisite: the SUT razorweb is running on a fresh piranha.db seeded through GET /seed
    /// (delete the db with the SUT stopped, then start it and seed). The seed alone has three posts, so
    /// the search terms below match at least six published posts only once task bd-1sz adds its demo posts
    /// (plan AD-13); until then the multi-page rows stay red. The result view carries the hooks
    /// <c>search-heading</c>, <c>search-count</c> and <c>search-none</c>.
    /// </summary>
    public class ArchiveSearchPagesTests
    {
        private const string ArchivePath = "/blog";
        private const string MatchingText = "rust";
        private const string MatchingTwoTermText = "rust language";
        private const string EncodedTwoTermQuery = "rust%20language";
        private const string UnmatchedText = "zzzz";
        private const string ScriptText = "<script>alert(1)</script>";
        private const string EncodedScriptTag = "&lt;script&gt;";
        private const string RawScriptTag = "<script>alert(1)";
        private const int ExpectedOk = 200;
        private const int PageSize = 5;
        private const int FirstPageOfMany = 1;

        private readonly AcceptanceDsl _dsl = new AcceptanceDsl(new LibraryDriver());

        private static string Query(string text) => "q=" + System.Uri.EscapeDataString(text);

        // AC-006
        // aura-scenario: Scenario: A search text shorter than two characters shows no matches
        // aura-scenario: 15808b7b-4a20-418e-b93a-5c01b7dd7246
        [Theory]
        [InlineData("q=a")]
        [InlineData("q=%20a%20")]
        [InlineData("")]
        public void SearchPage_TextShorterThanTwoCharacters_ShowsNoMatchesAndNoCards(string rawQuery)
        {
            var page = _dsl.ArchiveSearchPage(ArchivePath, rawQuery);

            Assert.Equal(ExpectedOk, page.Status);
            Assert.True(page.NoMatchShown, "The search page shows no no-match message for \"" + rawQuery + "\"");
            Assert.Equal(0, page.CardCount);
        }

        // AC-015
        // aura-scenario: Scenario: The archive page shows a search form
        // aura-scenario: e76f8927-cd8b-4e75-a658-802cda569c12
        [Fact]
        public void ArchivePage_Loaded_ShowsASearchFormThatOpensTheSearchAddress()
        {
            var page = _dsl.ArchiveSearchPage(ArchivePath, Query(MatchingText));

            Assert.Equal(ExpectedOk, page.Status);
            Assert.True(page.FormPresent, "The archive page has no search form with a text field named q and a submit button");
            Assert.Equal(ArchivePath + "/search", page.FormAction);
            Assert.Equal("get", page.FormMethod.ToLowerInvariant());
            Assert.Equal(MatchingText, page.FieldValue);
        }

        // AC-016
        // aura-scenario: Scenario: The result page shows the text, the count, the post cards and a pager that keeps the text
        // aura-scenario: 14b84888-a8e7-458a-91b9-57360f23f035
        [Fact]
        public void SearchPage_TextMatchingManyPosts_ShowsTextCountCardsAndAPagerThatKeepsTheText()
        {
            var page = _dsl.ArchiveSearchPage(ArchivePath, Query(MatchingText));

            Assert.Equal(ExpectedOk, page.Status);
            Assert.Contains(MatchingText, page.HeadingHtml);
            Assert.True(int.TryParse(page.CountText.Split(' ')[0], out var total) && total > PageSize,
                "The search page does not show a match count above one page: \"" + page.CountText + "\"");
            Assert.Equal(PageSize, page.CardCount);
            Assert.False(page.NoMatchShown, "The search page shows the no-match message although posts match");
            Assert.NotEmpty(page.PagerLinks);
            Assert.All(page.PagerLinks, link => Assert.Contains("q=" + MatchingText, link));
            Assert.Contains(page.PagerLinks, link => link.Contains("/search/page/2"));
        }

        // AC-016
        // aura-scenario: Scenario: The result page shows the text, the count, the post cards and a pager that keeps the text
        // aura-scenario: 14b84888-a8e7-458a-91b9-57360f23f035
        [Fact]
        public void SearchPage_TwoTermTextMatchingManyPosts_KeepsBothTermsUrlEncodedInThePagerLinks()
        {
            var page = _dsl.ArchiveSearchPage(ArchivePath, Query(MatchingTwoTermText));

            Assert.Equal(ExpectedOk, page.Status);
            Assert.NotEmpty(page.PagerLinks);
            Assert.All(page.PagerLinks, link => Assert.Contains("q=" + EncodedTwoTermQuery, link));
        }

        // AC-016
        // aura-scenario: 5f8f55fa-9ba7-4f67-8bea-969e29b7a30b
        [Fact]
        public void SearchPage_TextMatchingNoPost_SaysNothingMatchedAndShowsNoCards()
        {
            var page = _dsl.ArchiveSearchPage(ArchivePath, Query(UnmatchedText));

            Assert.Equal(ExpectedOk, page.Status);
            Assert.True(page.NoMatchShown, "The search page does not say that nothing matched");
            Assert.Equal(0, page.CardCount);
            Assert.Empty(page.PagerLinks);
        }

        // AC-016
        // aura-scenario: 14b84888-a8e7-458a-91b9-57360f23f035
        [Fact]
        public void SearchPage_SecondPageOfMatches_KeepsTheTextAndShowsTheRemainingCards()
        {
            var first = _dsl.ArchiveSearchPage(ArchivePath, Query(MatchingText), FirstPageOfMany);
            var second = _dsl.ArchiveSearchPage(ArchivePath, Query(MatchingText), FirstPageOfMany + 1);

            Assert.Equal(ExpectedOk, second.Status);
            Assert.Contains(MatchingText, second.HeadingHtml);
            Assert.InRange(second.CardCount, 1, PageSize);
            Assert.Equal(first.CountText, second.CountText);
        }

        // AC-017
        // aura-scenario: Scenario: The searched text is HTML-encoded
        // aura-scenario: 53a89e0e-7c12-4cc9-a5dc-a3cd1b041d08
        [Fact]
        public void SearchPage_TextWithMarkup_ShowsItEncodedInTheHeadingAndTheFormField()
        {
            var page = _dsl.ArchiveSearchPage(ArchivePath, Query(ScriptText));

            Assert.Equal(ExpectedOk, page.Status);
            Assert.Contains(EncodedScriptTag, page.HeadingHtml);
            Assert.Contains(EncodedScriptTag, page.FieldValue);
            Assert.DoesNotContain(RawScriptTag, page.Html);
            Assert.All(page.PagerLinks, link => Assert.DoesNotContain("<", link));
        }
    }
}
