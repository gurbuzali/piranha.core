using System;
using System.Linq;
using Piranha.Acceptance.Dsl;
using Piranha.Acceptance.Drivers;
using Xunit;

namespace Piranha.Acceptance.Features
{
    /// <summary>
    /// Related posts through the Web API (AC-001 to AC-008): GET api/post/related/{id}?take=N.
    /// </summary>
    public class RelatedPostsApiTests
    {
        private readonly AcceptanceDsl _dsl = new AcceptanceDsl(new LibraryDriver());

        private static readonly DateTime Past = new DateTime(2001, 1, 1);

        // AC-001
        // aura-scenario: Scenario: Related posts are ordered by shared tags, then same category, then newest first
        // aura-scenario: 35f094f1-794b-407d-8d08-495f742741b4
        [Fact]
        public void Related_CandidatesWithMixedOverlap_AreOrderedByTagsThenSameCategoryThenNewest()
        {
            var spec = new RelatedPostsSpec(
                RelatedPostSeed.Published("Subject", Past, "Category X", "Tag A", "Tag B"),
                RelatedPostSeed.Published("Two tags oldest", Past.AddDays(1), "Category Z", "Tag A", "Tag B"),
                RelatedPostSeed.Published("One tag same category older", Past.AddDays(2), "Category X", "Tag A"),
                RelatedPostSeed.Published("One tag same category newer", Past.AddDays(3), "Category X", "Tag B"),
                RelatedPostSeed.Published("One tag other category newest", Past.AddDays(4), "Category Y", "Tag A"));

            var outcome = _dsl.RelatedPostTitles(spec, take: 10);

            Assert.Equal(200, outcome.Status);
            Assert.Equal(
                new[]
                {
                    "Two tags oldest",
                    "One tag same category newer",
                    "One tag same category older",
                    "One tag other category newest"
                },
                outcome.Titles);
        }

        // AC-001
        // aura-scenario: 35c21387-3ef0-4311-b542-01d7b2ca5861
        [Fact]
        public void Related_PostSharingOnlyTheCategory_RanksAfterEveryPostSharingATag()
        {
            var spec = new RelatedPostsSpec(
                RelatedPostSeed.Published("Subject", Past, "Category X", "Tag A"),
                RelatedPostSeed.Published("Category only newest", Past.AddDays(9), "Category X"),
                RelatedPostSeed.Published("Tag in other category oldest", Past.AddDays(1), "Category Y", "Tag A"));

            var outcome = _dsl.RelatedPostTitles(spec);

            Assert.Equal(200, outcome.Status);
            Assert.Equal(new[] { "Tag in other category oldest", "Category only newest" }, outcome.Titles);
        }

        // AC-002
        // aura-scenario: Scenario: Only posts of the same archive that share a tag or the category are related
        // aura-scenario: c255169b-70ad-49ed-9940-71d0fb4f9622
        [Fact]
        public void Related_PostsOfAnotherArchiveOrSharingNothing_AreLeftOut()
        {
            var spec = new RelatedPostsSpec(
                RelatedPostSeed.Published("Subject", Past, "Category X", "Tag A"),
                RelatedPostSeed.Published("Tag sharer", Past.AddDays(1), "Category Y", "Tag A"),
                RelatedPostSeed.Published("Category sharer", Past.AddDays(2), "Category X"),
                RelatedPostSeed.Published("Other archive sharing both", Past.AddDays(3), "Category X", "Tag A").InArchive(2),
                RelatedPostSeed.Published("Sharing nothing", Past.AddDays(4), "Category Y", "Tag C"));

            var outcome = _dsl.RelatedPostTitles(spec);

            Assert.Equal(200, outcome.Status);
            Assert.Equal(new[] { "Tag sharer", "Category sharer" }, outcome.Titles);
        }

        // AC-003
        // aura-scenario: Scenario: The post itself, drafts and future-dated posts are never related
        // aura-scenario: bb2eb8e5-edaa-4a96-a89f-9f9f8572df4d
        [Fact]
        public void Related_PostItselfDraftAndFutureDatedPost_AreNeverReturned()
        {
            var spec = new RelatedPostsSpec(
                RelatedPostSeed.Published("Subject", Past, "Category X", "Tag A"),
                RelatedPostSeed.Draft("Draft sharer", "Category X", "Tag A"),
                RelatedPostSeed.FutureDated("Future sharer", "Category X", "Tag A"),
                RelatedPostSeed.Published("Published sharer", Past.AddDays(1), "Category X", "Tag A"));

            var outcome = _dsl.RelatedPostTitles(spec);

            Assert.Equal(200, outcome.Status);
            Assert.Equal(new[] { "Published sharer" }, outcome.Titles);
        }

