using System;
using System.Linq;
using Piranha.Acceptance.Dsl;
using Piranha.Acceptance.Drivers;
using Xunit;

namespace Piranha.Acceptance.Features
{
    /// <summary>
    /// Previous and next posts through the Web API (AC-001 to AC-005 and AC-007): GET api/post/adjacent/{id}.
    /// </summary>
    public class PostAdjacentApiTests
    {
        private readonly AcceptanceDsl _dsl = new AcceptanceDsl(new LibraryDriver());

        private static readonly DateTime Jan1 = new DateTime(2001, 1, 1);
        private static readonly DateTime Jan5 = new DateTime(2001, 1, 5);
        private static readonly DateTime Jan10 = new DateTime(2001, 1, 10);
        private static readonly DateTime Jan20 = new DateTime(2001, 1, 20);

        // AC-001
        // aura-scenario: Scenario: The previous and next post are the nearest published posts in the same archive
        // aura-scenario: 9ef96071-4afa-4c2d-a667-3e65dc1d65f2
        [Fact]
        public void Adjacent_PostBetweenTwoOthersOnEachSide_ReturnsTheNearestOlderAndTheNearestNewer()
        {
            var outcome = _dsl.AdjacentPosts(new AdjacentPostsSpec(
                RelatedPostSeed.Published("1 Jan post", Jan1, "News"),
                RelatedPostSeed.Published("5 Jan post", Jan5, "News"),
                RelatedPostSeed.Published("10 Jan post", Jan10, "News"),
                RelatedPostSeed.Published("20 Jan post", Jan20, "News")));

            var answer = outcome.Of("10 Jan post");

            Assert.Equal(200, answer.Status);
            Assert.Equal("5 Jan post", answer.Previous?.Title);
            Assert.Equal("20 Jan post", answer.Next?.Title);
        }

        // AC-002
        // aura-scenario: Scenario: Drafts, undated posts and future-dated posts are never a neighbour
        // aura-scenario: 946eea4f-1609-46e7-acfe-4b81c6535c60
        [Fact]
        public void Adjacent_DraftUndatedAndFutureDatedPostsBetweenPublishedOnes_AreSkipped()
        {
            var outcome = _dsl.AdjacentPosts(new AdjacentPostsSpec(
                RelatedPostSeed.Published("1 Jan post", Jan1, "News"),
                RelatedPostSeed.Published("20 Jan post", Jan20, "News"),
                RelatedPostSeed.Draft("Draft post", "News"),
                RelatedPostSeed.Draft("Undated post", "News"),
                RelatedPostSeed.FutureDated("Future post", "News")));

            var answer = outcome.Of("1 Jan post");

            Assert.Equal(200, answer.Status);
            Assert.Null(answer.Previous);
            Assert.Equal("20 Jan post", answer.Next?.Title);
            Assert.Equal("1 Jan post", outcome.Of("20 Jan post").Previous?.Title);
        }

        // AC-002
        // aura-scenario: Scenario: Drafts, undated posts and future-dated posts are never a neighbour
        // aura-scenario: 231f2d4b-15c3-4f5f-9f8f-e7f1bf4465e9
        [Fact]
        public void Adjacent_NewestPublishedPostWithAFutureDatedPostAfterIt_HasNoNext()
        {
            var outcome = _dsl.AdjacentPosts(new AdjacentPostsSpec(
                RelatedPostSeed.Published("5 Jan post", Jan5, "News"),
                RelatedPostSeed.Published("Newest post", Jan10, "News"),
                RelatedPostSeed.FutureDated("Future post", "News")));

            var answer = outcome.Of("Newest post");

            Assert.Equal(200, answer.Status);
            Assert.Equal("5 Jan post", answer.Previous?.Title);
            Assert.Null(answer.Next);
        }

        // AC-003
        // aura-scenario: Scenario: Posts of other archives never appear as a neighbour
        // aura-scenario: 8bfc0e7c-ebae-420f-9df6-31d9ff507426
        [Fact]
        public void Adjacent_PostOfAnotherArchiveDatedBetweenTwoPosts_IsNeverANeighbour()
        {
            var outcome = _dsl.AdjacentPosts(new AdjacentPostsSpec(
                RelatedPostSeed.Published("Early post", Jan1, "News"),
                RelatedPostSeed.Published("Late post", Jan20, "News"),
                RelatedPostSeed.Published("Other archive post", Jan10, "News").InArchive(2)));

            var early = outcome.Of("Early post");
            var late = outcome.Of("Late post");

            Assert.Equal(200, early.Status);
            Assert.Null(early.Previous);
            Assert.Equal("Late post", early.Next?.Title);
            Assert.Equal(200, late.Status);
            Assert.Equal("Early post", late.Previous?.Title);
            Assert.Null(late.Next);
        }

        // AC-004
        // aura-scenario: Scenario: Posts with the same publish date are walked once each in both directions
        // aura-scenario: 532e7a50-c29f-4f6f-b130-ad6e09fe45e4
        [Fact]
        public void Adjacent_ThreePostsWithTheSamePublishDate_WalkingNextVisitsEachExactlyOnce()
        {
            var outcome = _dsl.AdjacentPosts(SameDateSpec());

            Assert.All(outcome.Titles, title => Assert.Equal(200, outcome.Of(title).Status));
            var visited = outcome.WalkNextFromTheFirst();

            Assert.Equal(3, visited.Count);
            Assert.Equal(new[] { "Same date A", "Same date B", "Same date C" }, visited.OrderBy(t => t));
        }

