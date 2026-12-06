/*
 * Copyright (c) .NET Foundation and Contributors
 *
 * This software may be modified and distributed under the terms
 * of the MIT license. See the LICENSE file for details.
 *
 * https://github.com/piranhacms/piranha.core
 *
 */

namespace Piranha.Models;

/// <summary>
/// One page of a post search together with the total number of matches.
/// </summary>
/// <typeparam name="T">The type of the posts on the page</typeparam>
[Serializable]
public class PostSearchResult<T>
{
    /// <summary>
    /// Gets/sets the total number of matching posts, across all pages.
    /// </summary>
    public int Total { get; set; }

    /// <summary>
    /// Gets/sets the posts on the requested page.
    /// </summary>
    public IList<T> Posts { get; set; } = new List<T>();
}
