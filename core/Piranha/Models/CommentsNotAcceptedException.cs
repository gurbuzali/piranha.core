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
/// Thrown when a visitor's comment is refused because the post does not
/// accept comments (it is not published, or its comments are disabled
/// or closed).
/// </summary>
public sealed class CommentsNotAcceptedException : InvalidOperationException
{
    /// <summary>
    /// Gets the id of the post that does not accept comments.
    /// </summary>
    public Guid PostId { get; }

    /// <summary>
    /// Creates a new exception.
    /// </summary>
    /// <param name="postId">The id of the post that does not accept comments</param>
    public CommentsNotAcceptedException(Guid postId)
        : base($"The post with id '{postId}' does not accept comments")
    {
        PostId = postId;
    }
}
