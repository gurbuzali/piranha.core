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
using Xunit;
using Piranha.AttributeBuilder;
using Piranha.Models;
using Piranha.WebApi;

namespace Piranha.Tests.WebApi;

[Collection("Integration tests")]
public class PageChildrenTests : BaseTestsAsync
{
    private const string PERM_A = "TestPermA";
    private const string PERM_B = "TestPermB";

    private readonly Guid SITE_ID = Guid.NewGuid();
    private readonly Guid PRODUCTS_ID = Guid.NewGuid();
    private readonly Guid HARDWARE_ID = Guid.NewGuid();
    private readonly Guid SOFTWARE_ID = Guid.NewGuid();
    private readonly Guid LAPTOPS_ID = Guid.NewGuid();

    [PageType(Title = "ChildrenTestPage")]
    public class ChildrenTestPage : Models.Page<ChildrenTestPage> { }

    public override async Task InitializeAsync()
    {
        using (var api = CreateApi())
        {
            Piranha.App.Init(api);

            new ContentTypeBuilder(api)
                .AddType(typeof(ChildrenTestPage))
                .Build();

            await api.Sites.SaveAsync(new Site
            {
                Id = SITE_ID,
                Title = "Children Test Site",
                InternalId = "ChildrenTestSite",
                IsDefault = true
            });

            await SavePage(api, PRODUCTS_ID, "Products", null, 0);
            await SavePage(api, SOFTWARE_ID, "Software", PRODUCTS_ID, 1, navigationTitle: "Apps");
            await SavePage(api, HARDWARE_ID, "Hardware", PRODUCTS_ID, 0);
            await SavePage(api, LAPTOPS_ID, "Laptops", HARDWARE_ID, 0);
        }
    }

    public override async Task DisposeAsync()
    {
        using (var api = CreateApi())
        {
            var pages = (await api.Pages.GetAllAsync(SITE_ID)).ToList();

            // Delete leaves first: a page with children cannot be deleted
            while (pages.Count > 0)
            {
                foreach (var page in pages.Where(p => !pages.Any(c => c.ParentId == p.Id)).ToList())
                {
                    await api.Pages.DeleteAsync(page);
                    pages.Remove(page);
                }
            }
            foreach (var t in await api.PageTypes.GetAllAsync())
            {
                await api.PageTypes.DeleteAsync(t);
            }
            var site = await api.Sites.GetByIdAsync(SITE_ID);
            if (site != null)
            {
                await api.Sites.DeleteAsync(site);
            }
        }
    }

    [Fact]
    public async Task ReturnsDirectChildrenWithAllFields()
    {
        var items = await GetChildren(PRODUCTS_ID);

        Assert.Equal(2, items.Count);

        Assert.Equal(HARDWARE_ID, items[0].Id);
        Assert.Equal("Hardware", items[0].Title);
        Assert.Null(items[0].NavigationTitle);
        Assert.Equal("/products/hardware", items[0].Permalink);
        Assert.True(items[0].SortOrder < items[1].SortOrder);

        Assert.Equal(SOFTWARE_ID, items[1].Id);
        Assert.Equal("Software", items[1].Title);
        Assert.Equal("Apps", items[1].NavigationTitle);
        Assert.Equal("/products/apps", items[1].Permalink);
        using (var api = CreateApi())
        {
            Assert.Equal((await api.Pages.GetByIdAsync(HARDWARE_ID)).SortOrder, items[0].SortOrder);
            Assert.Equal((await api.Pages.GetByIdAsync(SOFTWARE_ID)).SortOrder, items[1].SortOrder);
        }
    }

    [Fact]
    public async Task NavigationTitleIsNotReplacedByTitle()
    {
        var items = await GetChildren(PRODUCTS_ID);

        Assert.Null(items.Single(i => i.Id == HARDWARE_ID).NavigationTitle);
    }

