/*
 * Copyright (c) .NET Foundation and Contributors
 *
 * This software may be modified and distributed under the terms
 * of the MIT license. See the LICENSE file for details.
 *
 * https://github.com/piranhacms/piranha.core
 *
 */

using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Xunit;
using Piranha.AttributeBuilder;
using Piranha.Models;

namespace Piranha.Tests.Services;

[Collection("Integration tests")]
public class ArchiveSearchTestsMemoryCache : ArchiveSearchTests
{
    public override async Task InitializeAsync()
    {
        _cache = new Cache.MemoryCache((IMemoryCache)_services.GetService(typeof(IMemoryCache)));
        await base.InitializeAsync();
    }
}

[Collection("Integration tests")]
public class ArchiveSearchTestsDistributedCache : ArchiveSearchTests
{
    public override async Task InitializeAsync()
    {
        _cache = new Cache.DistributedCache((IDistributedCache)_services.GetService(typeof(IDistributedCache)));
        await base.InitializeAsync();
    }
}

/// <summary>
/// Tests the search of the post archive service.
/// </summary>
[Collection("Integration tests")]
public class ArchiveSearchTests : BaseTestsAsync
{
    private const int DefaultPageSize = 5;
    private const int ConfiguredPageSize = 3;
    private const int MatchingPosts = 7;
    private const string SearchedText = "rust";

    private static readonly Guid SiteId = Guid.NewGuid();
    private static readonly Guid ArchiveId = Guid.NewGuid();
    private static readonly DateTime Day0 = new DateTime(2000, 1, 1);

    [PageType(Title = "Archive search blog")]
    public class SearchBlogPage : Page<SearchBlogPage> { }

    [PostType(Title = "Archive search post")]
    public class SearchPost : Post<SearchPost> { }

    public override async Task InitializeAsync()
    {
        using (var api = CreateApi())
        {
            Piranha.App.Init(api);

            new ContentTypeBuilder(api)
                .AddType(typeof(SearchBlogPage))
                .AddType(typeof(SearchPost))
                .Build();

            await api.Sites.SaveAsync(new Site
            {
                Id = SiteId,
                Title = "Archive search site",
                InternalId = "ArchiveSearchSite",
                IsDefault = true
            });

            var archive = await SearchBlogPage.CreateAsync(api);
            archive.Id = ArchiveId;
            archive.SiteId = SiteId;
            archive.Title = "Archive search blog";
            await api.Pages.SaveAsync(archive);

            for (var i = 0; i < MatchingPosts; i++)
            {
                await SavePost(api, "Rust post " + i, Day0.AddDays(i));
            }
            await SavePost(api, "Unrelated post", Day0);
        }
    }

    public override async Task DisposeAsync()
    {
        using (var api = CreateApi())
        {
            foreach (var post in await api.Posts.GetAllAsync(ArchiveId))
            {
                await api.Posts.DeleteAsync(post);
            }
            foreach (var type in await api.PostTypes.GetAllAsync())
            {
                await api.PostTypes.DeleteAsync(type);
            }
            await api.Pages.DeleteAsync(ArchiveId);
            foreach (var type in await api.PageTypes.GetAllAsync())
            {
                await api.PageTypes.DeleteAsync(type);
            }
            await api.Sites.DeleteAsync(SiteId);
        }
    }

    private static async Task SavePost(IApi api, string title, DateTime published)
    {
        var post = await SearchPost.CreateAsync(api);
        post.BlogId = ArchiveId;
        post.Category = new Taxonomy { Title = "Cat" };
        post.Title = title;
        post.Published = published;
        await api.Posts.SaveAsync(post);
    }

    private static async Task WithConfiguredPageSize(IApi api, int pageSize, Func<Task> action)
    {
        using (var config = new Piranha.Config(api.Params))
        {
            config.ArchivePageSize = pageSize;
        }
        try
        {
            await action();
        }
        finally
        {
            using (var config = new Piranha.Config(api.Params))
            {
                config.ArchivePageSize = 0;
            }
        }
    }

