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
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Piranha.AspNetCore.Services;
using Piranha.AttributeBuilder;
using Piranha.Data.EF.SQLite;
using Piranha.Models;
using Xunit;

namespace Piranha.Tests;

/// <summary>
/// Public site behavior of expired posts, driven through an
/// in-process TestServer running the Piranha routing and
/// sitemap middleware.
/// </summary>
[Collection("Integration tests")]
public class PostExpiryPublicSiteTests : IAsyncLifetime
{
    private readonly Guid SITE_ID = Guid.NewGuid();
    private readonly Guid BLOG_ID = Guid.NewGuid();
    private readonly Guid FUTURE_ID = Guid.NewGuid();
    private readonly Guid PAST_ID = Guid.NewGuid();
    private readonly Guid NULL_ID = Guid.NewGuid();

    private const string FUTURE_SLUG = "expiry-future-post";
    private const string PAST_SLUG = "expiry-past-post";
    private const string NULL_SLUG = "expiry-null-post";

    private const string FUTURE_TITLE = "Future expiry title";
    private const string PAST_TITLE = "Past expiry title";
    private const string NULL_TITLE = "Never expires title";

    [PageType(Id = "ExpiryBlog", Title = "Expiry blog", IsArchive = true)]
    public class ExpiryBlog : Models.Page<ExpiryBlog> { }

    [PostType(Id = "ExpiryPost", Title = "Expiry post")]
    public class ExpiryPost : Models.Post<ExpiryPost> { }

    private TestServer _server;
    private HttpClient _client;

    public async Task InitializeAsync()
    {
        _server = new TestServer(new WebHostBuilder()
            .ConfigureServices(services =>
            {
                services
                    .AddPiranhaEF<SQLiteDb>(db => db.UseSqlite("Filename=./piranha.tests.db"))
                    .AddPiranha(o => o.UseCms())
                    .AddMemoryCache()
                    .AddDistributedMemoryCache()
                    .AddPiranhaFileStorage();
            })
            .Configure(app =>
            {
                // Stand-in for the MVC post controller: loads the routed
                // post through the model loader, 404 if there is none.
                app.Run(async context =>
                {
                    if (context.Request.Path.StartsWithSegments("/post")
                        && Guid.TryParse(context.Request.Query["id"], out var id))
                    {
                        var loader = context.RequestServices.GetRequiredService<IModelLoader>();
                        var post = await loader.GetPostAsync<PostBase>(id, context.User);

                        if (post != null)
                        {
                            await context.Response.WriteAsync("POST:" + post.Title);
                            return;
                        }
                    }
                    context.Response.StatusCode = 404;
                });
            }));
        _client = _server.CreateClient();

        using (var scope = _server.Services.CreateScope())
        {
            var api = scope.ServiceProvider.GetRequiredService<IApi>();
            Piranha.App.Init(api);

            new ContentTypeBuilder(api)
                .AddType(typeof(ExpiryBlog))
                .AddType(typeof(ExpiryPost))
                .Build();

            await api.Sites.SaveAsync(new Site
            {
                Id = SITE_ID,
                Title = "Expiry Site",
                InternalId = "ExpiryPublicSite",
                IsDefault = true
            });

            var blog = await ExpiryBlog.CreateAsync(api);
            blog.Id = BLOG_ID;
            blog.SiteId = SITE_ID;
            blog.Title = "Expiry blog";
            blog.Slug = "expiry-blog";
            blog.Published = DateTime.Now.AddDays(-30);
            await api.Pages.SaveAsync(blog);

            await AddPostAsync(api, FUTURE_ID, FUTURE_TITLE, FUTURE_SLUG, DateTime.Now.AddDays(7));
            await AddPostAsync(api, PAST_ID, PAST_TITLE, PAST_SLUG, DateTime.Now.AddMinutes(-5));
            await AddPostAsync(api, NULL_ID, NULL_TITLE, NULL_SLUG, null);
        }
    }

