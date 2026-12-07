/*
 * Copyright (c) .NET Foundation and Contributors
 *
 * This software may be modified and distributed under the terms
 * of the MIT license. See the LICENSE file for details.
 *
 * https://github.com/piranhacms/piranha.core
 *
 */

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
/// Runs the post page comment handler against the real services on the test database; only the model
/// loader, the HttpContext and TempData are faked.
/// </summary>
[Collection("Integration tests")]
public class SinglePostWithCommentsTests : BaseTestsAsync
{
    private readonly Guid SITE_ID = Guid.NewGuid();
    private readonly Guid BLOG_ID = Guid.NewGuid();
    private readonly List<Guid> _postIds = new List<Guid>();

    [PageType(Title = "Post Comments Blog", IsArchive = true)]
    public class CommentsBlogPage : Piranha.Models.Page<CommentsBlogPage> { }

    [PostType(Title = "Post Comments Post")]
    public class CommentsPost : Piranha.Models.Post<CommentsPost> { }

    private class FakeLoader : IModelLoader
    {
        public Task<T> GetPageAsync<T>(Guid id, ClaimsPrincipal user, bool draft = false) where T : PageBase
            => Task.FromResult(Activator.CreateInstance<T>());

        public Task<T> GetPostAsync<T>(Guid id, ClaimsPrincipal user, bool draft = false) where T : PostBase
        {
            var post = Activator.CreateInstance<T>();
            post.Id = id;
            post.Slug = "slug";
            return Task.FromResult(post);
        }
    }

    private class FakeTempData : Dictionary<string, object>, ITempDataDictionary
    {
        public void Keep() { }
        public void Keep(string key) { }
        public void Load() { }
        public object Peek(string key) => TryGetValue(key, out var v) ? v : null;
        public void Save() { }
    }

    public override async Task InitializeAsync()
    {
        using (var api = CreateApi())
        {
            Piranha.App.Init(api);

            new ContentTypeBuilder(api).AddType(typeof(CommentsBlogPage)).AddType(typeof(CommentsPost)).Build();

            await api.Sites.SaveAsync(new Site { Id = SITE_ID, Title = "Post Comments Site", InternalId = "PostCommentsSite", IsDefault = true });

            var blog = await CommentsBlogPage.CreateAsync(api);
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
            using (var config = new Piranha.Config(api))
            {
                config.CommentsEnabledForPosts = true;
                config.CommentsApprove = false;
                config.CommentsCloseAfterDays = 0;
            }
            foreach (var post in await api.Posts.GetAllAsync(BLOG_ID))
            {
                await api.Posts.DeleteAsync(post);
            }
            foreach (var t in await api.PostTypes.GetAllAsync())
            {
                await api.PostTypes.DeleteAsync(t);
            }
            await api.Pages.DeleteAsync(BLOG_ID);
            foreach (var t in await api.PageTypes.GetAllAsync())
            {
                await api.PageTypes.DeleteAsync(t);
            }
            await api.Sites.DeleteAsync(SITE_ID);
        }
    }

    private async Task<Guid> CreatePost(bool enabled, bool approve, int closeAfterDays, DateTime? published)
    {
        using (var api = CreateApi())
        {
            using (var config = new Piranha.Config(api))
            {
                config.CommentsEnabledForPosts = enabled;
                config.CommentsApprove = approve;
                config.CommentsCloseAfterDays = closeAfterDays;
            }
            var post = await CommentsPost.CreateAsync(api);
            post.Id = Guid.NewGuid();
            post.BlogId = BLOG_ID;
            post.Category = new Taxonomy { Title = "Cat" };
            post.Title = "Post " + post.Id;
            post.Published = published;
            await api.Posts.SaveAsync(post);
            return post.Id;
        }
    }

    private static SinglePostWithComments<CommentsPost> CreatePage(IApi api, ITempDataDictionary tempData)
    {
        var context = new DefaultHttpContext();
        var page = new SinglePostWithComments<CommentsPost>(api, new FakeLoader())
        {
            PageContext = new Microsoft.AspNetCore.Mvc.RazorPages.PageContext { HttpContext = context },
            CommentAuthor = "John Doe",
            CommentEmail = "john@doe.com",
            CommentBody = "A comment body."
        };
        if (tempData != null)
        {
            page.TempData = tempData;
        }
        return page;
    }

