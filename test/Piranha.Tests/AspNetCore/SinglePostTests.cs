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
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Piranha.AspNetCore.Models;
using Piranha.AspNetCore.Services;
using Piranha.AttributeBuilder;
using Piranha.Models;
using Piranha.Security;
using Xunit;

namespace Piranha.Tests.AspNetCore;

/// <summary>
/// Runs the adjacent posts of the post page model against the real services on the
/// test database; only the model loader and the authorization service are faked.
/// </summary>
[Collection("Integration tests")]
public class SinglePostTests : BaseTestsAsync
{
    private const string Module = "SinglePostTests";
    private const string MembersPermission = "SinglePostTests.Members";

    private readonly Guid SITE_ID = Guid.NewGuid();
    private readonly Guid BLOG_ID = Guid.NewGuid();

    [PageType(Title = "Single Post Blog", IsArchive = true)]
    public class AdjacentBlogPage : Piranha.Models.Page<AdjacentBlogPage> { }

    [PostType(Title = "Single Post Post")]
    public class AdjacentPost : Piranha.Models.Post<AdjacentPost> { }

    private class FakeLoader : IModelLoader
    {
        public Task<T> GetPageAsync<T>(Guid id, ClaimsPrincipal user, bool draft = false) where T : PageBase
            => Task.FromResult(Activator.CreateInstance<T>());

        public Task<T> GetPostAsync<T>(Guid id, ClaimsPrincipal user, bool draft = false) where T : PostBase
        {
            var post = Activator.CreateInstance<T>();
            post.Id = id;
            return Task.FromResult(post);
        }
    }

    private class FakeAuthorizationService : IAuthorizationService
    {
        private readonly bool _grantMembers;

        public FakeAuthorizationService(bool grantMembers)
        {
            _grantMembers = grantMembers;
        }

        public Task<AuthorizationResult> AuthorizeAsync(ClaimsPrincipal user, object resource,
            IEnumerable<IAuthorizationRequirement> requirements)
            => Task.FromResult(AuthorizationResult.Failed());

        public Task<AuthorizationResult> AuthorizeAsync(ClaimsPrincipal user, object resource, string policyName)
            => Task.FromResult(_grantMembers && policyName == MembersPermission
                ? AuthorizationResult.Success()
                : AuthorizationResult.Failed());
    }

    public override async Task InitializeAsync()
    {
        using (var api = CreateApi())
        {
            Piranha.App.Init(api);

            Piranha.App.Permissions[Module].Clear();
            Piranha.App.Permissions[Module].Add(new PermissionItem { Name = MembersPermission, Title = "Members" });

            new ContentTypeBuilder(api).AddType(typeof(AdjacentBlogPage)).AddType(typeof(AdjacentPost)).Build();

            await api.Sites.SaveAsync(new Site { Id = SITE_ID, Title = "Single Post Site", InternalId = "SinglePostSite", IsDefault = true });

            var blog = await AdjacentBlogPage.CreateAsync(api);
            blog.Id = BLOG_ID;
            blog.SiteId = SITE_ID;
            blog.Title = "Blog";
            await api.Pages.SaveAsync(blog);
        }
    }

    public override async Task DisposeAsync()
    {
        Piranha.App.Permissions[Module].Clear();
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
    }

    private async Task<Guid> CreatePost(string title, DateTime published, params string[] permissions)
    {
        using (var api = CreateApi())
        {
            var post = await AdjacentPost.CreateAsync(api);
            post.Id = Guid.NewGuid();
            post.BlogId = BLOG_ID;
            post.Category = new Taxonomy { Title = "Cat" };
            post.Title = title;
            post.Published = published;
            foreach (var permission in permissions)
            {
                post.Permissions.Add(permission);
            }
            await api.Posts.SaveAsync(post);
            return post.Id;
        }
    }

    private async Task<AdjacentPosts<PostInfo>> Adjacent(Guid current, bool grantMembers)
    {
        using (var api = CreateApi())
        {
            var services = new ServiceCollection();
            services.AddSingleton<IAuthorizationService>(new FakeAuthorizationService(grantMembers));

            var page = new SinglePost<AdjacentPost>(api, new FakeLoader())
            {
                PageContext = new Microsoft.AspNetCore.Mvc.RazorPages.PageContext
                {
                    HttpContext = new DefaultHttpContext
                    {
                        RequestServices = services.BuildServiceProvider(),
                        User = new ClaimsPrincipal(new ClaimsIdentity("test"))
                    }
                }
            };
            await page.OnGet(current);

            return await page.GetAdjacentPostsAsync();
        }
    }

    [Fact]
    public async Task GetAdjacentPostsAsync_Returns_The_Visible_Neighbours_Of_Data()
    {
        var older = await CreatePost("Older", new DateTime(2000, 1, 1));
        var current = await CreatePost("Current", new DateTime(2000, 1, 2));
        var newer = await CreatePost("Newer", new DateTime(2000, 1, 3));
        await CreatePost("Far newer", new DateTime(2000, 1, 4));

        var result = await Adjacent(current, false);

        Assert.Equal(older, result.Previous.Id);
        Assert.Equal("Older", result.Previous.Title);
        Assert.Equal(newer, result.Next.Id);
    }

    [Fact]
    public async Task GetAdjacentPostsAsync_Skips_A_Neighbour_The_Caller_Lacks_The_Permission_For()
    {
        var older = await CreatePost("Older", new DateTime(2000, 1, 1));
        await CreatePost("Members only", new DateTime(2000, 1, 2), MembersPermission);
        var current = await CreatePost("Current", new DateTime(2000, 1, 3));
        var newer = await CreatePost("Newer", new DateTime(2000, 1, 4));

        var result = await Adjacent(current, false);

        Assert.Equal(older, result.Previous.Id);
        Assert.Equal(newer, result.Next.Id);
    }

    [Fact]
    public async Task GetAdjacentPostsAsync_Returns_A_Permissioned_Neighbour_To_A_Caller_Who_Holds_It()
    {
        var members = await CreatePost("Members only", new DateTime(2000, 1, 2), MembersPermission);
        var current = await CreatePost("Current", new DateTime(2000, 1, 3));

        var result = await Adjacent(current, true);

        Assert.Equal(members, result.Previous.Id);
        Assert.Null(result.Next);
    }
}
