using System;
using System.Linq;
using Piranha.Acceptance.Dsl;
using Piranha.Acceptance.Drivers;
using Xunit;

namespace Piranha.Acceptance.Features
{
    /// <summary>
    /// Listing the approved comments of a post through the Web API (AC-001 to AC-005):
    /// GET api/post/comments/{postId}?index=0&amp;pageSize=10.
    /// </summary>
    public class PostCommentsListApiTests
    {
        private readonly AcceptanceDsl _dsl = new AcceptanceDsl(new LibraryDriver());

        private static readonly DateTime Past = new DateTime(2001, 1, 1);

        private static CommentSeed[] NumberedApprovedComments(int count) =>
            Enumerable.Range(1, count).Select(i => CommentSeed.Approved("Reader " + i.ToString("D2"), Past.AddDays(i))).ToArray();

        // AC-001
        // aura-scenario: Scenario: The list returns approved comments only, newest first
        // aura-scenario: 623961c2-642b-40ed-b4e7-cfbc4fd706ee
        [Fact]
        public void List_ThreeApprovedCommentsAndOneHeld_ReturnsTheApprovedOnesNewestFirst()
        {
            var post = new PostCommentsSpec(
                CommentSeed.Approved("Oldest", Past.AddDays(1)),
                CommentSeed.Held("Held", Past.AddDays(4)),
                CommentSeed.Approved("Newest", Past.AddDays(3)),
                CommentSeed.Approved("Middle", Past.AddDays(2)));

            var outcome = _dsl.PostComments(post);

            Assert.Equal(200, outcome.Status);
            Assert.Equal(3, outcome.Total);
            Assert.Equal(new[] { "Newest", "Middle", "Oldest" }, outcome.Comments.Select(c => c.Author));
            Assert.Equal(new[] { outcome.SeededIds[2], outcome.SeededIds[3], outcome.SeededIds[0] }, outcome.Comments.Select(c => c.Id));
        }

        // AC-002
        // aura-scenario: Scenario: The list is paged and the total counts all approved comments
        // aura-scenario: cd880843-a062-4d73-9131-c456d74b50c0
        [Fact]
        public void ThirdPageOfTen_PostWithTwentyFiveApprovedComments_ReturnsTheFiveOldestAndTotalTwentyFive()
        {
            var post = new PostCommentsSpec(NumberedApprovedComments(25));

            var outcome = _dsl.PostComments(post, index: 2, pageSize: 10);

            Assert.Equal(200, outcome.Status);
            Assert.Equal(25, outcome.Total);
            Assert.Equal(outcome.SeededIds.Take(5).Reverse().ToList(), outcome.Comments.Select(c => c.Id).ToList());
        }

        // AC-002
        // aura-scenario: 90cee27e-00fc-49b6-800b-7547c9e1227c
        [Fact]
        public void PagePastTheEnd_PostWithTwentyFiveApprovedComments_ReturnsNoCommentsAndTotalTwentyFive()
        {
            var post = new PostCommentsSpec(NumberedApprovedComments(25));

            var outcome = _dsl.PostComments(post, index: 3, pageSize: 10);

            Assert.Equal(200, outcome.Status);
            Assert.Equal(25, outcome.Total);
            Assert.Empty(outcome.Comments);
        }

        // AC-003
        // aura-scenario: Scenario: A comment in a response shows only id, author, url, body and created
        // aura-scenario: fc0c2ac9-28a3-44f3-aa2a-fa39c2569927
        [Fact]
        public void ListedComment_StoredWithEmailUserIdIpAddressAndUserAgent_ShowsOnlyIdAuthorUrlBodyAndCreated()
        {
            var created = new DateTime(2001, 2, 3, 4, 5, 6);
            var post = new PostCommentsSpec(
                CommentSeed.Approved("Ada", created)
                    .WithBodyAndUrl("Nice post", "https://example.org/ada")
                    .WithPrivateFields("ada@example.org", "user-42", "203.0.113.7", "TestAgent/1.0"));

            var outcome = _dsl.PostComments(post);

            Assert.Equal(200, outcome.Status);
            var comment = Assert.Single(outcome.Comments);
            Assert.Equal(new[] { "author", "body", "created", "id", "url" }, comment.Properties);
            Assert.Equal(outcome.SeededIds[0], comment.Id);
            Assert.Equal("Ada", comment.Author);
            Assert.Equal("https://example.org/ada", comment.Url);
            Assert.Equal("Nice post", comment.Body);
            Assert.Equal(created, comment.Created);
        }

        // AC-004
        // aura-scenario: Scenario: A post with comments disabled lists no comments
        // aura-scenario: aa8f834d-dee0-40e8-9cea-85fd57a6fe92
        [Fact]
        public void List_PostWithCommentsDisabledButApprovedCommentsStored_ReturnsTotalZeroAndNoComments()
        {
            var post = new PostCommentsSpec(NumberedApprovedComments(3)).WithCommentsDisabled();

            var outcome = _dsl.PostComments(post);

            Assert.Equal(200, outcome.Status);
            Assert.Equal(0, outcome.Total);
            Assert.Empty(outcome.Comments);
        }

        // AC-005
        // aura-scenario: Scenario: The list defaults its page size and rejects invalid paging
        // aura-scenario: 1b013ef8-9ab2-4cf9-ae75-87a053afd433
        [Fact]
        public void ListWithoutPageSize_CommentsPageSizeTenAndTwentyFiveApprovedComments_ReturnsTheTenNewest()
        {
            var post = new PostCommentsSpec(NumberedApprovedComments(25)).WithPageSizeSetting(10);

            var outcome = _dsl.PostComments(post);

            Assert.Equal(200, outcome.Status);
            Assert.Equal(25, outcome.Total);
            Assert.Equal(outcome.SeededIds.Skip(15).Reverse().ToList(), outcome.Comments.Select(c => c.Id).ToList());
        }

        // AC-005
        // aura-scenario: 15802f74-d33f-48f7-9cff-bd2f4e9cbda5
        [Theory]
        [InlineData(-1, null)]
        [InlineData(null, 0)]
        [InlineData(null, 101)]
        public void List_InvalidPaging_RespondsBadRequest(int? index, int? pageSize)
        {
            var post = new PostCommentsSpec(NumberedApprovedComments(2));

            // Without the endpoint the route falls through to api/post/{archiveId}/{slug}, which also answers 400:
            // a valid request must be served first so the 400 below can only come from the paging check.
            Assert.Equal(200, _dsl.PostComments(post).Status);

            var outcome = _dsl.PostComments(post, index, pageSize);

            Assert.Equal(400, outcome.Status);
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
    }
}