        // AC-004
        // aura-scenario: Scenario: The caller sets the maximum number of related posts
        // aura-scenario: f1e1ba53-762d-447e-ab63-25989b38b5f5
        [Fact]
        public void Related_TakeSmallerAndLargerThanTheMatches_ReturnsTheBestOnesOrAll()
        {
            var spec = new RelatedPostsSpec(
                RelatedPostSeed.Published("Subject", Past, "Category X", "Tag A"),
                RelatedPostSeed.Published("Related 1", Past.AddDays(1), "Category X", "Tag A"),
                RelatedPostSeed.Published("Related 2", Past.AddDays(2), "Category X", "Tag A"),
                RelatedPostSeed.Published("Related 3", Past.AddDays(3), "Category X", "Tag A"),
                RelatedPostSeed.Published("Related 4", Past.AddDays(4), "Category X", "Tag A"),
                RelatedPostSeed.Published("Related 5", Past.AddDays(5), "Category X", "Tag A"));

            var three = _dsl.RelatedPostTitles(spec, take: 3);
            var ten = _dsl.RelatedPostTitles(spec, take: 10);

            Assert.Equal(200, three.Status);
            Assert.Equal(new[] { "Related 5", "Related 4", "Related 3" }, three.Titles);
            Assert.Equal(200, ten.Status);
            Assert.Equal(new[] { "Related 5", "Related 4", "Related 3", "Related 2", "Related 1" }, ten.Titles);
        }

        // AC-005
        // aura-scenario: Scenario: A post sharing no tag and no category has an empty result
        // aura-scenario: 914c9e9e-81f8-436a-ad79-af49c6ca4d56
        [Fact]
        public void Related_PostSharingNoTagAndNoCategory_RespondsOkWithAnEmptyList()
        {
            var spec = new RelatedPostsSpec(
                RelatedPostSeed.Published("Subject", Past, "Category X", "Tag A"),
                RelatedPostSeed.Published("Unrelated", Past.AddDays(1), "Category Y", "Tag C"));

            var outcome = _dsl.RelatedPostTitles(spec);

            Assert.Equal(200, outcome.Status);
            Assert.Empty(outcome.Titles);
        }

        // AC-006
        // aura-scenario: Scenario: The endpoint returns post info without content blocks
        // aura-scenario: 590aa60a-6ab5-4a78-be78-5b40f6299bde
        [Fact]
        public void Related_PostsWithContentBlocks_AreReturnedAsPostInfoWithoutBlocks()
        {
            var spec = new RelatedPostsSpec(
                RelatedPostSeed.Published("Subject", Past, "Category X", "Tag A"),
                RelatedPostSeed.Published("Related 1", Past.AddDays(1), "Category X", "Tag A"),
                RelatedPostSeed.Published("Related 2", Past.AddDays(2), "Category X", "Tag A")).WithContentBlocks();

            var outcome = _dsl.RelatedPostsAsInfo(spec);

            Assert.Equal(200, outcome.Status);
            Assert.Equal(2, outcome.EntryProperties.Count);
            Assert.All(outcome.EntryProperties, properties =>
            {
                Assert.Contains("title", properties);
                Assert.DoesNotContain("blocks", properties);
            });
        }

        // AC-007
        // aura-scenario: Scenario: An unknown post id answers 404
        // aura-scenario: 2669d624-24c0-4594-ba71-83e93d2a62f5
        [Fact]
        public void Related_UnknownPostId_RespondsNotFound()
        {
            Assert.Equal(404, _dsl.RelatedPostsStatusForUnknownPost());
        }

        // AC-008
        // aura-scenario: Scenario: The related endpoint follows the same access rules as the other post endpoints
        // aura-scenario: 46136208-cbb8-4978-b801-0f8ed0b766e9
        [Fact]
        public void Related_AnonymousAccessDisabledAndCallerLacksPermission_RespondsUnauthorized()
        {
            var (status, _) = _dsl.RelatedPostsStatusForCaller(anonymousAllowed: false, callerHasPermission: false);

            Assert.Equal(401, status);
        }

        // AC-008
        // aura-scenario: Scenario: The related endpoint follows the same access rules as the other post endpoints
        [Fact]
        public void Related_CallerWithPermission_ReturnsTheRelatedPosts()
        {
            var (status, related) = _dsl.RelatedPostsStatusForCaller(anonymousAllowed: false, callerHasPermission: true);

            Assert.Equal(200, status);
            Assert.Equal(2, related);
        }
    }
}
