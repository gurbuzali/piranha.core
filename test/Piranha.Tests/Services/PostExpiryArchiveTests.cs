/*
 * Copyright (c) .NET Foundation and Contributors
 *
 * This software may be modified and distributed under the terms
 * of the MIT license. See the LICENSE file for details.
 *
 * https://github.com/piranhacms/piranha.core
 *
 */

using Microsoft.Extensions.DependencyInjection;
using Xunit;
using Piranha.AttributeBuilder;
using Piranha.Models;

namespace Piranha.Tests.Services;

[Collection("Integration tests")]
public class PostExpiryArchiveTests : BaseTestsAsync
{
    private readonly Guid SITE_ID = Guid.NewGuid();
    private readonly Guid BLOG_ID = Guid.NewGuid();

    [PageType(Title = "ExpArchive blog page")]
    public class ExpArchiveBlogPage : Models.Page<ExpArchiveBlogPage> { }

    [PostType(Title = "ExpArchive PostType")]
    public class ExpArchivePost : Models.Post<ExpArchivePost> { }

    public override async Task InitializeAsync()
    {
        _services = CreateServiceCollection().BuildServiceProvider();

        using (var api = CreateApi())
        {
            Piranha.App.Init(api);

            new ContentTypeBuilder(api)
                .AddType(typeof(ExpArchiveBlogPage))
                .AddType(typeof(ExpArchivePost))
                .Build();

            await api.Sites.SaveAsync(new Site
            {
                Id = SITE_ID,
                Title = "ExpArchive Site",
                InternalId = "ExpArchiveSite",
                IsDefault = true
            });

            var page = await ExpArchiveBlogPage.CreateAsync(api);
            page.Id = BLOG_ID;
            page.SiteId = SITE_ID;
            page.Title = "ExpArchive blog";
            await api.Pages.SaveAsync(page);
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

    private async Task<Taxonomy> SaveAsync(string title, DateTime published, DateTime? expires, string category, string tag, List<Guid> ids)
    {
        using (var api = CreateApi())
        {
            var post = await ExpArchivePost.CreateAsync(api);
            post.Id = Guid.NewGuid();
            post.BlogId = BLOG_ID;
            post.Title = title;
            post.Category = new Taxonomy { Title = category };
            post.Tags.Add(new Taxonomy { Title = tag });
            post.Published = published;
            post.Expires = expires;
            await api.Posts.SaveAsync(post);
            ids.Add(post.Id);
            return post.Category;
        }
    }

    [Fact]
    public async Task ExpiredPostIsExcludedFromEveryArchiveListingAndCount()
    {
        var ids = new List<Guid>();
        var cat = await SaveAsync("Live", new DateTime(2020, 3, 10), null, "News", "t1", ids);
        await SaveAsync("Future expiry", new DateTime(2020, 3, 11), DateTime.Now.AddDays(5), "News", "t1", ids);
        await SaveAsync("Expired", new DateTime(2020, 3, 12), new DateTime(2020, 3, 13), "News", "t1", ids);
        var expired = ids[2];

        Guid tagId;
        using (var api = CreateApi())
        {
            tagId = (await api.Posts.GetByIdAsync<ExpArchivePost>(ids[0])).Tags[0].Id;
        }

        using (var api = CreateApi())
        {
            var all = await api.Archives.GetByIdAsync<PostInfo>(BLOG_ID);
            Assert.Equal(2, all.TotalPosts);
            Assert.Equal(2, all.Posts.Count);
            Assert.DoesNotContain(all.Posts, p => p.Id == expired);

            var byCategory = await api.Archives.GetByIdAsync<PostInfo>(BLOG_ID, categoryId: cat.Id);
            Assert.Equal(2, byCategory.TotalPosts);
            Assert.DoesNotContain(byCategory.Posts, p => p.Id == expired);

            var byTag = await api.Archives.GetByIdAsync<PostInfo>(BLOG_ID, tagId: tagId);
            Assert.Equal(2, byTag.TotalPosts);
            Assert.DoesNotContain(byTag.Posts, p => p.Id == expired);

            var byYear = await api.Archives.GetByIdAsync<PostInfo>(BLOG_ID, year: 2020);
            Assert.Equal(2, byYear.TotalPosts);
            Assert.DoesNotContain(byYear.Posts, p => p.Id == expired);

            var byMonth = await api.Archives.GetByIdAsync<PostInfo>(BLOG_ID, year: 2020, month: 3);
            Assert.Equal(2, byMonth.TotalPosts);
            Assert.DoesNotContain(byMonth.Posts, p => p.Id == expired);
        }
    }

    [Fact]
    public async Task PostWithoutExpiryOrWithFutureExpiryStaysListed()
    {
        var ids = new List<Guid>();
        await SaveAsync("Live", new DateTime(2020, 3, 10), null, "News", "t1", ids);
        await SaveAsync("Future expiry", new DateTime(2020, 3, 11), DateTime.Now.AddDays(5), "News", "t1", ids);

        using (var api = CreateApi())
        {
            var all = await api.Archives.GetByIdAsync<PostInfo>(BLOG_ID);
            Assert.Equal(2, all.TotalPosts);
            Assert.Contains(all.Posts, p => p.Id == ids[0]);
            Assert.Contains(all.Posts, p => p.Id == ids[1]);
        }
    }
}
