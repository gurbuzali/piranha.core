using System;
using System.Linq;
using Piranha.Acceptance.Drivers;
using Piranha.Acceptance.Dsl;
using Xunit;

namespace Piranha.Acceptance.Features
{
    /// <summary>
    /// Archive search form and result page of the running RazorWeb site (AC-006, AC-015, AC-016, AC-017).
    /// Prerequisite: the SUT razorweb is running on a fresh piranha.db seeded once through GET /seed
    /// (stop the SUT, delete the db, start it and seed). The search terms below are chosen against the
    /// seed in examples/RazorWeb/Controllers/SetupController.cs and hold on a fresh seed only.
    /// </summary>
    public class ArchiveSearchPagesTests
    {
        private const string ArchivePath = "/blog";

        /// <summary>The archive page size the result page uses.</summary>
        private const int PageSize = 5;

        /// <summary>
        /// A word in the excerpt of 6 seeded published posts (2 of the 3 original posts and all
        /// 4 related-posts demo posts): "Donec".
        /// </summary>
        private const string SingleTerm = "donec";

        /// <summary>First word of the two-word text: the tag "Euismod", on the same 6 seeded posts.</summary>
        private const string FirstWord = "euismod";

        /// <summary>Second word of the two-word text: the excerpt word "Donec" (6 posts, see above).</summary>
        private const string SecondWord = "donec";

        /// <summary>The posts the terms above match on the seed (6), so that a second result page of one card exists.</summary>
        private const int SeededMatches = PageSize + 1;

        private const string UnmatchedTerm = "zzzz";
        private const string ScriptText = "<script>alert(1)</script>";
        private const string QueryPrefix = "q=";
        private const string SpaceEncoded = "%20";

        private readonly AcceptanceDsl _dsl = new AcceptanceDsl(new LibraryDriver());

        // AC-006
        // aura-scenario: Scenario: A search text shorter than two characters shows no matches
        // aura-scenario: 15808b7b-4a20-418e-b93a-5c01b7dd7246
        [Theory]
        [InlineData("q=a")]
        [InlineData("q=%20a%20")]
        [InlineData("")]
        public void SearchPage_WithTextShorterThanTwoCharacters_ShowsNoMatchMessageAndNoCards(string rawQuery)
        {
            var outcome = _dsl.ArchiveSearchPage(ArchivePath, rawQuery);

            Assert.Equal(200, outcome.Status);
            Assert.True(outcome.NoMatchMessage, "The page shows no \"No posts matched\" message for query \"" + rawQuery + "\"");
            Assert.Equal(0, outcome.CardCount);
        }

        // AC-015
        // aura-scenario: Scenario: The archive page shows a search form
        // aura-scenario: e76f8927-cd8b-4e75-a658-802cda569c12
        [Fact]
        public void ArchivePage_ShowsSearchFormWithTextFieldAndSubmitButtonPostingToSearchUrl()
        {
            var outcome = _dsl.ArchiveSearchPage(ArchivePath, string.Empty);

            Assert.True(outcome.Form.Present, "The page has no search form");
            Assert.True(outcome.Form.IsGet, "The search form does not submit with GET");
            Assert.True(outcome.Form.HasTextField, "The search form has no text field named q");
            Assert.True(outcome.Form.HasSubmit, "The search form has no submit button");
            Assert.Equal(ArchivePath + "/search", outcome.Form.Action);
        }

        // AC-016
        // aura-scenario: Scenario: The result page shows the text, the count, the post cards and a pager that keeps the text
        // aura-scenario: 14b84888-a8e7-458a-91b9-57360f23f035
        [Fact]
        public void SearchPage_WithMoreMatchesThanOnePage_ShowsTextCountFirstPageCardsAndPagerKeepingText()
        {
            var outcome = _dsl.ArchiveSearchPage(ArchivePath, QueryPrefix + SingleTerm);

            Assert.Equal(200, outcome.Status);
            Assert.Contains(SingleTerm, outcome.HeadingText);
            Assert.True(outcome.ShownCount.HasValue, "The result heading shows no number of matches");
            Assert.Equal(SeededMatches, outcome.ShownCount);
            Assert.Equal(PageSize, outcome.CardCount);
            Assert.False(outcome.NoMatchMessage, "The page says nothing matched");
            Assert.Contains(outcome.PagerHrefs, h => h.Contains("/page/2"));
            Assert.All(outcome.PagerHrefs, h => Assert.Contains(QueryPrefix + SingleTerm, h));
        }

