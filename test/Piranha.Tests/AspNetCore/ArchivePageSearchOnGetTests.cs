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
using Piranha.AspNetCore.Http;
using Piranha.AspNetCore.Models;
using Piranha.AspNetCore.Services;
using Piranha.AttributeBuilder;
using Piranha.Models;
using Piranha.Security;
using Piranha.Services;
using Xunit;

namespace Piranha.Tests.AspNetCore;

/// <summary>
/// Runs the archive page search (OnGet) against the real archive and post services on the
/// test database; only the model loader and the authorization service are faked.
/// </summary>
[Collection("Integration tests")]
public class ArchivePageSearchOnGetTests : BaseTestsAsync
{
    private const string Module = "ArchivePageSearchOnGetTests";
    private const string AllowedPermission = "ArchivePageSearchOnGetTests.Allowed";
    private const string RestrictedPermission = "ArchivePageSearchOnGetTests.Restricted";

    private readonly Guid SITE_ID = Guid.NewGuid();
    private readonly Guid BLOG_ID = Guid.NewGuid();

    [PageType(Title = "Search OnGet Blog", IsArchive = true)]
    public class SearchBlogPage : Piranha.Models.Page<SearchBlogPage> { }

    [PostType(Title = "Search OnGet Post")]
    public class SearchPost : Piranha.Models.Post<SearchPost> { }

    private class FakeLoader : IModelLoader
    {
        public Task<T> GetPageAsync<T>(Guid id, ClaimsPrincipal user, bool draft = false) where T : PageBase
            => Task.FromResult(Activator.CreateInstance<T>());

        public Task<T> GetPostAsync<T>(Guid id, ClaimsPrincipal user, bool draft = false) where T : PostBase
            => Task.FromResult(Activator.CreateInstance<T>());
    }

    private class FakeAuth : IAuthorizationService
    {
        private readonly HashSet<string> _granted;

        public FakeAuth(params string[] granted) => _granted = new HashSet<string>(granted);

        public Task<AuthorizationResult> AuthorizeAsync(ClaimsPrincipal user, object resource,
            IEnumerable<IAuthorizationRequirement> requirements) => Task.FromResult(AuthorizationResult.Failed());

        public Task<AuthorizationResult> AuthorizeAsync(ClaimsPrincipal user, object resource, string policyName)
            => Task.FromResult(_granted.Contains(policyName) ? AuthorizationResult.Success() : AuthorizationResult.Failed());
    }

    private class TestPage : ArchivePage<DynamicPage, PostInfo>
    {
        public TestPage(IApi api) : base(api, new FakeLoader()) { }
    }

    public override async Task InitializeAsync()
    {
        Piranha.App.Permissions[Module].Clear();
        Piranha.App.Permissions[Module].Add(new PermissionItem { Name = AllowedPermission, Title = "Allowed" });
        Piranha.App.Permissions[Module].Add(new PermissionItem { Name = RestrictedPermission, Title = "Restricted" });

        using (var api = CreateApi())
        {
            Piranha.App.Init(api);

            new ContentTypeBuilder(api).AddType(typeof(SearchBlogPage)).AddType(typeof(SearchPost)).Build();

            await api.Sites.SaveAsync(new Site { Id = SITE_ID, Title = "OnGet Site", InternalId = "OnGetSite", IsDefault = true });

            var blog = await SearchBlogPage.CreateAsync(api);
            blog.Id = BLOG_ID;
            blog.SiteId = SITE_ID;
            blog.Title = "Blog";
            await api.Pages.SaveAsync(blog);

            await SavePost(api, "Needle open", null);
            await SavePost(api, "Needle allowed", AllowedPermission);
            await SavePost(api, "Needle restricted", RestrictedPermission);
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
    }

    private async Task SavePost(IApi api, string title, string permission)
    {
        var post = await SearchPost.CreateAsync(api);
        post.BlogId = BLOG_ID;
        post.Category = new Taxonomy { Title = "Cat" };
        post.Title = title;
        post.Published = new DateTime(2000, 1, 1);
        if (permission != null)
        {
            post.Permissions.Add(permission);
        }
        await api.Posts.SaveAsync(post);
    }

    private static TestPage CreatePage(IApi api, IAuthorizationService auth, bool search)
    {
        var services = new ServiceCollection();
        services.AddSingleton(auth);

        var page = new TestPage(api) { SearchText = "needle" };
        page.PageContext.HttpContext = new DefaultHttpContext { RequestServices = services.BuildServiceProvider() };
        if (search)
        {
            page.HttpContext.Items[RoutingMiddleware.SearchRouteItemKey] = true;
        }
        return page;
    }

    [Fact]
    public async Task OnGet_Search_Neither_Lists_Nor_Counts_A_Post_Requiring_A_Permission_The_Visitor_Lacks()
    {
        using (var api = CreateApi())
        {
            var page = CreatePage(api, new FakeAuth(AllowedPermission), true);

            await page.OnGet(BLOG_ID);

            Assert.Equal(2, page.Archive.TotalPosts);
            Assert.Equal(new[] { "Needle allowed", "Needle open" }, page.Archive.Posts.Select(p => p.Title).OrderBy(t => t));
        }
    }

    [Fact]
    public async Task OnGet_Search_Shows_The_Restricted_Post_To_A_Visitor_With_The_Permission()
    {
        using (var api = CreateApi())
        {
            var page = CreatePage(api, new FakeAuth(AllowedPermission, RestrictedPermission), true);

            await page.OnGet(BLOG_ID);

            Assert.Equal(3, page.Archive.TotalPosts);
            Assert.Contains(page.Archive.Posts, p => p.Title == "Needle restricted");
        }
    }

    [Fact]
    public async Task OnGet_Without_The_Search_Route_Ignores_The_Search_Text_And_Lists_The_Archive()
    {
        using (var api = CreateApi())
        {
            var page = CreatePage(api, new FakeAuth(), false);

            await page.OnGet(BLOG_ID);

            Assert.False(page.IsSearch);
            Assert.Null(page.Archive.SearchText);
        }
    }
}
