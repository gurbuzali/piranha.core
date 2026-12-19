/*
 * Copyright (c) .NET Foundation and Contributors
 *
 * This software may be modified and distributed under the terms
 * of the MIT license. See the LICENSE file for details.
 *
 * https://github.com/piranhacms/piranha.core
 *
 */

using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using Piranha.AttributeBuilder;
using Piranha.Extend;
using Piranha.Extend.Fields;
using Piranha.Models;

namespace Piranha.Tests.Services;

[Collection("Integration tests")]
public class PostTestsMemoryCache : PostTests
{
    public override async Task InitializeAsync()
    {
        _cache = new Cache.MemoryCache((IMemoryCache)_services.GetService(typeof(IMemoryCache)));
        await base.InitializeAsync();
    }
}

[Collection("Integration tests")]
public class PostTestsDistributedCache : PostTests
{
    public override async Task InitializeAsync()
    {
        _cache = new Cache.DistributedCache((IDistributedCache)_services.GetService(typeof(IDistributedCache)));
        await base.InitializeAsync();
    }
}

[Collection("Integration tests")]
public class PostTests : BaseTestsAsync
{
    private readonly Guid SITE_ID = Guid.NewGuid();
    private readonly Guid BLOG_ID = Guid.NewGuid();
    private readonly Guid CAT_1_ID = Guid.NewGuid();
    private readonly Guid POST_1_ID = Guid.NewGuid();
    private readonly Guid POST_2_ID = Guid.NewGuid();
    private readonly Guid POST_3_ID = Guid.NewGuid();
    private readonly Guid POST_DI_ID = Guid.NewGuid();

    public interface IMyService
    {
        string Value { get; }
    }

    public class MyService : IMyService
    {
        public string Value { get; private set; } = "My service value";
    }

    [Piranha.Extend.FieldType(Name = "Fourth")]
    public class MyFourthField : Extend.Fields.SimpleField<string>
    {
        public void Init(IMyService myService)
        {
            Value = myService.Value;
        }
    }

    [PageType(Title = "Blog page")]
    public class BlogPage : Models.Page<BlogPage> { }

    [PostType(Title = "My PostType")]
    public class MyPost : Models.Post<MyPost>
    {
        [Region]
        public TextField Ingress { get; set; }
        [Region]
        public MarkdownField Body { get; set; }
    }

    [PostType(Title = "Missing PostType")]
    public class MissingPost : Models.Post<MissingPost>
    {
        [Region]
        public TextField Ingress { get; set; }
        [Region]
        public MarkdownField Body { get; set; }
    }

    [PostType(Title = "My CollectionPost")]
    public class MyCollectionPost : Models.Post<MyCollectionPost>
    {
        [Region]
        public IList<TextField> Texts { get; set; } = new List<TextField>();
    }

    [PostType(Title = "Injection PostType")]
    public class MyDIPost : Models.Post<MyDIPost>
    {
        [Region]
        public MyFourthField Body { get; set; }
    }

