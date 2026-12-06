using System.Linq;
using Piranha.Acceptance.Dsl;
using Piranha.Acceptance.Drivers;
using Xunit;

namespace Piranha.Acceptance.Features
{
    /// <summary>
    /// Who may reach the comment endpoints of the post Web API and what the existing post routes answer (AC-006, AC-016, AC-017).
    /// AC-016 characterizes the routes as they answer today and passes from the start; AC-006 and AC-017 are red until the endpoints exist.
    /// </summary>
    public class PostCommentsAccessApiTests
    {
        private readonly AcceptanceDsl _dsl = new AcceptanceDsl(new LibraryDriver());

        // AC-006
        // aura-scenario: Scenario: Both endpoints answer 404 for unknown, draft, future-dated and permission-hidden posts
        // aura-scenario: a04fa3eb-1656-40c8-a0ff-804b89b089a4
        [Fact]
        public void Comments_UnknownDraftAndFutureDatedPosts_BothEndpointsAnswerNotFoundAndSaveNothing()
        {
            var outcomes = new[]
            {
                _dsl.PostCommentsStatusForPost(CommentTargetSpec.UnknownPost()),
                _dsl.PostCommentsStatusForPost(CommentTargetSpec.DraftPost()),
                _dsl.PostCommentsStatusForPost(CommentTargetSpec.FutureDatedPost())
            };

            Assert.All(outcomes, o => Assert.Equal(404, o.ListStatus));
            Assert.All(outcomes, o => Assert.Equal(404, o.SubmitStatus));
            Assert.All(outcomes, o => Assert.Equal(0, o.StoredComments));
        }

        // AC-006
        // aura-scenario: 70b68363-a853-48be-91bd-59aba5790ac7
        [Fact]
        public void Comments_PostRestrictedToAPermissionTheCallerLacks_AnswersTheSameNotFoundAsAMissingPost()
        {
            var unknown = _dsl.PostCommentsStatusForPost(CommentTargetSpec.UnknownPost());
            var hidden = _dsl.PostCommentsStatusForPost(CommentTargetSpec.PostRestrictedToMembers());

            Assert.Equal(404, hidden.ListStatus);
            Assert.Equal(404, hidden.SubmitStatus);
            Assert.Equal(unknown.ListStatus, hidden.ListStatus);
            Assert.Equal(unknown.SubmitStatus, hidden.SubmitStatus);
            Assert.Equal(0, hidden.StoredComments);
        }

        // AC-016
        // aura-scenario: Scenario: Existing api/post routes answer as before
        // aura-scenario: c903bd9c-c34c-4f26-b2c5-6de5eda9c5fe
        [Fact]
        public void PostApi_ExistingReadRoutes_AnswerAsBefore()
        {
            var outcome = _dsl.PostApiRouteStatuses(PostRoutesSpec.PublishedPost("route-check-post"));

            Assert.Equal(
                new[]
                {
                    "get by id=200",
                    "get by slug=200",
                    "info by id=200",
                    "info by slug=200",
                    "list=200",
                    "search=200",
                    "related=200"
                },
                outcome.Statuses.Select(s => s.Key + "=" + s.Value).ToArray());
        }

        // AC-017
        // aura-scenario: Scenario: Both endpoints apply the access check of the post list endpoint
        // aura-scenario: a8b5487d-ac36-419a-b114-4346c7071e53
        [Fact]
        public void Comments_AnonymousAccessOffAndCallerWithoutThePostsPermission_AreRefusedAsThePostListRefuses()
        {
            var outcome = _dsl.PostCommentsStatusForCaller(anonymousAllowed: false, callerHasPermission: false);

            Assert.Equal(401, outcome.PostList);
            Assert.Equal(outcome.PostList, outcome.List);
            Assert.Equal(outcome.PostList, outcome.Submit);
        }

        // AC-017
        // aura-scenario: a974a401-8061-44f7-a26f-5ac573d49882
        [Fact]
        public void Comments_AnonymousAccessOffAndCallerWithThePostsPermission_ListsTheComments()
        {
            var outcome = _dsl.PostCommentsStatusForCaller(anonymousAllowed: false, callerHasPermission: true);

            Assert.Equal(200, outcome.List);
            Assert.Equal(1, outcome.Listed);
        }
    }
}
