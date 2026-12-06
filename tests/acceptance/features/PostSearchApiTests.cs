using System;
using System.Linq;
using Piranha.Acceptance.Dsl;
using Piranha.Acceptance.Drivers;
using Xunit;

namespace Piranha.Acceptance.Features
{
    /// <summary>
    /// Searching the posts of an archive through the Web API (AC-001 to AC-005, AC-007 to AC-010 and AC-018):
    /// GET api/post/search/{archiveId}?q=&lt;text&gt;&amp;index=0&amp;pageSize=10.
    /// </summary>
    public class PostSearchApiTests
    {
        private const int ExpectedBadRequest = 400;
        private const int ExpectedNotFound = 404;
        private const int ExpectedOk = 200;
        private const int ExpectedUnauthorized = 401;
        private const int DefaultPageSize = 10;
        private const int PagedPostCount = 25;
        private const int LastPageIndex = 2;
        private const int LastPageCount = 5;
        private const int EndpointPostCount = 12;

        private readonly AcceptanceDsl _dsl = new AcceptanceDsl(new LibraryDriver());

        private static readonly DateTime Past = new DateTime(2001, 1, 1);

        // AC-001
        // aura-scenario: Scenario: A post matches when every term occurs in its title, excerpt, category title or a tag title
        // aura-scenario: ce6128e4-317a-4003-809d-6c9011fea654
        [Fact]
        public void Search_TermsSpreadOverTitleExcerptCategoryAndTag_MatchesOnlyPostsHavingEveryTerm()
        {
            var archive = new PostSearchSpec(
                RelatedPostSeed.Published("Rust in the title", Past, "Category X").WithExcerpt("About async code"),
                RelatedPostSeed.Published("Category and tag", Past.AddDays(1), "Rust corner", "Async runtime"),
                RelatedPostSeed.Published("Only one term", Past.AddDays(2), "Category X").WithExcerpt("Rust alone"));

            var outcome = _dsl.SearchArchivePosts(archive, "rust async");

            Assert.Equal(ExpectedOk, outcome.Status);
            Assert.Equal(new[] { "Category and tag", "Rust in the title" }, outcome.Titles);
            Assert.Equal(2, outcome.Total);
        }

        // AC-002
        // aura-scenario: Scenario: Matching ignores case
        // aura-scenario: f99c98f0-6ae9-45ce-b60c-95bb4564e8a8
        [Fact]
        public void Search_TextInOtherCase_FindsThePost()
        {
            var archive = new PostSearchSpec(RelatedPostSeed.Published("Hello World", Past, "Category X"));

            var outcome = _dsl.SearchArchivePosts(archive, "hello WORLD");

            Assert.Equal(ExpectedOk, outcome.Status);
            Assert.Equal(new[] { "Hello World" }, outcome.Titles);
        }

        // AC-003
        // aura-scenario: Scenario: Percent, underscore and bracket in the text match themselves
        // aura-scenario: 58cd5ccc-31f9-4fa5-a0dd-cbb56f523030
        [Fact]
        public void Search_PercentSign_MatchesItselfOnly()
        {
            var archive = new PostSearchSpec(
                RelatedPostSeed.Published("Sales up 100% this year", Past, "Category X"),
                RelatedPostSeed.Published("Sales up 1000 this year", Past.AddDays(1), "Category X"));

            var outcome = _dsl.SearchArchivePosts(archive, "100%");

            Assert.Equal(ExpectedOk, outcome.Status);
            Assert.Equal(new[] { "Sales up 100% this year" }, outcome.Titles);
        }

        // AC-003
        // aura-scenario: f7428ef5-96b0-4f5f-adad-84533899823f
        [Fact]
        public void Search_Underscore_MatchesItselfOnly()
        {
            var archive = new PostSearchSpec(
                RelatedPostSeed.Published("snake_case rules", Past, "Category X"),
                RelatedPostSeed.Published("snakeXcase rules", Past.AddDays(1), "Category X"));

            var outcome = _dsl.SearchArchivePosts(archive, "snake_case");

            Assert.Equal(ExpectedOk, outcome.Status);
            Assert.Equal(new[] { "snake_case rules" }, outcome.Titles);
        }