    public override async Task InitializeAsync()
    {
        _services = CreateServiceCollection()
            .AddSingleton<IMyService, MyService>()
            .BuildServiceProvider();

        using (var api = CreateApi())
        {
            Piranha.App.Init(api);

            Piranha.App.Fields.Register<MyFourthField>();

            new ContentTypeBuilder(api)
                .AddType(typeof(BlogPage))
                .AddType(typeof(MissingPost))
                .AddType(typeof(MyPost))
                .AddType(typeof(MyCollectionPost))
                .AddType(typeof(MyDIPost))
                .Build();

            // Add site
            var site = new Site
            {
                Id = SITE_ID,
                Title = "Post Site",
                InternalId = "PostSite",
                IsDefault = true
            };
            await api.Sites.SaveAsync(site);

            // Add blog page
            var page = await BlogPage.CreateAsync(api);
            page.Id = BLOG_ID;
            page.SiteId = SITE_ID;
            page.Title = "Blog";
            await api.Pages.SaveAsync(page);

            var category = new Models.Taxonomy
            {
                Id = CAT_1_ID,
                Title = "My category"
            };

            var post1 = await MyPost.CreateAsync(api);
            post1.Id = POST_1_ID;
            post1.BlogId = BLOG_ID;
            post1.Category = category;
            post1.Title = "My first post";
            post1.Ingress = "My first ingress";
            post1.Body = "My first body";
            post1.Blocks.Add(new Extend.Blocks.TextBlock
            {
                Body = "Sollicitudin Aenean"
            });
            post1.Blocks.Add(new Extend.Blocks.TextBlock
            {
                Body = "Ipsum Elit"
            });
            await api.Posts.SaveAsync(post1);

            var post2 = await MyPost.CreateAsync(api);
            post2.Id = POST_2_ID;
            post2.BlogId = BLOG_ID;
            post2.Category = category;
            post2.Title = "My second post";
            post2.Ingress = "My second ingress";
            post2.Body = "My second body";
            await api.Posts.SaveAsync(post2);

            var post3 = await MyPost.CreateAsync(api);
            post3.Id = POST_3_ID;
            post3.BlogId = BLOG_ID;
            post3.Category = category;
            post3.Title = "My third post";
            post3.Ingress = "My third ingress";
            post3.Body = "My third body";
            await api.Posts.SaveAsync(post3);

            var post4 = await MyCollectionPost.CreateAsync(api);
            post4.BlogId = BLOG_ID;
            post4.Category = category;
            post4.Title = "My collection post";
            post4.Texts.Add(new TextField
            {
                Value = "First text"
            });
            post4.Texts.Add(new TextField
            {
                Value = "Second text"
            });
            post4.Texts.Add(new TextField
            {
                Value = "Third text"
            });
            await api.Posts.SaveAsync(post4);

            var post6 = await MyDIPost.CreateAsync(api);
            post6.Id = POST_DI_ID;
            post6.BlogId = BLOG_ID;
            post6.Category = category;
            post6.Title = "My Injection Post";
            await api.Posts.SaveAsync(post6);
        }
    }

    public override async Task DisposeAsync()
    {
        using (var api = CreateApi())
        {
            var posts = await api.Posts.GetAllAsync(BLOG_ID);
            foreach (var post in posts)
            {
                await api.Posts.DeleteAsync(post);
            }

            var types = await api.PostTypes.GetAllAsync();
            foreach (var t in types)
            {
                await api.PostTypes.DeleteAsync(t);
            }

            await api.Pages.DeleteAsync(BLOG_ID);

            var pageTypes = await api.PageTypes.GetAllAsync();
            foreach (var t in pageTypes)
            {
                await api.PageTypes.DeleteAsync(t);
            }

            await api.Sites.DeleteAsync(SITE_ID);
        }
    }

    private async Task<MyPost> AddPostAsync(IApi api, string title, DateTime published,
        Guid? blogId = null, string permission = null, bool draft = false)
    {
        var post = await MyPost.CreateAsync(api);
        post.BlogId = blogId ?? BLOG_ID;
        post.Category = "My category";
        post.Title = title;
        post.Published = published;
        post.Blocks.Add(new Extend.Blocks.TextBlock { Body = title });
        if (permission != null)
        {
            post.Permissions.Add(permission);
        }
        if (draft)
        {
            await api.Posts.SaveDraftAsync(post);
        }
        else
        {
            await api.Posts.SaveAsync(post);
        }
        return post;
    }

