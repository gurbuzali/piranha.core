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
/// The rule that decides whether a post accepts new comments.
/// </summary>
public static class PostCommentRule
{
    /// <summary>
    /// Checks if the post is published, has comments enabled and
    /// has not passed its close-comments-after-days limit.
    /// </summary>
    /// <param name="post">The post, can be null</param>
    /// <returns>If the post accepts comments</returns>
    public static bool AcceptsComments(PostBase post)
    {
        return post != null && post.IsPublished && post.IsCommentsOpen;
    }
}
