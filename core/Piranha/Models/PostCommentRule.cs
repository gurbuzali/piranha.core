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
/// The one rule that decides whether a visitor may comment on a post.
/// </summary>
public static class PostCommentRule
{
    /// <summary>
    /// Checks if a visitor may comment on the given post: the post is
    /// published and its comments are open (enabled and not closed by
    /// the number of days after publishing).
    /// </summary>
    /// <param name="post">The post, or null if it does not exist</param>
    /// <returns>If a comment submitted now is accepted</returns>
    public static bool AcceptsComments(PostBase post)
    {
        return post != null && post.IsPublished && post.IsCommentsOpen;
    }
}
