using System;
using System.Linq;
using Piranha.Acceptance.Dsl;
using Piranha.Acceptance.Drivers;
using Xunit;

namespace Piranha.Acceptance.Features
{
    /// <summary>
    /// Submitting a comment to a post through the Web API (AC-007 to AC-009, AC-011 to AC-014):
    /// POST api/post/comments/{postId}. Red until the endpoint exists, except AC-014, which characterizes the manager's save and passes from the start.
    /// </summary>
    public class PostCommentsSubmitApiTests
    {
        private const string AgentName = "AcceptanceAgent/1.0";

        private readonly AcceptanceDsl _dsl = new AcceptanceDsl(new LibraryDriver());

        // AC-007
        // aura-scenario: Scenario: A submit answers 201 when approved and 202 when held
        // aura-scenario: f24651ac-886c-40b8-92be-7ae5efccd854
        [Fact]
        public void Submit_NewCommentsApprovedAtOnce_AnswersCreatedWithTheSavedComment()
        {
            var outcome = _dsl.SubmitPostComment(SubmitSpec.OpenPost(), CommentSubmission.Valid());

            Assert.Equal(201, outcome.Status);
            Assert.NotNull(outcome.Comment);
            Assert.NotNull(outcome.Comment.Id);
            Assert.Equal("Eve", outcome.Comment.Author);
            Assert.Equal("Nice post", outcome.Comment.Body);
            var stored = Assert.Single(outcome.Stored);
            Assert.True(stored.IsApproved);
            Assert.Equal(outcome.Comment.Id, stored.Id);
        }

        // AC-003
        // aura-scenario: ea252ad1-4eaf-40d5-83cc-86f407beecd0
        [Fact]
        public void Submit_ApprovedComment_ReturnsOnlyIdAuthorUrlBodyAndCreated()
        {
            var outcome = _dsl.SubmitPostComment(SubmitSpec.OpenPost(), CommentSubmission.Valid());

            Assert.Equal(201, outcome.Status);
            Assert.NotNull(outcome.Comment);
            Assert.Equal(new[] { "author", "body", "created", "id", "url" }, outcome.Comment.Properties);
        }

        // AC-007
        // aura-scenario: 2fef5206-afed-4cfe-9cc2-4f56ff668531
        [Fact]
        public void Submit_NewCommentsHeldForApproval_AnswersAcceptedWithNoBodyAndStoresTheCommentHeld()
        {
            var outcome = _dsl.SubmitPostComment(SubmitSpec.OpenPost().HoldingNewComments(), CommentSubmission.Valid());

            Assert.Equal(202, outcome.Status);
            Assert.True(string.IsNullOrWhiteSpace(outcome.ResponseBody));
            var stored = Assert.Single(outcome.Stored);
            Assert.False(stored.IsApproved);
        }

        // AC-008
        // aura-scenario: Scenario: A submit answers 400 for invalid input and saves nothing
        // aura-scenario: c1ae364a-182b-4838-a7b4-50e56041ea0e
        [Fact]
        public void Submit_MissingAuthorMissingOrInvalidEmailOrEmptyBody_AnswersBadRequestAndSavesNothing()
        {
            var submissions = new[]
            {
                CommentSubmission.Valid().Without("author"),
                CommentSubmission.Valid().Without("email"),
                CommentSubmission.Valid().With("email", "not-an-email"),
                CommentSubmission.Valid().Without("body"),
                CommentSubmission.Valid().With("body", string.Empty)
            };

            var outcomes = submissions.Select(s => _dsl.SubmitPostComment(SubmitSpec.OpenPost(), s)).ToList();

            Assert.All(outcomes, o => Assert.Equal(400, o.Status));
            Assert.All(outcomes, o => Assert.Empty(o.Stored));
        }

        // AC-008
        // aura-scenario: 1e8fce33-dea7-4e96-bdae-87055e5f28b2
        [Fact]
        public void Submit_AuthorEmailOrUrlLongerThanTheModelLimit_AnswersBadRequestAndSavesNothing()
        {
            var submissions = new[]
            {
                CommentSubmission.Valid().With("author", new string('a', 129)),
                CommentSubmission.Valid().With("email", new string('e', 120) + "@example.org"),
                CommentSubmission.Valid().With("url", "https://example.org/" + new string('u', 240))
            };

            var outcomes = submissions.Select(s => _dsl.SubmitPostComment(SubmitSpec.OpenPost(), s)).ToList();

            Assert.All(outcomes, o => Assert.Equal(400, o.Status));
            Assert.All(outcomes, o => Assert.Empty(o.Stored));
        }

        // AC-009
        // aura-scenario: Scenario: A submit answers 403 when comments are disabled or closed
        // aura-scenario: 49b5b0d3-8c3a-46d5-92e8-051ccbd089ea
        [Fact]
        public void Submit_PostWithCommentsDisabled_AnswersForbiddenAndSavesNothing()
        {
            var outcome = _dsl.SubmitPostComment(SubmitSpec.OpenPost().WithCommentsDisabled(), CommentSubmission.Valid());

            Assert.Equal(403, outcome.Status);
            Assert.Empty(outcome.Stored);
        }

