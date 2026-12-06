/*
 * Copyright (c) .NET Foundation and Contributors
 *
 * This software may be modified and distributed under the terms
 * of the MIT license. See the LICENSE file for details.
 *
 * https://github.com/piranhacms/piranha.core
 *
 */

using Piranha.Models;
using Piranha.Repositories;

namespace Piranha.Services;

internal sealed class ArchiveService : IArchiveService
{
    private readonly IArchiveRepository _repo;
    private readonly IParamService _paramService;
    private readonly IPostService _postService;

    private const int DefaultPageSize = 5;

    /// <summary>
    /// Default constructor.
    /// </summary>
    /// <param name="repo">The main repository</param>
    /// <param name="paramService">The param service</param>
    /// <param name="postService">The post service</param>
    public ArchiveService(IArchiveRepository repo, IParamService paramService, IPostService postService)
    {
        _repo = repo;
        _paramService = paramService;
        _postService = postService;
    }

    /// <summary>
    /// Gets the post archive for the specified archive page
    /// with the given filters applied.
    /// </summary>
    /// <param name="archiveId">The unique archive page id</param>
    /// <param name="currentPage">The optional page number</param>
    /// <param name="categoryId">The optional category id</param>
    /// <param name="tagId">The optional tag id</param>
    /// <param name="year">The optional year</param>
    /// <param name="month">The optional year</param>
    /// <param name="pageSize">The optional page size. If not provided, this will be read from config</param>
    /// <returns>The post archive</returns>
    public Task<PostArchive<DynamicPost>> GetByIdAsync(Guid archiveId, int? currentPage = 1,
        Guid? categoryId = null, Guid? tagId = null, int? year = null, int? month = null, int? pageSize = null)
    {
        return GetByIdAsync<DynamicPost>(archiveId, currentPage,
            categoryId, tagId, year, month, pageSize);
    }

    /// <summary>
    /// Gets the post archive for the specified archive page
    /// with the given filters applied.
    /// </summary>
    /// <param name="archiveId">The unique archive page id</param>
    /// <param name="currentPage">The optional page number</param>
    /// <param name="categoryId">The optional category id</param>
    /// <param name="tagId">The optional tag id</param>
    /// <param name="year">The optional year</param>
    /// <param name="month">The optional year</param>
    /// <param name="pageSize">The optional page size. If not provided, this will be read from config</param>
    /// <typeparam name="T">The post type</typeparam>
    /// <returns>The post archive</returns>
    public async Task<PostArchive<T>> GetByIdAsync<T>(Guid archiveId, int? currentPage = 1,
        Guid? categoryId = null, Guid? tagId = null, int? year = null, int? month = null, int? pageSize = null)
        where T : Models.PostBase
    {
        var model = new PostArchive<T>();

        // Ensure page size
        pageSize = EnsurePageSize(pageSize);

        // Set basic fields
        model.Year = year;
        model.Month = month;

        // Get paging info
        model.TotalPosts = await _repo.GetPostCount(archiveId, categoryId, tagId, year, month).ConfigureAwait(false);
        model.TotalPages = Math.Max(Convert.ToInt32(Math.Ceiling((double)model.TotalPosts / pageSize.Value)), 1);
        model.CurrentPage = Math.Min(Math.Max(1, currentPage.HasValue ? currentPage.Value : 1), model.TotalPages);

        // Set related info
        if (categoryId.HasValue)
        {
            model.Category = await _postService.GetCategoryByIdAsync(categoryId.Value).ConfigureAwait(false);
        }
        if (tagId.HasValue)
        {
            model.Tag = await _postService.GetTagByIdAsync(tagId.Value).ConfigureAwait(false);
        }

        // Get the id of the current posts
        var posts = await _repo.GetPosts(archiveId, pageSize.Value, model.CurrentPage, categoryId, tagId, year, month).ConfigureAwait(false);

        // Get the posts
        foreach (var postId in posts)
        {
            var post = await _postService.GetByIdAsync<T>(postId).ConfigureAwait(false);

            if (post != null)
            {
                model.Posts.Add(post);
            }
        }
        return model;
    }

    /// <summary>
    /// Searches the published posts of the specified archive page.
    /// </summary>
    /// <param name="archiveId">The unique archive page id</param>
    /// <param name="text">The text to search for</param>
    /// <param name="currentPage">The optional page number</param>
    /// <param name="pageSize">The optional page size. If not provided, this will be read from config</param>
    /// <param name="hiddenPermissions">The optional permissions whose posts are left out</param>
    /// <typeparam name="T">The post type</typeparam>
    /// <returns>The post archive holding the matches</returns>
    public async Task<PostArchive<T>> SearchAsync<T>(Guid archiveId, string text, int? currentPage = 1,
        int? pageSize = null, IEnumerable<string> hiddenPermissions = null) where T : Models.PostBase
    {
        var size = EnsurePageSize(pageSize);
        var model = new PostArchive<T>
        {
            SearchText = text,
            TotalPages = 1,
            CurrentPage = 1
        };

        if (size < 1 || PostSearch.GetTerms(text).Length == 0)
        {
            return model;
        }

        var requested = Math.Max(1, currentPage ?? 1);
        var found = await _postService.SearchPublishedAsync<T>(archiveId, text, requested - 1, size, hiddenPermissions).ConfigureAwait(false);

        model.TotalPosts = found.Total;
        model.TotalPages = Math.Max(Convert.ToInt32(Math.Ceiling((double)found.Total / size)), 1);
        model.CurrentPage = Math.Min(requested, model.TotalPages);

        if (model.CurrentPage != requested)
        {
            // The requested page lies past the last one, load the last page instead
            found = await _postService.SearchPublishedAsync<T>(archiveId, text, model.CurrentPage - 1, size, hiddenPermissions).ConfigureAwait(false);
        }

        model.Posts = found.Posts;
        return model;
    }

    /// <summary>
    /// Gets the page size to use, from the given value, the config or the default.
    /// </summary>
    /// <param name="pageSize">The optional page size</param>
    /// <returns>The page size</returns>
    private int EnsurePageSize(int? pageSize)
    {
        if (pageSize.HasValue)
        {
            return pageSize.Value;
        }

        using (var config = new Config(_paramService))
        {
            // No page size provided, get from config and default to 5 when none is configured
            return config.ArchivePageSize != 0 ? config.ArchivePageSize : DefaultPageSize;
        }
    }
}
