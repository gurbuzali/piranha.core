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
/// One page of the posts matching a search, with the number of all matches.
/// </summary>
/// <typeparam name="T">The type of the posts on the page</typeparam>
public class PostSearchResult<T>
{
    /// <summary>
    /// Gets/sets the number of all matching posts, not only those on the page.
    /// </summary>
    public int Total { get; set; }

    /// <summary>
    /// Gets/sets the matching posts of the requested page.
    /// </summary>
    public IList<T> Posts { get; set; } = new List<T>();
}
