/*
 * Copyright (c) .NET Foundation and Contributors
 *
 * This software may be modified and distributed under the terms
 * of the MIT license. See the LICENSE file for details.
 *
 * https://github.com/piranhacms/piranha.core
 *
 */

namespace Piranha.WebApi;

/// <summary>
/// The public representation of an approved post comment.
/// </summary>
public sealed class PostCommentInfo
{
    /// <summary>
    /// Gets/sets the comment id.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets/sets the author name.
    /// </summary>
    public string Author { get; set; }

    /// <summary>
    /// Gets/sets the optional author url.
    /// </summary>
    public string Url { get; set; }

    /// <summary>
    /// Gets/sets the comment body.
    /// </summary>
    public string Body { get; set; }

    /// <summary>
    /// Gets/sets when the comment was created.
    /// </summary>
    public DateTime Created { get; set; }
}

/// <summary>
/// One page of approved comments together with the total count.
/// </summary>
public sealed class PostCommentList
{
    /// <summary>
    /// Gets/sets the total number of approved comments of the post.
    /// </summary>
    public int Total { get; set; }

    /// <summary>
    /// Gets/sets the comments on the requested page.
    /// </summary>
    public IList<PostCommentInfo> Comments { get; set; } = new List<PostCommentInfo>();
}

/// <summary>
/// The request body for submitting a post comment.
/// </summary>
public sealed class PostCommentRequest
{
    /// <summary>
    /// Gets/sets the author name.
    /// </summary>
    public string Author { get; set; }

    /// <summary>
    /// Gets/sets the author email.
    /// </summary>
    public string Email { get; set; }

    /// <summary>
    /// Gets/sets the optional author url.
    /// </summary>
    public string Url { get; set; }

    /// <summary>
    /// Gets/sets the comment body.
    /// </summary>
    public string Body { get; set; }
}