        // AC-009
        // aura-scenario: 8c0ffa1b-550c-48c8-b51f-9a7befdc2e8b
        [Fact]
        public void Submit_PostWhoseCommentsClosedAfterTheConfiguredDays_AnswersForbiddenAndSavesNothing()
        {
            var outcome = _dsl.SubmitPostComment(SubmitSpec.OpenPost().WithCommentsClosedAfterOneDay(), CommentSubmission.Valid());

            Assert.Equal(403, outcome.Status);
            Assert.Empty(outcome.Stored);
        }

        // AC-011
        // aura-scenario: Scenario: Server-owned fields in the request body are ignored
        // aura-scenario: 090e3520-a44a-4982-99e4-62ddf7b132d1
        [Fact]
        public void Submit_BodyCarriesServerOwnedFields_TheSavedCommentIgnoresThem()
        {
            var forgedId = Guid.NewGuid();
            var otherPost = Guid.NewGuid();
            var submission = CommentSubmission.Valid()
                .With("id", forgedId)
                .With("created", new DateTime(2000, 1, 1, 12, 0, 0))
                .With("isApproved", true)
                .With("userId", "forged-user")
                .With("contentId", otherPost);
            var sentAt = DateTime.Now;

            // The setting holds new comments, so a stored approval would mean the forged isApproved won.
            var outcome = _dsl.SubmitPostComment(SubmitSpec.OpenPost().HoldingNewComments(), submission);

            Assert.Equal(202, outcome.Status);
            var stored = Assert.Single(outcome.Stored);
            Assert.NotEqual(forgedId, stored.Id);
            Assert.NotEqual(Guid.Empty, stored.Id);
            Assert.InRange(stored.Created, sentAt.AddDays(-1), sentAt.AddDays(1));
            Assert.False(stored.IsApproved);
            Assert.Null(stored.UserId);
            Assert.Equal(outcome.PostId, stored.PostId);
        }

        // AC-012
        // aura-scenario: Scenario: An approved submit raises the list total and CommentCount, a held one does not
        // aura-scenario: fcf1ecee-64f7-4f0f-9508-f2521d5f3c95
        [Fact]
        public void Submit_ApprovedComment_RaisesTheListTotalAndTheCommentCountByOne()
        {
            var outcome = _dsl.SubmitPostComment(SubmitSpec.OpenPost().WithApprovedComments(3), CommentSubmission.Valid());

            Assert.Equal(201, outcome.Status);
            Assert.Equal(4, outcome.ListTotal);
            Assert.Equal(4, outcome.CommentCount);
        }

        // AC-012
        // aura-scenario: b4439143-4568-4cbc-a241-2f203ae821db
        [Fact]
        public void Submit_HeldComment_ChangesNeitherTheListTotalNorTheCommentCount()
        {
            var outcome = _dsl.SubmitPostComment(
                SubmitSpec.OpenPost().HoldingNewComments().WithApprovedComments(3),
                CommentSubmission.Valid());

            Assert.Equal(202, outcome.Status);
            Assert.Equal(3, outcome.ListTotal);
            Assert.Equal(3, outcome.CommentCount);
        }

        // AC-013
        // aura-scenario: Scenario: A submit stores the caller's IP address and user agent, and validation hooks apply
        // aura-scenario: f25538a3-31a5-403e-a53a-24fd1ca7e991
        // The stored comment entity has no IP address or user agent column (no schema change is in scope), so the values
        // are observed on the comment the validation hook receives, which is the model that is saved.
        [Fact]
        public void Submit_FromAKnownAddressAndUserAgent_TheValidatedCommentCarriesThem()
        {
            var outcome = _dsl.SubmitPostComment(
                SubmitSpec.OpenPost().WithHook(ValidationHook.Recording),
                CommentSubmission.Valid().SentFrom(AgentName));

            Assert.Equal(201, outcome.Status);
            Assert.True(outcome.HookSeen);
            Assert.Equal(WebApiTestHost.KnownRemoteAddress, outcome.HookIpAddress);
            Assert.Equal(AgentName, outcome.HookUserAgent);
        }

        // AC-013
        // aura-scenario: 70dcee4c-8f32-4da8-b21f-4ce4fa00b919
        [Fact]
        public void Submit_ValidationHookRejectsTheComment_AnswersBadRequestAndSavesNothing()
        {
            var outcome = _dsl.SubmitPostComment(
                SubmitSpec.OpenPost().WithHook(ValidationHook.Rejecting),
                CommentSubmission.Valid());

            Assert.Equal(400, outcome.Status);
            Assert.True(outcome.HookSeen);
            Assert.Empty(outcome.Stored);
        }

        // AC-014
        // aura-scenario: Scenario: The manager's SaveCommentAsync still saves on any post
        // aura-scenario: 59032de3-7462-4307-977b-cbd5f6b9c6d1
        [Fact]
        public void ManagerSave_DraftPostAndPostWithCommentsDisabled_StillSavesTheComment()
        {
            var outcomes = new[]
            {
                _dsl.ManagerSavesComment(SubmitSpec.OpenPost().AsDraft()),
                _dsl.ManagerSavesComment(SubmitSpec.OpenPost().WithCommentsDisabled())
            };

            Assert.All(outcomes, o => Assert.Null(o.Error));
            Assert.All(outcomes, o => Assert.Single(o.Stored));
        }
    }
}
