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
using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Xunit;
using Piranha.Tests.Services;
using Piranha.WebApi;

namespace Piranha.Tests.WebApi;

[Collection("Integration tests")]
public class ArchiveMonthsApiTests : ArchiveMonthsTestBase
{
    private class TestAuthHandler : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        public TestAuthHandler(IOptionsMonitor<AuthenticationSchemeOptions> options,
            ILoggerFactory logger, UrlEncoder encoder) : base(options, logger, encoder) { }

        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            if (!Request.Headers.ContainsKey("X-Posts-Claim"))
            {
                return Task.FromResult(AuthenticateResult.NoResult());
            }
            var identity = new ClaimsIdentity(new[]
            {
                new Claim(Piranha.WebApi.Permissions.Posts, Piranha.WebApi.Permissions.Posts)
            }, "Test");
            return Task.FromResult(AuthenticateResult.Success(
                new AuthenticationTicket(new ClaimsPrincipal(identity), "Test")));
        }
    }

    private TestServer CreateServer(bool allowAnonymous)
    {
        var builder = new WebHostBuilder()
            .ConfigureServices(services =>
            {
                foreach (var d in CreateServiceCollection())
                {
                    services.Add(d);
                }
                services.AddPiranhaApi(o => o.AllowAnonymousAccess = allowAnonymous);
                services.AddAuthentication("Test")
                    .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>("Test", null);
                services.AddControllers().AddApplicationPart(typeof(ArchiveApiController).Assembly);
            })
            .Configure(app =>
            {
                app.UseRouting();
                app.UseAuthentication();
                app.UseAuthorization();
                app.UseEndpoints(e => e.MapControllers());
            });
        return new TestServer(builder);
    }

    private static HttpRequestMessage Get(string url, bool withClaim = false)
    {
        var req = new HttpRequestMessage(HttpMethod.Get, url);
        if (withClaim)
        {
            req.Headers.Add("X-Posts-Claim", "1");
        }
        return req;
    }

    private static async Task<(int, int, int)[]> MonthsAsync(HttpResponseMessage response)
    {
        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return doc.RootElement.EnumerateArray()
            .Select(e => (e.GetProperty("year").GetInt32(),
                e.GetProperty("month").GetInt32(),
                e.GetProperty("postCount").GetInt32())).ToArray();
    }

    [Fact]
    public async Task ReturnsMonthsNewestFirst()
    {
        using var server = CreateServer(true);
        using var client = server.CreateClient();

        var res = await client.SendAsync(Get($"api/archive/{BLOG_ID}/months"));

        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        Assert.Equal(new[] { (2026, 3, 3), (2026, 2, 2), (2025, 12, 1), (2025, 1, 1) }, await MonthsAsync(res));
    }

    [Fact]
    public async Task CategoryQueryNarrowsTheSummary()
    {
        using var server = CreateServer(true);
        using var client = server.CreateClient();

        var res = await client.SendAsync(Get($"api/archive/{BLOG_ID}/months?category={_tips}"));

        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        Assert.Equal(new[] { (2026, 3, 1), (2026, 2, 1), (2025, 1, 1) }, await MonthsAsync(res));
    }

    [Fact]
    public async Task TagQueryNarrowsTheSummary()
    {
        using var server = CreateServer(true);
        using var client = server.CreateClient();

        var res = await client.SendAsync(Get($"api/archive/{BLOG_ID}/months?tag={_beta}"));

        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        Assert.Equal(new[] { (2026, 3, 1), (2026, 2, 1) }, await MonthsAsync(res));
    }

    [Fact]
    public async Task CategoryAndTagQueryCombine()
    {
        using var server = CreateServer(true);
        using var client = server.CreateClient();

        var res = await client.SendAsync(Get($"api/archive/{BLOG_ID}/months?category={_news}&tag={_beta}"));

        Assert.Equal(new[] { (2026, 3, 1) }, await MonthsAsync(res));
    }

    [Fact]
    public async Task EmptyArchiveReturnsEmptyArray()
    {
        using var server = CreateServer(true);
        using var client = server.CreateClient();

        var res = await client.SendAsync(Get($"api/archive/{EMPTY_BLOG_ID}/months"));

        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        Assert.Equal("[]", await res.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task UnknownArchiveIsNotFound()
    {
        using var server = CreateServer(true);
        using var client = server.CreateClient();

        var res = await client.SendAsync(Get($"api/archive/{Guid.NewGuid()}/months"));

        Assert.Equal(HttpStatusCode.NotFound, res.StatusCode);
    }

    [Theory]
    [InlineData("category=abc")]
    [InlineData("tag=abc")]
    public async Task InvalidFilterIdIsBadRequest(string query)
    {
        using var server = CreateServer(true);
        using var client = server.CreateClient();

        var res = await client.SendAsync(Get($"api/archive/{BLOG_ID}/months?{query}"));

        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
    }

    [Fact]
    public async Task AnonymousOffRequiresPostsClaim()
    {
        using var server = CreateServer(false);
        using var client = server.CreateClient();

        var res = await client.SendAsync(Get($"api/archive/{BLOG_ID}/months"));
        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);

        res = await client.SendAsync(Get($"api/archive/{BLOG_ID}/months", true));
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        Assert.Equal(4, (await MonthsAsync(res)).Length);
    }

    [Fact]
    public async Task UnauthorizedIsCheckedBeforeLookup()
    {
        using var server = CreateServer(false);
        using var client = server.CreateClient();

        var res = await client.SendAsync(Get($"api/archive/{Guid.NewGuid()}/months"));
        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);

        res = await client.SendAsync(Get($"api/archive/{Guid.NewGuid()}/months", true));
        Assert.Equal(HttpStatusCode.NotFound, res.StatusCode);
    }

    [Fact]
    public async Task AnonymousOnServesWithoutClaim()
    {
        using var server = CreateServer(true);
        using var client = server.CreateClient();

        var res = await client.SendAsync(Get($"api/archive/{BLOG_ID}/months"));

        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
    }
}