    [Fact]
    public async Task ReturnsChildrenInSortOrder()
    {
        var thirdId = Guid.NewGuid();
        var secondId = Guid.NewGuid();
        using (var api = CreateApi())
        {
            await SavePage(api, thirdId, "Third", PRODUCTS_ID, 5);
            await SavePage(api, secondId, "Second", PRODUCTS_ID, 3);
        }

        var items = await GetChildren(PRODUCTS_ID);

        Assert.Equal(new[] { "Hardware", "Software", "Second", "Third" }, items.Select(i => i.Title));
        Assert.Equal(items.Select(i => i.SortOrder).OrderBy(o => o), items.Select(i => i.SortOrder));
        Assert.Equal(4, items.Select(i => i.SortOrder).Distinct().Count());
        using (var api = CreateApi())
        {
            foreach (var item in items)
            {
                Assert.Equal((await api.Pages.GetByIdAsync(item.Id)).SortOrder, item.SortOrder);
            }
        }
    }

    [Fact]
    public async Task DoesNotReturnGrandchildren()
    {
        var items = await GetChildren(PRODUCTS_ID);

        Assert.DoesNotContain(items, i => i.Id == LAPTOPS_ID);

        var inner = await GetChildren(HARDWARE_ID);
        Assert.Equal(new[] { "Laptops" }, inner.Select(i => i.Title));
    }

