using System;
using Piranha.Acceptance.Dsl;
using Piranha.Acceptance.Drivers;
using Xunit;

namespace Piranha.Acceptance.Features
{
    /// <summary>
    /// The post page comment form (AC-010, AC-015), driven through the real SinglePostWithComments page model:
    /// a refused form answers 403 and saves nothing, a held comment shows the notice once after the redirect.
    /// </summary>
    public class PostCommentsPageTests
    {
        private readonly AcceptanceDsl _dsl = new AcceptanceDsl(new LibraryDriver());

        private static CommentSubmission Submission() => CommentSubmission.Valid().From("203.0.113.7", "TestAgent/1.0");

        // A submit to a post with comments open: the baseline every refusal below is measured against,
        // so a refusal can only come from the handler's own check.
        private void AssertOpenPostSubmitIsSaved()
        {
            var control = _dsl.SubmitCommentOnPostPage(new PostCommentsSpec(), Submission());
            Assert.Equal(302, control.Status);
            Assert.Equal(1, control.StoredCount);
        }

        // AC-010
        // aura-scenario: Scenario: The post page comment form is refused for closed or unpublished posts
        // aura-scenario: 57dfe3a6-f17e-4432-8bb1-bc8d9a79c53d
        [Fact]
        public void PostPage_CommentsDisabled_RefusesAndSavesNothing()
        {
            AssertOpenPostSubmitIsSaved();

            var outcome = _dsl.SubmitCommentOnPostPage(new PostCommentsSpec().WithCommentsDisabled(), Submission());

            Assert.Equal(403, outcome.Status);
            Assert.Equal(0, outcome.StoredCount);
        }

        // AC-010
        // aura-scenario: Scenario: The post page comment form is refused for closed or unpublished posts
        // aura-scenario: 57dfe3a6-f17e-4432-8bb1-bc8d9a79c53d
        [Fact]
        public void PostPage_CommentsClosed_RefusesAndSavesNothing()
        {
            AssertOpenPostSubmitIsSaved();

            // Published on a fixed past date, so one day after publication is long gone.
            var outcome = _dsl.SubmitCommentOnPostPage(new PostCommentsSpec().WithCommentsClosedAfterDays(1), Submission());

            Assert.Equal(403, outcome.Status);
            Assert.Equal(0, outcome.StoredCount);
        }

        // AC-010
        // aura-scenario: Scenario: The post page comment form is refused for closed or unpublished posts
        // aura-scenario: f70b72b9-60aa-4d3d-bc62-1310db10aabf
        [Fact]
        public void PostPage_PostNotPublished_RefusesAndSavesNothing()
        {
            AssertOpenPostSubmitIsSaved();

            var outcome = _dsl.SubmitCommentOnPostPage(new PostCommentsSpec().AsDraft(), Submission());

            Assert.Equal(403, outcome.Status);
            Assert.Equal(0, outcome.StoredCount);
        }

        // AC-015
        // aura-scenario: Scenario: A held comment shows a notice after the redirect
        // aura-scenario: 059937e3-0123-4684-ba77-66992205f85d
        [Fact]
        public void PostPage_HeldComment_ShowsNoticeOnceAfterTheRedirect()
        {
            var outcome = _dsl.SubmitCommentOnPostPage(new PostCommentsSpec().WithCommentsApprove(false), Submission());

            Assert.Equal(302, outcome.Status);
            Assert.Equal(1, outcome.StoredCount);
            Assert.True(outcome.HeldNoticeOnFirstView);
            Assert.False(outcome.HeldNoticeOnSecondView);
        }

        // AC-015
        // aura-scenario: Scenario: A held comment shows a notice after the redirect
        // aura-scenario: 19d7ecd4-97a9-4eba-b92a-f6da5b5df8a9
        [Fact]
        public void PostPage_ApprovedComment_ShowsNoNotice()
        {
            var outcome = _dsl.SubmitCommentOnPostPage(new PostCommentsSpec().WithCommentsApprove(true), Submission());

            Assert.Equal(302, outcome.Status);
            Assert.Equal(1, outcome.StoredCount);
            Assert.False(outcome.HeldNoticeOnFirstView);
            Assert.False(outcome.HeldNoticeOnSecondView);
        }
    }
}
