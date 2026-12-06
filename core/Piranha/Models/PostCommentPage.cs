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
/// One page of the approved comments of a post together with the total
/// number of approved comments.
/// </summary>
[Serializable]
public class PostCommentPage
{
    /// <summary>
    /// Gets/sets the total number of approved comments, across all pages.
    /// </summary>
    public int Total { get; set; }

    /// <summary>
    /// Gets/sets the comments on the requested page, newest first.
    /// </summary>
    public IList<Comment> Comments { get; set; } = new List<Comment>();
}