    [Fact]
    public async Task AdjacentPostsStayInArchiveAndSkipUnpublishedPosts()
    {
        using var api = CreateApi();
        var date = DateTime.Today.AddDays(-10);
        var newest = await AddPostAsync(api, "Newest", date.AddDays(4));
        var oldest = await AddPostAsync(api, "Oldest", date);
        var middle = await AddPostAsync(api, "Middle", date.AddDays(2));
        await AddPostAsync(api, "Scheduled", DateTime.Today.AddDays(2));
        await AddPostAsync(api, "Draft", date.AddDays(3), draft: true);

        var other = await BlogPage.CreateAsync(api);
        other.SiteId = SITE_ID;
        other.Title = "Other archive";
        await api.Pages.SaveAsync(other);
        var foreign = await AddPostAsync(api, "Other post", date.AddDays(1), other.Id);
        try
        {
            var first = await api.Posts.GetAdjacentAsync(oldest.Id);
            Assert.Null(first.Previous);
            Assert.Equal(middle.Id, first.Next.Id);

            var neighbours = await api.Posts.GetAdjacentAsync(middle.Id);
            Assert.Equal(oldest.Id, neighbours.Previous.Id);
            Assert.Equal(newest.Id, neighbours.Next.Id);
            Assert.Equal($"/blog/{newest.Slug}", neighbours.Next.Permalink);

            var last = await api.Posts.GetAdjacentAsync(newest.Id);
            Assert.Equal(middle.Id, last.Previous.Id);
            Assert.Null(last.Next);

            var single = await api.Posts.GetAdjacentAsync(foreign.Id);
            Assert.Null(single.Previous);
            Assert.Null(single.Next);
        }
        finally
        {
            await api.Posts.DeleteAsync(foreign);
            await api.Pages.DeleteAsync(other.Id);
        }
    }

    [Fact]
    public async Task AdjacentPostsWalkEqualDatesInIdOrder()
    {
        using var api = CreateApi();
        var date = DateTime.Today.AddDays(-1);
        var posts = new[]
        {
            await AddPostAsync(api, "Alpha", date),
            await AddPostAsync(api, "Beta", date),
            await AddPostAsync(api, "Gamma", date)
        };
        var ids = posts.Select(p => p.Id).OrderBy(id => id).ToArray();
        var first = await api.Posts.GetAdjacentAsync(ids[0]);
        Assert.Null(first.Previous);
        Assert.Equal(ids[1], first.Next.Id);
        var middle = await api.Posts.GetAdjacentAsync(first.Next.Id);
        Assert.Equal(ids[0], middle.Previous.Id);
        Assert.Equal(ids[2], middle.Next.Id);
        var last = await api.Posts.GetAdjacentAsync(middle.Next.Id);
        Assert.Equal(ids[1], last.Previous.Id);
        Assert.Null(last.Next);
    }

