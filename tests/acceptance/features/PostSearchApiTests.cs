using System;
using System.Collections.Generic;
using System.Linq;
using Piranha.Acceptance.Dsl;
using Piranha.Acceptance.Drivers;
using Xunit;

namespace Piranha.Acceptance.Features
{
    /// <summary>
    /// Searching the posts of an archive through the Web API (AC-001 to AC-005, AC-007 to AC-010, AC-018):
    /// GET api/post/search/{archiveId}?q=&lt;text&gt;&amp;index=0&amp;pageSize=10. AC-002 is proven on SQLite only.
    /// </summary>
    public class PostSearchApiTests
    {
        private const string News = "News";
        private const string SearchPath = "/api/post/search/{archiveId}";

        private readonly AcceptanceDsl _dsl = new AcceptanceDsl(new LibraryDriver());

        private static readonly DateTime Past = new DateTime(2001, 1, 1);

        private static IEnumerable<RelatedPostSeed> NumberedRustPosts(int count) =>
            Enumerable.Range(1, count).Select(i => RelatedPostSeed.Published("Rust post " + i.ToString("D2"), Past.AddDays(i), News));

        // AC-001
        // aura-scenario: Scenario: A post matches when every term occurs in its title, excerpt, category title or a tag title
        // aura-scenario: ce6128e4-317a-4003-809d-6c9011fea654
        [Fact]
        public void Search_TermsSpreadOverTitleExcerptCategoryAndTag_FindsOnlyPostsHoldingEveryTerm()
        {
            var archive = new SearchSpec(
                RelatedPostSeed.Published("Learning rust", Past.AddDays(1), News).WithExcerpt("All about async code"),
                RelatedPostSeed.Published("Second post", Past.AddDays(2), "Rust", "async"),
                RelatedPostSeed.Published("Only rust here", Past.AddDays(3), News));

            var outcome = _dsl.SearchArchivePosts(archive, "rust async");

            Assert.Equal(200, outcome.Status);
            Assert.Equal(2, outcome.Total);
            Assert.Equal(new[] { "Second post", "Learning rust" }, outcome.Titles);
        }

        // AC-002
        // aura-scenario: Scenario: Matching ignores case
        // aura-scenario: f99c98f0-6ae9-45ce-b60c-95bb4564e8a8
        [Fact]
        public void Search_TextInOtherCaseThanTheTitle_FindsThePost()
        {
            var archive = new SearchSpec(RelatedPostSeed.Published("Hello World", Past, News));

            var outcome = _dsl.SearchArchivePosts(archive, "hello WORLD");

            Assert.Equal(200, outcome.Status);
            Assert.Equal(new[] { "Hello World" }, outcome.Titles);
        }

        // AC-003
        // aura-scenario: Scenario: Percent, underscore and bracket in the text match themselves
        // aura-scenario: 58cd5ccc-31f9-4fa5-a0dd-cbb56f523030
        [Fact]
        public void Search_PercentSign_MatchesOnlyAPostHoldingThePercentSign()
        {
            var archive = new SearchSpec(
                RelatedPostSeed.Published("Sales up 100% this year", Past.AddDays(1), News),
                RelatedPostSeed.Published("Sales up 1000 this year", Past.AddDays(2), News));

            var outcome = _dsl.SearchArchivePosts(archive, "100%");

            Assert.Equal(200, outcome.Status);
            Assert.Equal(new[] { "Sales up 100% this year" }, outcome.Titles);
        }

        // AC-003
        // aura-scenario: f7428ef5-96b0-4f5f-adad-84533899823f
        [Fact]
        public void Search_Underscore_MatchesOnlyAPostHoldingTheUnderscore()
        {
            var archive = new SearchSpec(
                RelatedPostSeed.Published("snake_case rules", Past.AddDays(1), News),
                RelatedPostSeed.Published("snakeXcase rules", Past.AddDays(2), News));

            var outcome = _dsl.SearchArchivePosts(archive, "snake_case");

            Assert.Equal(200, outcome.Status);
            Assert.Equal(new[] { "snake_case rules" }, outcome.Titles);
        }