    [Fact]
    public async Task SearchWithoutPageSizeUsesTheDefaultPageSize()
    {
        using (var api = CreateApi())
        {
            var archive = await api.Archives.SearchAsync<SearchPost>(ArchiveId, SearchedText);

            Assert.Equal(MatchingPosts, archive.TotalPosts);
            Assert.Equal(2, archive.TotalPages);
            Assert.Equal(1, archive.CurrentPage);
            Assert.Equal(DefaultPageSize, archive.Posts.Count);
            Assert.Equal(SearchedText, archive.SearchText);
        }
    }

    [Fact]
    public async Task SearchWithoutPageSizeUsesTheConfiguredArchivePageSize()
    {
        using (var api = CreateApi())
        {
            await WithConfiguredPageSize(api, ConfiguredPageSize, async () =>
            {
                var archive = await api.Archives.SearchAsync<SearchPost>(ArchiveId, SearchedText);

                Assert.Equal(3, archive.TotalPages);
                Assert.Equal(ConfiguredPageSize, archive.Posts.Count);
            });
        }
    }

    [Fact]
    public async Task SearchWithAnExplicitPageSizeOverridesTheConfiguredOne()
    {
        using (var api = CreateApi())
        {
            await WithConfiguredPageSize(api, ConfiguredPageSize, async () =>
            {
                var archive = await api.Archives.SearchAsync<SearchPost>(ArchiveId, SearchedText, 1, MatchingPosts);

                Assert.Equal(1, archive.TotalPages);
                Assert.Equal(MatchingPosts, archive.Posts.Count);
            });
        }
    }

    [Fact]
    public async Task SearchTheSecondPageHoldsTheRemainderNewestFirst()
    {
        using (var api = CreateApi())
        {
            var archive = await api.Archives.SearchAsync<SearchPost>(ArchiveId, SearchedText, 2);

            Assert.Equal(2, archive.CurrentPage);
            Assert.Equal(new[] { "Rust post 1", "Rust post 0" }, archive.Posts.Select(p => p.Title));
        }
    }

    [Theory]
    [InlineData(99)]
    [InlineData(0)]
    [InlineData(-4)]
    public async Task SearchWithAPageOutsideTheRangeIsClampedToTheNearestPage(int requested)
    {
        using (var api = CreateApi())
        {
            var archive = await api.Archives.SearchAsync<SearchPost>(ArchiveId, SearchedText, requested);

            var expected = requested > 1 ? 2 : 1;
            Assert.Equal(expected, archive.CurrentPage);
            Assert.NotEmpty(archive.Posts);
        }
    }

    [Fact]
    public async Task SearchWithoutAPageNumberShowsTheFirstPage()
    {
        using (var api = CreateApi())
        {
            var archive = await api.Archives.SearchAsync<SearchPost>(ArchiveId, SearchedText, null);

            Assert.Equal(1, archive.CurrentPage);
            Assert.Equal("Rust post 6", archive.Posts[0].Title);
        }
    }

    [Theory]
    [InlineData("a")]
    [InlineData("  ")]
    [InlineData(null)]
    public async Task SearchWithShortTextHasNoPostsAndOnePage(string text)
    {
        using (var api = CreateApi())
        {
            var archive = await api.Archives.SearchAsync<SearchPost>(ArchiveId, text, 3);

            Assert.Equal(0, archive.TotalPosts);
            Assert.Equal(1, archive.TotalPages);
            Assert.Equal(1, archive.CurrentPage);
            Assert.Empty(archive.Posts);
            Assert.Equal(text, archive.SearchText);
        }
    }

    [Fact]
    public async Task SearchWithTextMatchingNothingHasNoPostsAndOnePage()
    {
        using (var api = CreateApi())
        {
            var archive = await api.Archives.SearchAsync<SearchPost>(ArchiveId, "zzzz", 2);

            Assert.Equal(0, archive.TotalPosts);
            Assert.Equal(1, archive.TotalPages);
            Assert.Equal(1, archive.CurrentPage);
            Assert.Empty(archive.Posts);
        }
    }

    [Fact]
    public async Task SearchAsDynamicPostReturnsTheFirstPageOfDynamicPosts()
    {
        using (var api = CreateApi())
        {
            var archive = await api.Archives.SearchAsync<DynamicPost>(ArchiveId, SearchedText);

            Assert.Equal(DefaultPageSize, archive.Posts.Count);
        }
    }
}
