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
using Piranha.Models;
using Piranha.Security;
using Xunit;

namespace Piranha.Tests.AspNetCore;

/// <summary>
/// Unit tests for the hidden permission computation of the archive page. Only the
/// authorization service, a system edge, is faked.
/// </summary>
public class ArchivePageSearchTests
{
    private const string Module = "ArchivePageSearchTests";
    private const string GrantedPermission = "ArchivePageSearchTests.Granted";
    private const string DeniedPermission = "ArchivePageSearchTests.Denied";
    private const string InternalPermission = "ArchivePageSearchTests.Internal";

    private class FakeAuthorizationService : IAuthorizationService
    {
        private readonly HashSet<string> _granted;

        public ClaimsPrincipal LastUser { get; private set; }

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
            LastUser = user;
            return Task.FromResult(_granted.Contains(policyName)
                ? AuthorizationResult.Success()
                : AuthorizationResult.Failed());
        }
    }

    private class TestArchivePage : ArchivePage<DynamicPage>
    {
        public TestArchivePage() : base(null, null) { }

        public Task<IList<string>> HiddenPermissions() => GetHiddenPermissionsAsync();
    }

    private static TestArchivePage CreatePage(IAuthorizationService auth, ClaimsPrincipal user)
    {
        var services = new ServiceCollection();
        services.AddSingleton(auth);

        var page = new TestArchivePage();
        page.PageContext.HttpContext = new DefaultHttpContext
        {
            RequestServices = services.BuildServiceProvider(),
            User = user
        };
        return page;
    }

    public ArchivePageSearchTests()
    {
        Piranha.App.Permissions[Module].Clear();
        Piranha.App.Permissions[Module].Add(new PermissionItem { Name = GrantedPermission, Title = "Granted" });
        Piranha.App.Permissions[Module].Add(new PermissionItem { Name = DeniedPermission, Title = "Denied" });
        Piranha.App.Permissions[Module].Add(new PermissionItem { Name = InternalPermission, Title = "Internal", IsInternal = true });
    }

    [Fact]
    public async Task Hidden_Permissions_Are_The_Public_Permissions_The_Caller_Lacks()
    {
        var page = CreatePage(new FakeAuthorizationService(GrantedPermission), new ClaimsPrincipal());

        var hidden = await page.HiddenPermissions();

        Assert.Contains(DeniedPermission, hidden);
        Assert.DoesNotContain(GrantedPermission, hidden);
    }

    [Fact]
    public async Task Internal_Permissions_Are_Never_Hidden()
    {
        var page = CreatePage(new FakeAuthorizationService(), new ClaimsPrincipal());

        var hidden = await page.HiddenPermissions();

        Assert.DoesNotContain(InternalPermission, hidden);
    }

    [Fact]
    public async Task Nothing_Is_Hidden_From_A_Caller_With_Every_Permission()
    {
        var page = CreatePage(new FakeAuthorizationService(Piranha.App.Permissions.GetPublicPermissions().Select(p => p.Name).ToArray()),
            new ClaimsPrincipal());

        var hidden = await page.HiddenPermissions();

        Assert.Empty(hidden);
    }

    [Fact]
    public async Task Authorization_Is_Checked_For_The_Current_User()
    {
        var user = new ClaimsPrincipal(new ClaimsIdentity("test"));
        var auth = new FakeAuthorizationService();
        var page = CreatePage(auth, user);

        await page.HiddenPermissions();

        Assert.Same(user, auth.LastUser);
    }

    [Fact]
    public void Search_Properties_Default_To_No_Search()
    {
        var page = new TestArchivePage();

        Assert.Null(page.SearchText);
        Assert.False(page.IsSearch);
    }

    [Fact]
    public void IsSearch_Is_Set_Only_By_The_Routing_Middleware_Item()
    {
        var page = CreatePage(new FakeAuthorizationService(), new ClaimsPrincipal());
        Assert.False(page.IsSearch);

        page.HttpContext.Items[Piranha.AspNetCore.Http.RoutingMiddleware.SearchRouteItemKey] = true;

        Assert.True(page.IsSearch);
    }

    [Fact]
    public void A_Client_Supplied_Search_Parameter_Does_Not_Make_The_Request_A_Search()
    {
        var page = CreatePage(new FakeAuthorizationService(), new ClaimsPrincipal());
        page.HttpContext.Request.QueryString = new QueryString("?search=true&q=rust");

        Assert.False(page.IsSearch);
        Assert.Null(typeof(TestArchivePage).GetProperty(nameof(ArchivePage<DynamicPage>.IsSearch))
            .GetCustomAttributes(typeof(Microsoft.AspNetCore.Mvc.BindPropertyAttribute), true).FirstOrDefault());
    }
}