        // AC-016
        // aura-scenario: Scenario: The result page shows the text, the count, the post cards and a pager that keeps the text
        // aura-scenario: 14b84888-a8e7-458a-91b9-57360f23f035
        [Fact]
        public void SearchPage_WithTwoWordText_KeepsTextUrlEncodedInPagerLinks()
        {
            var text = FirstWord + SpaceEncoded + SecondWord;
            var outcome = _dsl.ArchiveSearchPage(ArchivePath, QueryPrefix + text);

            Assert.Equal(SeededMatches, outcome.ShownCount);
            Assert.NotEmpty(outcome.PagerHrefs);
            Assert.All(outcome.PagerHrefs, h => Assert.EndsWith("?" + QueryPrefix + text, h));
        }

        // AC-016
        // aura-scenario: Scenario: The result page shows the text, the count, the post cards and a pager that keeps the text
        // aura-scenario: 5f8f55fa-9ba7-4f67-8bea-969e29b7a30b
        [Fact]
        public void SearchPage_WithTextNoPostContains_SaysNothingMatchedAndShowsNoCards()
        {
            var outcome = _dsl.ArchiveSearchPage(ArchivePath, QueryPrefix + UnmatchedTerm);

            Assert.Equal(200, outcome.Status);
            Assert.True(outcome.NoMatchMessage, "The page does not say that nothing matched");
            Assert.Equal(0, outcome.CardCount);
        }

        // AC-017
        // aura-scenario: Scenario: The searched text is HTML-encoded
        // aura-scenario: 53a89e0e-7c12-4cc9-a5dc-a3cd1b041d08
        [Fact]
        public void SearchPage_WithScriptText_ShowsItEncodedInHeadingAndFormFieldNeverRaw()
        {
            var outcome = _dsl.ArchiveSearchPage(ArchivePath, QueryPrefix + Uri.EscapeDataString(ScriptText));

            Assert.Equal(200, outcome.Status);
            Assert.Contains("&lt;script&gt;", outcome.HeadingHtml);
            Assert.Contains("&lt;script&gt;", outcome.Form.FieldValue);
            Assert.DoesNotContain(ScriptText, outcome.Body);
        }

        // AC-017
        // aura-scenario: Scenario: The searched text is HTML-encoded
        // aura-scenario: 53a89e0e-7c12-4cc9-a5dc-a3cd1b041d08
        [Fact]
        public void SearchPage_WithTextThatMatchesMoreThanOnePage_KeepsItUrlEncodedInPagerLinksNeverRaw()
        {
            // "." is in the excerpt of the same 6 seeded posts as the first word; no seeded post can match
            // "<" or a quote, so the pager is rendered with a space and a punctuation mark instead.
            var outcome = _dsl.ArchiveSearchPage(ArchivePath, QueryPrefix + SingleTerm + SpaceEncoded + ".");

            Assert.Equal(SeededMatches, outcome.ShownCount);
            Assert.NotEmpty(outcome.PagerHrefs);
            Assert.All(outcome.PagerHrefs, h =>
            {
                Assert.EndsWith("?" + QueryPrefix + SingleTerm + SpaceEncoded + ".", h);
                Assert.DoesNotContain("<", h);
                Assert.DoesNotContain("\"", h);
                Assert.DoesNotContain(" ", h);
            });
        }

        // AC-011
        // aura-scenario: Scenario: Search URLs route to the archive page with the search
        [Fact]
        public void SearchPage2_WithMoreMatchesThanOnePage_ShowsTheSecondPageOfMatches()
        {
            var first = _dsl.ArchiveSearchPage(ArchivePath, QueryPrefix + SingleTerm);
            var second = _dsl.ArchiveSearchPage(ArchivePath, QueryPrefix + SingleTerm, 2);

            Assert.Equal(200, second.Status);
            Assert.Equal(SeededMatches, second.ShownCount);
            Assert.Equal(SeededMatches - PageSize, second.CardCount);
            Assert.Empty(second.CardTitles.Intersect(first.CardTitles));
            Assert.Equal(SeededMatches, first.CardTitles.Count + second.CardTitles.Count);
        }
    }
}
