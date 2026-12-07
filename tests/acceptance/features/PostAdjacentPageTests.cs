using System;
using Piranha.Acceptance.Drivers;
using Piranha.Acceptance.Dsl;
using Xunit;

namespace Piranha.Acceptance.Features
{
    /// <summary>
    /// Previous and next links on the post page (AC-011, AC-012).
    /// The running-site scenarios need the SUT razorweb running on a fresh piranha.db seeded through GET /seed
    /// (delete the db with the SUT stopped, then start it and seed); the others run the page model in-process.
    /// </summary>
    public class PostAdjacentPageTests
    {
        private readonly AcceptanceDsl _dsl = new AcceptanceDsl(new LibraryDriver());

        private static readonly DateTime Jan1 = new DateTime(2001, 1, 1);
        private static readonly DateTime Jan5 = new DateTime(2001, 1, 5);
        private static readonly DateTime Jan6 = new DateTime(2001, 1, 6);
        private static readonly DateTime Jan10 = new DateTime(2001, 1, 10);

        // AC-011
        // aura-scenario: Scenario: The post page ends with previous and next links before the related posts
        // aura-scenario: 4d5de9b4-95ad-4076-b37b-67cd485883e4
        [Fact]
        public void PostPage_WithAPreviousAndANextPost_ShowsBothLinksWithTitlesBeforeTheRelatedPosts()
        {
            var slugs = _dsl.BlogPostSlugs();
            Assert.True(slugs.Count >= 3, "The archive lists fewer than three posts, so no post has both neighbours");

            var outcome = _dsl.PostPageAdjacentLinks(slugs[1]);

            Assert.True(outcome.NavPresent, "The post page has no adjacent-posts block");
            Assert.True(outcome.BeforeRelated, "The adjacent-posts block comes after the related posts");
            Assert.NotNull(outcome.Previous);
            Assert.NotNull(outcome.Next);
            Assert.Equal(outcome.ExpectedPreviousHref, outcome.Previous.Href);
            Assert.Equal(outcome.ExpectedNextHref, outcome.Next.Href);
            Assert.False(string.IsNullOrWhiteSpace(outcome.Previous.Title), "The previous link shows no title");
            Assert.False(string.IsNullOrWhiteSpace(outcome.Next.Title), "The next link shows no title");
        }

        // AC-011
        // aura-scenario: Scenario: The post page ends with previous and next links before the related posts
        // aura-scenario: 2e160807-d3e2-4447-b5fc-7c6b430fe08b
        [Fact]
        public void PostPage_OfTheOldestPost_ShowsOnlyTheNextLink()
        {
            var slugs = _dsl.BlogPostSlugs();
            Assert.True(slugs.Count >= 2, "The archive lists fewer than two posts");

            var outcome = _dsl.PostPageAdjacentLinks(slugs[slugs.Count - 1]);

            Assert.True(outcome.NavPresent, "The post page has no adjacent-posts block");
            Assert.Null(outcome.Previous);
            Assert.NotNull(outcome.Next);
            Assert.Equal(outcome.ExpectedNextHref, outcome.Next.Href);
        }

        // AC-011
        // aura-scenario: Scenario: The post page ends with previous and next links before the related posts
        // aura-scenario: e96f5ed2-1634-4995-860e-d0475ad1d1d9
        [Fact]
        public void PageModel_PostAloneInItsArchive_ReturnsNeitherNeighbour()
        {
            var outcome = _dsl.AdjacentLinksOnPage(new AdjacentPostsSpec(
                RelatedPostSeed.Published("Only post", Jan5, "News")));

            var answer = outcome.Of("Only post");

            Assert.True(answer.MethodExists, "The post page model has no GetAdjacentPostsAsync");
            Assert.Null(answer.PreviousTitle);
            Assert.Null(answer.NextTitle);
        }

        // AC-012
        // aura-scenario: Scenario: The post page never links to a draft, a future post or a post the reader may not see
        // aura-scenario: 3d36e806-a808-4a53-883b-df3f8bec9d27
        [Fact]
        public void PageModel_DraftFuturePostAndPostTheReaderMayNotSee_AreNeverLinked()
        {
            var outcome = _dsl.AdjacentLinksOnPage(
                new AdjacentPostsSpec(
                    RelatedPostSeed.Published("1 Jan post", Jan1, "News"),
                    RelatedPostSeed.Published("5 Jan post", Jan5, "News"),
                    RelatedPostSeed.Published("Members post", Jan6, "News").WithPermission(WebApiTestHost.MembersPermission),
                    RelatedPostSeed.Published("10 Jan post", Jan10, "News"),
                    RelatedPostSeed.Draft("Draft post", "News"),
                    RelatedPostSeed.FutureDated("Future post", "News")),
                callerHasPermission: false);

            var answer = outcome.Of("5 Jan post");

            Assert.True(answer.MethodExists, "The post page model has no GetAdjacentPostsAsync");
            Assert.Equal("1 Jan post", answer.PreviousTitle);
            Assert.Equal("10 Jan post", answer.NextTitle);
        }
    }
}
