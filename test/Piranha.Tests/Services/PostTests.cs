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

    /// <summary>
    /// Creates an archive of its own holding the given posts and runs the action
    /// against it, removing the archive and its posts afterwards. Dates are fixed,
    /// far from the wall clock: day N of 2000 for published posts, 2999 for scheduled.
    /// </summary>
    private async Task WithArchive(int published, int drafts, int scheduled, Func<IApi, Guid, Task> action)
    {
        using (var api = CreateApi())
        {
            var archive = await BlogPage.CreateAsync(api);
            archive.Id = Guid.NewGuid();
            archive.SiteId = SITE_ID;
            archive.Title = "Published listing " + archive.Id;
            await api.Pages.SaveAsync(archive);

            try
            {
                for (var i = 1; i <= published; i++)
                {
                    await SavePost(api, archive.Id, "Published " + i.ToString("00"), new DateTime(2000, 1, 1).AddDays(i));
                }
                for (var i = 1; i <= drafts; i++)
                {
                    await SavePost(api, archive.Id, "Draft " + i.ToString("00"), null);
                }
                for (var i = 1; i <= scheduled; i++)
                {
                    await SavePost(api, archive.Id, "Scheduled " + i.ToString("00"), new DateTime(2999, 1, 1).AddDays(i));
                }

                await action(api, archive.Id);
            }
            finally
            {
                foreach (var post in await api.Posts.GetAllAsync(archive.Id))
                {
                    await api.Posts.DeleteAsync(post);
                }
                await api.Pages.DeleteAsync(archive.Id);
            }
        }
    }

    private static async Task SavePost(IApi api, Guid archiveId, string title, DateTime? published)
    {
        var post = await MyPost.CreateAsync(api);
        post.BlogId = archiveId;
        post.Category = new Models.Taxonomy { Title = "Listing" };
        post.Title = title;
        post.Published = published;
        post.Blocks.Add(new Extend.Blocks.TextBlock { Body = "Block of " + title });
        await api.Posts.SaveAsync(post);
    }

    [Fact]
    public async Task GetPublishedPagesNewestFirst()
    {
        await WithArchive(25, 0, 0, async (api, archiveId) =>
        {
            var page = await api.Posts.GetPublishedAsync<Models.PostInfo>(archiveId, 1, 10);

            // The 11th to 20th newest of 25: Published 15 down to Published 06
            Assert.Equal(
                Enumerable.Range(6, 10).Reverse().Select(i => "Published " + i.ToString("00")),
                page.Select(p => p.Title));
        });
    }

    [Fact]
    public async Task GetPublishedLastPageHoldsTheRemainder()
    {
        await WithArchive(25, 0, 0, async (api, archiveId) =>
        {
            var page = await api.Posts.GetPublishedAsync<Models.PostInfo>(archiveId, 2, 10);

            Assert.Equal(5, page.Count());
        });
    }

    [Fact]
    public async Task GetPublishedBeyondTheLastPageIsEmpty()
    {
        await WithArchive(3, 0, 0, async (api, archiveId) =>
        {
            var page = await api.Posts.GetPublishedAsync<Models.PostInfo>(archiveId, 5, 10);

            Assert.NotNull(page);
            Assert.Empty(page);
        });
    }

    [Fact]
    public async Task GetPublishedLeavesOutDraftsAndTheyTakeNoSlot()
    {
        await WithArchive(3, 2, 0, async (api, archiveId) =>
        {
            // A page as long as the published posts is filled by them alone
            var page = await api.Posts.GetPublishedAsync<Models.PostInfo>(archiveId, 0, 3);

            Assert.Equal(3, page.Count());
            Assert.All(page, p => Assert.StartsWith("Published", p.Title));
        });
    }

    [Fact]
    public async Task GetPublishedLeavesOutScheduledPosts()
    {
        await WithArchive(2, 0, 2, async (api, archiveId) =>
        {
            var page = await api.Posts.GetPublishedAsync<Models.PostInfo>(archiveId, 0, 10);

            Assert.Equal(2, page.Count());
            Assert.All(page, p => Assert.StartsWith("Published", p.Title));
        });
    }

    [Fact]
    public async Task GetPublishedOfArchiveWithOnlyDraftsIsEmpty()
    {
        await WithArchive(0, 2, 0, async (api, archiveId) =>
        {
            var page = await api.Posts.GetPublishedAsync<Models.PostInfo>(archiveId, 0, 10);

            Assert.NotNull(page);
            Assert.Empty(page);
        });
    }

    [Fact]
    public async Task GetPublishedWithAnOverflowingPageOffsetIsEmpty()
    {
        await WithArchive(3, 0, 0, async (api, archiveId) =>
        {
            // index * pageSize does not fit an int: the page lies far beyond the last post
            var page = await api.Posts.GetPublishedAsync<Models.PostInfo>(archiveId, int.MaxValue, 10);

            Assert.NotNull(page);
            Assert.Empty(page);
        });
    }

    [Fact]
    public async Task GetPublishedOfUnknownArchiveIsEmpty()
    {
        using (var api = CreateApi())
        {
            var page = await api.Posts.GetPublishedAsync<Models.PostInfo>(Guid.NewGuid(), 0, 10);

            Assert.NotNull(page);
            Assert.Empty(page);
        }
    }

    [Fact]
    public async Task GetPublishedReturnsPostInfoWithSummaryData()
    {
        await WithArchive(1, 0, 0, async (api, archiveId) =>
        {
            var page = await api.Posts.GetPublishedAsync<Models.PostInfo>(archiveId, 0, 10);

            var entry = Assert.Single(page);
            Assert.IsType<Models.PostInfo>(entry);
            Assert.Equal("Published 01", entry.Title);
            Assert.False(string.IsNullOrEmpty(entry.Slug));
            Assert.Equal(new DateTime(2000, 1, 2), entry.Published);
        });
    }

    private static readonly DateTime Day0 = new DateTime(2000, 1, 1);

    private Task<IEnumerable<Guid>> GetRelatedIds(Guid postId, int take)
    {
        var repo = new Piranha.Repositories.PostRepository(GetDb(),
            new Piranha.Services.ContentServiceFactory(new Piranha.Services.ContentFactory(_services)));
        return repo.GetRelated(postId, take);
    }

    private static async Task<Guid> SaveRelatedPost(IApi api, Guid archiveId, string title,
        DateTime? published, string category, params string[] tags)
    {
        var post = await MyPost.CreateAsync(api);
        post.BlogId = archiveId;
        post.Category = new Models.Taxonomy { Title = category };
        post.Title = title;
        post.Published = published;
        foreach (var tag in tags)
        {
            post.Tags.Add(new Models.Taxonomy { Title = tag });
        }
        await api.Posts.SaveAsync(post);
        return post.Id;
    }

    private async Task<Guid> CreateArchive(IApi api)
    {
        var archive = await BlogPage.CreateAsync(api);
        archive.Id = Guid.NewGuid();
        archive.SiteId = SITE_ID;
        archive.Title = "Related archive " + archive.Id;
        await api.Pages.SaveAsync(archive);
        return archive.Id;
    }

    private async Task WithRelatedArchives(Func<IApi, Guid, Guid, Task> action)
    {
        using (var api = CreateApi())
        {
            var a = await CreateArchive(api);
            var b = await CreateArchive(api);
            try
            {
                await action(api, a, b);
            }
            finally
            {
                foreach (var id in new[] { a, b })
                {
                    foreach (var post in await api.Posts.GetAllAsync(id))
                    {
                        await api.Posts.DeleteAsync(post);
                    }
                    await api.Pages.DeleteAsync(id);
                }
            }
        }
    }

    [Fact]
    public async Task GetRelatedOrdersBySharedTagsThenCategoryThenDateThenTitle()
    {
        await WithRelatedArchives(async (api, a, b) =>
        {
            var source = await SaveRelatedPost(api, a, "Source", Day0, "Cat", "t1", "t2");
            var twoTags = await SaveRelatedPost(api, a, "Two tags", Day0.AddDays(1), "Other", "t1", "t2");
            var oneTagSameCat = await SaveRelatedPost(api, a, "One tag same cat", Day0.AddDays(2), "Cat", "t1");
            var oneTagOtherCatNew = await SaveRelatedPost(api, a, "One tag new", Day0.AddDays(9), "Other", "t2");
            var oneTagOtherCatOld = await SaveRelatedPost(api, a, "One tag old", Day0.AddDays(3), "Other", "t1");
            var tieB = await SaveRelatedPost(api, a, "B tie", Day0.AddDays(3), "Other", "t2");
            var tieA = await SaveRelatedPost(api, a, "A tie", Day0.AddDays(3), "Other", "t2");

            var ids = (await GetRelatedIds(source, 10)).ToList();

            Assert.Equal(6, ids.Count);
            Assert.Equal(twoTags, ids[0]);
            Assert.Equal(oneTagSameCat, ids[1]);
            Assert.Equal(oneTagOtherCatNew, ids[2]);
            // Remaining three tie on tags, category and date: title ascending
            Assert.Equal(new[] { tieA, oneTagOtherCatOld, tieB }.OrderBy(id =>
                id == tieA ? "A tie" : id == tieB ? "B tie" : "One tag old"), ids.Skip(3));
        });
    }

    [Fact]
    public async Task GetRelatedPutsCategoryOnlyPostsAfterTagSharingPosts()
    {
        await WithRelatedArchives(async (api, a, b) =>
        {
            var source = await SaveRelatedPost(api, a, "Source", Day0, "Cat", "t1");
            var catOnly = await SaveRelatedPost(api, a, "Cat only", Day0.AddDays(50), "Cat");
            var tagOnly = await SaveRelatedPost(api, a, "Tag only", Day0.AddDays(1), "Other", "t1");

            var ids = (await GetRelatedIds(source, 10)).ToList();

            Assert.Equal(new[] { tagOnly, catOnly }, ids);
        });
    }

    [Fact]
    public async Task GetRelatedStaysInTheSameArchive()
    {
        await WithRelatedArchives(async (api, a, b) =>
        {
            var source = await SaveRelatedPost(api, a, "Source", Day0, "Cat", "t1");
            var same = await SaveRelatedPost(api, a, "Same", Day0.AddDays(1), "Cat", "t1");
            await SaveRelatedPost(api, b, "Elsewhere", Day0.AddDays(2), "Cat", "t1");

            var ids = await GetRelatedIds(source, 10);

            Assert.Equal(new[] { same }, ids);
        });
    }

    [Fact]
    public async Task GetRelatedExcludesSelfDraftsAndFuturePosts()
    {
        await WithRelatedArchives(async (api, a, b) =>
        {
            var source = await SaveRelatedPost(api, a, "Source", Day0, "Cat", "t1");
            var ok = await SaveRelatedPost(api, a, "Published", Day0.AddDays(1), "Cat", "t1");
            await SaveRelatedPost(api, a, "Draft", null, "Cat", "t1");
            await SaveRelatedPost(api, a, "Scheduled", new DateTime(2999, 1, 1), "Cat", "t1");

            var ids = await GetRelatedIds(source, 10);

            Assert.Equal(new[] { ok }, ids);
            Assert.DoesNotContain(source, ids);
        });
    }

    [Fact]
    public async Task GetRelatedReturnsExactlyTake()
    {
        await WithRelatedArchives(async (api, a, b) =>
        {
            var source = await SaveRelatedPost(api, a, "Source", Day0, "Cat", "t1");
            for (var i = 1; i <= 6; i++)
            {
                await SaveRelatedPost(api, a, "Candidate " + i, Day0.AddDays(i), "Cat", "t1");
            }

            Assert.Equal(4, (await GetRelatedIds(source, 4)).Count());
            Assert.Equal(6, (await GetRelatedIds(source, 20)).Count());
        });
    }

    [Fact]
    public async Task GetRelatedWithoutMatchesIsEmpty()
    {
        await WithRelatedArchives(async (api, a, b) =>
        {
            var source = await SaveRelatedPost(api, a, "Source", Day0, "Cat", "t1");
            await SaveRelatedPost(api, a, "Unrelated", Day0.AddDays(1), "Other", "t9");

            var ids = await GetRelatedIds(source, 10);

            Assert.NotNull(ids);
            Assert.Empty(ids);
        });
    }

    [Fact]
    public async Task GetRelatedOfUnknownPostIsEmpty()
    {
        var ids = await GetRelatedIds(Guid.NewGuid(), 10);

        Assert.NotNull(ids);
        Assert.Empty(ids);
    }

    [Fact]
    public async Task GetRelatedAsyncReturnsPostInfoWithoutBlocksInRepositoryOrder()
    {
        await WithRelatedArchives(async (api, a, b) =>
        {
            var source = await SaveRelatedPost(api, a, "Source", Day0, "Cat", "t1", "t2");
            var twoTags = await SaveRelatedPost(api, a, "Two tags", Day0.AddDays(1), "Other", "t1", "t2");
            var oneTag = await SaveRelatedPost(api, a, "One tag", Day0.AddDays(2), "Other", "t1");
            foreach (var id in new[] { twoTags, oneTag })
            {
                var full = await api.Posts.GetByIdAsync<MyPost>(id);
                full.Blocks.Add(new Extend.Blocks.TextBlock { Body = "Block " + id });
                await api.Posts.SaveAsync(full);
            }

            var expected = (await GetRelatedIds(source, 10)).ToList();
            var related = (await api.Posts.GetRelatedAsync<Models.PostInfo>(source, 10)).ToList();

            Assert.Equal(2, related.Count);
            Assert.Equal(expected, related.Select(p => p.Id));
            Assert.Equal(new[] { twoTags, oneTag }, related.Select(p => p.Id));
            Assert.All(related, p => Assert.Empty(p.Blocks));
        });
    }

    [Fact]
    public async Task GetRelatedAsyncRespectsTake()
    {
        await WithRelatedArchives(async (api, a, b) =>
        {
            var source = await SaveRelatedPost(api, a, "Source", Day0, "Cat", "t1");
            for (var i = 0; i < 4; i++)
            {
                await SaveRelatedPost(api, a, "Rel " + i, Day0.AddDays(i + 1), "Cat", "t1");
            }

            Assert.Equal(3, (await api.Posts.GetRelatedAsync<Models.PostInfo>(source, 3)).Count());
        });
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task GetRelatedAsyncWithTakeBelowOneIsEmpty(int take)
    {
        await WithRelatedArchives(async (api, a, b) =>
        {
            var source = await SaveRelatedPost(api, a, "Source", Day0, "Cat", "t1");
            await SaveRelatedPost(api, a, "Other", Day0.AddDays(1), "Cat", "t1");

            var related = await api.Posts.GetRelatedAsync<Models.PostInfo>(source, take);

            Assert.NotNull(related);
            Assert.Empty(related);
        });
    }

    [Fact]
    public async Task GetRelatedAsyncOfUnknownPostIsEmpty()
    {
        using (var api = CreateApi())
        {
            var related = await api.Posts.GetRelatedAsync<Models.PostInfo>(Guid.NewGuid(), 10);

            Assert.NotNull(related);
            Assert.Empty(related);
        }
    }

    private Task<Piranha.Models.PostSearchResult<Guid>> SearchIds(Guid archiveId, string text,
        int index = 0, int pageSize = 10, IEnumerable<string> hidden = null)
    {
        var repo = new Piranha.Repositories.PostRepository(GetDb(),
            new Piranha.Services.ContentServiceFactory(new Piranha.Services.ContentFactory(_services)));
        return repo.SearchPublished(archiveId, text, index, pageSize, hidden);
    }

    private static async Task<Guid> SaveSearchPost(IApi api, Guid archiveId, string title, DateTime? published,
        string excerpt = null, string category = "Cat", string[] tags = null, string[] permissions = null)
    {
        var post = await MyPost.CreateAsync(api);
        post.BlogId = archiveId;
        post.Category = new Models.Taxonomy { Title = category };
        post.Title = title;
        post.Excerpt = excerpt;
        post.Published = published;
        foreach (var tag in tags ?? new string[0])
        {
            post.Tags.Add(new Models.Taxonomy { Title = tag });
        }
        foreach (var permission in permissions ?? new string[0])
        {
            post.Permissions.Add(permission);
        }
        await api.Posts.SaveAsync(post);
        return post.Id;
    }

    [Fact]
    public async Task SearchPublishedRequiresEveryTermAcrossTitleExcerptCategoryAndTag()
    {
        await WithRelatedArchives(async (api, a, b) =>
        {
            var all = await SaveSearchPost(api, a, "Alpha story", Day0, "about beta", "Gamma", new[] { "delta" });
            await SaveSearchPost(api, a, "Alpha only", Day0.AddDays(1), "nothing", "Other", new[] { "none" });
            await SaveSearchPost(api, a, "Other", Day0.AddDays(2), "beta", "Gamma", new[] { "delta" });

            var result = await SearchIds(a, "alpha beta gamma delta");

            Assert.Equal(1, result.Total);
            Assert.Equal(new[] { all }, result.Posts);
        });
    }

    [Fact]
    public async Task SearchPublishedMatchesEachFieldOnItsOwn()
    {
        await WithRelatedArchives(async (api, a, b) =>
        {
            var title = await SaveSearchPost(api, a, "Zebra", Day0.AddDays(1));
            var excerpt = await SaveSearchPost(api, a, "Two", Day0.AddDays(2), "has a zebra inside");
            var category = await SaveSearchPost(api, a, "Three", Day0.AddDays(3), null, "Zebras");
            var tag = await SaveSearchPost(api, a, "Four", Day0.AddDays(4), null, "Cat", new[] { "zebra" });
            await SaveSearchPost(api, a, "Five", Day0.AddDays(5));

            var result = await SearchIds(a, "zebra");

            Assert.Equal(4, result.Total);
            Assert.Equal(new[] { tag, category, excerpt, title }, result.Posts);
        });
    }

    [Fact]
    public async Task SearchPublishedIgnoresCase()
    {
        await WithRelatedArchives(async (api, a, b) =>
        {
            var id = await SaveSearchPost(api, a, "Mixed CASE Title", Day0);

            Assert.Equal(new[] { id }, (await SearchIds(a, "mixed case")).Posts);
            Assert.Equal(new[] { id }, (await SearchIds(a, "TITLE")).Posts);
        });
    }

    [Theory]
    [InlineData("100%", "100% sure", "100 sure")]
    [InlineData("a_c", "a_c here", "abc here")]
    [InlineData("[ab]", "see [ab] now", "see a now")]
    public async Task SearchPublishedTreatsWildcardCharactersAsLiterals(string text, string match, string other)
    {
        await WithRelatedArchives(async (api, a, b) =>
        {
            var id = await SaveSearchPost(api, a, match, Day0);
            await SaveSearchPost(api, a, other, Day0.AddDays(1));

            var result = await SearchIds(a, text);

            Assert.Equal(1, result.Total);
            Assert.Equal(new[] { id }, result.Posts);
        });
    }

    [Fact]
    public async Task SearchPublishedLeavesOutDraftsScheduledAndOtherArchives()
    {
        await WithRelatedArchives(async (api, a, b) =>
        {
            var ok = await SaveSearchPost(api, a, "Needle ok", Day0);
            await SaveSearchPost(api, a, "Needle draft", null);
            await SaveSearchPost(api, a, "Needle scheduled", new DateTime(2999, 1, 1));
            await SaveSearchPost(api, b, "Needle elsewhere", Day0);

            var result = await SearchIds(a, "needle");

            Assert.Equal(1, result.Total);
            Assert.Equal(new[] { ok }, result.Posts);
        });
    }

    [Fact]
    public async Task SearchPublishedLeavesOutPostsWithAHiddenPermission()
    {
        await WithRelatedArchives(async (api, a, b) =>
        {
            var open = await SaveSearchPost(api, a, "Needle open", Day0);
            var allowed = await SaveSearchPost(api, a, "Needle allowed", Day0.AddDays(1), permissions: new[] { "Allowed" });
            await SaveSearchPost(api, a, "Needle hidden", Day0.AddDays(2), permissions: new[] { "Allowed", "Hidden" });

            var result = await SearchIds(a, "needle", hidden: new[] { "Hidden" });

            Assert.Equal(2, result.Total);
            Assert.Equal(new[] { allowed, open }, result.Posts);
            Assert.Equal(3, (await SearchIds(a, "needle")).Total);
            Assert.Equal(3, (await SearchIds(a, "needle", hidden: new string[0])).Total);
        });
    }

    [Fact]
    public async Task SearchPublishedOrdersNewestFirstThenLastModifiedThenTitle()
    {
        await WithRelatedArchives(async (api, a, b) =>
        {
            var oldest = await SaveSearchPost(api, a, "Needle oldest", Day0);
            var newest = await SaveSearchPost(api, a, "Needle newest", Day0.AddDays(5));
            var middle = await SaveSearchPost(api, a, "Needle middle", Day0.AddDays(2));

            Assert.Equal(new[] { newest, middle, oldest }, (await SearchIds(a, "needle")).Posts);
        });
    }

    [Fact]
    public async Task SearchPublishedPagesWithTheFullTotal()
    {
        await WithRelatedArchives(async (api, a, b) =>
        {
            var ids = new List<Guid>();
            for (var i = 1; i <= 7; i++)
            {
                ids.Add(await SaveSearchPost(api, a, "Needle " + i, Day0.AddDays(i)));
            }
            ids.Reverse();

            var first = await SearchIds(a, "needle", 0, 3);
            var last = await SearchIds(a, "needle", 2, 3);

            Assert.Equal(7, first.Total);
            Assert.Equal(3, first.Posts.Count);
            Assert.Equal(ids.Take(3), first.Posts);
            Assert.Equal(7, last.Total);
            Assert.Equal(ids.Skip(6), last.Posts);
        });
    }

    [Fact]
    public async Task SearchPublishedPastTheEndIsEmptyWithTheTotal()
    {
        await WithRelatedArchives(async (api, a, b) =>
        {
            await SaveSearchPost(api, a, "Needle", Day0);

            var result = await SearchIds(a, "needle", 5, 10);
            var overflow = await SearchIds(a, "needle", int.MaxValue, 10);

            Assert.Equal(1, result.Total);
            Assert.Empty(result.Posts);
            Assert.Empty(overflow.Posts);
        });
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("a")]
    [InlineData(" a ")]
    public async Task SearchPublishedWithShortOrBlankTextIsEmpty(string text)
    {
        await WithRelatedArchives(async (api, a, b) =>
        {
            await SaveSearchPost(api, a, "A title", Day0);

            var result = await SearchIds(a, text);

            Assert.Equal(0, result.Total);
            Assert.NotNull(result.Posts);
            Assert.Empty(result.Posts);
        });
    }

    [Fact]
    public async Task SearchPublishedReturnsExactlyPageSizeIdsOverMoreMatches()
    {
        await WithRelatedArchives(async (api, a, b) =>
        {
            for (var i = 1; i <= 9; i++)
            {
                await SaveSearchPost(api, a, "Needle " + i, Day0.AddDays(i));
            }

            var result = await SearchIds(a, "needle", 0, 4);

            Assert.Equal(4, result.Posts.Count);
            Assert.Equal(9, result.Total);
        });
    }

    public class SearchRepoProxy : System.Reflection.DispatchProxy
    {
        public Piranha.Repositories.IPostRepository Inner { get; set; }
        public Piranha.Models.PostSearchResult<Guid> Canned { get; set; }
        public int SearchCalls { get; private set; }

        protected override object Invoke(System.Reflection.MethodInfo targetMethod, object[] args)
        {
            if (targetMethod.Name == nameof(Piranha.Repositories.IPostRepository.SearchPublished))
            {
                SearchCalls++;
                if (Canned != null)
                {
                    return Task.FromResult(Canned);
                }
            }
            return targetMethod.Invoke(Inner, args);
        }
    }

    private (Piranha.Services.IPostService Service, SearchRepoProxy Proxy) CreateSearchService(IApi api)
    {
        var factory = new Piranha.Services.ContentFactory(_services);
        var inner = new Piranha.Repositories.PostRepository(GetDb(), new Piranha.Services.ContentServiceFactory(factory));
        var repo = System.Reflection.DispatchProxy.Create<Piranha.Repositories.IPostRepository, SearchRepoProxy>();
        var proxy = (SearchRepoProxy)(object)repo;
        proxy.Inner = inner;
        var service = new Piranha.Services.PostService(repo, factory, api.Sites, api.Pages, api.Params, api.Media, _cache);
        return (service, proxy);
    }

    [Theory]
    [InlineData(null, 10)]
    [InlineData("", 10)]
    [InlineData(" a ", 10)]
    [InlineData("needle", 0)]
    [InlineData("needle", -1)]
    public async Task SearchPublishedAsyncWithShortTextOrNoPageSizeIsEmptyWithoutRepositoryCall(string text, int pageSize)
    {
        await WithRelatedArchives(async (api, a, b) =>
        {
            await SaveSearchPost(api, a, "Needle", Day0);
            var (service, proxy) = CreateSearchService(api);

            var result = await service.SearchPublishedAsync<Models.PostInfo>(a, text, 0, pageSize);

            Assert.NotNull(result);
            Assert.Equal(0, result.Total);
            Assert.NotNull(result.Posts);
            Assert.Empty(result.Posts);
            Assert.Equal(0, proxy.SearchCalls);
        });
    }

    [Fact]
    public async Task SearchPublishedAsyncReturnsPostInfoOfTheMatches()
    {
        await WithRelatedArchives(async (api, a, b) =>
        {
            var id = await SaveSearchPost(api, a, "Needle", Day0);
            var full = await api.Posts.GetByIdAsync<MyPost>(id);
            full.Blocks.Add(new Extend.Blocks.TextBlock { Body = "Block of Needle" });
            await api.Posts.SaveAsync(full);
            await SaveSearchPost(api, a, "Other", Day0.AddDays(1));
            var (service, proxy) = CreateSearchService(api);

            var result = await service.SearchPublishedAsync<Models.PostInfo>(a, "needle", 0, 10);

            Assert.Equal(1, proxy.SearchCalls);
            Assert.Equal(1, result.Total);
            var post = Assert.Single(result.Posts);
            Assert.IsType<Models.PostInfo>(post);
            Assert.Equal(id, post.Id);
            Assert.Equal("Needle", post.Title);
            Assert.Empty(post.Blocks);
        });
    }

    [Fact]
    public async Task SearchPublishedAsyncKeepsRepositoryOrderPassesTotalAndSkipsNulls()
    {
        await WithRelatedArchives(async (api, a, b) =>
        {
            var first = await SaveSearchPost(api, a, "First", Day0);
            var second = await SaveSearchPost(api, a, "Second", Day0.AddDays(1));
            var third = await SaveSearchPost(api, a, "Third", Day0.AddDays(2));
            var (service, proxy) = CreateSearchService(api);
            proxy.Canned = new Piranha.Models.PostSearchResult<Guid>
            {
                Total = 42,
                Posts = new List<Guid> { second, Guid.NewGuid(), third, first }
            };

            var result = await service.SearchPublishedAsync<Models.PostInfo>(a, "anything", 0, 10);

            Assert.Equal(42, result.Total);
            Assert.Equal(new[] { second, third, first }, result.Posts.Select(p => p.Id).ToArray());
        });
    }

    [Fact]
    public void GetTermsTrimsSplitsDistinctsAndLowerCases()
    {
        Assert.Equal(new[] { "foo", "bar" }, Piranha.Models.PostSearch.GetTerms("  Foo   BAR foo "));
        Assert.Empty(Piranha.Models.PostSearch.GetTerms(null));
        Assert.Empty(Piranha.Models.PostSearch.GetTerms(" x "));
    }

    private Task<Piranha.Models.AdjacentPosts<Guid?>> GetAdjacentIds(Guid postId, IEnumerable<string> hidden = null)
    {
        var repo = new Piranha.Repositories.PostRepository(GetDb(),
            new Piranha.Services.ContentServiceFactory(new Piranha.Services.ContentFactory(_services)));
        return repo.GetAdjacent(postId, hidden);
    }

    [Fact]
    public async Task GetAdjacentReturnsTheNearestPostOnEachSide()
    {
        await WithRelatedArchives(async (api, a, b) =>
        {
            var p1 = await SaveSearchPost(api, a, "P1", Day0);
            var p2 = await SaveSearchPost(api, a, "P2", Day0.AddDays(1));
            var p3 = await SaveSearchPost(api, a, "P3", Day0.AddDays(2));
            var p4 = await SaveSearchPost(api, a, "P4", Day0.AddDays(3));
            var p5 = await SaveSearchPost(api, a, "P5", Day0.AddDays(4));

            var result = await GetAdjacentIds(p3);

            Assert.Equal(p2, result.Previous);
            Assert.Equal(p4, result.Next);
            Assert.Null((await GetAdjacentIds(p1)).Previous);
            Assert.Equal(p2, (await GetAdjacentIds(p1)).Next);
            Assert.Equal(p4, (await GetAdjacentIds(p5)).Previous);
            Assert.Null((await GetAdjacentIds(p5)).Next);
        });
    }

    [Fact]
    public async Task GetAdjacentOfAPostAloneInItsArchiveIsEmpty()
    {
        await WithRelatedArchives(async (api, a, b) =>
        {
            var only = await SaveSearchPost(api, a, "Only", Day0);
            await SaveSearchPost(api, b, "Elsewhere", Day0.AddDays(1));

            var result = await GetAdjacentIds(only);

            Assert.NotNull(result);
            Assert.Null(result.Previous);
            Assert.Null(result.Next);
        });
    }

    [Fact]
    public async Task GetAdjacentSkipsDraftsUndatedAndFuturePosts()
    {
        await WithRelatedArchives(async (api, a, b) =>
        {
            var older = await SaveSearchPost(api, a, "Older", Day0);
            await SaveSearchPost(api, a, "Undated", null);
            var current = await SaveSearchPost(api, a, "Current", Day0.AddDays(2));
            await SaveSearchPost(api, a, "Future", DateTime.Now.AddDays(30));
            var newer = await SaveSearchPost(api, a, "Newer", Day0.AddDays(4));
            await SaveSearchPost(api, a, "Future two", DateTime.Now.AddDays(60));

            var result = await GetAdjacentIds(current);
            Assert.Equal(older, result.Previous);
            Assert.Equal(newer, result.Next);
            Assert.Null((await GetAdjacentIds(newer)).Next);
        });
    }

    [Fact]
    public async Task GetAdjacentIgnoresOtherArchives()
    {
        await WithRelatedArchives(async (api, a, b) =>
        {
            var older = await SaveSearchPost(api, a, "Older", Day0);
            var current = await SaveSearchPost(api, a, "Current", Day0.AddDays(2));
            await SaveSearchPost(api, b, "Other before", Day0.AddDays(1));
            await SaveSearchPost(api, b, "Other after", Day0.AddDays(3));

            var result = await GetAdjacentIds(current);

            Assert.Equal(older, result.Previous);
            Assert.Null(result.Next);
        });
    }

    [Fact]
    public async Task GetAdjacentWalksPostsWithTheSameDateOnceEachInBothDirections()
    {
        await WithRelatedArchives(async (api, a, b) =>
        {
            var first = await SaveSearchPost(api, a, "First", Day0);
            var same = new List<Guid>();
            for (var i = 0; i < 3; i++)
            {
                same.Add(await SaveSearchPost(api, a, "Same " + i, Day0.AddDays(1)));
            }
            var last = await SaveSearchPost(api, a, "Last", Day0.AddDays(2));

            var all = new[] { first, last }.Concat(same).ToList();

            var forward = new List<Guid>();
            var current = (await GetAdjacentIds(first)).Next;
            while (current != null)
            {
                forward.Add(current.Value);
                current = (await GetAdjacentIds(current.Value)).Next;
            }
            Assert.Equal(4, forward.Count);
            Assert.Equal(last, forward.Last());
            Assert.Equal(forward.Count, forward.Distinct().Count());
            Assert.Equal(all.OrderBy(i => i).ToList(), forward.Concat(new[] { first }).OrderBy(i => i).ToList());

            var backward = new List<Guid>();
            current = (await GetAdjacentIds(last)).Previous;
            while (current != null)
            {
                backward.Add(current.Value);
                current = (await GetAdjacentIds(current.Value)).Previous;
            }
            Assert.Equal(4, backward.Count);
            Assert.Equal(first, backward.Last());
            Assert.Equal(backward.Count, backward.Distinct().Count());
            Assert.Equal(forward.Take(3).Reverse().ToList(), backward.Take(3).ToList());
        });
    }

    [Fact]
    public async Task GetAdjacentSkipsPostsWithAHiddenPermission()
    {
        await WithRelatedArchives(async (api, a, b) =>
        {
            var visibleBefore = await SaveSearchPost(api, a, "Visible before", Day0, permissions: new[] { "Allowed" });
            await SaveSearchPost(api, a, "Hidden before", Day0.AddDays(1), permissions: new[] { "Hidden" });
            var current = await SaveSearchPost(api, a, "Current", Day0.AddDays(2));
            await SaveSearchPost(api, a, "Hidden after", Day0.AddDays(3), permissions: new[] { "Allowed", "Hidden" });
            var visibleAfter = await SaveSearchPost(api, a, "Visible after", Day0.AddDays(4));

            var result = await GetAdjacentIds(current, new[] { "Hidden" });
            Assert.Equal(visibleBefore, result.Previous);
            Assert.Equal(visibleAfter, result.Next);

            var open = await GetAdjacentIds(current);
            Assert.NotEqual(visibleBefore, open.Previous);
            Assert.NotEqual(visibleAfter, open.Next);
            Assert.NotNull((await GetAdjacentIds(current, new string[0])).Previous);
        });
    }

    [Fact]
    public async Task GetAdjacentOfUnknownDraftOrFuturePostIsEmpty()
    {
        await WithRelatedArchives(async (api, a, b) =>
        {
            await SaveSearchPost(api, a, "Before", Day0);
            var draft = await SaveSearchPost(api, a, "Draft", null);
            var future = await SaveSearchPost(api, a, "Future", DateTime.Now.AddDays(30));
            await SaveSearchPost(api, a, "After", Day0.AddDays(5));

            foreach (var id in new[] { Guid.NewGuid(), draft, future })
            {
                var result = await GetAdjacentIds(id);
                Assert.NotNull(result);
                Assert.Null(result.Previous);
                Assert.Null(result.Next);
            }
        });
    }

    public class AdjacentRepoProxy : System.Reflection.DispatchProxy
    {
        public Piranha.Repositories.IPostRepository Inner { get; set; }
        public Piranha.Models.AdjacentPosts<Guid?> Canned { get; set; }
        public IEnumerable<string> Hidden { get; private set; }
        public int Calls { get; private set; }

        protected override object Invoke(System.Reflection.MethodInfo targetMethod, object[] args)
        {
            if (targetMethod.Name == nameof(Piranha.Repositories.IPostRepository.GetAdjacent))
            {
                Calls++;
                Hidden = (IEnumerable<string>)args[1];
                if (Canned != null)
                {
                    return Task.FromResult(Canned);
                }
            }
            return targetMethod.Invoke(Inner, args);
        }
    }

    private (Piranha.Services.IPostService Service, AdjacentRepoProxy Proxy) CreateAdjacentService(IApi api)
    {
        var factory = new Piranha.Services.ContentFactory(_services);
        var inner = new Piranha.Repositories.PostRepository(GetDb(), new Piranha.Services.ContentServiceFactory(factory));
        var repo = System.Reflection.DispatchProxy.Create<Piranha.Repositories.IPostRepository, AdjacentRepoProxy>();
        var proxy = (AdjacentRepoProxy)(object)repo;
        proxy.Inner = inner;
        var service = new Piranha.Services.PostService(repo, factory, api.Sites, api.Pages, api.Params, api.Media, _cache);
        return (service, proxy);
    }

    [Fact]
    public async Task GetAdjacentAsyncReturnsPostInfoWithoutBlocks()
    {
        await WithRelatedArchives(async (api, a, b) =>
        {
            var older = await SaveSearchPost(api, a, "Older", Day0);
            var current = await SaveSearchPost(api, a, "Current", Day0.AddDays(1));
            var newer = await SaveSearchPost(api, a, "Newer", Day0.AddDays(2));
            foreach (var id in new[] { older, newer })
            {
                var full = await api.Posts.GetByIdAsync<MyPost>(id);
                full.Blocks.Add(new Extend.Blocks.TextBlock { Body = "Block " + id });
                await api.Posts.SaveAsync(full);
            }

            var result = await api.Posts.GetAdjacentAsync<Models.PostInfo>(current);

            Assert.IsType<Models.PostInfo>(result.Previous);
            Assert.IsType<Models.PostInfo>(result.Next);
            Assert.Equal(older, result.Previous.Id);
            Assert.Equal(newer, result.Next.Id);
            Assert.Empty(result.Previous.Blocks);
            Assert.Empty(result.Next.Blocks);
        });
    }

    [Fact]
    public async Task GetAdjacentAsyncSkipsNullIdsAndMissingModels()
    {
        await WithRelatedArchives(async (api, a, b) =>
        {
            var current = await SaveSearchPost(api, a, "Current", Day0);
            var (service, proxy) = CreateAdjacentService(api);
            proxy.Canned = new Piranha.Models.AdjacentPosts<Guid?> { Previous = null, Next = current };

            var result = await service.GetAdjacentAsync<Models.PostInfo>(current);
            Assert.Null(result.Previous);
            Assert.Equal(current, result.Next.Id);

            proxy.Canned = new Piranha.Models.AdjacentPosts<Guid?> { Previous = Guid.NewGuid(), Next = null };
            result = await service.GetAdjacentAsync<Models.PostInfo>(current);
            Assert.NotNull(result);
            Assert.Null(result.Previous);
            Assert.Null(result.Next);
        });
    }

    [Fact]
    public async Task GetAdjacentAsyncPassesTheHiddenSetToTheRepository()
    {
        await WithRelatedArchives(async (api, a, b) =>
        {
            var current = await SaveSearchPost(api, a, "Current", Day0);
            var (service, proxy) = CreateAdjacentService(api);
            var hidden = new List<string> { "Hidden" };

            await service.GetAdjacentAsync<Models.PostInfo>(current, hidden);

            Assert.Equal(1, proxy.Calls);
            Assert.Same(hidden, proxy.Hidden);
        });
    }
}
