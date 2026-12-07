// red-first stub — AC-011 (c05c914f-0d8d-4d3e-a4bc-6c9aff02e363)
// red-first stub — AC-012 (4ff64a25-d361-4e3e-8756-5324f053dee7)

using System;
using Piranha.Acceptance.Drivers;
using Piranha.Acceptance.Dsl;
using Xunit;

namespace Piranha.Acceptance.Features
{
    /// <summary>
    /// Previous and next links on the post page (AC-011, AC-012). The running-site tests need the SUT razorweb
    /// running on a fresh piranha.db seeded through GET /seed (as <see cref="RelatedPostsPageTests"/>); the page-model tests use the in-process
    /// host; the rendered-page tests render the real Pages/Post.cshtml in that host from the RazorWeb build (examples/RazorWeb/bin).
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
            Assert.Equal(outcome.ExpectedPreviousTitle, outcome.Previous.Title);
            Assert.Equal(outcome.ExpectedNextTitle, outcome.Next.Title);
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
            Assert.False(string.IsNullOrWhiteSpace(outcome.ExpectedNextTitle), "The newer neighbour's page shows no title");
            Assert.Equal(outcome.ExpectedNextTitle, outcome.Next.Title);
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
        public void PostPage_RenderedForAPostAloneInItsArchive_HasNoAdjacentBlock()
        {
            // A post close by in another archive is never its neighbour.
            var spec = new AdjacentPostsSpec(
                RelatedPostSeed.Published("Alone", Jan(5), "News"),
                RelatedPostSeed.Published("Elsewhere older", Jan(4), "News").InArchive(2),
                RelatedPostSeed.Published("Elsewhere newer", Jan(6), "News").InArchive(2));

            var page = _dsl.AdjacentLinksOnRenderedPostPage(spec);

            Assert.Equal("Alone", page.Heading);
            Assert.False(page.NavPresent, "The page renders an adjacent-posts block with no neighbour to link");
            Assert.False(page.MentionsAdjacentPosts, "The page renders adjacent-posts markup with no neighbour to link");
            Assert.Null(page.Previous);
            Assert.Null(page.Next);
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
            Assert.Equal(newest.ExpectedPreviousHref, newest.Previous.Href);
            Assert.False(string.IsNullOrWhiteSpace(newest.ExpectedPreviousTitle), "The older neighbour's page shows no title");
            Assert.Equal(newest.ExpectedPreviousTitle, newest.Previous.Title);
            Assert.Null(oldest.Previous);
            Assert.NotNull(oldest.Next);
            Assert.Equal(oldest.ExpectedNextTitle, oldest.Next.Title);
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

        // aura-scenario: Scenario: The post page never links to a draft, a future post or a post the reader may not see
        [Fact]
        public void PostPage_RenderedAmongADraftAFuturePostAndAMembersOnlyPost_LinksOnlyTheVisibleNeighbours()
        {
            // Unfiltered, the members-only post would be the subject's previous and the future post its next;
            // the draft has no date and must never appear at all.
            var spec = new AdjacentPostsSpec(
                RelatedPostSeed.Published("Subject", Jan(5), "News"),
                RelatedPostSeed.Published("Older public", Jan(1), "News"),
                RelatedPostSeed.Published("Members only", Jan(3), "News").WithPermission(WebApiTestHost.MembersPermission),
                RelatedPostSeed.Draft("Draft", "News"),
                RelatedPostSeed.FutureDated("Future", "News"));

            var reader = _dsl.AdjacentLinksOnRenderedPostPage(spec, readerHoldsMembers: false);

            Assert.Equal("Subject", reader.Heading);
            Assert.True(reader.NavPresent, "The page has no adjacent-posts block although an older public post exists");
            Assert.Equal(1, reader.NavLinkCount);
            Assert.NotNull(reader.Previous);
            Assert.Equal("Older public", reader.Previous.Title);
            Assert.Equal(reader.Permalinks["Older public"], reader.Previous.Href);
            Assert.Null(reader.Next);
            foreach (var hidden in new[] { "Members only", "Draft", "Future" })
            {
                Assert.NotEqual(reader.Permalinks[hidden], reader.Previous.Href);
            }

            // Control: the members-only post is the direct previous neighbour, hidden only by the reader's missing permission.
            var member = _dsl.AdjacentLinksOnRenderedPostPage(spec, readerHoldsMembers: true);

            Assert.NotNull(member.Previous);
            Assert.Equal("Members only", member.Previous.Title);
            Assert.Equal(member.Permalinks["Members only"], member.Previous.Href);
            Assert.Null(member.Next);
        }
    }
}
