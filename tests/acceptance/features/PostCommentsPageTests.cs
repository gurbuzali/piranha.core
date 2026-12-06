using System.Linq;
using Piranha.Acceptance.Dsl;
using Piranha.Acceptance.Drivers;
using Xunit;

namespace Piranha.Acceptance.Features
{
    /// <summary>
    /// The comment form of the post page (AC-010, AC-015): the real SinglePostWithComments page model runs over the host's
    /// services; only the HTTP context and the TempData store are stand-ins. Red until the handler applies the comment rule
    /// and the page model exposes the held-comment flag.
    /// </summary>
    public class PostCommentsPageTests
    {
        private readonly AcceptanceDsl _dsl = new AcceptanceDsl(new LibraryDriver());

        // AC-010
        // aura-scenario: Scenario: The post page comment form is refused for closed or unpublished posts
        // aura-scenario: 57dfe3a6-f17e-4432-8bb1-bc8d9a79c53d
        [Fact]
        public void PostPage_CommentsDisabledOrClosed_RefusesTheFormAndSavesNothing()
        {
            var outcomes = new[]
            {
                _dsl.SubmitCommentOnPostPage(SubmitSpec.OpenPost().WithCommentsDisabled(), CommentSubmission.Valid()),
                _dsl.SubmitCommentOnPostPage(SubmitSpec.OpenPost().WithCommentsClosedAfterOneDay(), CommentSubmission.Valid())
            };

            Assert.All(outcomes, o => Assert.Equal(403, o.Status));
            Assert.All(outcomes, o => Assert.Equal(0, o.StoredComments));
        }

        // AC-010
        // aura-scenario: f70b72b9-60aa-4d3d-bc62-1310db10aabf
        [Fact]
        public void PostPage_PostNotPublished_RefusesTheFormAndSavesNothing()
        {
            var outcome = _dsl.SubmitCommentOnPostPage(SubmitSpec.OpenPost().AsDraft(), CommentSubmission.Valid());

            Assert.Equal(403, outcome.Status);
            Assert.Equal(0, outcome.StoredComments);
        }

        // AC-015
        // aura-scenario: Scenario: A held comment shows a notice after the redirect
        // aura-scenario: 059937e3-0123-4684-ba77-66992205f85d
        [Fact]
        public void PostPage_CommentHeldForApproval_ShowsTheNoticeOnceAfterTheRedirect()
        {
            var outcome = _dsl.SubmitCommentOnPostPage(SubmitSpec.OpenPost().HoldingNewComments(), CommentSubmission.Valid());

            Assert.Equal(302, outcome.Status);
            Assert.Equal(1, outcome.StoredComments);
            Assert.True(outcome.FlagExposed);
            Assert.True(outcome.HeldAfterRedirect);
            Assert.False(outcome.HeldAfterRefresh);
        }

        // AC-015
        // aura-scenario: 19d7ecd4-97a9-4eba-b92a-f6da5b5df8a9
        [Fact]
        public void PostPage_CommentApproved_ShowsTheCommentAndNoNotice()
        {
            var outcome = _dsl.SubmitCommentOnPostPage(SubmitSpec.OpenPost(), CommentSubmission.Valid());

            Assert.Equal(302, outcome.Status);
            Assert.Equal(1, outcome.CommentsShown);
            Assert.True(outcome.FlagExposed);
            Assert.False(outcome.HeldAfterRedirect);
        }
    }
}
