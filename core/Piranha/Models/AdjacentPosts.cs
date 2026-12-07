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
/// The posts directly before and after a post in its archive, ordered by
/// published date and then id.
/// </summary>
/// <typeparam name="T">The type of the neighbouring posts</typeparam>
[Serializable]
public sealed class AdjacentPosts<T>
{
    /// <summary>
    /// Gets/sets the previous (older) post, or the default value if there is none.
    /// </summary>
    public T Previous { get; set; }

    /// <summary>
    /// Gets/sets the next (newer) post, or the default value if there is none.
    /// </summary>
    public T Next { get; set; }
}
