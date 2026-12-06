using System;
using Piranha.Acceptance.Dsl;
using Piranha.Acceptance.Drivers;
using Xunit;

namespace Piranha.Acceptance.Features
{
    /// <summary>
    /// Submitting a comment through the Web API (AC-003 shape, AC-007 to AC-009, AC-011 to AC-014):
    /// POST api/post/comments/{postId} with a JSON body of author, email, url and body.
    /// A held comment is one the CommentsApprove setting does not approve: setting on approves new comments (201), setting off holds them (202).
    /// </summary>
    public class PostCommentsSubmitApiTests
    {
        private readonly AcceptanceDsl _dsl = new AcceptanceDsl(new LibraryDriver());

        private static readonly DateTime Past = new DateTime(2001, 1, 1);

        // A valid submit to a post with comments open: the baseline every refusal below is measured against, so a refusal
        // can only come from the endpoint's own check (without the endpoint the route falls through and answers 405 or another non-201).
        private void AssertValidSubmitIsAccepted()
        {
            var control = _dsl.SubmitPostComment(new PostCommentsSpec(), CommentSubmission.Valid());
            Assert.Equal(201, control.Status);
            Assert.Single(control.Stored);
        }

        // AC-003
        // aura-scenario: Scenario: A comment in a response shows only id, author, url, body and created
        // aura-scenario: ea252ad1-4eaf-40d5-83cc-86f407beecd0
        [Fact]
        public void Submit_ApprovedComment_ResponseShowsOnlyIdAuthorUrlBodyAndCreated()
        {
            var outcome = _dsl.SubmitPostComment(
                new PostCommentsSpec().WithCommentsApprove(true),
                CommentSubmission.Valid().From("203.0.113.7", "TestAgent/1.0"));

            Assert.Equal(201, outcome.Status);
            var stored = Assert.Single(outcome.Stored);
            Assert.NotNull(outcome.Response);
            Assert.Equal(new[] { "author", "body", "created", "id", "url" }, outcome.Response.Properties);
            Assert.Equal(stored.Id, outcome.Response.Id);
            Assert.Equal("Ada", outcome.Response.Author);
            Assert.Equal("https://example.org/ada", outcome.Response.Url);
            Assert.Equal("Nice post", outcome.Response.Body);
            Assert.Equal(stored.Created, outcome.Response.Created);
        }

        // AC-007
        // aura-scenario: Scenario: A submit answers 201 when approved and 202 when held
        // aura-scenario: f24651ac-886c-40b8-92be-7ae5efccd854
        [Fact]
        public void Submit_CommentThatIsApproved_AnswersCreatedWithTheSavedComment()
        {
            var outcome = _dsl.SubmitPostComment(new PostCommentsSpec().WithCommentsApprove(true), CommentSubmission.Valid());

            Assert.Equal(201, outcome.Status);
            var stored = Assert.Single(outcome.Stored);
            Assert.True(stored.IsApproved);
            Assert.NotNull(outcome.Response);
            Assert.Equal(stored.Id, outcome.Response.Id);
            Assert.Equal("Ada", outcome.Response.Author);
            Assert.Equal("Nice post", outcome.Response.Body);
        }

        // AC-007
        // aura-scenario: 2fef5206-afed-4cfe-9cc2-4f56ff668531
        [Fact]
        public void Submit_CommentThatIsHeld_AnswersAcceptedWithNoBodyAndStoresItNotApproved()
        {
            var outcome = _dsl.SubmitPostComment(new PostCommentsSpec().WithCommentsApprove(false), CommentSubmission.Valid());

            Assert.Equal(202, outcome.Status);
            Assert.True(string.IsNullOrEmpty(outcome.Body), "A held submit must answer with no body, got: " + outcome.Body);
            var stored = Assert.Single(outcome.Stored);
            Assert.False(stored.IsApproved);
            Assert.Equal("Ada", stored.Author);
        }

        // AC-008
        // aura-scenario: Scenario: A submit answers 400 for invalid input and saves nothing
        // aura-scenario: c1ae364a-182b-4838-a7b4-50e56041ea0e
        [Theory]
        [InlineData("missing author", "author", null)]
        [InlineData("empty author", "author", "")]
        [InlineData("missing email", "email", null)]
        [InlineData("empty email", "email", "")]
        [InlineData("invalid email", "email", "not-an-email")]
        [InlineData("missing body", "body", null)]
        [InlineData("empty body", "body", "")]
        public void Submit_MissingOrInvalidField_AnswersBadRequestAndSavesNothing(string caseName, string field, string value)
        {
            AssertValidSubmitIsAccepted();
            var submission = value == null ? CommentSubmission.Valid().Without(field) : CommentSubmission.Valid().With(field, value);

            var outcome = _dsl.SubmitPostComment(new PostCommentsSpec(), submission);

            Assert.True(outcome.Status == 400, caseName + " answered " + outcome.Status);
            Assert.Empty(outcome.Stored);
        }

