/*
 * Copyright (c) .NET Foundation and Contributors
 *
 * This software may be modified and distributed under the terms
 * of the MIT license. See the LICENSE file for details.
 *
 * https://github.com/piranhacms/piranha.core
 *
 */

using System.Net;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Piranha.AspNetCore.Models;
using Piranha.AspNetCore.Services;
using Piranha.AttributeBuilder;
using Piranha.Models;
using Xunit;

namespace Piranha.Tests.AspNetCore;

/// <summary>
/// Runs the comment form handler and the page of a single post against the real post
/// service on the test database; only the model loader, the HTTP context and the
/// TempData store are faked.
/// </summary>
[Collection("Integration tests")]
public class SinglePostWithCommentsTests : BaseTestsAsync
{
    private const string Permalink = "/blog/commented-post";

    private readonly Guid SITE_ID = Guid.NewGuid();
    private readonly Guid BLOG_ID = Guid.NewGuid();

    [PageType(Title = "Commented Blog", IsArchive = true)]
    public class CommentedBlogPage : Piranha.Models.Page<CommentedBlogPage> { }

    [PostType(Title = "Commented Post")]
    public class CommentedPost : Piranha.Models.Post<CommentedPost> { }

    private class FakeLoader : IModelLoader
    {
        public Task<T> GetPageAsync<T>(Guid id, ClaimsPrincipal user, bool draft = false) where T : PageBase
            => Task.FromResult(Activator.CreateInstance<T>());

        public Task<T> GetPostAsync<T>(Guid id, ClaimsPrincipal user, bool draft = false) where T : PostBase
        {
            var post = Activator.CreateInstance<T>();
            post.Id = id;
            post.Permalink = Permalink;
            return Task.FromResult(post);
        }
    }

    private class MemoryTempDataProvider : ITempDataProvider
    {
        public IDictionary<string, object> LoadTempData(HttpContext context) => new Dictionary<string, object>();

        public void SaveTempData(HttpContext context, IDictionary<string, object> values) { }
    }

    private class TestPage : SinglePostWithComments<CommentedPost>
    {
        public TestPage(IApi api) : base(api, new FakeLoader()) { }
    }

    public override async Task InitializeAsync()
    {
        using (var api = CreateApi())
        {
            Piranha.App.Init(api);

            new ContentTypeBuilder(api).AddType(typeof(CommentedBlogPage)).AddType(typeof(CommentedPost)).Build();

            await api.Sites.SaveAsync(new Site { Id = SITE_ID, Title = "Comment Page Site", InternalId = "CommentPageSite" + SITE_ID, IsDefault = true });

            var blog = await CommentedBlogPage.CreateAsync(api);
            blog.Id = BLOG_ID;
            blog.SiteId = SITE_ID;
            blog.Title = "Blog";
            await api.Pages.SaveAsync(blog);
        }
    }

    public override async Task DisposeAsync()
    {
        using (var api = CreateApi())
        {
            foreach (var post in await api.Posts.GetAllAsync(BLOG_ID))
            {
                await api.Posts.DeleteAsync(post);
            }
            await api.Pages.DeleteAsync(BLOG_ID);
            await api.Sites.DeleteAsync(SITE_ID);
        }
    }

    private async Task<Guid> SavePost(IApi api, string state)
    {
        var post = await CommentedPost.CreateAsync(api);
        post.Id = Guid.NewGuid();
        post.BlogId = BLOG_ID;
        post.Category = new Taxonomy { Title = "Cat" };
        post.Title = "Commented post " + post.Id;
        post.EnableComments = state != "disabled";
        post.Published = DateTime.Now.AddDays(-10);
        switch (state)
        {
            case "unpublished":
                post.Published = null;
                break;
            case "closed":
                post.CloseCommentsAfterDays = 5;
                break;
        }
        await api.Posts.SaveAsync(post);
        return post.Id;
    }

    private static TestPage CreatePage(IApi api, bool withTempData)
    {
        var http = new DefaultHttpContext();
        http.Connection.RemoteIpAddress = IPAddress.Parse("203.0.113.7");
        http.Request.Headers["User-Agent"] = "SinglePostWithCommentsTests";

        var page = new TestPage(api)
        {
            CommentAuthor = "Eve",
            CommentEmail = "eve@example.org",
            CommentBody = "Nice post"
        };
        page.PageContext.HttpContext = http;
        if (withTempData)
        {
            page.TempData = new TempDataDictionary(http, new MemoryTempDataProvider());
        }
        return page;
    }

