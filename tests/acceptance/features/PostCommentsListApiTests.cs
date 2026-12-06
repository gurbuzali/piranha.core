using System;
using Piranha.Acceptance.Dsl;
using Piranha.Acceptance.Drivers;
using Xunit;

namespace Piranha.Acceptance.Features
{
    /// <summary>
    /// Listing the approved comments of a post through the Web API (AC-001 to AC-005):
    /// GET api/post/comments/{postId}?index=0&amp;pageSize=10. Red until the endpoint exists.
    /// </summary>
    public class PostCommentsListApiTests
    {
        private static readonly string[] CommentProperties = { "author", "body", "created", "id", "url" };

        private readonly AcceptanceDsl _dsl = new AcceptanceDsl(new LibraryDriver());

        private static DateTime Day(int day) => new DateTime(2001, 1, day, 12, 0, 0);

        // AC-001
        // aura-scenario: Scenario: The list returns approved comments only, newest first
        // aura-scenario: 623961c2-642b-40ed-b4e7-cfbc4fd706ee
        [Fact]
        public void Comments_ApprovedAndHeldComments_ListsApprovedOnlyNewestFirst()
        {
            var spec = new PostCommentsSpec(
                CommentSeed.ApprovedOn("Alice", Day(1)),
                CommentSeed.ApprovedOn("Cara", Day(2)),
                CommentSeed.ApprovedOn("Bob", Day(3)),
                CommentSeed.HeldOn("Held", Day(4)));

            var outcome = _dsl.PostComments(spec);

            Assert.Equal(200, outcome.Status);
            Assert.Equal(3, outcome.Total);
            Assert.Equal(new[] { "Bob", "Cara", "Alice" }, outcome.Authors);
        }

        // AC-002
        // aura-scenario: Scenario: The list is paged and the total counts all approved comments
        // aura-scenario: cd880843-a062-4d73-9131-c456d74b50c0
        [Fact]
        public void Comments_ThirdPageOfTwentyFive_ReturnsFiveCommentsAndTheFullTotal()
        {
            var outcome = _dsl.PostComments(PostCommentsSpec.WithApprovedComments(25), index: 2, pageSize: 10);

            Assert.Equal(200, outcome.Status);
            Assert.Equal(5, outcome.Comments.Count);
            Assert.Equal(25, outcome.Total);
        }

        // AC-002
        // aura-scenario: 90cee27e-00fc-49b6-800b-7547c9e1227c
        [Fact]
        public void Comments_PagePastTheLast_ReturnsNoCommentsAndTheFullTotal()
        {
            var outcome = _dsl.PostComments(PostCommentsSpec.WithApprovedComments(25), index: 3, pageSize: 10);

            Assert.Equal(200, outcome.Status);
            Assert.Empty(outcome.Comments);
            Assert.Equal(25, outcome.Total);
        }

        // AC-003
        // aura-scenario: Scenario: A comment in a response shows only id, author, url, body and created
        // aura-scenario: fc0c2ac9-28a3-44f3-aa2a-fa39c2569927
        [Fact]
        public void Comments_CommentStoredWithPrivateDetails_ShowsOnlyIdAuthorUrlBodyAndCreated()
        {
            var created = Day(5);
            var spec = new PostCommentsSpec(
                CommentSeed.ApprovedOn("Dana", created).WithDetails("dana@example.org", "https://dana.example.org", "A fine post", "user-42"));

            var outcome = _dsl.PostComments(spec);

            Assert.Equal(200, outcome.Status);
            var comment = Assert.Single(outcome.Comments);
            Assert.Equal(CommentProperties, comment.Properties);
            Assert.NotNull(comment.Id);
            Assert.Equal("Dana", comment.Author);
            Assert.Equal("https://dana.example.org", comment.Url);
            Assert.Equal("A fine post", comment.Body);
            Assert.Equal(created, comment.Created);
        }

        // AC-003
        // aura-scenario: ea252ad1-4eaf-40d5-83cc-86f407beecd0
        [Fact]
        public void Comments_SubmittedApprovedComment_ReturnsOnlyIdAuthorUrlBodyAndCreated()
        {
            var outcome = _dsl.SubmitPostComment(SubmitSpec.OpenPost(), CommentSubmission.Valid());

            Assert.Equal(201, outcome.Status);
            Assert.NotNull(outcome.Comment);
            Assert.Equal(CommentProperties, outcome.Comment.Properties);
        }

        // AC-004
        // aura-scenario: Scenario: A post with comments disabled lists no comments
        // aura-scenario: aa8f834d-dee0-40e8-9cea-85fd57a6fe92
        [Fact]
        public void Comments_PostWithCommentsDisabledButApprovedCommentsStored_ListsNothing()
        {
            var spec = PostCommentsSpec.WithApprovedComments(3).WithCommentsDisabled();

            var outcome = _dsl.PostComments(spec);

            Assert.Equal(200, outcome.Status);
            Assert.Equal(0, outcome.Total);
            Assert.Empty(outcome.Comments);
        }

        // AC-005
        // aura-scenario: Scenario: The list defaults its page size and rejects invalid paging
        // aura-scenario: 1b013ef8-9ab2-4cf9-ae75-87a053afd433
        [Fact]
        public void Comments_NoPageSizeGiven_ReturnsTheConfiguredPageSize()
        {
            var spec = PostCommentsSpec.WithApprovedComments(25).UnderCommentsPageSize(10);

            var outcome = _dsl.PostComments(spec);

            Assert.Equal(200, outcome.Status);
            Assert.Equal(10, outcome.Comments.Count);
            Assert.Equal(25, outcome.Total);
        }

        // AC-005
        // aura-scenario: 15802f74-d33f-48f7-9cff-bd2f4e9cbda5
        [Fact]
        public void Comments_NegativeIndexOrPageSizeOutsideOneToHundred_AnswersBadRequest()
        {
            var spec = PostCommentsSpec.WithApprovedComments(1);

            // The first call is the control: valid paging is served, so a 400 below comes from the paging check.
            var statuses = new[]
            {
                _dsl.PostComments(spec, index: 0, pageSize: 100).Status,
                _dsl.PostComments(spec, index: -1).Status,
                _dsl.PostComments(spec, pageSize: 0).Status,
                _dsl.PostComments(spec, pageSize: 101).Status
            };

            Assert.Equal(new[] { 200, 400, 400, 400 }, statuses);
        }
    }
}
