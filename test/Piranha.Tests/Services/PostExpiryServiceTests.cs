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
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using Piranha.AttributeBuilder;
using Piranha.Models;

namespace Piranha.Tests.Services;

[Collection("Integration tests")]
public class PostExpiryServiceTests : BaseTestsAsync
{
    private readonly Guid SITE_ID = Guid.NewGuid();
    private readonly Guid BLOG_ID = Guid.NewGuid();

    [PageType(Title = "ExpService blog page")]
    public class ExpServiceBlogPage : Models.Page<ExpServiceBlogPage> { }

    [PostType(Title = "ExpService PostType")]
    public class ExpServicePost : Models.Post<ExpServicePost> { }

    public override async Task InitializeAsync()
    {
        _services = CreateServiceCollection().BuildServiceProvider();

        using (var api = CreateApi())
        {
            Piranha.App.Init(api);

            new ContentTypeBuilder(api)
                .AddType(typeof(ExpServiceBlogPage))
                .AddType(typeof(ExpServicePost))
                .Build();

            await api.Sites.SaveAsync(new Site
            {
                Id = SITE_ID,
                Title = "ExpService Site",
                InternalId = "ExpServiceSite",
                IsDefault = true
            });

            var page = await ExpServiceBlogPage.CreateAsync(api);
            page.Id = BLOG_ID;
            page.SiteId = SITE_ID;
            page.Title = "ExpService blog";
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

    private static readonly DateTime Now = DateTime.Now;

    private async Task<PostBase> NewAsync(string title, DateTime? published, DateTime? expires, params string[] tags)
    {
        using (var api = CreateApi())
        {
            var post = await ExpServicePost.CreateAsync(api);
            post.Id = Guid.NewGuid();
            post.BlogId = BLOG_ID;
            post.Title = title;
            post.Category = new Taxonomy { Title = "General" };
            foreach (var tag in tags)
            {
                post.Tags.Add(new Taxonomy { Title = tag });
            }
            post.Published = published;
            post.Expires = expires;
            return post;
        }
    }

    private async Task SaveAsync(PostBase post)
    {
        using (var api = CreateApi())
        {
            await api.Posts.SaveAsync(post);
        }
    }

    [Fact]
    public async Task ExpiryEqualToPublishedIsRejectedAndNothingIsStored()
    {
        var published = Now.AddDays(-3);
        var post = await NewAsync("Equal", published, published);

        var ex = await Assert.ThrowsAsync<ValidationException>(() => SaveAsync(post));

        Assert.Contains("expiry", ex.Message, StringComparison.OrdinalIgnoreCase);
        using (var api = CreateApi())
        {
            Assert.Null(await api.Posts.GetByIdAsync(post.Id));
        }
    }

    [Fact]
    public async Task ExpiryBeforePublishedIsRejectedAndExistingPostIsUnchanged()
    {
        var published = Now.AddDays(-3);
        var post = await NewAsync("Before", published, Now.AddDays(2));
        await SaveAsync(post);

        post.Expires = published.AddMinutes(-1);
        await Assert.ThrowsAsync<ValidationException>(() => SaveAsync(post));

        using (var api = CreateApi())
        {
            var stored = await api.Posts.GetByIdAsync<PostBase>(post.Id);
            Assert.Equal(Now.AddDays(2), stored.Expires);
        }
    }

    [Fact]
    public async Task ExpiryAfterPublishedIsAcceptedEvenWhenAlreadyInThePast()
    {
        var published = Now.AddDays(-10);
        var soon = await NewAsync("Soon", published, published.AddMinutes(1));
        await SaveAsync(soon);
        var past = await NewAsync("Past", published, Now.AddDays(-1));
        await SaveAsync(past);

        using (var api = CreateApi())
        {
            var stored = await api.Posts.GetByIdAsync<PostBase>(past.Id);
            Assert.Equal(Now.AddDays(-1), stored.Expires);
            Assert.True(stored.IsExpired);
            Assert.Equal(published.AddMinutes(1), (await api.Posts.GetByIdAsync<PostBase>(soon.Id)).Expires);
        }
    }

    [Fact]
    public async Task RelatedPostsNeverIncludeExpiredPosts()
    {
        var a = await NewAsync("A", Now.AddDays(-1), null, "x", "y");
        // Shares more tags than the live one, would rank first if it were not expired.
        var expired = await NewAsync("Expired", Now.AddDays(-9), Now.AddDays(-2), "x", "y");
        var live = await NewAsync("Live", Now.AddDays(-5), Now.AddDays(3), "x");
        foreach (var p in new[] { a, expired, live })
        {
            await SaveAsync(p);
        }

        using (var api = CreateApi())
        {
            var related = (await api.Posts.GetRelatedAsync<PostInfo>(a.Id)).Select(p => p.Id).ToArray();
            Assert.Equal(new[] { live.Id }, related);
        }
    }

    [Fact]
    public async Task UnpublishedPostWithExpiryIsSavedAndStaysUnpublished()
    {
        var unpublished = await NewAsync("Unpublished", null, Now.AddDays(-4), "x");
        var a = await NewAsync("A", Now.AddDays(-1), null, "x");
        await SaveAsync(unpublished);
        await SaveAsync(a);

        using (var api = CreateApi())
        {
            var stored = await api.Posts.GetByIdAsync<PostBase>(unpublished.Id);
            Assert.Null(stored.Published);
            Assert.Equal(Now.AddDays(-4), stored.Expires);
            Assert.False(stored.IsPublished);
            Assert.Empty(await api.Posts.GetRelatedAsync<PostInfo>(a.Id));
            var archive = await api.Archives.GetByIdAsync<PostInfo>(BLOG_ID);
            Assert.Equal(1, archive.TotalPosts);
        }
    }

    [Fact]
    public async Task DraftSaveOfExpiredPublishedPostKeepsThePublishedVersion()
    {
        var post = await NewAsync("Original", Now.AddDays(-10), Now.AddDays(-1));
        await SaveAsync(post);

        post.Title = "Changed in draft";
        using (var api = CreateApi())
        {
            await api.Posts.SaveDraftAsync(post);
        }

        using (var api = CreateApi())
        {
            Assert.Equal("Original", (await api.Posts.GetByIdAsync<PostBase>(post.Id)).Title);
            Assert.Equal("Changed in draft", (await api.Posts.GetDraftByIdAsync<PostBase>(post.Id)).Title);
        }
    }

    [Fact]
    public async Task ClearingOrMovingExpiryBringsPostBackToArchiveAndRelated()
    {
        var a = await NewAsync("A", Now.AddDays(-1), null, "x");
        var b = await NewAsync("B", Now.AddDays(-5), Now.AddDays(-2), "x");
        await SaveAsync(a);
        await SaveAsync(b);

        using (var api = CreateApi())
        {
            Assert.Empty(await api.Posts.GetRelatedAsync<PostInfo>(a.Id));
            Assert.Equal(1, (await api.Archives.GetByIdAsync<PostInfo>(BLOG_ID)).TotalPosts);
        }

        b.Expires = Now.AddDays(4);
        await SaveAsync(b);
        using (var api = CreateApi())
        {
            Assert.Equal(new[] { b.Id }, (await api.Posts.GetRelatedAsync<PostInfo>(a.Id)).Select(p => p.Id).ToArray());
            Assert.Equal(2, (await api.Archives.GetByIdAsync<PostInfo>(BLOG_ID)).TotalPosts);
        }

        b.Expires = Now.AddDays(-1);
        await SaveAsync(b);
        b.Expires = null;
        await SaveAsync(b);
        using (var api = CreateApi())
        {
            Assert.Equal(new[] { b.Id }, (await api.Posts.GetRelatedAsync<PostInfo>(a.Id)).Select(p => p.Id).ToArray());
            Assert.Equal(2, (await api.Archives.GetByIdAsync<PostInfo>(BLOG_ID)).TotalPosts);
        }
    }

    [Fact]
    public async Task ExpiredPostIsExcludedFromCategoryOnlyRelatedFallback()
    {
        var a = await NewAsync("A", Now.AddDays(-1), null);
        var expired = await NewAsync("Expired", Now.AddDays(-5), Now.AddDays(-2));
        var live = await NewAsync("Live", Now.AddDays(-6), null);
        foreach (var p in new[] { a, expired, live })
        {
            await SaveAsync(p);
        }

        using (var api = CreateApi())
        {
            var related = (await api.Posts.GetRelatedAsync<PostInfo>(a.Id)).Select(p => p.Id).ToArray();
            Assert.Equal(new[] { live.Id }, related);
        }
    }

    [Fact]
    public async Task EditingAnExpiredPostKeepsItExpiredAndSaves()
    {
        var post = await NewAsync("Original", Now.AddDays(-10), Now.AddDays(-1));
        await SaveAsync(post);

        post.Title = "Edited";
        await SaveAsync(post);

        using (var api = CreateApi())
        {
            var stored = await api.Posts.GetByIdAsync<PostBase>(post.Id);
            Assert.Equal("Edited", stored.Title);
            Assert.True(stored.IsExpired);
        }
    }

    [Fact]
    public async Task ExpiryEqualToAndBeforeNowCountsAsExpired()
    {
        var post = await NewAsync("Boundary", Now.AddDays(-2), DateTime.Now.AddMilliseconds(-1));
        await SaveAsync(post);

        using (var api = CreateApi())
        {
            Assert.True((await api.Posts.GetByIdAsync<PostBase>(post.Id)).IsExpired);
        }
    }
}