    [Fact]
    public async Task UnknownParentIsNotFound()
    {
        var result = await CreateController(allowAnonymous: true, Anonymous()).GetChildrenById(Guid.NewGuid());

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task AnonymousIsUnauthorizedWhenAnonymousAccessIsOff()
    {
        var result = await CreateController(false, Anonymous()).GetChildrenById(PRODUCTS_ID);

        Assert.IsType<UnauthorizedResult>(result);
    }

    [Fact]
    public async Task CallerWithoutPagesClaimIsUnauthorized()
    {
        var result = await CreateController(false, User()).GetChildrenById(PRODUCTS_ID);

        Assert.IsType<UnauthorizedResult>(result);
    }

    [Fact]
    public async Task CallerWithPagesClaimGetsTheList()
    {
        var result = await CreateController(false, User(Piranha.WebApi.Permissions.Pages)).GetChildrenById(PRODUCTS_ID);

        var list = Assert.IsType<List<PageChildItem>>(Assert.IsType<JsonResult>(result).Value);
        Assert.Equal(2, list.Count);
    }

    [Fact]
    public async Task AnonymousGetsTheListWhenAnonymousAccessIsOn()
    {
        var result = await CreateController(true, Anonymous()).GetChildrenById(PRODUCTS_ID);

        var list = Assert.IsType<List<PageChildItem>>(Assert.IsType<JsonResult>(result).Value);
        Assert.Equal(2, list.Count);
    }

    [Fact]
    public async Task SitemapClaimDoesNotGrantAccess()
    {
        var result = await CreateController(false, User(Piranha.WebApi.Permissions.Sitemap)).GetChildrenById(PRODUCTS_ID);

        Assert.IsType<UnauthorizedResult>(result);
    }

    [Fact]
    public async Task UnpublishedChildrenAreNotListed()
    {
        using (var api = CreateApi())
        {
            await SavePage(api, Guid.NewGuid(), "Future", PRODUCTS_ID, 5, published: DateTime.Now.AddDays(1));
            await SavePage(api, Guid.NewGuid(), "Draft", PRODUCTS_ID, 6);
            var draft = await api.Pages.GetBySlugAsync<PageBase>("products/draft", SITE_ID);
            draft.Published = null;
            await api.Pages.SaveAsync(draft);
        }

        var titles = (await GetChildren(PRODUCTS_ID)).Select(i => i.Title).ToList();

        Assert.Equal(new[] { "Hardware", "Software" }, titles);
    }

    [Fact]
    public async Task HiddenChildrenAreNotListed()
    {
        using (var api = CreateApi())
        {
            await SavePage(api, Guid.NewGuid(), "Secret", PRODUCTS_ID, 5, hidden: true);
        }

        var titles = (await GetChildren(PRODUCTS_ID)).Select(i => i.Title).ToList();

        Assert.Equal(new[] { "Hardware", "Software" }, titles);
    }

    [Fact]
    public async Task RestrictedChildNeedsEveryPermission()
    {
        using (var api = CreateApi())
        {
            await SavePage(api, Guid.NewGuid(), "Members", PRODUCTS_ID, 5,
                permissions: new[] { PERM_A, PERM_B });
        }
        var open = new[] { "Hardware", "Software" };
        var all = new[] { "Hardware", "Software", "Members" };

        Assert.Equal(open, Titles(await Children(true, Anonymous())));
        Assert.Equal(open, Titles(await Children(true, User(PERM_A))));
        Assert.Equal(open, Titles(await Children(true, User(PERM_B))));
        Assert.Equal(all, Titles(await Children(true, User(PERM_A, PERM_B))));
    }

    [Fact]
    public async Task ChildItemExposesNoRestrictionInformation()
    {
        Assert.Equal(
            new[] { "Id", "NavigationTitle", "Permalink", "SortOrder", "Title" },
            typeof(PageChildItem).GetProperties().Select(p => p.Name).OrderBy(n => n));
        await Task.CompletedTask;
    }

    [Fact]
    public async Task ParentWithOnlyHiddenChildReturnsEmptyList()
    {
        var parentId = Guid.NewGuid();
        using (var api = CreateApi())
        {
            await SavePage(api, parentId, "Lonely", null, 5);
            await SavePage(api, Guid.NewGuid(), "Hidden child", parentId, 0, hidden: true);
        }

        Assert.Empty(await GetChildren(parentId));
    }

    [Fact]
    public async Task ParentWithoutChildrenReturnsEmptyList()
    {
        Assert.Empty(await GetChildren(LAPTOPS_ID));
    }

    [Fact]
    public async Task UnpublishedParentStillReturnsItsPublishedChildren()
    {
        var parentId = Guid.NewGuid();
        using (var api = CreateApi())
        {
            await SavePage(api, parentId, "Draft parent", null, 5);
            await SavePage(api, Guid.NewGuid(), "Live child", parentId, 0);
            var parent = await api.Pages.GetByIdAsync<PageBase>(parentId);
            parent.Published = null;
            await api.Pages.SaveAsync(parent);
        }

        Assert.Equal(new[] { "Live child" }, Titles(await GetChildren(parentId)));
    }

    [Fact]
    public async Task UnknownParentIsUnauthorizedForCallerWithoutPagesClaim()
    {
        var result = await CreateController(false, User()).GetChildrenById(Guid.NewGuid());

        Assert.IsType<UnauthorizedResult>(result);
    }

    [Fact]
    public async Task UnknownParentIsNotFoundForCallerWithPagesClaim()
    {
        var result = await CreateController(false, User(Piranha.WebApi.Permissions.Pages)).GetChildrenById(Guid.NewGuid());

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task ExcludedChildBeforeVisibleSiblingDoesNotHideTheRest()
    {
        using (var api = CreateApi())
        {
            await SavePage(api, Guid.NewGuid(), "HiddenFirst", PRODUCTS_ID, 0, hidden: true);
            await SavePage(api, Guid.NewGuid(), "RestrictedSecond", PRODUCTS_ID, 1, permissions: new[] { PERM_A });
        }

        var titles = Titles(await GetChildren(PRODUCTS_ID));

        Assert.Equal(new[] { "Hardware", "Software" }, titles);
    }

    [Fact]
    public async Task FilterAppliesToCredentialedCallerWhenAnonymousAccessIsOff()
    {
        using (var api = CreateApi())
        {
            await SavePage(api, Guid.NewGuid(), "Members", PRODUCTS_ID, 0, permissions: new[] { PERM_A });
            await SavePage(api, Guid.NewGuid(), "Secret", PRODUCTS_ID, 1, hidden: true);
        }
        var pages = Piranha.WebApi.Permissions.Pages;

        Assert.Equal(new[] { "Hardware", "Software" }, Titles(await Children(false, User(pages))));
        Assert.Equal(new[] { "Members", "Hardware", "Software" }, Titles(await Children(false, User(pages, PERM_A))));
    }

    [Fact]
    public async Task HiddenAndRestrictedParentsStillReturnTheirVisibleChildren()
    {
        var hiddenId = Guid.NewGuid();
        var restrictedId = Guid.NewGuid();
        using (var api = CreateApi())
        {
            await SavePage(api, hiddenId, "Hidden parent", null, 5, hidden: true);
            await SavePage(api, Guid.NewGuid(), "Child of hidden", hiddenId, 0);
            await SavePage(api, restrictedId, "Restricted parent", null, 6, permissions: new[] { PERM_A });
            await SavePage(api, Guid.NewGuid(), "Child of restricted", restrictedId, 0);
        }

        Assert.Equal(new[] { "Child of hidden" }, Titles(await GetChildren(hiddenId)));
        Assert.Equal(new[] { "Child of restricted" }, Titles(await GetChildren(restrictedId)));
    }

    [Fact]
    public async Task ChildWithUnregisteredPermissionIsHiddenFromEveryoneLackingIt()
    {
        using (var api = CreateApi())
        {
            await SavePage(api, Guid.NewGuid(), "Stale", PRODUCTS_ID, 5, permissions: new[] { "NeverRegistered" });
        }

        Assert.Equal(new[] { "Hardware", "Software" }, Titles(await GetChildren(PRODUCTS_ID)));
    }

    private static List<string> Titles(List<PageChildItem> items) => items.Select(i => i.Title).ToList();

    private async Task<List<PageChildItem>> Children(bool allowAnonymous, ClaimsPrincipal user)
    {
        var result = await CreateController(allowAnonymous, user).GetChildrenById(PRODUCTS_ID);

        return Assert.IsType<List<PageChildItem>>(Assert.IsType<JsonResult>(result).Value);
    }

    private async Task<List<PageChildItem>> GetChildren(Guid id)
    {
        var result = await CreateController(true, Anonymous()).GetChildrenById(id);

        return Assert.IsType<List<PageChildItem>>(Assert.IsType<JsonResult>(result).Value);
    }

    private PageApiController CreateController(bool allowAnonymous, ClaimsPrincipal user)
    {
        var services = new ServiceCollection()
            .AddLogging()
            .AddPiranhaApi(o => o.AllowAnonymousAccess = allowAnonymous)
            .AddAuthorization(o =>
            {
                o.AddPolicy(PERM_A, p => p.RequireClaim(PERM_A, PERM_A));
                o.AddPolicy(PERM_B, p => p.RequireClaim(PERM_B, PERM_B));
            })
            .BuildServiceProvider();

        return new PageApiController(CreateApi(), services.GetRequiredService<IAuthorizationService>())
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = user }
            }
        };
    }

    private static ClaimsPrincipal Anonymous() => new ClaimsPrincipal(new ClaimsIdentity());

    private static ClaimsPrincipal User(params string[] claims) =>
        new ClaimsPrincipal(new ClaimsIdentity(claims.Select(c => new Claim(c, c)), "test"));

    private async Task SavePage(IApi api, Guid id, string title, Guid? parentId, int sortOrder,
        DateTime? published = null, bool hidden = false, string navigationTitle = null,
        string[] permissions = null)
    {
        var page = await ChildrenTestPage.CreateAsync(api);
        page.Id = id;
        page.SiteId = SITE_ID;
        page.Title = title;
        page.NavigationTitle = navigationTitle;
        page.ParentId = parentId;
        page.SortOrder = sortOrder;
        page.IsHidden = hidden;
        page.Published = published ?? DateTime.Now.AddDays(-1);
        foreach (var p in permissions ?? Array.Empty<string>())
        {
            page.Permissions.Add(p);
        }
        await api.Pages.SaveAsync(page);
    }
}
