// red-first stub — AC-011 (c05c914f-0d8d-4d3e-a4bc-6c9aff02e363)
// red-first stub — AC-012 (4ff64a25-d361-4e3e-8756-5324f053dee7)

using System;
using Piranha.Acceptance.Drivers;
using Piranha.Acceptance.Dsl;
using Xunit;

namespace Piranha.Acceptance.Features
{
    /// <summary>
    /// Previous and next links on the post page (AC-011, AC-012). The two running-site tests need the SUT razorweb
    /// running on a fresh piranha.db seeded through GET /seed (as <see cref="RelatedPostsPageTests"/>); the others use the page model over the in-process host.
    /// </summary>
    public class PostAdjacentPageTests
    {
        private readonly AcceptanceDsl _dsl = new AcceptanceDsl(new LibraryDriver());

        private static DateTime Jan(int day) => new DateTime(2001, 1, day, 12, 0, 0);

        // aura-scenario: Scenario: The post page ends with previous and next links before the related posts
        [Fact]
        public void PostPage_WithNewerAndOlderPosts_ShowsBothLinksBeforeTheRelatedPosts()
        {
            var slugs = _dsl.ArchivePostSlugsNewestFirst();
            Assert.True(slugs.Count >= 3, "The archive needs at least three posts");

            var outcome = _dsl.PostPageAdjacentLinks(slugs[1]);

            Assert.True(outcome.NavPresent, "The post page has no adjacent-posts block");
            Assert.NotNull(outcome.Previous);
            Assert.NotNull(outcome.Next);
            Assert.False(string.IsNullOrWhiteSpace(outcome.Previous.Title), "The previous link shows no title");
            Assert.False(string.IsNullOrWhiteSpace(outcome.Next.Title), "The next link shows no title");
            Assert.Equal(outcome.ExpectedPreviousHref, outcome.Previous.Href);
            Assert.Equal(outcome.ExpectedNextHref, outcome.Next.Href);
            Assert.True(outcome.RelatedPresent, "The post page has no related-posts section, so the order cannot be checked");
            Assert.True(outcome.BeforeRelated, "The adjacent-posts block does not come before the related-posts section");
        }

        // aura-scenario: Scenario: The post page ends with previous and next links before the related posts
        [Fact]
        public void PostPage_OfTheOldestPost_ShowsOnlyTheNextLink()
        {
            var slugs = _dsl.ArchivePostSlugsNewestFirst();
            Assert.True(slugs.Count >= 2, "The archive needs at least two posts");

            var outcome = _dsl.PostPageAdjacentLinks(slugs[slugs.Count - 1]);

            Assert.True(outcome.NavPresent, "The post page has no adjacent-posts block");
            Assert.Null(outcome.Previous);
            Assert.NotNull(outcome.Next);
            Assert.Equal(outcome.ExpectedNextHref, outcome.Next.Href);
        }

        // aura-scenario: Scenario: The post page ends with previous and next links before the related posts
        [Fact]
        public void PostPage_OfAPostAloneInItsArchive_OffersNoLink()
        {
            var spec = new AdjacentPostsSpec(RelatedPostSeed.Published("Alone", Jan(1), "News"));

            var page = _dsl.AdjacentLinksOnPage(spec);

            Assert.Null(page.PreviousTitle);
            Assert.Null(page.NextTitle);
        }

        // aura-scenario: Scenario: The post page ends with previous and next links before the related posts
        [Fact]
        public void PostPage_NewestAndOldestOnTheRunningSite_OfferNoLinkBeyondTheEnds()
        {
            var slugs = _dsl.ArchivePostSlugsNewestFirst();
            Assert.True(slugs.Count >= 2, "The archive needs at least two posts");

            var newest = _dsl.PostPageAdjacentLinks(slugs[0]);
            var oldest = _dsl.PostPageAdjacentLinks(slugs[slugs.Count - 1]);

            Assert.Null(newest.Next);
            Assert.NotNull(newest.Previous);
            Assert.Null(oldest.Previous);
            Assert.NotNull(oldest.Next);
            foreach (var outcome in new[] { newest, oldest })
            {
                // A nav is only rendered when it holds a link, never an empty one.
                Assert.True(outcome.NavPresent == (outcome.Previous != null || outcome.Next != null), "The adjacent-posts block is rendered empty or missing its links");
                if (outcome.NavPresent)
                {
                    Assert.True(outcome.NavLinkCount >= 1, "The adjacent-posts block holds no link");
                }
            }
        }

        // aura-scenario: Scenario: The post page never links to a draft, a future post or a post the reader may not see
        [Fact]
        public void PostPage_DraftAndFutureDatedPosts_AreNeverLinked()
        {
            var spec = new AdjacentPostsSpec(
                RelatedPostSeed.Published("Newest", Jan(9), "News"),
                RelatedPostSeed.Published("Older", Jan(1), "News"),
                RelatedPostSeed.Published("Middle", Jan(5), "News"),
                RelatedPostSeed.Draft("Draft", "News"),
                RelatedPostSeed.FutureDated("Future", "News"));

            var page = _dsl.AdjacentLinksOnPage(spec);

            // The subject is the newest published post: the future post would be its next if unfiltered.
            Assert.Equal("Middle", page.PreviousTitle);
            Assert.Null(page.NextTitle);
        }

        // aura-scenario: Scenario: The post page never links to a draft, a future post or a post the reader may not see
        [Fact]
        public void PostPage_PostTheReaderMayNotSee_IsNotLinked()
        {
            var spec = new AdjacentPostsSpec(
                RelatedPostSeed.Published("Middle", Jan(5), "News"),
                RelatedPostSeed.Published("Older", Jan(1), "News"),
                RelatedPostSeed.Published("Members only", Jan(7), "News").WithPermission(WebApiTestHost.MembersPermission),
                RelatedPostSeed.Published("Newer public", Jan(9), "News"));

            var withoutPermission = _dsl.AdjacentLinksOnPage(spec, readerHoldsMembers: false);
            var withPermission = _dsl.AdjacentLinksOnPage(spec, readerHoldsMembers: true);

            Assert.Equal("Newer public", withoutPermission.NextTitle);
            Assert.Equal("Members only", withPermission.NextTitle);
        }
    }
}