        // AC-003
        // aura-scenario: 12c43555-71c8-48b3-91da-86718f782a47
        [Fact]
        public void Search_OpeningBracket_MatchesOnlyAPostHoldingTheBracketedText()
        {
            var archive = new SearchSpec(
                RelatedPostSeed.Published("Arrays [0] explained", Past.AddDays(1), News).WithSlug("arrays-bracket-zero-explained"),
                RelatedPostSeed.Published("Arrays 0 explained", Past.AddDays(2), News).WithSlug("arrays-zero-explained"));

            var outcome = _dsl.SearchArchivePosts(archive, "[0]");

            Assert.Equal(200, outcome.Status);
            Assert.Equal(new[] { "Arrays [0] explained" }, outcome.Titles);
        }

        // AC-004
        // aura-scenario: Scenario: Only published posts of the searched archive are returned
        // aura-scenario: aa86529f-a1a6-4b4b-bcf7-a8aab8a6ade4
        [Fact]
        public void Search_ArchiveWithDraftFutureDatedAndForeignPosts_ReturnsOnlyItsPublishedPost()
        {
            var archive = new SearchSpec(
                RelatedPostSeed.Published("Rust published", Past, News),
                RelatedPostSeed.Draft("Rust draft", News),
                RelatedPostSeed.FutureDated("Rust future", News),
                RelatedPostSeed.Published("Rust in another archive", Past.AddDays(1), News).InArchive(2));

            var outcome = _dsl.SearchArchivePosts(archive, "rust");

            Assert.Equal(200, outcome.Status);
            Assert.Equal(1, outcome.Total);
            Assert.Equal(new[] { "Rust published" }, outcome.Titles);
        }

        // AC-005
        // aura-scenario: Scenario: Results are ordered newest first
        // aura-scenario: 267e5c7d-69bf-49d4-9267-9651703f6215
        [Fact]
        public void Search_PostsPublishedOnDifferentDates_ComeBackNewestFirst()
        {
            var archive = new SearchSpec(
                RelatedPostSeed.Published("Rust middle", Past.AddDays(2), News),
                RelatedPostSeed.Published("Rust oldest", Past.AddDays(1), News),
                RelatedPostSeed.Published("Rust newest", Past.AddDays(3), News));

            var outcome = _dsl.SearchArchivePosts(archive, "rust");

            Assert.Equal(200, outcome.Status);
            Assert.Equal(new[] { "Rust newest", "Rust middle", "Rust oldest" }, outcome.Titles);
        }

        // AC-007
        // aura-scenario: Scenario: The result is paged and the total counts all matches
        // aura-scenario: cf86220f-b0f9-4200-8462-cd2a077e1679
        [Fact]
        public void Search_LastPageOfTwentyFiveMatches_ReturnsFivePostsAndTheFullTotal()
        {
            var archive = new SearchSpec(NumberedRustPosts(25).ToArray());

            var outcome = _dsl.SearchArchivePosts(archive, "rust", index: 2, pageSize: 10);

            Assert.Equal(200, outcome.Status);
            Assert.Equal(25, outcome.Total);
            Assert.Equal(
                new[] { "Rust post 05", "Rust post 04", "Rust post 03", "Rust post 02", "Rust post 01" },
                outcome.Titles);
        }

        // AC-007
        // aura-scenario: d8b83682-dd9a-42aa-aed9-231da63c9820
        [Fact]
        public void Search_PageIndexPastTheLastPage_ReturnsNoPostsAndTheFullTotal()
        {
            var archive = new SearchSpec(NumberedRustPosts(25).ToArray());

            var outcome = _dsl.SearchArchivePosts(archive, "rust", index: 3, pageSize: 10);

            Assert.Equal(200, outcome.Status);
            Assert.Equal(25, outcome.Total);
            Assert.Empty(outcome.Titles);
        }

        // AC-008
        // aura-scenario: Scenario: The search endpoint returns the total and post info of the page
        // aura-scenario: a7af6637-534f-4a78-8c2b-c6cfd286fd3d
        [Fact]
        public void Search_TwelveMatchesWithContentBlocks_ReturnsTotalTwelveAndTenPostsWithoutBlocks()
        {
            var archive = new SearchSpec(NumberedRustPosts(12).ToArray()).WithContentBlocks();

            var outcome = _dsl.SearchArchivePosts(archive, "rust", index: 0, pageSize: 10);

            Assert.Equal(200, outcome.Status);
            Assert.Equal(12, outcome.Total);
            Assert.Equal(10, outcome.Titles.Count);
            Assert.False(outcome.AnyPostHasBlocks);
        }