        // AC-004
        // aura-scenario: Scenario: Posts with the same publish date are walked once each in both directions
        // aura-scenario: 63ee3b82-d094-498f-b5f5-950115042601
        [Fact]
        public void Adjacent_ThreePostsWithTheSamePublishDate_WalkingPreviousVisitsEachOnceInReverseOrder()
        {
            var outcome = _dsl.AdjacentPosts(SameDateSpec());

            Assert.All(outcome.Titles, title => Assert.Equal(200, outcome.Of(title).Status));
            var forward = outcome.WalkNextFromTheFirst();
            var backward = outcome.WalkPreviousFromTheLast();

            Assert.Equal(3, backward.Count);
            Assert.Equal(forward.Reverse(), backward);
        }

        // AC-005
        // aura-scenario: Scenario: The oldest post has no previous and the newest has no next
        // aura-scenario: 567c6ebf-8dbb-4c83-95cc-2cbfd053fcd6
        [Fact]
        public void Adjacent_OldestPostOfSeveral_HasNoPreviousAndHasANext()
        {
            var outcome = _dsl.AdjacentPosts(SeveralPostsSpec());

            var answer = outcome.Of("1 Jan post");

            Assert.Equal(200, answer.Status);
            Assert.Null(answer.Previous);
            Assert.Equal("5 Jan post", answer.Next?.Title);
        }

        // AC-005
        // aura-scenario: Scenario: The oldest post has no previous and the newest has no next
        // aura-scenario: 995971ae-2e68-4099-ac00-da67848821ab
        [Fact]
        public void Adjacent_NewestPostOfSeveral_HasAPreviousAndNoNext()
        {
            var outcome = _dsl.AdjacentPosts(SeveralPostsSpec());

            var answer = outcome.Of("10 Jan post");

            Assert.Equal(200, answer.Status);
            Assert.Equal("5 Jan post", answer.Previous?.Title);
            Assert.Null(answer.Next);
        }

        // AC-005
        // aura-scenario: Scenario: The oldest post has no previous and the newest has no next
        // aura-scenario: f374fc2e-c8c8-4e02-b132-966d74f28e79
        [Fact]
        public void Adjacent_PostAloneInItsArchive_HasNeitherPreviousNorNext()
        {
            var outcome = _dsl.AdjacentPosts(new AdjacentPostsSpec(
                RelatedPostSeed.Published("Only post", Jan5, "News")));

            var answer = outcome.Of("Only post");

            Assert.Equal(200, answer.Status);
            Assert.Null(answer.Previous);
            Assert.Null(answer.Next);
        }

        // AC-007
        // aura-scenario: Scenario: The endpoint returns previous and next as post info without blocks
        // aura-scenario: 1c77fe98-b79e-46f8-b896-b104246147f9
        [Fact]
        public void Adjacent_PostWithBothNeighboursHoldingBlocks_ReturnsBothAsPostInfoWithoutBlocks()
        {
            var outcome = _dsl.AdjacentPosts(SeveralPostsSpec().WithContentBlocks());

            var answer = outcome.Of("5 Jan post");

            Assert.Equal(200, answer.Status);
            Assert.NotNull(answer.Previous);
            Assert.NotNull(answer.Next);
            Assert.All(new[] { answer.Previous, answer.Next }, entry =>
            {
                Assert.Contains("title", entry.Properties);
                Assert.DoesNotContain("blocks", entry.Properties);
            });
        }

        // AC-007
        // aura-scenario: Scenario: The endpoint returns previous and next as post info without blocks
        // aura-scenario: f4cf9742-6b58-4ef0-8726-33ab8fbf52df
        [Fact]
        public void Adjacent_OldestPost_ReturnsNullPreviousAndTheNextAsPostInfo()
        {
            var outcome = _dsl.AdjacentPosts(SeveralPostsSpec().WithContentBlocks());

            var answer = outcome.Of("1 Jan post");

            Assert.Equal(200, answer.Status);
            Assert.Null(answer.Previous);
            Assert.NotNull(answer.Next);
            Assert.Contains("title", answer.Next.Properties);
            Assert.DoesNotContain("blocks", answer.Next.Properties);
        }

        private static AdjacentPostsSpec SeveralPostsSpec() => new AdjacentPostsSpec(
            RelatedPostSeed.Published("1 Jan post", Jan1, "News"),
            RelatedPostSeed.Published("5 Jan post", Jan5, "News"),
            RelatedPostSeed.Published("10 Jan post", Jan10, "News"));

        private static AdjacentPostsSpec SameDateSpec() => new AdjacentPostsSpec(
            RelatedPostSeed.PublishedAtExactly("Same date A", Jan10),
            RelatedPostSeed.PublishedAtExactly("Same date B", Jan10),
            RelatedPostSeed.PublishedAtExactly("Same date C", Jan10));
    }
}
