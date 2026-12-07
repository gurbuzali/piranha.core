// red-first stub — AC-006 (b674034d-883b-40ae-95f6-7f14bdaa0b4b)
// red-first stub — AC-008 (8d281e45-66b7-4338-ad8c-7c992fa803cd)
// red-first stub — AC-009 (c73bda33-1d92-4681-8781-5543338ba5e0)
// red-first stub — AC-010 (3019118e-ba8f-4b67-90ee-44b47a260fce)

using System;
using Piranha.Acceptance.Dsl;
using Piranha.Acceptance.Drivers;
using Xunit;

namespace Piranha.Acceptance.Features
{
    /// <summary>
    /// Visibility and access rules of the adjacent posts endpoint (AC-006, AC-008, AC-009, AC-010):
    /// GET api/post/adjacent/{id}.
    /// </summary>
    public class PostAdjacentAccessApiTests
    {
        private readonly AcceptanceDsl _dsl = new AcceptanceDsl(new LibraryDriver());

        private static readonly DateTime Past = new DateTime(2001, 1, 1);

        private static AdjacentPostsSpec MembersNeighbourSpec() =>
            new AdjacentPostsSpec(
                RelatedPostSeed.Published("Requested", Past, "Access"),
                RelatedPostSeed.Published("Members post", Past.AddDays(1), "Access").WithPermission(WebApiTestHost.MembersPermission),
                RelatedPostSeed.Published("Public later post", Past.AddDays(2), "Access"));

        // aura-scenario: Scenario: A post the caller may not see is skipped as a neighbour
        [Fact]
        public void Adjacent_NextPostRequiresAPermissionTheCallerLacks_IsSkipped()
        {
            var outcome = _dsl.AdjacentPostsAsCaller(MembersNeighbourSpec(), callerHasPermission: false);

            Assert.Equal(200, outcome.Status);
            Assert.Equal("Public later post", outcome.NextTitle);
        }

        // aura-scenario: Scenario: A post the caller may not see is skipped as a neighbour
        [Fact]
        public void Adjacent_NextPostRequiresAPermissionTheCallerHolds_IsReturned()
        {
            var outcome = _dsl.AdjacentPostsAsCaller(MembersNeighbourSpec(), callerHasPermission: true);

            Assert.Equal(200, outcome.Status);
            Assert.Equal("Members post", outcome.NextTitle);
        }

        // aura-scenario: Scenario: The endpoint answers 404 for an unknown id, a draft and a future-dated post
        [Fact]
        public void Adjacent_UnknownPostId_RespondsNotFound() =>
            AssertNotFoundNextToAVisibleControl(null);

        // aura-scenario: Scenario: The endpoint answers 404 for an unknown id, a draft and a future-dated post
        [Fact]
        public void Adjacent_DraftPost_RespondsNotFound() =>
            AssertNotFoundNextToAVisibleControl(RelatedPostSeed.Draft("Draft post", "Access"));

        // aura-scenario: Scenario: The endpoint answers 404 for an unknown id, a draft and a future-dated post
        [Fact]
        public void Adjacent_FutureDatedPost_RespondsNotFound() =>
            AssertNotFoundNextToAVisibleControl(RelatedPostSeed.FutureDated("Future post", "Access"));

        private void AssertNotFoundNextToAVisibleControl(RelatedPostSeed post)
        {
            var outcome = _dsl.AdjacentPostsStatusForPost(post);

            // Baseline: a visible post is served, so the 404 can only come from the endpoint's own visibility check.
            Assert.Equal(200, outcome.ControlStatus);
            Assert.Equal(404, outcome.Status);
        }

        // aura-scenario: Scenario: The endpoint applies the access check of the post list endpoint
        [Fact]
        public void Adjacent_AnonymousAccessOffAndCallerWithoutPermission_RespondsUnauthorized()
        {
            var (status, _) = _dsl.AdjacentPostsStatusForCaller(anonymousAllowed: false, callerHasPermission: false);

            Assert.Equal(401, status);
            Assert.Equal(_dsl.PostListStatusForCaller(anonymousAllowed: false, callerHasPermission: false).Status, status);
        }

        // aura-scenario: Scenario: The endpoint applies the access check of the post list endpoint
        [Fact]
        public void Adjacent_CallerWithPermission_ReturnsTheNeighbours()
        {
            var (status, neighbours) = _dsl.AdjacentPostsStatusForCaller(anonymousAllowed: false, callerHasPermission: true);

            Assert.Equal(200, status);
            Assert.Equal(2, neighbours);
            Assert.Equal(_dsl.PostListStatusForCaller(anonymousAllowed: false, callerHasPermission: true).Status, status);
        }

        // aura-scenario: Scenario: Existing api/post routes answer as before
        [Fact]
        public void ExistingRoutes_PublishedPost_AllAnswerOk()
        {
            var statuses = _dsl.PostApiRouteStatuses(RelatedPostSeed.Published("Route post", Past, "Access").WithSlug("adjacent-route-post"));

            Assert.Equal(AcceptanceDsl.PostApiRoutes.Length, statuses.Count);
            foreach (var route in AcceptanceDsl.PostApiRoutes)
            {
                Assert.True(statuses[route] == 200, "api/post/" + route + " answered " + statuses[route]);
            }

            var body = _dsl.PostApiListRouteBody(RelatedPostSeed.Published("Route post", Past, "Access").WithSlug("adjacent-route-post"));
            Assert.False(string.IsNullOrWhiteSpace(body), "The list route answered an empty body");
            using (var doc = System.Text.Json.JsonDocument.Parse(body))
            {
                Assert.Equal(System.Text.Json.JsonValueKind.Array, doc.RootElement.ValueKind);
                Assert.True(doc.RootElement.GetArrayLength() >= 1, "The list route listed no post");
            }
        }
    }
}