        // AC-003
        // aura-scenario: 12c43555-71c8-48b3-91da-86718f782a47
        [Fact]
        public void Search_OpeningBracket_MatchesItselfOnly()
        {
            var archive = new PostSearchSpec(
                RelatedPostSeed.Published("Arrays [0] explained", Past, "Category X"),
                RelatedPostSeed.Published("Arrays 0 explained", Past.AddDays(1), "Category X"));

            var outcome = _dsl.SearchArchivePosts(archive, "[0]");

            Assert.Equal(ExpectedOk, outcome.Status);
            Assert.Equal(new[] { "Arrays [0] explained" }, outcome.Titles);
        }

        // AC-004
        // aura-scenario: Scenario: Only published posts of the searched archive are returned
        // aura-scenario: aa86529f-a1a6-4b4b-bcf7-a8aab8a6ade4
        [Fact]
        public void Search_ArchiveWithDraftFutureAndForeignPosts_ReturnsOnlyItsPublishedPost()
        {
            var archive = new PostSearchSpec(
                RelatedPostSeed.Published("Published rust", Past, "Category X"),
                RelatedPostSeed.Draft("Draft rust", "Category X"),
                RelatedPostSeed.FutureDated("Future rust", "Category X"),
                RelatedPostSeed.Published("Other archive rust", Past.AddDays(1), "Category X").InArchive(2));

            var outcome = _dsl.SearchArchivePosts(archive, "rust");

            Assert.Equal(ExpectedOk, outcome.Status);
            Assert.Equal(new[] { "Published rust" }, outcome.Titles);
            Assert.Equal(1, outcome.Total);
        }

        // AC-005
        // aura-scenario: Scenario: Results are ordered newest first
        // aura-scenario: 267e5c7d-69bf-49d4-9267-9651703f6215
        [Fact]
        public void Search_PostsPublishedOnDifferentDates_AreOrderedNewestFirst()
        {
            var archive = new PostSearchSpec(
                RelatedPostSeed.Published("Middle rust", Past.AddDays(5), "Category X"),
                RelatedPostSeed.Published("Oldest rust", Past, "Category X"),
                RelatedPostSeed.Published("Newest rust", Past.AddDays(9), "Category X"));

            var outcome = _dsl.SearchArchivePosts(archive, "rust");

            Assert.Equal(ExpectedOk, outcome.Status);
            Assert.Equal(new[] { "Newest rust", "Middle rust", "Oldest rust" }, outcome.Titles);
        }

        // AC-007
        // aura-scenario: Scenario: The result is paged and the total counts all matches
        // aura-scenario: cf86220f-b0f9-4200-8462-cd2a077e1679
        [Fact]
        public void Search_LastPartialPage_ReturnsTheRemainingPostsAndTheFullTotal()
        {
            var archive = ManyRustPosts();

            var outcome = _dsl.SearchArchivePosts(archive, "rust", index: LastPageIndex, pageSize: DefaultPageSize);

            Assert.Equal(ExpectedOk, outcome.Status);
            Assert.Equal(LastPageCount, outcome.Titles.Count);
            Assert.Equal(PagedPostCount, outcome.Total);
        }

        // AC-007
        // aura-scenario: d8b83682-dd9a-42aa-aed9-231da63c9820
        [Fact]
        public void Search_PageIndexPastTheLastPage_ReturnsAnEmptyPageAndTheFullTotal()
        {
            var archive = ManyRustPosts();

            var outcome = _dsl.SearchArchivePosts(archive, "rust", index: LastPageIndex + 1, pageSize: DefaultPageSize);

            Assert.Equal(ExpectedOk, outcome.Status);
            Assert.Empty(outcome.Titles);
            Assert.Equal(PagedPostCount, outcome.Total);
        }

        // AC-008
        // aura-scenario: Scenario: The search endpoint returns the total and post info of the page
        // aura-scenario: a7af6637-534f-4a78-8c2b-c6cfd286fd3d
        [Fact]
        public void Search_ArchiveWithMoreMatchesThanThePage_ReturnsTotalAndPostInfoWithoutBlocks()
        {
            var archive = new PostSearchSpec(Enumerable.Range(0, EndpointPostCount)
                .Select(i => RelatedPostSeed.Published("Rust post " + i, Past.AddDays(i), "Category X"))
                .ToArray()).WithContentBlocks();

            var outcome = _dsl.SearchArchivePosts(archive, "rust", index: 0, pageSize: DefaultPageSize);

            Assert.Equal(ExpectedOk, outcome.Status);
            Assert.Equal(EndpointPostCount, outcome.Total);
            Assert.Equal(DefaultPageSize, outcome.Titles.Count);
            Assert.False(outcome.AnyBlocks);
        }

