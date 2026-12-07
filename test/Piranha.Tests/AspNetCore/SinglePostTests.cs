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
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Piranha.AspNetCore.Models;
using Piranha.AspNetCore.Services;
using Piranha.AttributeBuilder;
using Piranha.Models;
using Piranha.Security;
using Xunit;

namespace Piranha.Tests.AspNetCore;

/// <summary>
/// Runs the adjacent posts method of the post page model against the real services on the test
/// database; only the model loader and the authorization service are faked.
/// </summary>
[Collection("Integration tests")]
public class SinglePostTests : BaseTestsAsync
{
    private const string Module = "SinglePostTests";
    private const string MembersPermission = "SinglePostTests.Members";

    private readonly Guid SITE_ID = Guid.NewGuid();
    private readonly Guid BLOG_ID = Guid.NewGuid();
    private static readonly DateTime Day0 = new DateTime(2000, 1, 1);

    [PageType(Title = "Single Post Blog", IsArchive = true)]
    public class SinglePostBlogPage : Piranha.Models.Page<SinglePostBlogPage> { }

    [PostType(Title = "Single Post Post")]
    public class SinglePostPost : Piranha.Models.Post<SinglePostPost> { }

    private class FakeLoader : IModelLoader
    {
        public Task<T> GetPageAsync<T>(Guid id, ClaimsPrincipal user, bool draft = false) where T : PageBase
            => Task.FromResult(Activator.CreateInstance<T>());

        public Task<T> GetPostAsync<T>(Guid id, ClaimsPrincipal user, bool draft = false) where T : PostBase
            => Task.FromResult(Activator.CreateInstance<T>());
    }

    private class FakeAuthorizationService : IAuthorizationService
    {
        private readonly HashSet<string> _granted;

        public FakeAuthorizationService(params string[] granted)
        {
            _granted = new HashSet<string>(granted);
        }

        public Task<AuthorizationResult> AuthorizeAsync(ClaimsPrincipal user, object resource,
            IEnumerable<IAuthorizationRequirement> requirements)
        {
            return Task.FromResult(AuthorizationResult.Failed());
        }

        public Task<AuthorizationResult> AuthorizeAsync(ClaimsPrincipal user, object resource, string policyName)
        {
            return Task.FromResult(_granted.Contains(policyName)
                ? AuthorizationResult.Success()
                : AuthorizationResult.Failed());
        }
    }

    public override async Task InitializeAsync()
    {
        using (var api = CreateApi())
        {
            Piranha.App.Init(api);
            Piranha.App.Permissions[Module].Clear();
            Piranha.App.Permissions[Module].Add(new PermissionItem { Name = MembersPermission, Title = "Members" });

            new ContentTypeBuilder(api).AddType(typeof(SinglePostBlogPage)).AddType(typeof(SinglePostPost)).Build();

            await api.Sites.SaveAsync(new Site { Id = SITE_ID, Title = "Single Post Site", InternalId = "SinglePostSite", IsDefault = true });

            var blog = await SinglePostBlogPage.CreateAsync(api);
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
        Piranha.App.Permissions[Module].Clear();
    }

    private async Task<SinglePostPost> SavePost(IApi api, string title, DateTime? published, string permission = null)
    {
        var post = await SinglePostPost.CreateAsync(api);
        post.BlogId = BLOG_ID;
        post.Category = new Taxonomy { Title = "Cat" };
        post.Title = title;
        post.Published = published;
        if (permission != null)
        {
            post.Permissions.Add(permission);
        }
        await api.Posts.SaveAsync(post);
        return post;
    }

    private static SinglePost<SinglePostPost> CreatePage(IApi api, SinglePostPost data, params string[] granted)
    {
        var services = new ServiceCollection();
        services.AddSingleton<IAuthorizationService>(new FakeAuthorizationService(granted));

        return new SinglePost<SinglePostPost>(api, new FakeLoader())
        {
            Data = data,
            PageContext = new Microsoft.AspNetCore.Mvc.RazorPages.PageContext
            {
                HttpContext = new DefaultHttpContext
                {
                    RequestServices = services.BuildServiceProvider(),
                    User = new ClaimsPrincipal()
                }
            }
        };
    }

    [Fact]
    public async Task GetAdjacentPostsAsync_Returns_The_Visible_Neighbours_Of_The_Page_Post()
    {
        using (var api = CreateApi())
        {
            var before = await SavePost(api, "Before", Day0);
            var current = await SavePost(api, "Current", Day0.AddDays(1));
            var after = await SavePost(api, "After", Day0.AddDays(2));

            var adjacent = await CreatePage(api, current).GetAdjacentPostsAsync();

            Assert.Equal(before.Id, adjacent.Previous.Id);
            Assert.Equal(after.Id, adjacent.Next.Id);
            Assert.IsType<PostInfo>(adjacent.Previous);
        }
    }

    [Fact]
    public async Task GetAdjacentPostsAsync_Skips_A_Neighbour_With_A_Permission_The_Caller_Lacks()
    {
        using (var api = CreateApi())
        {
            var first = await SavePost(api, "First", Day0);
            await SavePost(api, "Restricted", Day0.AddDays(1), MembersPermission);
            var third = await SavePost(api, "Third", Day0.AddDays(2));

            var adjacent = await CreatePage(api, first).GetAdjacentPostsAsync();

            Assert.Equal(third.Id, adjacent.Next.Id);
        }
    }

    [Fact]
    public async Task GetAdjacentPostsAsync_Returns_A_Permissioned_Neighbour_To_A_Caller_Who_Holds_The_Permission()
    {
        using (var api = CreateApi())
        {
            var first = await SavePost(api, "First", Day0);
            var restricted = await SavePost(api, "Restricted", Day0.AddDays(1), MembersPermission);
            await SavePost(api, "Third", Day0.AddDays(2));

            var adjacent = await CreatePage(api, first, MembersPermission).GetAdjacentPostsAsync();

            Assert.Equal(restricted.Id, adjacent.Next.Id);
        }
    }

    [Fact]
    public async Task GetAdjacentPostsAsync_Never_Returns_A_Draft_Or_A_Future_Post()
    {
        using (var api = CreateApi())
        {
            var early = await SavePost(api, "Early", Day0);
            await SavePost(api, "Draft", null);
            await SavePost(api, "Future", DateTime.Now.AddDays(30));
            var late = await SavePost(api, "Late", Day0.AddDays(10));

            var adjacent = await CreatePage(api, early).GetAdjacentPostsAsync();

            Assert.Null(adjacent.Previous);
            Assert.Equal(late.Id, adjacent.Next.Id);
        }
    }

    [Fact]
    public async Task GetAdjacentPostsAsync_Of_A_Post_Alone_In_Its_Archive_Has_No_Neighbours()
    {
        using (var api = CreateApi())
        {
            var only = await SavePost(api, "Only", Day0);

            var adjacent = await CreatePage(api, only).GetAdjacentPostsAsync();

            Assert.NotNull(adjacent);
            Assert.Null(adjacent.Previous);
            Assert.Null(adjacent.Next);
        }
    }
}
