/*
 * Copyright (c) .NET Foundation and Contributors
 *
 * This software may be modified and distributed under the terms
 * of the MIT license. See the LICENSE file for details.
 *
 * https://github.com/piranhacms/piranha.core
 *
 */

using Xunit;

namespace Piranha.Tests.Services;

[Collection("Integration tests")]
public class ArchiveMonthsTests : ArchiveMonthsTestBase
{
    [Fact]
    public async Task ReturnsPublishedMonthsNewestFirst()
    {
        using var api = CreateApi();

        var months = await api.Archives.GetMonthsAsync(BLOG_ID);

        // Draft, scheduled and other-blog posts are excluded; empty months are absent.
        Assert.Equal(new[] { (2026, 3, 3), (2026, 2, 2), (2025, 12, 1), (2025, 1, 1) }, Tuples(months));
    }

    [Fact]
    public async Task MonthAndYearBoundariesAreSeparateBuckets()
    {
        using var api = CreateApi();

        var months = Tuples(await api.Archives.GetMonthsAsync(BLOG_ID));

        Assert.Contains((2026, 3, 3), months);   // 03-01 08:00 .. 03-31 23:59
        Assert.Contains((2026, 2, 2), months);   // 02-01 00:00 counted in February
        Assert.Contains((2025, 12, 1), months);  // 12-31 23:59 stays in 2025
    }

    [Fact]
    public async Task ExcludesDraftsAndFuturePosts()
    {
        using var api = CreateApi();

        var months = await api.Archives.GetMonthsAsync(BLOG_ID);

        Assert.Equal(7, months.Sum(m => m.PostCount));
        Assert.DoesNotContain(months, m => m.Year >= DateTime.Now.Year + 1);
    }

    [Fact]
    public async Task OnlyCountsTheRequestedArchive()
    {
        using var api = CreateApi();

        Assert.Equal(new[] { (2026, 3, 1) }, Tuples(await api.Archives.GetMonthsAsync(OTHER_BLOG_ID)));
    }

    [Fact]
    public async Task ArchiveWithoutPostsReturnsEmptyList()
    {
        using var api = CreateApi();

        var months = await api.Archives.GetMonthsAsync(EMPTY_BLOG_ID);

        Assert.NotNull(months);
        Assert.Empty(months);
    }

    [Fact]
    public async Task UnknownArchiveReturnsNull()
    {
        using var api = CreateApi();

        Assert.Null(await api.Archives.GetMonthsAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task CategoryFilterNarrowsTheSummary()
    {
        using var api = CreateApi();

        Assert.Equal(new[] { (2026, 3, 2), (2026, 2, 1), (2025, 12, 1) },
            Tuples(await api.Archives.GetMonthsAsync(BLOG_ID, categoryId: _news)));
        Assert.Equal(new[] { (2026, 3, 1), (2026, 2, 1), (2025, 1, 1) },
            Tuples(await api.Archives.GetMonthsAsync(BLOG_ID, categoryId: _tips)));
    }

    [Fact]
    public async Task TagFilterNarrowsTheSummary()
    {
        using var api = CreateApi();

        Assert.Equal(new[] { (2026, 3, 2), (2026, 2, 1), (2025, 12, 1), (2025, 1, 1) },
            Tuples(await api.Archives.GetMonthsAsync(BLOG_ID, tagId: _alpha)));
        Assert.Equal(new[] { (2026, 3, 1), (2026, 2, 1) },
            Tuples(await api.Archives.GetMonthsAsync(BLOG_ID, tagId: _beta)));
    }

    [Fact]
    public async Task CategoryAndTagFiltersCombine()
    {
        using var api = CreateApi();

        Assert.Equal(new[] { (2026, 3, 1) },
            Tuples(await api.Archives.GetMonthsAsync(BLOG_ID, _news, _beta)));
    }

    [Fact]
    public async Task UnknownCategoryOrTagReturnsEmptyList()
    {
        using var api = CreateApi();

        Assert.Empty(await api.Archives.GetMonthsAsync(BLOG_ID, categoryId: Guid.NewGuid()));
        Assert.Empty(await api.Archives.GetMonthsAsync(BLOG_ID, tagId: Guid.NewGuid()));
    }

    [Fact]
    public async Task FilterDoesNotLeakAcrossArchives()
    {
        using var api = CreateApi();

        // The category/tag ids belong to BLOG_ID's taxonomy; the empty blog has no posts.
        Assert.Empty(await api.Archives.GetMonthsAsync(EMPTY_BLOG_ID, categoryId: _news));
    }
}