        // AC-009
        // aura-scenario: Scenario: The search endpoint answers 400 and 404 for invalid requests
        // aura-scenario: 75914712-b4bd-4ac4-858f-4299272a8b70
        [Fact]
        public void Search_MissingOrTooShortText_Answers400()
        {
            var archive = new PostSearchSpec(RelatedPostSeed.Published("Rust post", Past, "Category X"));

            Assert.Equal(ExpectedOk, _dsl.SearchStatusForRequest(archive, "{archiveId}?q=rust"));
            Assert.Equal(ExpectedBadRequest, _dsl.SearchStatusForRequest(archive, "{archiveId}"));
            Assert.Equal(ExpectedBadRequest, _dsl.SearchStatusForRequest(archive, "{archiveId}?q=a"));
        }

        // AC-009
        // aura-scenario: eb01b9bb-3f04-4a71-833f-87a43c07bff0
        [Fact]
        public void Search_NegativeIndexOrPageSizeBelowTheMinimum_Answers400()
        {
            var archive = new PostSearchSpec(RelatedPostSeed.Published("Rust post", Past, "Category X"));

            Assert.Equal(ExpectedOk, _dsl.SearchStatusForRequest(archive, "{archiveId}?q=rust&index=0&pageSize=1"));
            Assert.Equal(ExpectedBadRequest, _dsl.SearchStatusForRequest(archive, "{archiveId}?q=rust&index=-1"));
            Assert.Equal(ExpectedBadRequest, _dsl.SearchStatusForRequest(archive, "{archiveId}?q=rust&pageSize=0"));
        }

        // AC-009
        // aura-scenario: 1c5efee9-8065-4711-979c-bcad3e3bf7cc
        [Fact]
        public void Search_IdOfNoPageOrOfAPageThatIsNotAnArchive_Answers404()
        {
            var archive = new PostSearchSpec(RelatedPostSeed.Published("Rust post", Past, "Category X"));

            Assert.Equal(ExpectedNotFound, _dsl.SearchStatusForRequest(archive, "{unknownId}?q=rust"));
            Assert.Equal(ExpectedNotFound, _dsl.SearchStatusForRequest(archive, "{pageId}?q=rust"));
        }

        // AC-010
        // aura-scenario: Scenario: The search endpoint follows the access rules of the post list endpoint
        // aura-scenario: 9e52408f-944e-4704-9716-4a6872c23246
        [Fact]
        public void Search_CallerWithoutPermissionWhenAnonymousAccessIsOff_IsRefusedAsTheListIs()
        {
            var refused = _dsl.SearchStatusForCaller(anonymousAllowed: false, callerHasPermission: false);
            var permitted = _dsl.SearchStatusForCaller(anonymousAllowed: false, callerHasPermission: true);

            Assert.Equal(ExpectedUnauthorized, refused.List);
            Assert.Equal(refused.List, refused.Search);
            Assert.Equal(ExpectedOk, permitted.Search);
            Assert.Equal(2, permitted.Found);
        }

        // AC-018
        // aura-scenario: Scenario: A post the visitor cannot see does not appear in search results
        // aura-scenario: baa9c8a6-1094-43bf-b5c4-e91a1feef5a9
        [Fact]
        public void Search_PostRequiringAPermissionTheCallerLacks_IsNeitherListedNorCounted()
        {
            var archive = new PostSearchSpec(
                RelatedPostSeed.Published("Open rust", Past, "Category X"),
                RelatedPostSeed.Published("Members only rust", Past.AddDays(1), "Category X")
                    .WithPermission(WebApiTestHost.MembersPermission));

            var outcome = _dsl.SearchArchivePosts(archive, "rust");

            Assert.Equal(ExpectedOk, outcome.Status);
            Assert.Equal(new[] { "Open rust" }, outcome.Titles);
            Assert.Equal(1, outcome.Total);
        }

        private static PostSearchSpec ManyRustPosts() =>
            new PostSearchSpec(Enumerable.Range(0, PagedPostCount)
                .Select(i => RelatedPostSeed.Published("Rust post " + i, Past.AddDays(i), "Category X"))
                .ToArray());
    }
}
