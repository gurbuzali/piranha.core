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

namespace Piranha.Services;

public interface IArchiveService
{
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
    Task<PostArchive<DynamicPost>> GetByIdAsync(Guid archiveId, int? currentPage = 1,
        Guid? categoryId = null, Guid? tagId = null, int? year = null, int? month = null, int? pageSize = null);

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
    Task<PostArchive<T>> GetByIdAsync<T>(Guid archiveId, int? currentPage = 1,
        Guid? categoryId = null, Guid? tagId = null, int? year = null, int? month = null, int? pageSize = null)
        where T : Models.PostBase;

    /// <summary>
    /// Searches the published posts of the specified archive page and gets the requested
    /// page of the matches, newest first. A text shorter than <see cref="PostSearch.MinimumTextLength"/>
    /// after trimming matches nothing. A page outside the range is clamped to the nearest page.
    /// </summary>
    /// <param name="archiveId">The unique archive page id</param>
    /// <param name="text">The text to search for</param>
    /// <param name="currentPage">The optional page number</param>
    /// <param name="pageSize">The optional page size. If not provided, this will be read from config</param>
    /// <param name="hiddenPermissions">The optional permissions whose posts are left out</param>
    /// <typeparam name="T">The post type</typeparam>
    /// <returns>The post archive holding the matches</returns>
    Task<PostArchive<T>> SearchAsync<T>(Guid archiveId, string text, int? currentPage = 1, int? pageSize = null,
        IEnumerable<string> hiddenPermissions = null) where T : Models.PostBase;
}