        // AC-008
        // aura-scenario: 1e8fce33-dea7-4e96-bdae-87055e5f28b2
        [Theory]
        [InlineData("author", CommentSubmission.MaxAuthorLength)]
        [InlineData("email", CommentSubmission.MaxEmailLength)]
        [InlineData("url", CommentSubmission.MaxUrlLength)]
        public void Submit_FieldLongerThanTheModelAllows_AnswersBadRequestAndSavesNothing(string field, int limit)
        {
            AssertValidSubmitIsAccepted();
            var tooLong = field == "email"
                ? new string('a', limit - "@example.org".Length + 1) + "@example.org"
                : new string('x', limit + 1);

            var outcome = _dsl.SubmitPostComment(new PostCommentsSpec(), CommentSubmission.Valid().With(field, tooLong));

            Assert.Equal(400, outcome.Status);
            Assert.Empty(outcome.Stored);
        }

        // AC-009
        // aura-scenario: Scenario: A submit answers 403 when comments are disabled or closed
        // aura-scenario: 49b5b0d3-8c3a-46d5-92e8-051ccbd089ea
        [Fact]
        public void Submit_PostWithCommentsDisabled_AnswersForbiddenAndSavesNothing()
        {
            AssertValidSubmitIsAccepted();

            var outcome = _dsl.SubmitPostComment(new PostCommentsSpec().WithCommentsDisabled(), CommentSubmission.Valid());

            Assert.Equal(403, outcome.Status);
            Assert.Empty(outcome.Stored);
        }

        // AC-009
        // aura-scenario: 8c0ffa1b-550c-48c8-b51f-9a7befdc2e8b
        [Fact]
        public void Submit_PostWhoseCommentsClosedAfterOneDay_AnswersForbiddenAndSavesNothing()
        {
            AssertValidSubmitIsAccepted();

            // The post was published on a fixed date in 2001, so a one-day window closed long ago.
            var outcome = _dsl.SubmitPostComment(new PostCommentsSpec().WithCommentsClosedAfterDays(1), CommentSubmission.Valid());

            Assert.Equal(403, outcome.Status);
            Assert.Empty(outcome.Stored);
        }

        // AC-011
        // aura-scenario: Scenario: Server-owned fields in the request body are ignored
        // aura-scenario: 090e3520-a44a-4982-99e4-62ddf7b132d1
        [Fact]
        public void Submit_BodyCarryingIdCreatedIsApprovedUserIdAndContentId_IgnoresThemAll()
        {
            // Setting off holds new comments, so a forged isApproved: true would show if it were honoured.
            var outcome = _dsl.SubmitPostComment(
                new PostCommentsSpec().WithCommentsApprove(false),
                CommentSubmission.Valid().WithServerOwnedFields());

            Assert.Equal(202, outcome.Status);
            var stored = Assert.Single(outcome.Stored);
            Assert.NotEqual(CommentSubmission.ForgedId, stored.Id);
            Assert.NotEqual(Guid.Empty, stored.Id);
            Assert.True(stored.Created >= outcome.SubmitStarted.AddSeconds(-1) && stored.Created <= outcome.SubmitFinished.AddSeconds(1),
                "Created " + stored.Created.ToString("o") + " is not the submit time");
            Assert.False(stored.IsApproved);
            Assert.True(string.IsNullOrEmpty(stored.UserId), "UserId was " + stored.UserId);
            Assert.Equal(outcome.PostId, stored.ContentId);
            Assert.Equal(0, outcome.StoredOnOtherPost);
        }

        // AC-011
        [Fact]
        public void Submit_ApprovedBodyCarryingForgedFields_ResponseAndStoredCommentUseServerValues()
        {
            var outcome = _dsl.SubmitPostComment(
                new PostCommentsSpec().WithCommentsApprove(true),
                CommentSubmission.Valid().WithServerOwnedFields());

            Assert.Equal(201, outcome.Status);
            var stored = Assert.Single(outcome.Stored);
            Assert.NotEqual(CommentSubmission.ForgedId, stored.Id);
            Assert.Equal(stored.Id, outcome.Response.Id);
            Assert.NotEqual(CommentSubmission.ForgedCreated, outcome.Response.Created);
            Assert.True(string.IsNullOrEmpty(stored.UserId));
            Assert.Equal(outcome.PostId, stored.ContentId);
            Assert.Equal(0, outcome.StoredOnOtherPost);
        }

