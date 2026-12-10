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
public class PostRelatedTests : BaseTestsAsync
{
    private readonly Guid SITE_ID = Guid.NewGuid();
    private readonly Guid BLOG_ID = Guid.NewGuid();
    private readonly Guid OTHER_BLOG_ID = Guid.NewGuid();

    [PageType(Title = "Related blog page")]
    public class RelatedBlogPage : Models.Page<RelatedBlogPage> { }

    [PostType(Title = "Related PostType")]
    public class RelatedPost : Models.Post<RelatedPost> { }

    public override async Task InitializeAsync()
    {
        _services = CreateServiceCollection().BuildServiceProvider();

        using (var api = CreateApi())
        {
            Piranha.App.Init(api);

            new ContentTypeBuilder(api)
                .AddType(typeof(RelatedBlogPage))
                .AddType(typeof(RelatedPost))
                .Build();

            await api.Sites.SaveAsync(new Site
            {
                Id = SITE_ID,
                Title = "Related Site",
                InternalId = "RelatedSite",
                IsDefault = true
            });

            foreach (var id in new[] { BLOG_ID, OTHER_BLOG_ID })
            {
                var page = await RelatedBlogPage.CreateAsync(api);
                page.Id = id;
                page.SiteId = SITE_ID;
                page.Title = "Blog " + id;
                await api.Pages.SaveAsync(page);
            }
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
            foreach (var t in await api.PageTypes.GetAllAsync())
            {
                await api.PageTypes.DeleteAsync(t);
            }
            await api.Sites.DeleteAsync(SITE_ID);
        }
    }

    private static readonly DateTime Now = DateTime.Now;

    private async Task<Guid> AddAsync(string title, string[] tags, string category = "General",
        int? publishedDaysAgo = 1, Guid? blogId = null)
    {
        using (var api = CreateApi())
        {
            var post = await RelatedPost.CreateAsync(api);
            post.Id = Guid.NewGuid();
            post.BlogId = blogId ?? BLOG_ID;
            post.Title = title;
            if (category != null)
            {
                post.Category = new Taxonomy { Title = category };
            }
            foreach (var tag in tags)
            {
                post.Tags.Add(new Taxonomy { Title = tag });
            }
            post.Published = publishedDaysAgo.HasValue ? Now.AddDays(-publishedDaysAgo.Value) : null;
            await api.Posts.SaveAsync(post);
            return post.Id;
        }
    }

    private async Task<Guid[]> RelatedAsync(Guid id, int? count = null)
    {
        using (var api = CreateApi())
        {
            var result = count.HasValue
                ? await api.Posts.GetRelatedAsync<PostInfo>(id, count.Value)
                : await api.Posts.GetRelatedAsync<PostInfo>(id);
            return result.Select(p => p.Id).ToArray();
        }
    }

    [Fact]
    public async Task SharedTagIsReturnedUnrelatedIsNot()
    {
        var a = await AddAsync("A", new[] { "x", "y" });
        var b = await AddAsync("B", new[] { "y" });
        await AddAsync("C", new[] { "z" });

        Assert.Equal(new[] { b }, await RelatedAsync(a));
    }

    [Fact]
    public async Task RankedBySharedTagsThenNewest()
    {
        var a = await AddAsync("A", new[] { "x", "y" });
        var c = await AddAsync("C", new[] { "x" }, publishedDaysAgo: 5);
        var d = await AddAsync("D", new[] { "x" }, publishedDaysAgo: 2);
        var b = await AddAsync("B", new[] { "x", "y" }, publishedDaysAgo: 9);

        Assert.Equal(new[] { b, d, c }, await RelatedAsync(a));
    }

    [Fact]
    public async Task UntaggedFallsBackToCategoryNewestFirst()
    {
        var a = await AddAsync("A", new string[0], "News");
        var old = await AddAsync("Old", new string[0], "News", publishedDaysAgo: 8);
        var recent = await AddAsync("Recent", new string[0], "News", publishedDaysAgo: 2);
        await AddAsync("Sport", new string[0], "Sport");
        await AddAsync("Tagged", new[] { "x" }, "Sport");

        Assert.Equal(new[] { recent, old }, await RelatedAsync(a));
    }