    public async Task DisposeAsync()
    {
        using (var scope = _server.Services.CreateScope())
        {
            var api = scope.ServiceProvider.GetRequiredService<IApi>();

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
        _client.Dispose();
        _server.Dispose();
    }

    private async Task AddPostAsync(IApi api, Guid id, string title, string slug, DateTime? expires)
    {
        var post = await ExpiryPost.CreateAsync(api);
        post.Id = id;
        post.BlogId = BLOG_ID;
        post.Category = new Models.Taxonomy { Title = "Expiry category" };
        post.Title = title;
        post.Slug = slug;
        post.Published = DateTime.Now.AddDays(-10);
        post.Expires = expires;
        await api.Posts.SaveAsync(post);
    }

    private async Task SetExpiresAsync(Guid id, DateTime? expires)
    {
        using (var scope = _server.Services.CreateScope())
        {
            var api = scope.ServiceProvider.GetRequiredService<IApi>();
            var post = await api.Posts.GetByIdAsync<ExpiryPost>(id);

            post.Expires = expires;
            await api.Posts.SaveAsync(post);
        }
    }

    private static string Url(string slug) => "/expiry-blog/" + slug;

    [Fact]
    public async Task FutureExpiryPermalinkReturnsPost()
    {
        var response = await _client.GetAsync(Url(FUTURE_SLUG));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("POST:" + FUTURE_TITLE, await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task PastExpiryPermalinkReturnsNotFound()
    {
        var response = await _client.GetAsync(Url(PAST_SLUG));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.DoesNotContain(PAST_TITLE, await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task NullExpiryPermalinkReturnsPost()
    {
        var response = await _client.GetAsync(Url(NULL_SLUG));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("POST:" + NULL_TITLE, await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task ModelLoaderReturnsNullWhenExpired()
    {
        using (var scope = _server.Services.CreateScope())
        {
            var loader = scope.ServiceProvider.GetRequiredService<IModelLoader>();
            var user = new ClaimsPrincipal();

            Assert.Null(await loader.GetPostAsync<PostBase>(PAST_ID, user));
            Assert.Equal(FUTURE_TITLE, (await loader.GetPostAsync<PostBase>(FUTURE_ID, user))?.Title);
            Assert.Equal(NULL_TITLE, (await loader.GetPostAsync<PostBase>(NULL_ID, user))?.Title);
        }
    }

    [Fact]
    public async Task SitemapListsLivePostsAndOmitsExpired()
    {
        var response = await _client.GetAsync("/sitemap.xml");
        var xml = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("http://localhost" + Url(FUTURE_SLUG) + "<", xml);
        Assert.Contains("http://localhost" + Url(NULL_SLUG) + "<", xml);
        Assert.DoesNotContain(PAST_SLUG, xml);
    }

    [Fact]
    public async Task MovingExpiryToFutureRestoresPermalinkAndSitemap()
    {
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync(Url(PAST_SLUG))).StatusCode);

        await SetExpiresAsync(PAST_ID, DateTime.Now.AddDays(3));

        var response = await _client.GetAsync(Url(PAST_SLUG));
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("POST:" + PAST_TITLE, await response.Content.ReadAsStringAsync());

        var xml = await (await _client.GetAsync("/sitemap.xml")).Content.ReadAsStringAsync();
        Assert.Contains("http://localhost" + Url(PAST_SLUG) + "<", xml);
    }

    [Fact]
    public async Task ClearingExpiryRestoresPermalink()
    {
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync(Url(PAST_SLUG))).StatusCode);

        await SetExpiresAsync(PAST_ID, null);

        var response = await _client.GetAsync(Url(PAST_SLUG));
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("POST:" + PAST_TITLE, await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task SettingExpiryInThePastHidesPublishedPost()
    {
        Assert.Equal(HttpStatusCode.OK, (await _client.GetAsync(Url(NULL_SLUG))).StatusCode);

        await SetExpiresAsync(NULL_ID, DateTime.Now.AddMinutes(-1));

        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync(Url(NULL_SLUG))).StatusCode);
        var xml = await (await _client.GetAsync("/sitemap.xml")).Content.ReadAsStringAsync();
        Assert.DoesNotContain(NULL_SLUG, xml);
    }
}
