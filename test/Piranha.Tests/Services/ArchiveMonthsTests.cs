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
public class ArchiveMonthsTests : BaseTestsAsync
{
    private readonly Guid SITE_ID = Guid.NewGuid();
    private readonly Guid BLOG_ID = Guid.NewGuid();
    private readonly Guid OTHER_BLOG_ID = Guid.NewGuid();
    private readonly Guid PLAIN_PAGE_ID = Guid.NewGuid();

    [PageType(Title = "Months blog page", IsArchive = true)]
    public class MonthsBlogPage : Models.Page<MonthsBlogPage> { }

    [PageType(Title = "Months plain page")]
    public class MonthsPlainPage : Models.Page<MonthsPlainPage> { }

    [PostType(Title = "Months PostType")]
    public class MonthsPost : Models.Post<MonthsPost> { }

    public override async Task InitializeAsync()
    {
        _services = CreateServiceCollection().BuildServiceProvider();

        using (var api = CreateApi())
        {
            Piranha.App.Init(api);

            new ContentTypeBuilder(api)
                .AddType(typeof(MonthsBlogPage))
                .AddType(typeof(MonthsPlainPage))
                .AddType(typeof(MonthsPost))
                .Build();

            await api.Sites.SaveAsync(new Site
            {
                Id = SITE_ID,
                Title = "Months Site",
                InternalId = "MonthsSite",
                IsDefault = true
            });

            foreach (var id in new[] { BLOG_ID, OTHER_BLOG_ID })
            {
                var page = await MonthsBlogPage.CreateAsync(api);
                page.Id = id;
                page.SiteId = SITE_ID;
                page.Title = "Blog " + id;
                await api.Pages.SaveAsync(page);
            }
            var plain = await MonthsPlainPage.CreateAsync(api);
            plain.Id = PLAIN_PAGE_ID;
            plain.SiteId = SITE_ID;
            plain.Title = "Plain";
            await api.Pages.SaveAsync(plain);
        }
    }

    public override async Task DisposeAsync()
    {
        using (var api = CreateApi())
        {
            foreach (var blog in new[] { BLOG_ID, OTHER_BLOG_ID })
            {
                foreach (var post in await api.Posts.GetAllAsync(blog))
                {
                    await api.Posts.DeleteAsync(post);
                }
            }
            foreach (var t in await api.PostTypes.GetAllAsync())
            {
                await api.PostTypes.DeleteAsync(t);
            }
            await api.Pages.DeleteAsync(BLOG_ID);
            await api.Pages.DeleteAsync(OTHER_BLOG_ID);
            await api.Pages.DeleteAsync(PLAIN_PAGE_ID);
            foreach (var t in await api.PageTypes.GetAllAsync())
            {
                await api.PageTypes.DeleteAsync(t);
            }
            await api.Sites.DeleteAsync(SITE_ID);
        }
    }

    private async Task<Guid> AddAsync(DateTime? published, string category = "General",
        string[] tags = null, Guid? blogId = null)
    {
        using (var api = CreateApi())
        {
            var post = await MonthsPost.CreateAsync(api);
            post.Id = Guid.NewGuid();
            post.BlogId = blogId ?? BLOG_ID;
            post.Title = "Post " + post.Id;
            post.Category = new Taxonomy { Title = category };
            foreach (var tag in tags ?? Array.Empty<string>())
            {
                post.Tags.Add(new Taxonomy { Title = tag });
            }
            post.Published = published;
            await api.Posts.SaveAsync(post);
            return post.Id;
        }
    }

    private async Task<Guid> TagIdAsync(Guid postId, string title)
    {
        using (var api = CreateApi())
        {
            var post = await api.Posts.GetByIdAsync<PostInfo>(postId);
            return post.Tags.Single(t => t.Title == title).Id;
        }
    }

    private async Task<(Guid category, Guid[] tags)> TaxonomyOfAsync(Guid postId)
    {
        using (var api = CreateApi())
        {
            var post = await api.Posts.GetByIdAsync<PostInfo>(postId);
            return (post.Category.Id, post.Tags.Select(t => t.Id).ToArray());
        }
    }

    private async Task<(int Year, int Month, int Count)[]> MonthsAsync(Guid? blogId = null,
        Guid? categoryId = null, Guid? tagId = null)
    {
        using (var api = CreateApi())
        {
            var result = await api.Archives.GetMonthsAsync(blogId ?? BLOG_ID, categoryId, tagId);
            Assert.NotNull(result);
            return result.Select(m => (m.Year, m.Month, m.Count)).ToArray();
        }
    }

    private static DateTime D(int year, int month, int day = 5) => new DateTime(year, month, day, 12, 0, 0);

    [Fact]
    public async Task CountsPublishedPostsPerMonth()
    {
        for (var i = 1; i <= 4; i++) await AddAsync(D(2026, 12, i));
        for (var i = 1; i <= 2; i++) await AddAsync(D(2026, 11, i));

        Assert.Equal(new[] { (2026, 12, 4), (2026, 11, 2) }, await MonthsAsync());
    }

    [Fact]
    public async Task DraftsAndFuturePostsAreNotCounted()
    {
        var future = DateTime.Now.AddDays(30);
        // Months with a published post plus a draft
        await AddAsync(D(2025, 3, 1));
        await AddAsync(null);
        await AddAsync(D(2025, 5, 1));
        await AddAsync(null);
        // Month holding only future-dated posts
        await AddAsync(future);
        await AddAsync(future.AddDays(40));

        Assert.Equal(new[] { (2025, 5, 1), (2025, 3, 1) }, await MonthsAsync());
    }

