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
using Piranha.AttributeBuilder;
using Piranha.Models;
using Piranha.WebApi;

namespace Piranha.Tests.WebApi;

[Collection("Integration tests")]
public class PostRelatedApiTests : BaseTestsAsync
{
    private readonly Guid SITE_ID = Guid.NewGuid();
    private readonly Guid BLOG_ID = Guid.NewGuid();
    private Guid _a, _b, _c, _d, _e, _q;
    private readonly List<Guid> _more = new List<Guid>();

    [PageType(Title = "Api blog page")]
    public class ApiBlogPage : Models.Page<ApiBlogPage> { }

    [PostType(Title = "Api PostType")]
    public class ApiPost : Models.Post<ApiPost> { }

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
                services.AddControllers().AddApplicationPart(typeof(PostApiController).Assembly);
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

    private static async Task<Guid[]> IdsAsync(HttpResponseMessage response)
    {
        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return doc.RootElement.EnumerateArray()
            .Select(e => e.GetProperty("id").GetGuid()).ToArray();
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

    private async Task<Guid> AddAsync(IApi api, string title, string[] tags, int daysAgo)
    {
        var post = await ApiPost.CreateAsync(api);
        post.Id = Guid.NewGuid();
        post.BlogId = BLOG_ID;
        post.Title = title;
        post.Category = new Taxonomy { Title = "General" };
        foreach (var t in tags)
        {
            post.Tags.Add(new Taxonomy { Title = t });
        }
        post.Published = DateTime.Now.AddDays(-daysAgo);
        await api.Posts.SaveAsync(post);
        return post.Id;
    }

    public override async Task InitializeAsync()
    {
        _services = CreateServiceCollection().BuildServiceProvider();

        using (var api = CreateApi())
        {
            Piranha.App.Init(api);

            new ContentTypeBuilder(api)
                .AddType(typeof(ApiBlogPage))
                .AddType(typeof(ApiPost))
                .Build();

            await api.Sites.SaveAsync(new Site
            {
                Id = SITE_ID,
                Title = "Api Site",
                InternalId = "ApiSite",
                IsDefault = true
            });
            var page = await ApiBlogPage.CreateAsync(api);
            page.Id = BLOG_ID;
            page.SiteId = SITE_ID;
            page.Title = "Api Blog";
            await api.Pages.SaveAsync(page);

            _a = await AddAsync(api, "A", new[] { "x", "y" }, 1);
            _b = await AddAsync(api, "B", new[] { "x", "y" }, 9);
            _c = await AddAsync(api, "C", new[] { "x" }, 5);
            _d = await AddAsync(api, "D", new[] { "x" }, 2);
            _e = await AddAsync(api, "E", new[] { "z" }, 3);
            for (var i = 0; i < 12; i++)
            {
                _more.Add(await AddAsync(api, "M" + i, new[] { "q" }, 20 + i));
            }
            _q = await AddAsync(api, "Q", new[] { "q" }, 30);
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

    [Fact]
    public async Task KnownPostReturnsRelatedPosts()
    {
        using var server = CreateServer(true);
        using var client = server.CreateClient();

        var res = await client.SendAsync(Get($"api/post/{_a}/related"));
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        Assert.Equal(new[] { _b, _d, _c }, await IdsAsync(res));

        res = await client.SendAsync(Get($"api/post/{_a}/related?count=2"));
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        Assert.Equal(new[] { _b, _d }, await IdsAsync(res));
    }

    [Fact]
    public async Task DefaultIsThreeAndCapIsTenOverHttp()
    {
        using var server = CreateServer(true);
        using var client = server.CreateClient();

        var res = await client.SendAsync(Get($"api/post/{_q}/related"));
        Assert.Equal(_more.Take(3), await IdsAsync(res));

        res = await client.SendAsync(Get($"api/post/{_q}/related?count=50"));
        Assert.Equal(_more.Take(10), await IdsAsync(res));
    }

    [Fact]
    public async Task BlogIdAsFirstSegmentIsNotFound()
    {
        // `{archiveId}/related` is taken by the related route; a blog id is not a post.
        using var server = CreateServer(true);
        using var client = server.CreateClient();

        var res = await client.SendAsync(Get($"api/post/{BLOG_ID}/related"));
        Assert.Equal(HttpStatusCode.NotFound, res.StatusCode);
    }

    [Fact]
    public async Task UnauthorizedIsCheckedBeforeCountAndCountBeforeLookup()
    {
        using (var server = CreateServer(false))
        using (var client = server.CreateClient())
        {
            var res = await client.SendAsync(Get($"api/post/{_a}/related?count=0"));
            Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);
        }
        using (var server = CreateServer(true))
        using (var client = server.CreateClient())
        {
            var res = await client.SendAsync(Get($"api/post/{Guid.NewGuid()}/related?count=0"));
            Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
        }
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-1")]
    [InlineData("abc")]
    public async Task InvalidCountIsBadRequest(string count)
    {
        using var server = CreateServer(true);
        using var client = server.CreateClient();

        var res = await client.SendAsync(Get($"api/post/{_a}/related?count={count}"));
        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
    }

    [Fact]
    public async Task UnknownIdIsNotFoundAndServiceReturnsNull()
    {
        using (var api = CreateApi())
        {
            Assert.Null(await api.Posts.GetRelatedAsync<PostBase>(Guid.NewGuid()));
        }

        using var server = CreateServer(true);
        using var client = server.CreateClient();
        var res = await client.SendAsync(Get($"api/post/{Guid.NewGuid()}/related"));
        Assert.Equal(HttpStatusCode.NotFound, res.StatusCode);
    }

    [Fact]
    public async Task AnonymousOffRequiresPostsClaim()
    {
        using var server = CreateServer(false);
        using var client = server.CreateClient();

        var res = await client.SendAsync(Get($"api/post/{_a}/related"));
        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);

        res = await client.SendAsync(Get($"api/post/{_a}/related", true));
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        Assert.Equal(new[] { _b, _d, _c }, await IdsAsync(res));
    }

    [Fact]
    public async Task AnonymousOnServesWithoutClaim()
    {
        using var server = CreateServer(true);
        using var client = server.CreateClient();

        var res = await client.SendAsync(Get($"api/post/{_a}/related"));
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
    }

    [Fact]
    public async Task ExistingPostEndpointsStillResolve()
    {
        using var server = CreateServer(true);
        using var client = server.CreateClient();

        var res = await client.SendAsync(Get($"api/post/{_a}"));
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        using (var doc = JsonDocument.Parse(await res.Content.ReadAsStringAsync()))
        {
            Assert.Equal(_a, doc.RootElement.GetProperty("id").GetGuid());
        }

        string slug;
        using (var api = CreateApi())
        {
            slug = (await api.Posts.GetByIdAsync<PostInfo>(_a)).Slug;
        }
        res = await client.SendAsync(Get($"api/post/{BLOG_ID}/{slug}"));
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        using (var doc = JsonDocument.Parse(await res.Content.ReadAsStringAsync()))
        {
            Assert.Equal(_a, doc.RootElement.GetProperty("id").GetGuid());
        }
    }
}
