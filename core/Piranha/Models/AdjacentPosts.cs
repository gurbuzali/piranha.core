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
/// Published neighbours of a post in its archive.
/// </summary>
public class AdjacentPosts
{
    /// <summary>
    /// The closest older post, if any.
    /// </summary>
    public PostInfo Previous { get; set; }

    /// <summary>
    /// The closest newer post, if any.
    /// </summary>
    public PostInfo Next { get; set; }
}
