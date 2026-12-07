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
/// Thrown when a comment is added to a post that does not accept comments.
/// </summary>
public sealed class CommentsNotAcceptedException : InvalidOperationException
{
    /// <summary>
    /// Gets the id of the post that does not accept comments.
    /// </summary>
    public Guid PostId { get; }

    /// <summary>
    /// Creates a new exception for the given post.
    /// </summary>
    /// <param name="postId">The unique post id</param>
    public CommentsNotAcceptedException(Guid postId)
        : base($"Post {postId} does not accept comments.")
    {
        PostId = postId;
    }
}
