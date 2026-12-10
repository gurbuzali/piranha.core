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
public class ArchiveMonthsApiTests : BaseTestsAsync
{
    private readonly Guid SITE_ID = Guid.NewGuid();
    private readonly Guid BLOG_ID = Guid.NewGuid();
    private readonly Guid EMPTY_BLOG_ID = Guid.NewGuid();
    private readonly Guid PLAIN_PAGE_ID = Guid.NewGuid();
    private Guid _catA, _catB, _tagX, _firstPost;

    [PageType(Title = "Months api blog", IsArchive = true)]
    public class MonthsApiBlog : Models.Page<MonthsApiBlog> { }

    [PageType(Title = "Months api plain")]
    public class MonthsApiPlain : Models.Page<MonthsApiPlain> { }

    [PostType(Title = "Months api post")]
    public class MonthsApiPost : Models.Post<MonthsApiPost> { }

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
            .Select(e => (e.GetProperty("year").GetInt32(), e.GetProperty("month").GetInt32(),
                e.GetProperty("count").GetInt32())).ToArray();
    }

    private async Task<Guid> AddAsync(IApi api, DateTime? published, string category, string[] tags)
    {
        var post = await MonthsApiPost.CreateAsync(api);
        post.Id = Guid.NewGuid();
        post.BlogId = BLOG_ID;
        post.Title = "Post " + post.Id;
        post.Category = new Taxonomy { Title = category };
        foreach (var t in tags)
        {
            post.Tags.Add(new Taxonomy { Title = t });
        }
        post.Published = published;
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
                .AddType(typeof(MonthsApiBlog))
                .AddType(typeof(MonthsApiPlain))
                .AddType(typeof(MonthsApiPost))
                .Build();

            await api.Sites.SaveAsync(new Site
            {
                Id = SITE_ID,
                Title = "Months Api Site",
                InternalId = "MonthsApiSite",
                IsDefault = true
            });
            foreach (var id in new[] { BLOG_ID, EMPTY_BLOG_ID })
            {
                var page = await MonthsApiBlog.CreateAsync(api);
                page.Id = id;
                page.SiteId = SITE_ID;
                page.Title = "Blog " + id;
                await api.Pages.SaveAsync(page);
            }
            var plain = await MonthsApiPlain.CreateAsync(api);
            plain.Id = PLAIN_PAGE_ID;
            plain.SiteId = SITE_ID;
            plain.Title = "Plain";
            await api.Pages.SaveAsync(plain);

            // Dec 2025: 2 (A,x) + 1 (B,y); Nov 2025: 1 (B,y); Oct 2025: 1 (A,x); a draft and a future post
            _firstPost = await AddAsync(api, new DateTime(2025, 12, 3), "A", new[] { "x" });
            await AddAsync(api, new DateTime(2025, 12, 4), "A", new[] { "x" });
            var b = await AddAsync(api, new DateTime(2025, 12, 5), "B", new[] { "y" });
            await AddAsync(api, new DateTime(2025, 11, 5), "B", new[] { "y" });
            await AddAsync(api, new DateTime(2025, 10, 5), "A", new[] { "x" });
            await AddAsync(api, null, "A", new[] { "x" });
            await AddAsync(api, DateTime.Now.AddDays(30), "A", new[] { "x" });

            var info = await api.Posts.GetByIdAsync<PostInfo>(_firstPost);
            _catA = info.Category.Id;
            _tagX = info.Tags[0].Id;
            _catB = (await api.Posts.GetByIdAsync<PostInfo>(b)).Category.Id;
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
            await api.Pages.DeleteAsync(EMPTY_BLOG_ID);
            await api.Pages.DeleteAsync(PLAIN_PAGE_ID);
            foreach (var t in await api.PageTypes.GetAllAsync())
            {
                await api.PageTypes.DeleteAsync(t);
            }
            await api.Sites.DeleteAsync(SITE_ID);
        }
    }

    [Fact]
    public async Task ReturnsMonthsAsJsonNewestFirst()
    {
        using var server = CreateServer(true);
        using var client = server.CreateClient();

        var res = await client.SendAsync(Get($"api/archive/{BLOG_ID}/months"));
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        var body = await res.Content.ReadAsStringAsync();
        Assert.Equal("[{\"year\":2025,\"month\":12,\"count\":3},{\"year\":2025,\"month\":11,\"count\":1},{\"year\":2025,\"month\":10,\"count\":1}]", body);
    }

    [Fact]
    public async Task CategoryAndTagNarrowTheResult()
    {
        using var server = CreateServer(true);
        using var client = server.CreateClient();

        var res = await client.SendAsync(Get($"api/archive/{BLOG_ID}/months?category={_catA}"));
        Assert.Equal(new[] { (2025, 12, 2), (2025, 10, 1) }, await MonthsAsync(res));

        res = await client.SendAsync(Get($"api/archive/{BLOG_ID}/months?tag={_tagX}"));
        Assert.Equal(new[] { (2025, 12, 2), (2025, 10, 1) }, await MonthsAsync(res));

        res = await client.SendAsync(Get($"api/archive/{BLOG_ID}/months?category={_catA}&tag={_tagX}"));
        Assert.Equal(new[] { (2025, 12, 2), (2025, 10, 1) }, await MonthsAsync(res));

        res = await client.SendAsync(Get($"api/archive/{BLOG_ID}/months?category={_catB}&tag={_tagX}"));
        Assert.Empty(await MonthsAsync(res));

        res = await client.SendAsync(Get($"api/archive/{BLOG_ID}/months?category={_catB}"));
        Assert.Equal(new[] { (2025, 12, 1), (2025, 11, 1) }, await MonthsAsync(res));

        res = await client.SendAsync(Get($"api/archive/{BLOG_ID}/months?category={_catA}&tag={Guid.NewGuid()}"));
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        Assert.Empty(await MonthsAsync(res));
    }

    [Fact]
    public async Task UnparseableFilterIsBadRequest()
    {
        using var server = CreateServer(true);
        using var client = server.CreateClient();

        var res = await client.SendAsync(Get($"api/archive/{BLOG_ID}/months?category=abc"));
        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
    }

    [Fact]
    public async Task UnknownOrNonArchiveIdIsNotFound()
    {
        using (var api = CreateApi())
        {
            Assert.Null(await api.Archives.GetMonthsAsync(Guid.NewGuid()));
            Assert.Null(await api.Archives.GetMonthsAsync(PLAIN_PAGE_ID));
        }

        using var server = CreateServer(true);
        using var client = server.CreateClient();
        var res = await client.SendAsync(Get($"api/archive/{Guid.NewGuid()}/months"));
        Assert.Equal(HttpStatusCode.NotFound, res.StatusCode);
        res = await client.SendAsync(Get($"api/archive/{PLAIN_PAGE_ID}/months"));
        Assert.Equal(HttpStatusCode.NotFound, res.StatusCode);
    }

    [Fact]
    public async Task EmptyArchiveIsOkWithEmptyArray()
    {
        using var server = CreateServer(true);
        using var client = server.CreateClient();

        var res = await client.SendAsync(Get($"api/archive/{EMPTY_BLOG_ID}/months"));
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        Assert.Equal("[]", await res.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task AnonymousOffRequiresPostsClaim()
    {
        using var server = CreateServer(false);
        using var client = server.CreateClient();

        var res = await client.SendAsync(Get($"api/archive/{BLOG_ID}/months"));
        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);

        res = await client.SendAsync(Get($"api/archive/{Guid.NewGuid()}/months"));
        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);

        res = await client.SendAsync(Get($"api/archive/{BLOG_ID}/months", true));
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        Assert.Equal(3, (await MonthsAsync(res)).Length);
    }

    [Fact]
    public async Task AnonymousOnServesWithoutClaim()
    {
        using var server = CreateServer(true);
        using var client = server.CreateClient();

        var res = await client.SendAsync(Get($"api/archive/{BLOG_ID}/months"));
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
    }

    [Fact]
    public async Task ExistingListingAndPostEndpointsAreUnchanged()
    {
        using (var api = CreateApi())
        {
            var archive = await api.Archives.GetByIdAsync(BLOG_ID);
            Assert.Equal(5, archive.TotalPosts);
        }

        using var server = CreateServer(true);
        using var client = server.CreateClient();
        var res = await client.SendAsync(Get($"api/post/{_firstPost}"));
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        using var doc = JsonDocument.Parse(await res.Content.ReadAsStringAsync());
        Assert.Equal(_firstPost, doc.RootElement.GetProperty("id").GetGuid());
    }
}
