using System;
using Piranha.Acceptance.Dsl;
using Piranha.Acceptance.Drivers;
using Xunit;

namespace Piranha.Acceptance.Features
{
    /// <summary>
    /// Visibility and access rules of the post comment endpoints (AC-006, AC-016, AC-017):
    /// GET and POST api/post/comments/{postId}.
    /// </summary>
    public class PostCommentsAccessApiTests
    {
        private readonly AcceptanceDsl _dsl = new AcceptanceDsl(new LibraryDriver());

        private static readonly DateTime Past = new DateTime(2001, 1, 1);

        private void AssertBothAnswerNotFound(RelatedPostSeed post)
        {
            var outcome = _dsl.PostCommentsStatusForPost(post);

            // Baseline: a visible post is served by both endpoints, so the 404s below can only come from the endpoints' own visibility check
            // (without the endpoints, GET falls through to api/post/{archiveId}/{slug} and answers 400, POST answers 405).
            Assert.Equal(200, outcome.ControlGet);
            Assert.Equal(201, outcome.ControlPost);

            Assert.Equal(404, outcome.Get);
            Assert.Equal(404, outcome.Post);
        }

        // AC-006
        // aura-scenario: Scenario: Both endpoints answer 404 for unknown, draft, future-dated and permission-hidden posts
        [Fact]
        public void Comments_UnknownPostId_BothEndpointsAnswerNotFound() => AssertBothAnswerNotFound(null);

        // AC-006
        // aura-scenario: Scenario: Both endpoints answer 404 for unknown, draft, future-dated and permission-hidden posts
        [Fact]
        public void Comments_DraftPost_BothEndpointsAnswerNotFound() =>
            AssertBothAnswerNotFound(RelatedPostSeed.Draft("Draft post", "Access"));

        // AC-006
        // aura-scenario: Scenario: Both endpoints answer 404 for unknown, draft, future-dated and permission-hidden posts
        [Fact]
        public void Comments_FutureDatedPost_BothEndpointsAnswerNotFound() =>
            AssertBothAnswerNotFound(RelatedPostSeed.FutureDated("Future post", "Access"));

        // AC-006
        // aura-scenario: Scenario: Both endpoints answer 404 for unknown, draft, future-dated and permission-hidden posts
        [Fact]
        public void Comments_PublishedPostWithPermissionTheCallerLacks_BothEndpointsAnswerNotFound() =>
            AssertBothAnswerNotFound(RelatedPostSeed.Published("Members post", Past, "Access").WithPermission(WebApiTestHost.MembersPermission));

        // AC-016
        // aura-scenario: Scenario: Existing api/post routes answer as before
        [Fact]
        public void ExistingRoutes_PublishedPost_AllAnswerOk()
        {
            var statuses = _dsl.PostApiRouteStatuses(RelatedPostSeed.Published("Route post", Past, "Access").WithSlug("route-post"));

            Assert.Equal(AcceptanceDsl.PostApiRoutes.Length, statuses.Count);
            foreach (var route in AcceptanceDsl.PostApiRoutes)
            {
                Assert.True(statuses[route] == 200, "api/post/" + route + " answered " + statuses[route]);
            }
        }

        // AC-017
        // aura-scenario: Scenario: Both endpoints apply the access check of the post list endpoint
        [Fact]
        public void Comments_AnonymousAccessOffAndCallerWithoutPermission_BothEndpointsAnswerUnauthorizedLikeList()
        {
            var statuses = _dsl.PostCommentsStatusForCaller(anonymousAllowed: false, callerHasPermission: false);

            Assert.Equal(401, statuses.List);
            Assert.Equal(401, statuses.CommentsGet);
            Assert.Equal(401, statuses.CommentsPost);
        }

        // AC-017
        // aura-scenario: Scenario: Both endpoints apply the access check of the post list endpoint
        [Fact]
        public void Comments_AnonymousAccessOffAndCallerWithPermission_ListsComments()
        {
            var statuses = _dsl.PostCommentsStatusForCaller(anonymousAllowed: false, callerHasPermission: true);

            Assert.Equal(200, statuses.List);
            Assert.Equal(200, statuses.CommentsGet);
            Assert.Equal(201, statuses.CommentsPost);
        }
    }
}