    [Fact]
    public async Task AdjacentEndpointChecksAccessAndSkipsHiddenPosts()
    {
        using var api = CreateApi();
        var date = DateTime.Today.AddDays(-5);
        const string permission = "AdjacentMembers";
        Assert.DoesNotContain(Piranha.App.Permissions.GetPublicPermissions(), p => p.Name == permission);
        var first = await AddPostAsync(api, "First", date);
        var unresolved = await AddPostAsync(api, "Unresolved", date.AddHours(1), permission: "MissingPolicy");
        var restricted = await AddPostAsync(api, "Restricted", date.AddDays(1), permission: permission);
        var last = await AddPostAsync(api, "Last", date.AddDays(2));
        var draft = await AddPostAsync(api, "Draft", date, draft: true);
        var scheduled = await AddPostAsync(api, "Scheduled", DateTime.Today.AddDays(1));

        using var services = new ServiceCollection()
            .AddLogging()
            .AddAuthorizationCore(options =>
            {
                options.AddPolicy(WebApi.Permissions.Posts, p => p.RequireClaim("ReadPosts"));
                options.AddPolicy(permission, p => p.RequireClaim(permission));
            })
            .BuildServiceProvider();
        var policies = services.GetRequiredService<IAuthorizationPolicyProvider>();
        var controller = new WebApi.PostApiController(api, services.GetRequiredService<IAuthorizationService>())
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() }
        };
        Assert.IsType<UnauthorizedResult>(await controller.GetAdjacent(first.Id, policies));
        var identity = new ClaimsIdentity();
        identity.AddClaim(new Claim("ReadPosts", "true"));
        controller.HttpContext.User = new ClaimsPrincipal(identity);
        foreach (var id in new[] { Guid.NewGuid(), POST_1_ID, draft.Id, scheduled.Id, restricted.Id, unresolved.Id })
        {
            Assert.IsType<NotFoundResult>(await controller.GetAdjacent(id, policies));
        }

        var response = Assert.IsType<JsonResult>(await controller.GetAdjacent(first.Id, policies));
        var adjacent = Assert.IsType<AdjacentPosts>(response.Value);
        Assert.Null(adjacent.Previous);
        Assert.Equal(last.Id, adjacent.Next.Id);
        Assert.Empty(adjacent.Next.Blocks);
        var reverse = await api.Posts.GetAdjacentAsync(last.Id, new[] { permission, "MissingPolicy" });
        Assert.Equal(first.Id, reverse.Previous.Id);

        identity.AddClaim(new Claim(permission, "true"));
        response = Assert.IsType<JsonResult>(await controller.GetAdjacent(first.Id, policies));
        Assert.Equal(restricted.Id, Assert.IsType<AdjacentPosts>(response.Value).Next.Id);
    }

    [Fact]
    public async Task AdjacentLinksAreRecomputedForEachReaderWithPostCachingConfigured()
    {
        using var api = CreateApi();
        var date = DateTime.Today.AddDays(-5);
        var first = await AddPostAsync(api, "First", date);
        var restricted = await AddPostAsync(api, "Restricted", date.AddDays(1), permission: "Member");
        var last = await AddPostAsync(api, "Last", date.AddDays(2));
        var site = new Site();
        var options = new Piranha.AspNetCore.RoutingOptions();
        var middleware = new Piranha.AspNetCore.Http.RoutingMiddleware(
            _ => Task.CompletedTask, Microsoft.Extensions.Options.Options.Create(options));

        // Use the validators a publicly cached version of this post would have returned.
        var original = new DefaultHttpContext();
        Assert.False(middleware.HandleCache(original, site, first, 10));
        Assert.True(original.Response.GetTypedHeaders().CacheControl.Public);
        options.UsePostCaching = false;

        foreach (var member in new[] { true, false })
        {
            var context = new DefaultHttpContext();
            if (member)
            {
                context.User = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim("Member", "true") }));
            }
            context.Request.Headers["If-None-Match"] = original.Response.Headers["ETag"];
            context.Request.Headers["If-Modified-Since"] = original.Response.Headers["Last-Modified"];

            Assert.False(middleware.HandleCache(context, site, first, 10));
            Assert.Equal(StatusCodes.Status200OK, context.Response.StatusCode);
            var headers = context.Response.GetTypedHeaders();
            Assert.True(headers.CacheControl.Private);
            Assert.True(headers.CacheControl.NoStore);
            Assert.Null(headers.ETag);
            Assert.Null(headers.LastModified);

            var adjacent = await api.Posts.GetAdjacentAsync(first.Id, isAuthorized: permission =>
                Task.FromResult(context.User.HasClaim(permission, "true")));
            Assert.Equal(member ? restricted.Id : last.Id, adjacent.Next.Id);
        }
    }

    [Fact]
    public void IsCached()
    {
        using (var api = CreateApi())
        {
            Assert.Equal(((Api)api).IsCached,
                this.GetType() == typeof(PostTestsMemoryCache) ||
                this.GetType() == typeof(PostTestsDistributedCache));
        }
    }

    [Fact]
    public async Task GetNoneById()
    {
        using (var api = CreateApi())
        {
            var none = await api.Posts.GetByIdAsync(Guid.NewGuid());

            Assert.Null(none);
        }
    }

    [Fact]
    public async Task GetNoneBySlug()
    {
        using (var api = CreateApi())
        {
            var none = await api.Posts.GetBySlugAsync("blog", "none-existing-slug");

            Assert.Null(none);
        }
    }

    [Fact]
    public async Task GetNoneBySlugId()
    {
        using (var api = CreateApi())
        {
            var none = await api.Posts.GetBySlugAsync(BLOG_ID, "none-existing-slug");

            Assert.Null(none);
        }
    }

    [Fact]
    public async Task GetNoneBySlugBlog()
    {
        using (var api = CreateApi())
        {
            var none = await api.Posts.GetBySlugAsync("no-blog", "none-existing-slug");

            Assert.Null(none);
        }
    }

    [Fact]
    public async Task GetNoneBySlugBlogId()
    {
        using (var api = CreateApi())
        {
            var none = await api.Posts.GetBySlugAsync(Guid.NewGuid(), "none-existing-slug");

            Assert.Null(none);
        }
    }

    [Fact]
    public async Task GetAll()
    {
        using (var api = CreateApi())
        {
            var posts = await api.Posts.GetAllBySiteIdAsync();

            Assert.NotNull(posts);
            Assert.NotEmpty(posts);
        }
    }

    [Fact]
    public async Task GetAllBaseClass()
    {
        using (var api = CreateApi())
        {
            var posts = await api.Posts.GetAllBySiteIdAsync<Models.PostBase>();

            Assert.NotNull(posts);
            Assert.NotEmpty(posts);
        }
    }

    [Fact]
    public async Task GetAllById()
    {
        using (var api = CreateApi())
        {
            var posts = await api.Posts.GetAllAsync(BLOG_ID);

            Assert.NotNull(posts);
            Assert.NotEmpty(posts);
        }
    }

    [Fact]
    public async Task GetAllBaseClassById()
    {
        using (var api = CreateApi())
        {
            var posts = await api.Posts.GetAllAsync<Models.PostBase>(BLOG_ID);

            Assert.NotNull(posts);
            Assert.NotEmpty(posts);
        }
    }

    [Fact]
    public async Task GetAllByIdMissing()
    {
        using (var api = CreateApi())
        {
            var posts = await api.Posts.GetAllAsync<MissingPost>(BLOG_ID);

            Assert.NotNull(posts);
            Assert.Empty(posts);
        }
    }

    [Fact]
    public async Task GetAllBySlug()
    {
        using (var api = CreateApi())
        {
            var posts = await api.Posts.GetAllAsync("blog");

            Assert.NotNull(posts);
            Assert.NotEmpty(posts);
        }
    }

    [Fact]
    public async Task GetAllBaseClassBySlug()
    {
        using (var api = CreateApi())
        {
            var posts = await api.Posts.GetAllAsync<Models.PostBase>("blog");

            Assert.NotNull(posts);
            Assert.NotEmpty(posts);
        }
    }

    [Fact]
    public async Task GetAllBySlugMissing()
    {
        using (var api = CreateApi())
        {
            var posts = await api.Posts.GetAllAsync<MissingPost>("blog");

            Assert.NotNull(posts);
            Assert.Empty(posts);
        }
    }

    [Fact]
    public async Task GetAllBySlugAndSite()
    {
        using (var api = CreateApi())
        {
            var posts = await api.Posts.GetAllAsync("blog", SITE_ID);

            Assert.NotNull(posts);
            Assert.NotEmpty(posts);
        }
    }

    [Fact]
    public async Task GetAllNoneById()
    {
        using (var api = CreateApi())
        {
            var posts = await api.Posts.GetAllAsync(Guid.NewGuid());

            Assert.NotNull(posts);
            Assert.Empty(posts);
        }
    }

    [Fact]
    public async Task GetAllNoneBySlug()
    {
        using (var api = CreateApi())
        {
            var posts = await api.Posts.GetAllAsync("no-blog");

            Assert.NotNull(posts);
            Assert.Empty(posts);
        }
    }

    [Fact]
    public async Task GetAllNoneBySlugAndSite()
    {
        using (var api = CreateApi())
        {
            var posts = await api.Posts.GetAllAsync("blog", Guid.NewGuid());

            Assert.NotNull(posts);
            Assert.Empty(posts);
        }
    }

    [Fact]
    public async Task GetGenericById()
    {
        using (var api = CreateApi())
        {
            var model = await api.Posts.GetByIdAsync<MyPost>(POST_1_ID);

            Assert.NotNull(model);
            Assert.Equal("my-first-post", model.Slug);
            Assert.Equal("/blog/my-first-post", model.Permalink);
            Assert.Equal("My first body", model.Body.Value);
        }
    }

    [Fact]
    public async Task GetBaseClassById()
    {
        using (var api = CreateApi())
        {
            var model = await api.Posts.GetByIdAsync<Models.PostBase>(POST_1_ID);

            Assert.NotNull(model);
            Assert.Equal(typeof(MyPost), model.GetType());
            Assert.Equal("my-first-post", model.Slug);
            Assert.Equal("/blog/my-first-post", model.Permalink);
            Assert.Equal("My first body", ((MyPost)model).Body.Value);
        }
    }

    [Fact]
    public async Task GetBlocksById()
    {
        using (var api = CreateApi())
        {
            var model = await api.Posts.GetByIdAsync<MyPost>(POST_1_ID);

            Assert.NotNull(model);
            Assert.Equal(2, model.Blocks.Count);
            Assert.IsType<Extend.Blocks.TextBlock>(model.Blocks[0]);
            Assert.IsType<Extend.Blocks.TextBlock>(model.Blocks[1]);
        }
    }

    [Fact]
    public async Task GetMissingById()
    {
        using (var api = CreateApi())
        {
            var model = await api.Posts.GetByIdAsync<MissingPost>(POST_1_ID);

            Assert.Null(model);
        }
    }

    [Fact]
    public async Task GetInfoById()
    {
        using (var api = CreateApi())
        {
            var model = await api.Posts.GetByIdAsync<Models.PostInfo>(POST_1_ID);

            Assert.NotNull(model);
            Assert.Equal("my-first-post", model.Slug);
            Assert.Equal("/blog/my-first-post", model.Permalink);
            Assert.Empty(model.Blocks);
        }
    }

    [Fact]
    public async Task GetGenericBySlug()
    {
        using (var api = CreateApi())
        {
            var model = await api.Posts.GetBySlugAsync<MyPost>("blog", "my-first-post");

            Assert.NotNull(model);
            Assert.Equal("my-first-post", model.Slug);
            Assert.Equal("/blog/my-first-post", model.Permalink);
            Assert.Equal("My first body", model.Body.Value);
        }
    }

    [Fact]
    public async Task GetBaseClassBySlug()
    {
        using (var api = CreateApi())
        {
            var model = await api.Posts.GetBySlugAsync<Models.PostBase>("blog", "my-first-post");

            Assert.NotNull(model);
            Assert.Equal(typeof(MyPost), model.GetType());
            Assert.Equal("my-first-post", model.Slug);
            Assert.Equal("/blog/my-first-post", model.Permalink);
            Assert.Equal("My first body", ((MyPost)model).Body.Value);
        }
    }

    [Fact]
    public async Task GetMissingBySlug()
    {
        using (var api = CreateApi())
        {
            var model = await api.Posts.GetBySlugAsync<MissingPost>("blog", "my-first-post");

            Assert.Null(model);
        }
    }

    [Fact]
    public async Task GetInfoBySlug()
    {
        using (var api = CreateApi())
        {
            var model = await api.Posts.GetBySlugAsync<Models.PostInfo>("blog", "my-first-post");

            Assert.NotNull(model);
            Assert.Equal("my-first-post", model.Slug);
            Assert.Equal("/blog/my-first-post", model.Permalink);
            Assert.Empty(model.Blocks);
        }
    }

    [Fact]
    public async Task GetDynamicById()
    {
        using (var api = CreateApi())
        {
            var model = await api.Posts.GetByIdAsync(POST_1_ID);

            Assert.NotNull(model);
            Assert.Equal("my-first-post", model.Slug);
            Assert.Equal("/blog/my-first-post", model.Permalink);
            Assert.Equal("My first body", model.Regions.Body.Value);
        }
    }

    [Fact]
    public async Task GetDynamicBySlug()
    {
        using (var api = CreateApi())
        {
            var model = await api.Posts.GetBySlugAsync("blog", "my-first-post");

            Assert.NotNull(model);
            Assert.Equal("My first post", model.Title);
            Assert.Equal("My first body", model.Regions.Body.Value);
        }
    }

    [Fact]
    public async Task CheckPermlinkSyntax()
    {
        using (var api = CreateApi())
        {
            var model = await api.Posts.GetByIdAsync(POST_1_ID);

            Assert.NotNull(model);
            Assert.NotNull(model.Permalink);
            Assert.StartsWith("/", model.Permalink);
        }
    }

    [Fact]
    public async Task GetCollectionPost()
    {
        using (var api = CreateApi())
        {
            var post = await api.Posts.GetBySlugAsync<MyCollectionPost>(BLOG_ID, "my-collection-post");

            Assert.NotNull(post);
            Assert.Equal(3, post.Texts.Count);
            Assert.Equal("Second text", post.Texts[1].Value);
        }
    }

    [Fact]
    public async Task GetBaseClassCollectionPost()
    {
        using (var api = CreateApi())
        {
            var post = await api.Posts.GetBySlugAsync<Models.PostBase>(BLOG_ID, "my-collection-post");

            Assert.NotNull(post);
            Assert.Equal(typeof(MyCollectionPost), post.GetType());
            Assert.Equal(3, ((MyCollectionPost)post).Texts.Count);
            Assert.Equal("Second text", ((MyCollectionPost)post).Texts[1].Value);
        }
    }
    [Fact]
    public async Task GetDynamicCollectionPost()
    {
        using (var api = CreateApi())
        {
            var post = await api.Posts.GetBySlugAsync(BLOG_ID, "my-collection-post");

            Assert.NotNull(post);
            Assert.Equal(3, post.Regions.Texts.Count);
            Assert.Equal("Second text", post.Regions.Texts[1].Value);
        }
    }

    [Fact]
    public async Task Add()
    {
        using (var api = CreateApi())
        {
            var count = (await api.Posts.GetAllAsync(BLOG_ID)).Count();
            var catCount = (await api.Posts.GetAllCategoriesAsync(BLOG_ID)).Count();
            var post = await MyPost.CreateAsync(api, "MyPost");
            post.BlogId = BLOG_ID;
            post.Category = "My category";
            post.Title = "My fourth post";
            post.Ingress = "My fourth ingress";
            post.Body = "My fourth body";

            await api.Posts.SaveAsync(post);

            Assert.Equal(count + 1, (await api.Posts.GetAllAsync(BLOG_ID)).Count());
            Assert.Equal(catCount, (await api.Posts.GetAllCategoriesAsync(BLOG_ID)).Count());
        }
    }

    [Fact]
    public async Task AddWithTags()
    {
        using (var api = CreateApi())
        {
            var count = (await api.Posts.GetAllAsync(BLOG_ID)).Count();
            var catCount = (await api.Posts.GetAllCategoriesAsync(BLOG_ID)).Count();
            var tagCount = (await api.Posts.GetAllTagsAsync(BLOG_ID)).Count();

            var post = await MyPost.CreateAsync(api, "MyPost");
            post.BlogId = BLOG_ID;
            post.Category = "My category";
            post.Tags.Add("Testing", "Trying", "Adding");
            post.Title = "My fifth post";
            post.Ingress = "My fifth ingress";
            post.Body = "My fifth body";

            await api.Posts.SaveAsync(post);

            Assert.Equal(count + 1, (await api.Posts.GetAllAsync(BLOG_ID)).Count());
            Assert.Equal(catCount, (await api.Posts.GetAllCategoriesAsync(BLOG_ID)).Count());
            Assert.Equal(tagCount + 3, (await api.Posts.GetAllTagsAsync(BLOG_ID)).Count());

            post = await api.Posts.GetBySlugAsync<MyPost>(BLOG_ID, Piranha.Utils.GenerateSlug("My fifth post"));

            Assert.NotNull(post);
            Assert.Equal(3, post.Tags.Count);
            post.Tags.Add("Another tag");

            await api.Posts.SaveAsync(post);

            Assert.Equal(tagCount + 4, (await api.Posts.GetAllTagsAsync(BLOG_ID)).Count());

            post = await api.Posts.GetBySlugAsync<MyPost>(BLOG_ID, Piranha.Utils.GenerateSlug("My fifth post"));

            Assert.NotNull(post);
            Assert.Equal(4, post.Tags.Count);
        }
    }

    [Fact]
    public async Task AddDuplicateSlugShouldThrow()
    {
        using (var api = CreateApi())
        {
            var post = await MyPost.CreateAsync(api);
            post.BlogId = BLOG_ID;
            post.Title = "My first post";
            post.Published = DateTime.Now;

            await Assert.ThrowsAsync<ValidationException>(async () =>
            {
                await api.Posts.SaveAsync(post);
            });
        }
    }

    [Fact]
    public async Task Update()
    {
        using (var api = CreateApi())
        {
            var post = await api.Posts.GetByIdAsync<MyPost>(POST_1_ID);

            Assert.NotNull(post);
            Assert.Equal("My first post", post.Title);

            post.Title = "Updated post";
            await api.Posts.SaveAsync(post);

            post = await api.Posts.GetByIdAsync<MyPost>(POST_1_ID);

            Assert.NotNull(post);
            Assert.Equal("Updated post", post.Title);
        }
    }

    [Fact]
    public async Task UpdateCollectionPost()
    {
        using (var api = CreateApi())
        {
            var post = await api.Posts.GetBySlugAsync<MyCollectionPost>("blog", "my-collection-post");

            Assert.NotNull(post);
            Assert.Equal(3, post.Texts.Count);
            Assert.Equal("First text", post.Texts[0].Value);

            post.Texts[0] = "Updated text";
            post.Texts.RemoveAt(2);
            await api.Posts.SaveAsync(post);

            post = await api.Posts.GetBySlugAsync<MyCollectionPost>("blog", "my-collection-post");

            Assert.NotNull(post);
            Assert.Equal(2, post.Texts.Count);
            Assert.Equal("Updated text", post.Texts[0].Value);
        }
    }

    [Fact]
    public async Task Delete()
    {
        using (var api = CreateApi())
        {
            var post = await api.Posts.GetByIdAsync<MyPost>(POST_3_ID);
            var count = (await api.Posts.GetAllAsync(BLOG_ID)).Count();

            Assert.NotNull(post);

            await api.Posts.DeleteAsync(post);

            Assert.Equal(count - 1, (await api.Posts.GetAllAsync(BLOG_ID)).Count());
        }
    }

    [Fact]
    public async Task DeleteById()
    {
        using (var api = CreateApi())
        {
            var count = (await api.Posts.GetAllAsync(BLOG_ID)).Count();

            await api.Posts.DeleteAsync(POST_2_ID);

            Assert.Equal(count - 1, (await api.Posts.GetAllAsync(BLOG_ID)).Count());
        }
    }

    [Fact]
    public async Task GetDIGeneric()
    {
        using (var api = CreateApi())
        {
            var post = await api.Posts.GetByIdAsync<MyDIPost>(POST_DI_ID);

            Assert.NotNull(post);
            Assert.Equal("My service value", post.Body.Value);
        }
    }

    [Fact]
    public async Task GetDIDynamic()
    {
        using (var api = CreateApi())
        {
            var post = await api.Posts.GetByIdAsync(POST_DI_ID);

            Assert.NotNull(post);
            Assert.Equal("My service value", post.Regions.Body.Value);
        }
    }
}
