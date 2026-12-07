using System;
using Piranha.Acceptance.Dsl;
using Piranha.Acceptance.Drivers;
using Xunit;

namespace Piranha.Acceptance.Features
{
    /// <summary>
    /// Visibility and access rules of the adjacent posts endpoint (AC-006, AC-008 to AC-010): GET api/post/adjacent/{id}.
    /// </summary>
    public class PostAdjacentAccessApiTests
    {
        private readonly AcceptanceDsl _dsl = new AcceptanceDsl(new LibraryDriver());

        private static readonly DateTime Jan1 = new DateTime(2001, 1, 1);
        private static readonly DateTime Jan5 = new DateTime(2001, 1, 5);
        private static readonly DateTime Jan10 = new DateTime(2001, 1, 10);

        private static AdjacentPostsSpec RestrictedMiddleSpec() => new AdjacentPostsSpec(
            RelatedPostSeed.Published("1 Jan post", Jan1, "News"),
            RelatedPostSeed.Published("Members post", Jan5, "News").WithPermission(WebApiTestHost.MembersPermission),
            RelatedPostSeed.Published("10 Jan post", Jan10, "News"));

        private void AssertNotFoundWhileControlIsServed(RelatedPostSeed post)
        {
            var statuses = _dsl.AdjacentPostsStatusForPost(post);

            // Baseline: a visible post is served, so the 404 below can only come from the endpoint's own visibility check
            // (without the endpoint, the route falls through to api/post/{archiveId}/{slug} and answers 400).
            Assert.Equal(200, statuses.Control);
            Assert.Equal(404, statuses.Target);
        }

        // AC-006
        // aura-scenario: Scenario: A post the caller may not see is skipped as a neighbour
        // aura-scenario: 186eb2ea-8109-481f-87ed-c7535fca614a
        [Fact]
        public void Adjacent_PostWithPermissionTheCallerLacks_IsSkippedAsANeighbour()
        {
            var outcome = _dsl.AdjacentPostsAsCaller(RestrictedMiddleSpec(), callerHasPermission: false);

            Assert.Equal(200, outcome.Of("1 Jan post").Status);
            Assert.Equal("10 Jan post", outcome.Of("1 Jan post").Next?.Title);
            Assert.Equal("1 Jan post", outcome.Of("10 Jan post").Previous?.Title);
            Assert.Equal(404, outcome.Of("Members post").Status);
        }

        // AC-006
        // aura-scenario: Scenario: A post the caller may not see is skipped as a neighbour
        // aura-scenario: cb024e9b-d7d4-4526-b4ce-12fd109e95e8
        [Fact]
        public void Adjacent_PostWithPermissionTheCallerHolds_IsReturnedAsANeighbour()
        {
            var outcome = _dsl.AdjacentPostsAsCaller(RestrictedMiddleSpec(), callerHasPermission: true);

            Assert.Equal(200, outcome.Of("1 Jan post").Status);
            Assert.Equal("Members post", outcome.Of("1 Jan post").Next?.Title);
            Assert.Equal("Members post", outcome.Of("10 Jan post").Previous?.Title);
        }

        // AC-008
        // aura-scenario: Scenario: The endpoint answers 404 for an unknown id, a draft and a future-dated post
        // aura-scenario: 6d27bca1-8686-450d-a5ec-d58074e80e0c
        [Fact]
        public void Adjacent_UnknownPostId_AnswersNotFound() => AssertNotFoundWhileControlIsServed(null);

        // AC-008
        // aura-scenario: Scenario: The endpoint answers 404 for an unknown id, a draft and a future-dated post
        // aura-scenario: 6d27bca1-8686-450d-a5ec-d58074e80e0c
        [Fact]
        public void Adjacent_DraftPost_AnswersNotFound() =>
            AssertNotFoundWhileControlIsServed(RelatedPostSeed.Draft("Draft post", "Access"));

        // AC-008
        // aura-scenario: Scenario: The endpoint answers 404 for an unknown id, a draft and a future-dated post
        // aura-scenario: 6d27bca1-8686-450d-a5ec-d58074e80e0c
        [Fact]
        public void Adjacent_FutureDatedPost_AnswersNotFound() =>
            AssertNotFoundWhileControlIsServed(RelatedPostSeed.FutureDated("Future post", "Access"));

        // AC-009
        // aura-scenario: Scenario: The endpoint applies the access check of the post list endpoint
        // aura-scenario: a15b92ff-2e17-4d7f-ba5b-f87b970f3f12
        [Fact]
        public void Adjacent_AnonymousAccessOffAndCallerWithoutPermission_AnswersUnauthorizedLikeList()
        {
            var statuses = _dsl.AdjacentPostsStatusForCaller(anonymousAllowed: false, callerHasPermission: false);

            Assert.Equal(401, statuses.List);
            Assert.Equal(401, statuses.Adjacent);
        }

        // AC-009
        // aura-scenario: Scenario: The endpoint applies the access check of the post list endpoint
        // aura-scenario: 05aa48b9-c878-4368-b699-c5d562b938a2
        [Fact]
        public void Adjacent_AnonymousAccessOffAndCallerWithPermission_ReturnsTheNeighbours()
        {
            var statuses = _dsl.AdjacentPostsStatusForCaller(anonymousAllowed: false, callerHasPermission: true);

            Assert.Equal(200, statuses.List);
            Assert.Equal(200, statuses.Adjacent);
        }

        // AC-010
        // aura-scenario: Scenario: Existing api/post routes answer as before
        // aura-scenario: 43663827-2aee-4a8a-acfd-5feedda85852
        [Fact]
        public void ExistingRoutes_PublishedPost_StillAnswerOk()
        {
            var statuses = _dsl.PostApiRouteStatuses(RelatedPostSeed.Published("Route post", Jan1, "Access").WithSlug("route-post"));

            Assert.Equal(AcceptanceDsl.PostApiRoutes.Length, statuses.Count);
            foreach (var route in AcceptanceDsl.PostApiRoutes)
            {
                Assert.True(statuses[route] == 200, "api/post/" + route + " answered " + statuses[route]);
            }
        }
    }
}
