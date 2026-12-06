/*
 * Copyright (c) .NET Foundation and Contributors
 *
 * This software may be modified and distributed under the terms
 * of the MIT license. See the LICENSE file for details.
 *
 * https://github.com/piranhacms/piranha.core
 *
 */

using System.Reflection;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.DependencyInjection;
using Piranha.AspNetCore.Models;
using Piranha.Models;
using Piranha.Security;
using Xunit;

namespace Piranha.Tests.AspNetCore;

/// <summary>
/// Unit tests for the search binding of the archive page model. The authorization
/// service is faked at the system edge; no database is used.
/// </summary>
public class ArchivePageSearchTests
{
    private const string TestModule = "ArchivePageSearchTests";
    private const string GrantedPermission = "ArchivePageSearchGranted";
    private const string MissingPermission = "ArchivePageSearchMissing";
    private const string InternalPermission = "ArchivePageSearchInternal";

    static ArchivePageSearchTests()
    {
        Piranha.App.Permissions[TestModule].Add(new PermissionItem { Name = GrantedPermission, Title = GrantedPermission });
        Piranha.App.Permissions[TestModule].Add(new PermissionItem { Name = MissingPermission, Title = MissingPermission });
        Piranha.App.Permissions[TestModule].Add(new PermissionItem { Name = InternalPermission, Title = InternalPermission, IsInternal = true });
    }

    /// <summary>Accepts only the permissions it was given.</summary>
    private sealed class FakeAuthorizationService : IAuthorizationService
    {
        private readonly ISet<string> _granted;

        public FakeAuthorizationService(params string[] granted) => _granted = new HashSet<string>(granted);

        public Task<AuthorizationResult> AuthorizeAsync(ClaimsPrincipal user, object resource,
            IEnumerable<IAuthorizationRequirement> requirements) => Task.FromResult(AuthorizationResult.Failed());

        public Task<AuthorizationResult> AuthorizeAsync(ClaimsPrincipal user, object resource, string policyName) =>
            Task.FromResult(_granted.Contains(policyName) ? AuthorizationResult.Success() : AuthorizationResult.Failed());
    }

    /// <summary>Exposes the protected helper of the page model.</summary>
    private sealed class TestArchivePage : ArchivePage<PageInfo, PostInfo>
    {
        public TestArchivePage(IAuthorizationService auth) : base(null, null)
        {
            var services = new ServiceCollection();
            if (auth != null)
            {
                services.AddSingleton(auth);
            }
            PageContext = new PageContext
            {
                HttpContext = new DefaultHttpContext
                {
                    RequestServices = services.BuildServiceProvider(),
                    User = new ClaimsPrincipal(new ClaimsIdentity())
                }
            };
        }

        public Task<IList<string>> HiddenPermissions() => GetHiddenPermissionsAsync();
    }

    [Fact]
    public async Task GetHiddenPermissions_CallerLacksOnePublicPermission_ReturnsOnlyThatOne()
    {
        var page = new TestArchivePage(new FakeAuthorizationService(GrantedPermission));

        var hidden = await page.HiddenPermissions();

        Assert.Contains(MissingPermission, hidden);
        Assert.DoesNotContain(GrantedPermission, hidden);
    }

    [Fact]
    public async Task GetHiddenPermissions_PermissionIsInternal_IsNeverHidden()
    {
        var page = new TestArchivePage(new FakeAuthorizationService());

        var hidden = await page.HiddenPermissions();

        Assert.DoesNotContain(InternalPermission, hidden);
    }

    [Fact]
    public async Task GetHiddenPermissions_CallerHoldsEveryPermission_ReturnsNone()
    {
        var all = Piranha.App.Permissions.GetPublicPermissions().Select(p => p.Name).ToArray();
        var page = new TestArchivePage(new FakeAuthorizationService(all));

        var hidden = await page.HiddenPermissions();

        Assert.Empty(hidden);
    }

    [Fact]
    public async Task GetHiddenPermissions_NoAuthorizationService_HidesEveryPublicPermission()
    {
        var page = new TestArchivePage(null);

        var hidden = await page.HiddenPermissions();

        Assert.Contains(GrantedPermission, hidden);
        Assert.Contains(MissingPermission, hidden);
    }

    [Theory]
    [InlineData(nameof(ArchivePage<PageInfo, PostInfo>.SearchText), "q")]
    [InlineData(nameof(ArchivePage<PageInfo, PostInfo>.IsSearch), "search")]
    public void SearchProperties_AreBoundFromTheQueryStringOnGet(string property, string name)
    {
        var attribute = typeof(ArchivePage<PageInfo, PostInfo>).GetProperty(property)
            .GetCustomAttribute<BindPropertyAttribute>();

        Assert.NotNull(attribute);
        Assert.Equal(name, attribute.Name);
        Assert.True(attribute.SupportsGet);
    }
}