    private static async Task<bool> WithCommentsApprove(IApi api, bool approve, Func<Task> action)
    {
        bool previous;
        using (var config = new Piranha.Config(api))
        {
            previous = config.CommentsApprove;
            config.CommentsApprove = approve;
        }
        try
        {
            await action();
        }
        finally
        {
            using (var config = new Piranha.Config(api))
            {
                config.CommentsApprove = previous;
            }
        }
        return previous;
    }

    [Theory]
    [InlineData("disabled")]
    [InlineData("closed")]
    [InlineData("unpublished")]
    public async Task OnPostSaveComment_Refuses_A_Post_That_Does_Not_Accept_Comments(string state)
    {
        using (var api = CreateApi())
        {
            var postId = await SavePost(api, state);
            var page = CreatePage(api, true);

            var result = await page.OnPostSaveComment(postId);

            var status = Assert.IsType<StatusCodeResult>(result);
            Assert.Equal(403, status.StatusCode);
            Assert.Empty(await api.Posts.GetAllCommentsAsync(postId, false, 0, 100));
        }
    }

    [Fact]
    public async Task OnPostSaveComment_Redirects_And_Flags_A_Comment_Held_For_Approval()
    {
        using (var api = CreateApi())
        {
            var postId = await SavePost(api, "open");
            var page = CreatePage(api, true);

            await WithCommentsApprove(api, false, async () =>
            {
                var result = await page.OnPostSaveComment(postId);

                var redirect = Assert.IsType<RedirectResult>(result);
                Assert.Equal(Permalink + "#comments", redirect.Url);
            });

            Assert.True(page.TempData.ContainsKey("CommentHeld"));
            var comment = Assert.Single(await api.Posts.GetAllCommentsAsync(postId, false, 0, 100));
            Assert.False(comment.IsApproved);
        }
    }

    [Fact]
    public async Task OnPostSaveComment_Redirects_Without_A_Flag_For_An_Approved_Comment()
    {
        using (var api = CreateApi())
        {
            var postId = await SavePost(api, "open");
            var page = CreatePage(api, true);

            await WithCommentsApprove(api, true, async () =>
            {
                var result = await page.OnPostSaveComment(postId);

                Assert.IsType<RedirectResult>(result);
            });

            Assert.False(page.TempData.ContainsKey("CommentHeld"));
            Assert.True(Assert.Single(await api.Posts.GetAllCommentsAsync(postId, true, 0, 100)).IsApproved);
        }
    }

    [Fact]
    public async Task OnPostSaveComment_Does_Not_Throw_When_There_Is_No_TempData()
    {
        using (var api = CreateApi())
        {
            var postId = await SavePost(api, "open");
            var page = CreatePage(api, false);

            await WithCommentsApprove(api, false, async () =>
            {
                var result = await page.OnPostSaveComment(postId);

                Assert.IsType<RedirectResult>(result);
            });
        }
    }

    [Fact]
    public async Task OnGet_Exposes_The_Held_Flag_Once()
    {
        using (var api = CreateApi())
        {
            var postId = await SavePost(api, "open");
            var page = CreatePage(api, true);
            page.TempData["CommentHeld"] = true;

            await page.OnGet(postId);
            var first = page.IsCommentHeld;
            await page.OnGet(postId);
            var second = page.IsCommentHeld;

            Assert.True(first);
            Assert.False(second);
            Assert.False(page.TempData.ContainsKey("CommentHeld"));
        }
    }

    [Fact]
    public async Task OnGet_Shows_No_Held_Flag_Unless_A_Comment_Was_Held()
    {
        using (var api = CreateApi())
        {
            var postId = await SavePost(api, "open");
            var page = CreatePage(api, true);

            await page.OnGet(postId);

            Assert.False(page.IsCommentHeld);
        }
    }

    [Fact]
    public async Task OnGet_Does_Not_Throw_When_There_Is_No_TempData()
    {
        using (var api = CreateApi())
        {
            var postId = await SavePost(api, "open");
            var page = CreatePage(api, false);

            await page.OnGet(postId);

            Assert.False(page.IsCommentHeld);
        }
    }
}