    [Fact]
    public async Task UntaggedWithNoOtherInCategoryIsEmpty()
    {
        // A category is required on save, so "no category" cannot be stored;
        // the nothing-matches case is a post alone in its category.
        var a = await AddAsync("A", new string[0], "Alone");
        await AddAsync("B", new string[0], "Other");

        Assert.Empty(await RelatedAsync(a));
    }

    [Fact]
    public async Task TaggedWithoutMatchIsEmptyEvenInSameCategory()
    {
        var a = await AddAsync("A", new[] { "x" }, "News");
        await AddAsync("B", new[] { "z" }, "News");

        Assert.Empty(await RelatedAsync(a));
    }

    [Fact]
    public async Task SelfIsExcluded()
    {
        var a = await AddAsync("A", new[] { "x" });
        var b = await AddAsync("B", new[] { "x" });

        var result = await RelatedAsync(a);
        Assert.DoesNotContain(a, result);
        Assert.Equal(new[] { b }, result);
    }

    [Fact]
    public async Task DraftsAndScheduledAreExcluded()
    {
        var a = await AddAsync("A", new[] { "x" });
        await AddAsync("Draft", new[] { "x" }, publishedDaysAgo: null);
        await AddAsync("Future", new[] { "x" }, publishedDaysAgo: -5);
        var ok = await AddAsync("Published", new[] { "x" });

        Assert.Equal(new[] { ok }, await RelatedAsync(a));
    }

    [Fact]
    public async Task OtherBlogIsExcluded()
    {
        var a = await AddAsync("A", new[] { "x" });
        await AddAsync("Other", new[] { "x" }, blogId: OTHER_BLOG_ID);
        var same = await AddAsync("Same", new[] { "x" });

        Assert.Equal(new[] { same }, await RelatedAsync(a));
    }

    [Fact]
    public async Task CountDefaultsToThreeAndCapsAtTen()
    {
        var a = await AddAsync("A", new[] { "x" });
        var ids = new List<Guid>();
        for (var i = 1; i <= 15; i++)
        {
            ids.Add(await AddAsync("P" + i, new[] { "x" }, publishedDaysAgo: i));
        }

        Assert.Equal(ids.Take(3), await RelatedAsync(a));
        Assert.Equal(ids.Take(10), await RelatedAsync(a, 50));
        Assert.Equal(ids.Take(5), await RelatedAsync(a, 5));
    }

    [Fact]
    public async Task UnknownIdReturnsNull()
    {
        using (var api = CreateApi())
        {
            Assert.Null(await api.Posts.GetRelatedAsync<PostInfo>(Guid.NewGuid()));
            Assert.Null(await api.Posts.GetRelatedAsync(Guid.NewGuid()));
        }
    }

    [Fact]
    public async Task CategoryFallbackAppliesSameRulesAndExcludesTaggedPosts()
    {
        var a = await AddAsync("A", new string[0], "News");
        await AddAsync("Draft", new string[0], "News", publishedDaysAgo: null);
        await AddAsync("Future", new string[0], "News", publishedDaysAgo: -5);
        await AddAsync("OtherBlog", new string[0], "News", blogId: OTHER_BLOG_ID);
        var ids = new List<Guid>();
        for (var i = 1; i <= 12; i++)
        {
            ids.Add(await AddAsync("N" + i, new string[0], "News", publishedDaysAgo: i));
        }
        // A tagged post in the same category is also a candidate for an untagged post.
        var tagged = await AddAsync("Tagged", new[] { "x" }, "News", publishedDaysAgo: 1);

        Assert.Equal(new[] { tagged, ids[0], ids[1] }, await RelatedAsync(a));
        Assert.Equal(new[] { tagged }.Concat(ids.Take(9)), await RelatedAsync(a, 50));
    }

    [Fact]
    public async Task CountBelowOneIsClampedToOne()
    {
        var a = await AddAsync("A", new[] { "x" });
        var newest = await AddAsync("B", new[] { "x" }, publishedDaysAgo: 1);
        await AddAsync("C", new[] { "x" }, publishedDaysAgo: 2);

        Assert.Equal(new[] { newest }, await RelatedAsync(a, 0));
        Assert.Equal(new[] { newest }, await RelatedAsync(a, -3));
    }
}
