// red-first stub — AC-001 (d61e4db9-2d47-4203-afaf-aedcb45daa64)
// red-first stub — AC-002 (27ae065d-c62f-4cc9-9ffc-058d61815981)
// red-first stub — AC-003 (ee33987f-5b72-43be-b081-1fcb31c0a333)
// red-first stub — AC-004 (8c9ac0b5-dd4f-48bb-8fad-30063bc4cb9a)
// red-first stub — AC-005 (203131cf-d72d-4dee-a464-60d6a1865e68)
// red-first stub — AC-007 (90852898-2c2d-411e-87bb-b93b20d482b6)

using System;
using System.Linq;
using Piranha.Acceptance.Dsl;
using Piranha.Acceptance.Drivers;
using Xunit;

namespace Piranha.Acceptance.Features
{
    /// <summary>
    /// Previous and next posts through the Web API (AC-001 to AC-005, AC-007): GET api/post/adjacent/{id}.
    /// </summary>
    public class PostAdjacentApiTests
    {
        private readonly AcceptanceDsl _dsl = new AcceptanceDsl(new LibraryDriver());

        private static DateTime Jan(int day) => new DateTime(2001, 1, day, 12, 0, 0);

        // aura-scenario: Scenario: The previous and next post are the nearest published posts in the same archive
        [Fact]
        public void Adjacent_PostsOfFourDates_NeighboursOfTheThirdAreTheSecondAndFourth()
        {
            var spec = new AdjacentPostsSpec(
                RelatedPostSeed.Published("10 Jan", Jan(10), "News"),
                RelatedPostSeed.Published("1 Jan", Jan(1), "News"),
                RelatedPostSeed.Published("5 Jan", Jan(5), "News"),
                RelatedPostSeed.Published("20 Jan", Jan(20), "News"));

            var outcome = _dsl.AdjacentPosts(spec);

            Assert.Equal(200, outcome.Status);
            Assert.Equal("5 Jan", outcome.PreviousTitle);
            Assert.Equal("20 Jan", outcome.NextTitle);
        }

        // aura-scenario: Scenario: Drafts, undated posts and future-dated posts are never a neighbour
        [Fact]
        public void Adjacent_DraftUndatedAndFuturePosts_AreSkipped()
        {
            var spec = new AdjacentPostsSpec(
                RelatedPostSeed.Published("10 Jan", Jan(10), "News"),
                RelatedPostSeed.Published("1 Jan", Jan(1), "News"),
                RelatedPostSeed.Published("5 Jan", Jan(5), "News"),
                RelatedPostSeed.Draft("Draft", "News"),
                RelatedPostSeed.Draft("Undated", "News"),
                RelatedPostSeed.FutureDated("Future", "News"));

            var subject = _dsl.AdjacentPosts(spec);
            var oldest = _dsl.AdjacentPosts(spec, "1 Jan");

            // The subject is the newest published post: the future post would be its next if unfiltered.
            Assert.Equal(200, subject.Status);
            Assert.Equal("5 Jan", subject.PreviousTitle);
            Assert.Null(subject.NextTitle);
            // The oldest published post: a draft / undated post (no publish date) must not become its previous.
            Assert.Equal(200, oldest.Status);
            Assert.Null(oldest.PreviousTitle);
            Assert.Equal("5 Jan", oldest.NextTitle);
        }

        // aura-scenario: Scenario: Drafts, undated posts and future-dated posts are never a neighbour
        [Fact]
        public void Adjacent_NewestPublishedPostWithAFuturePostAfterIt_HasNoNext()
        {
            var spec = new AdjacentPostsSpec(
                RelatedPostSeed.Published("Newest", Jan(20), "News"),
                RelatedPostSeed.Published("Older", Jan(1), "News"),
                RelatedPostSeed.FutureDated("Future", "News"));

            var outcome = _dsl.AdjacentPosts(spec);

            Assert.Equal(200, outcome.Status);
            Assert.Equal("Older", outcome.PreviousTitle);
            Assert.Null(outcome.NextTitle);
        }