        // AC-009
        // aura-scenario: Scenario: The search endpoint answers 400 and 404 for invalid requests
        // aura-scenario: 75914712-b4bd-4ac4-858f-4299272a8b70
        [Theory]
        [InlineData(SearchPath)]
        [InlineData(SearchPath + "?q=a")]
        public void Search_MissingOrTooShortText_RespondsBadRequest(string pathAndQuery)
        {
            var archive = new SearchSpec(RelatedPostSeed.Published("Rust post", Past, News));

            Assert.Equal(200, _dsl.SearchStatusForRequest(archive, SearchPath + "?q=rust"));
            Assert.Equal(400, _dsl.SearchStatusForRequest(archive, pathAndQuery));
        }

        // AC-009
        // aura-scenario: eb01b9bb-3f04-4a71-833f-87a43c07bff0
        [Theory]
        [InlineData(-1, 10)]
        [InlineData(0, 0)]
        public void Search_InvalidPaging_RespondsBadRequest(int index, int pageSize)
        {
            var archive = new SearchSpec(RelatedPostSeed.Published("Rust post", Past, News));

            Assert.Equal(200, _dsl.SearchStatusForRequest(archive, SearchPath + "?q=rust"));
            Assert.Equal(400, _dsl.SearchStatusForRequest(archive, SearchPath + "?q=rust&index=" + index + "&pageSize=" + pageSize));
        }

        // AC-009
        // aura-scenario: 1c5efee9-8065-4711-979c-bcad3e3bf7cc
        [Theory]
        [InlineData("/api/post/search/00000000-0000-0000-0000-00000000abcd?q=rust")]
        [InlineData("/api/post/search/{postId}?q=rust")]
        public void Search_IdOfNoArchive_RespondsNotFound(string pathAndQuery)
        {
            var archive = new SearchSpec(RelatedPostSeed.Published("Rust post", Past, News));

            Assert.Equal(200, _dsl.SearchStatusForRequest(archive, SearchPath + "?q=rust"));
            Assert.Equal(404, _dsl.SearchStatusForRequest(archive, pathAndQuery));
        }

        // AC-010
        // aura-scenario: Scenario: The search endpoint follows the access rules of the post list endpoint
        // aura-scenario: 9e52408f-944e-4704-9716-4a6872c23246
        [Fact]
        public void Search_AnonymousAccessDisabledAndCallerLacksPermission_IsRefusedLikeTheList()
        {
            var (search, list) = _dsl.SearchStatusForCaller(anonymousAllowed: false, callerHasPermission: false);

            Assert.Equal(401, list);
            Assert.Equal(list, search);
        }

        // AC-010
        // aura-scenario: 9e52408f-944e-4704-9716-4a6872c23246
        [Fact]
        public void Search_AnonymousAccessDisabledAndCallerHasPermission_ReturnsTheResult()
        {
            var (search, list) = _dsl.SearchStatusForCaller(anonymousAllowed: false, callerHasPermission: true);

            Assert.Equal(200, list);
            Assert.Equal(200, search);
        }

        // AC-018
        // aura-scenario: Scenario: A post the visitor cannot see does not appear in search results
        // aura-scenario: baa9c8a6-1094-43bf-b5c4-e91a1feef5a9
        [Fact]
        public void Search_PostRequiringAPermissionTheCallerLacks_IsNeitherListedNorCounted()
        {
            var archive = new SearchSpec(
                RelatedPostSeed.Published("Rust for everyone", Past.AddDays(1), News),
                RelatedPostSeed.Published("Rust for members", Past.AddDays(2), News).WithPermission(WebApiTestHost.MembersPermission));

            var outcome = _dsl.SearchArchivePosts(archive, "rust");

            Assert.Equal(200, outcome.Status);
            Assert.Equal(1, outcome.Total);
            Assert.Equal(new[] { "Rust for everyone" }, outcome.Titles);
        }
    }
}