    [Fact]
    public async Task PublishedAndFuturePostInSameMonthCountsOnlyPublished()
    {
        var now = DateTime.Now;
        var published = now.AddMinutes(-1);
        await AddAsync(published);
        await AddAsync(now.AddHours(1));

        var months = await MonthsAsync();
        // The future post is either in the same month (must not count) or the next one (must not be listed)
        Assert.Equal(new[] { (published.Year, published.Month, 1) }, months);
    }

    [Fact]
    public async Task SameMonthNumberInDifferentYearsIsGroupedSeparately()
    {
        await AddAsync(D(2025, 12));
        await AddAsync(D(2024, 12));
        await AddAsync(D(2024, 12, 20));

        Assert.Equal(new[] { (2025, 12, 1), (2024, 12, 2) }, await MonthsAsync());
    }

    [Fact]
    public async Task MonthBoundaryTimesGroupByStoredDate()
    {
        await AddAsync(new DateTime(2025, 6, 1, 0, 0, 0));
        await AddAsync(new DateTime(2025, 5, 31, 23, 59, 59));

        Assert.Equal(new[] { (2025, 6, 1), (2025, 5, 1) }, await MonthsAsync());
    }

    [Fact]
    public async Task PostWithSeveralTagsCountsOnce()
    {
        var p = await AddAsync(D(2025, 12), "A", new[] { "x", "y" });
        await AddAsync(D(2025, 12), "A", new[] { "x" });

        Assert.Equal(new[] { (2025, 12, 2) }, await MonthsAsync(tagId: await TagIdAsync(p, "x")));
        Assert.Equal(new[] { (2025, 12, 1) }, await MonthsAsync(tagId: await TagIdAsync(p, "y")));
    }

    [Fact]
    public async Task OrderedNewestFirstAcrossYears()
    {
        await AddAsync(D(2025, 1));
        await AddAsync(D(2024, 12));
        await AddAsync(D(2025, 11));

        Assert.Equal(new[] { (2025, 11, 1), (2025, 1, 1), (2024, 12, 1) }, await MonthsAsync());
    }

    [Fact]
    public async Task EmptyMonthsAreOmitted()
    {
        await AddAsync(D(2025, 12));
        await AddAsync(D(2025, 10));

        Assert.Equal(new[] { (2025, 12, 1), (2025, 10, 1) }, await MonthsAsync());
    }

    [Fact]
    public async Task OtherBlogsAreNotCounted()
    {
        await AddAsync(D(2025, 12));
        await AddAsync(D(2025, 12), blogId: OTHER_BLOG_ID);
        await AddAsync(D(2025, 12), blogId: OTHER_BLOG_ID);
        await AddAsync(D(2025, 6), blogId: OTHER_BLOG_ID);

        Assert.Equal(new[] { (2025, 12, 1) }, await MonthsAsync());
        Assert.Equal(new[] { (2025, 12, 2), (2025, 6, 1) }, await MonthsAsync(OTHER_BLOG_ID));
    }

    [Fact]
    public async Task CategoryFilterNarrowsCountsAndMonths()
    {
        var a1 = await AddAsync(D(2025, 12), "A");
        await AddAsync(D(2025, 12), "A");
        await AddAsync(D(2025, 12), "B");
        await AddAsync(D(2025, 9), "B");
        var catA = (await TaxonomyOfAsync(a1)).category;

        Assert.Equal(new[] { (2025, 12, 2) }, await MonthsAsync(categoryId: catA));
    }

    [Fact]
    public async Task TagFilterNarrowsAndCombinesWithCategory()
    {
        var p1 = await AddAsync(D(2025, 12), "A", new[] { "x" });
        await AddAsync(D(2025, 12), "B", new[] { "x" });
        await AddAsync(D(2025, 12), "A", new[] { "y" });
        await AddAsync(D(2025, 8), "A", new[] { "y" });
        var (catA, tags) = await TaxonomyOfAsync(p1);
        var tagX = tags[0];

        Assert.Equal(new[] { (2025, 12, 2) }, await MonthsAsync(tagId: tagX));
        Assert.Equal(new[] { (2025, 12, 1) }, await MonthsAsync(categoryId: catA, tagId: tagX));
    }

    [Fact]
    public async Task NoMatchesGiveEmptyList()
    {
        Assert.Empty(await MonthsAsync());

        await AddAsync(D(2025, 12), "A", new[] { "x" });
        Assert.Empty(await MonthsAsync(categoryId: Guid.NewGuid()));
        Assert.Empty(await MonthsAsync(tagId: Guid.NewGuid()));
    }

    [Fact]
    public async Task UnknownOrNonArchiveIdReturnsNull()
    {
        using (var api = CreateApi())
        {
            Assert.Null(await api.Archives.GetMonthsAsync(Guid.NewGuid()));
            Assert.Null(await api.Archives.GetMonthsAsync(PLAIN_PAGE_ID));
        }
    }

    [Fact]
    public async Task ExistingListingIsUnchanged()
    {
        await AddAsync(D(2025, 12, 1));
        await AddAsync(D(2025, 12, 2));
        await AddAsync(D(2025, 11, 1));
        await AddAsync(null);

        using (var api = CreateApi())
        {
            var all = await api.Archives.GetByIdAsync(BLOG_ID);
            Assert.Equal(3, all.TotalPosts);
            Assert.Equal(3, all.Posts.Count);
            var dec = await api.Archives.GetByIdAsync(BLOG_ID, year: 2025, month: 12);
            Assert.Equal(2, dec.TotalPosts);
        }
    }
}