        private static PostCommentsSpec ThreeApprovedComments() =>
            new PostCommentsSpec(
                CommentSeed.Approved("Reader 1", Past.AddDays(1)),
                CommentSeed.Approved("Reader 2", Past.AddDays(2)),
                CommentSeed.Approved("Reader 3", Past.AddDays(3)));

        // AC-012
        // aura-scenario: Scenario: An approved submit raises the list total and CommentCount, a held one does not
        // aura-scenario: fcf1ecee-64f7-4f0f-9508-f2521d5f3c95
        [Fact]
        public void Submit_ApprovedCommentOnPostWithThree_ListTotalAndCommentCountAreFour()
        {
            var outcome = _dsl.SubmitPostComment(ThreeApprovedComments().WithCommentsApprove(true), CommentSubmission.Valid());

            Assert.Equal(201, outcome.Status);
            Assert.Equal(4, outcome.ListTotal);
            Assert.Equal(4, outcome.CommentCount);
        }

        // AC-012
        // aura-scenario: b4439143-4568-4cbc-a241-2f203ae821db
        [Fact]
        public void Submit_HeldCommentOnPostWithThree_ListTotalAndCommentCountStayThree()
        {
            var outcome = _dsl.SubmitPostComment(ThreeApprovedComments().WithCommentsApprove(false), CommentSubmission.Valid());

            Assert.Equal(202, outcome.Status);
            Assert.Equal(4, outcome.Stored.Count);
            Assert.Equal(3, outcome.ListTotal);
            Assert.Equal(3, outcome.CommentCount);
        }

        // AC-013
        // aura-scenario: Scenario: A submit stores the caller's IP address and user agent, and validation hooks apply
        // aura-scenario: f25538a3-31a5-403e-a53a-24fd1ca7e991
        [Fact]
        public void Submit_FromKnownIpAddressAndUserAgent_SavedCommentCarriesThem()
        {
            // The comment model does not persist these two fields (they exist for validation), so the observable
            // "stored" comment is the model the service saved, seen by an after-save hook.
            var outcome = _dsl.SubmitPostComment(
                new PostCommentsSpec(),
                CommentSubmission.Valid().From("203.0.113.7", "AcceptanceAgent/2.0"));

            Assert.Equal(201, outcome.Status);
            Assert.Equal(1, outcome.SaveCount);
            Assert.Equal("203.0.113.7", outcome.SavedIpAddress);
            Assert.Equal("AcceptanceAgent/2.0", outcome.SavedUserAgent);
        }

        // AC-013
        // aura-scenario: 70dcee4c-8f32-4da8-b21f-4ce4fa00b919
        [Fact]
        public void Submit_CommentRejectedByValidationHook_AnswersBadRequestAndSavesNothing()
        {
            AssertValidSubmitIsAccepted();

            var outcome = _dsl.SubmitPostComment(new PostCommentsSpec().WithRejectingValidationHook(), CommentSubmission.Valid());

            Assert.Equal(400, outcome.Status);
            Assert.Empty(outcome.Stored);
            Assert.Equal(0, outcome.SaveCount);
        }

        // AC-014
        // aura-scenario: Scenario: The manager's SaveCommentAsync still saves on any post
        // aura-scenario: 59032de3-7462-4307-977b-cbd5f6b9c6d1
        [Fact]
        public void ManagerSaveComment_DraftPost_SavesTheComment()
        {
            var outcome = _dsl.ManagerSavesComment(new PostCommentsSpec().AsDraft());

            var stored = Assert.Single(outcome.Stored);
            Assert.Equal(outcome.CommentId, stored.Id);
            Assert.Equal("Manager comment", stored.Author);
        }

        // AC-014
        [Fact]
        public void ManagerSaveComment_PostWithCommentsDisabled_SavesTheComment()
        {
            var outcome = _dsl.ManagerSavesComment(new PostCommentsSpec().WithCommentsDisabled());

            var stored = Assert.Single(outcome.Stored);
            Assert.Equal(outcome.CommentId, stored.Id);
            Assert.Equal("Manager comment", stored.Author);
        }
    }
}