        // aura-scenario: Scenario: Posts of other archives never appear as a neighbour
        [Fact]
        public void Adjacent_PostOfAnotherArchiveBetweenTwoPosts_IsNeverANeighbour()
        {
            var spec = new AdjacentPostsSpec(
                RelatedPostSeed.Published("First archive early", Jan(1), "News"),
                RelatedPostSeed.Published("First archive late", Jan(10), "News"),
                RelatedPostSeed.Published("Other archive middle", Jan(5), "News").InArchive(2));

            var early = _dsl.AdjacentPosts(spec, "First archive early");
            var late = _dsl.AdjacentPosts(spec, "First archive late");

            Assert.Equal(200, early.Status);
            Assert.Equal("First archive late", early.NextTitle);
            Assert.Equal(200, late.Status);
            Assert.Equal("First archive early", late.PreviousTitle);
        }

        // aura-scenario: Scenario: Posts with the same publish date are walked once each in both directions
        [Fact]
        public void Adjacent_ThreePostsWithTheSamePublishDate_AreWalkedOnceEachInBothDirections()
        {
            var spec = new AdjacentPostsSpec(
                RelatedPostSeed.Published("Same A", Jan(5), "News").PublishedAtExactly(Jan(5)),
                RelatedPostSeed.Published("Same B", Jan(5), "News").PublishedAtExactly(Jan(5)),
                RelatedPostSeed.Published("Same C", Jan(5), "News").PublishedAtExactly(Jan(5)));

            var walks = _dsl.AdjacentPostsWalks(spec);

            Assert.Equal(3, walks.Forward.Count);
            Assert.Equal(new[] { "Same A", "Same B", "Same C" }, walks.Forward.OrderBy(t => t));
            Assert.Equal(3, walks.Backward.Count);
            Assert.Equal(walks.Forward.Reverse().ToArray(), walks.Backward.ToArray());
        }

        // aura-scenario: Scenario: The oldest post has no previous and the newest has no next
        [Fact]
        public void Adjacent_OldestAndNewestPost_HaveNoPreviousAndNoNextRespectively()
        {
            var spec = new AdjacentPostsSpec(
                RelatedPostSeed.Published("Oldest", Jan(1), "News"),
                RelatedPostSeed.Published("Middle", Jan(5), "News"),
                RelatedPostSeed.Published("Newest", Jan(9), "News"));

            var oldest = _dsl.AdjacentPosts(spec);
            var newest = _dsl.AdjacentPosts(spec, "Newest");

            Assert.Equal(200, oldest.Status);
            Assert.Null(oldest.PreviousTitle);
            Assert.Equal("Middle", oldest.NextTitle);
            Assert.Equal(200, newest.Status);
            Assert.Equal("Middle", newest.PreviousTitle);
            Assert.Null(newest.NextTitle);
        }

        // aura-scenario: Scenario: The oldest post has no previous and the newest has no next
        [Fact]
        public void Adjacent_LonePostInItsArchive_HasNeitherNeighbour()
        {
            var spec = new AdjacentPostsSpec(RelatedPostSeed.Published("Alone", Jan(1), "News"));

            var outcome = _dsl.AdjacentPosts(spec);

            Assert.Equal(200, outcome.Status);
            Assert.Null(outcome.PreviousTitle);
            Assert.Null(outcome.NextTitle);
        }

        // aura-scenario: Scenario: The endpoint returns previous and next as post info without blocks
        [Fact]
        public void Adjacent_PostsWithContentBlocks_AreReturnedAsPostInfoWithoutBlocksOrNull()
        {
            var spec = new AdjacentPostsSpec(
                RelatedPostSeed.Published("Middle", Jan(5), "News"),
                RelatedPostSeed.Published("Older", Jan(1), "News"),
                RelatedPostSeed.Published("Newer", Jan(9), "News")).WithContentBlocks();
            var oldestOnly = new AdjacentPostsSpec(
                RelatedPostSeed.Published("Only older", Jan(1), "News"),
                RelatedPostSeed.Published("Only newer", Jan(9), "News")).WithContentBlocks();

            var middle = _dsl.AdjacentPosts(spec);
            var edge = _dsl.AdjacentPosts(oldestOnly);

            Assert.Equal(200, middle.Status);
            foreach (var properties in new[] { middle.PreviousProperties, middle.NextProperties })
            {
                Assert.NotNull(properties);
                Assert.Contains("title", properties);
                Assert.DoesNotContain("blocks", properties);
            }
            Assert.Equal(200, edge.Status);
            Assert.Null(edge.PreviousTitle);
            Assert.Null(edge.PreviousProperties);
            Assert.Equal("Only newer", edge.NextTitle);
        }
    }
}