    private async Task<int> StoredComments(Guid id)
    {
        using (var api = CreateApi())
        {
            return (await api.Posts.GetAllCommentsAsync(id, false, 0, 1000)).Count();
        }
    }

    private static int Status(IActionResult result) => ((Microsoft.AspNetCore.Mvc.Infrastructure.IStatusCodeActionResult)result).StatusCode.Value;

    [Fact]
    public async Task Closed_Post_Is_Refused_With_403_And_Nothing_Saved()
    {
        var id = await CreatePost(true, true, 5, DateTime.Now.AddDays(-20));
        var tempData = new FakeTempData();

        using (var api = CreateApi())
        {
            var result = await CreatePage(api, tempData).OnPostSaveComment(id);

            Assert.Equal(403, Status(result));
        }
        Assert.Equal(0, await StoredComments(id));
        Assert.False(tempData.ContainsKey("CommentHeld"));
    }

    [Fact]
    public async Task Disabled_Post_Is_Refused_With_403_And_Nothing_Saved()
    {
        var id = await CreatePost(false, true, 0, DateTime.Now.AddDays(-1));

        using (var api = CreateApi())
        {
            var result = await CreatePage(api, new FakeTempData()).OnPostSaveComment(id);

            Assert.Equal(403, Status(result));
        }
        Assert.Equal(0, await StoredComments(id));
    }

    [Fact]
    public async Task Unpublished_Post_Is_Refused_With_403_Instead_Of_Throwing()
    {
        var id = await CreatePost(true, true, 0, null);

        using (var api = CreateApi())
        {
            var result = await CreatePage(api, new FakeTempData()).OnPostSaveComment(id);

            Assert.Equal(403, Status(result));
        }
        Assert.Equal(0, await StoredComments(id));
    }

    [Fact]
    public async Task Held_Comment_Sets_The_Flag_And_Redirects()
    {
        var id = await CreatePost(true, false, 0, DateTime.Now.AddDays(-1));
        var tempData = new FakeTempData();

        using (var api = CreateApi())
        {
            var result = await CreatePage(api, tempData).OnPostSaveComment(id);

            Assert.IsType<RedirectResult>(result);
            Assert.EndsWith("#comments", ((RedirectResult)result).Url);
        }
        Assert.Equal(true, tempData["CommentHeld"]);
        Assert.Equal(1, await StoredComments(id));
    }

    [Fact]
    public async Task Approved_Comment_Sets_No_Flag()
    {
        var id = await CreatePost(true, true, 0, DateTime.Now.AddDays(-1));
        var tempData = new FakeTempData();

        using (var api = CreateApi())
        {
            var result = await CreatePage(api, tempData).OnPostSaveComment(id);

            Assert.IsType<RedirectResult>(result);
        }
        Assert.False(tempData.ContainsKey("CommentHeld"));
        Assert.Equal(1, await StoredComments(id));
    }

    [Fact]
    public async Task Null_TempData_Does_Not_Throw()
    {
        var held = await CreatePost(true, false, 0, DateTime.Now.AddDays(-1));

        using (var api = CreateApi())
        {
            var page = CreatePage(api, null);

            Assert.IsType<RedirectResult>(await page.OnPostSaveComment(held));
            await page.OnGet(held);
            Assert.False(page.IsCommentHeld);
        }
    }

    [Fact]
    public async Task OnGet_Exposes_IsCommentHeld_Once_And_Removes_The_Key()
    {
        var id = await CreatePost(true, false, 0, DateTime.Now.AddDays(-1));
        var tempData = new FakeTempData { ["CommentHeld"] = true };

        using (var api = CreateApi())
        {
            var first = CreatePage(api, tempData);
            await first.OnGet(id);
            Assert.True(first.IsCommentHeld);
            Assert.False(tempData.ContainsKey("CommentHeld"));

            var second = CreatePage(api, tempData);
            await second.OnGet(id);
            Assert.False(second.IsCommentHeld);
        }
    }
}
