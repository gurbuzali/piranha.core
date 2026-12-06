/*
 * Copyright (c) .NET Foundation and Contributors
 *
 * This software may be modified and distributed under the terms
 * of the MIT license. See the LICENSE file for details.
 *
 * https://github.com/piranhacms/piranha.core
 *
 */

using System.Reflection;
using Piranha.Models;
using Piranha.Repositories;
using Piranha.Services;
using Xunit;

namespace Piranha.Tests.Services;

public class ArchiveSearchTests
{
    private const int DefaultPageSize = 5;
    private static readonly Guid ArchiveId = Guid.NewGuid();

    /// <summary>
    /// Stands in for the post service: serves a fixed number of matching posts
    /// and records every search call.
    /// </summary>
    public class FakePostService : DispatchProxy
    {
        public int MatchCount { get; set; }
        public List<(string Text, int Index, int PageSize, IEnumerable<string> Hidden)> Calls { get; } = new();

        protected override object Invoke(MethodInfo targetMethod, object[] args)
        {
            if (targetMethod.Name != nameof(IPostService.SearchPublishedAsync))
            {
                throw new NotSupportedException(targetMethod.Name);
            }

            var text = (string)args[1];
            var index = (int)args[2];
            var pageSize = (int)args[3];
            Calls.Add((text, index, pageSize, (IEnumerable<string>)args[4]));

            var type = targetMethod.GetGenericArguments()[0];
            var resultType = typeof(PostSearchResult<>).MakeGenericType(type);
            var result = Activator.CreateInstance(resultType);
            var matches = PostSearch.GetTerms(text).Length == 0 ? 0 : MatchCount;
            resultType.GetProperty(nameof(PostSearchResult<PostInfo>.Total)).SetValue(result, matches);

            var posts = resultType.GetProperty(nameof(PostSearchResult<PostInfo>.Posts)).GetValue(result);
            var add = posts.GetType().GetMethod("Add");
            var take = Math.Max(0, Math.Min(pageSize, matches - index * pageSize));
            for (var i = 0; i < take; i++)
            {
                add.Invoke(posts, new[] { Activator.CreateInstance(type) });
            }
            return typeof(Task).GetMethod(nameof(Task.FromResult)).MakeGenericMethod(resultType).Invoke(null, new[] { result });
        }
    }

    /// <summary>
    /// Stands in for the param service: only serves the configured archive page size.
    /// </summary>
    public class FakeParamService : DispatchProxy
    {
        public string ArchivePageSize { get; set; }

        protected override object Invoke(MethodInfo targetMethod, object[] args)
        {
            if (targetMethod.Name != nameof(IParamService.GetByKeyAsync))
            {
                throw new NotSupportedException(targetMethod.Name);
            }
            var param = (string)args[0] == "ArchivePageSize" && ArchivePageSize != null
                ? new Param { Key = "ArchivePageSize", Value = ArchivePageSize }
                : null;
            return Task.FromResult(param);
        }
    }

    private readonly FakePostService _posts;
    private readonly FakeParamService _params;
    private readonly IArchiveService _service;

    public ArchiveSearchTests()
    {
        _posts = DispatchProxy.Create<IPostService, FakePostService>() as FakePostService;
        _params = DispatchProxy.Create<IParamService, FakeParamService>() as FakeParamService;
        _service = new ArchiveService(null, (IParamService)_params, (IPostService)_posts);
    }

    [Fact]
    public async Task SearchAsyncUsesFiveAsPageSizeWhenNothingIsConfigured()
    {
        _posts.MatchCount = 12;

        var archive = await _service.SearchAsync<PostInfo>(ArchiveId, "story");

        Assert.Equal(DefaultPageSize, _posts.Calls.Single().PageSize);
        Assert.Equal(DefaultPageSize, archive.Posts.Count);
        Assert.Equal(3, archive.TotalPages);
    }

    [Fact]
    public async Task SearchAsyncUsesTheConfiguredArchivePageSize()
    {
        _params.ArchivePageSize = "8";
        _posts.MatchCount = 12;

        var archive = await _service.SearchAsync<PostInfo>(ArchiveId, "story");

        Assert.Equal(8, _posts.Calls.Single().PageSize);
        Assert.Equal(2, archive.TotalPages);
    }

    [Fact]
    public async Task SearchAsyncExplicitPageSizeOverridesTheConfiguredOne()
    {
        _params.ArchivePageSize = "8";
        _posts.MatchCount = 12;

        var archive = await _service.SearchAsync<PostInfo>(ArchiveId, "story", 1, 3);

        Assert.Equal(3, _posts.Calls.Single().PageSize);
        Assert.Equal(3, archive.Posts.Count);
        Assert.Equal(4, archive.TotalPages);
    }

    [Fact]
    public async Task SearchAsyncReportsTotalsAndCurrentPage()
    {
        _posts.MatchCount = 12;

        var archive = await _service.SearchAsync<PostInfo>(ArchiveId, "story", 2, 5);

        Assert.Equal(12, archive.TotalPosts);
        Assert.Equal(3, archive.TotalPages);
        Assert.Equal(2, archive.CurrentPage);
        Assert.Equal(5, archive.Posts.Count);
        Assert.Equal(1, _posts.Calls.Single().Index);
    }

    [Fact]
    public async Task SearchAsyncPastTheLastPageIsClampedToTheLastPageWithOneExtraCall()
    {
        _posts.MatchCount = 12;

        var archive = await _service.SearchAsync<PostInfo>(ArchiveId, "story", 9, 5);

        Assert.Equal(3, archive.CurrentPage);
        Assert.Equal(2, archive.Posts.Count);
        Assert.Equal(new[] { 8, 2 }, _posts.Calls.Select(c => c.Index));
    }

    [Fact]
    public async Task SearchAsyncTreatsAMissingOrLowPageAsTheFirstPage()
    {
        _posts.MatchCount = 12;

        var none = await _service.SearchAsync<PostInfo>(ArchiveId, "story", null, 5);
        var zero = await _service.SearchAsync<PostInfo>(ArchiveId, "story", 0, 5);

        Assert.Equal(1, none.CurrentPage);
        Assert.Equal(1, zero.CurrentPage);
        Assert.All(_posts.Calls, c => Assert.Equal(0, c.Index));
    }

    [Fact]
    public async Task SearchAsyncEchoesTheSearchText()
    {
        _posts.MatchCount = 1;

        var archive = await _service.SearchAsync<PostInfo>(ArchiveId, "  story ");

        Assert.Equal("  story ", archive.SearchText);
    }

    [Fact]
    public async Task SearchAsyncWithTooShortTextHasNoPostsAndOnePage()
    {
        _posts.MatchCount = 12;

        var archive = await _service.SearchAsync<PostInfo>(ArchiveId, "a", 3);

        Assert.Equal("a", archive.SearchText);
        Assert.Equal(0, archive.TotalPosts);
        Assert.Equal(1, archive.TotalPages);
        Assert.Equal(1, archive.CurrentPage);
        Assert.Empty(archive.Posts);
    }

    [Fact]
    public async Task SearchAsyncPassesTheHiddenPermissionsOn()
    {
        var hidden = new[] { "secret" };

        await _service.SearchAsync<PostInfo>(ArchiveId, "story", 1, 5, hidden);

        Assert.Same(hidden, _posts.Calls.Single().Hidden);
    }
}
