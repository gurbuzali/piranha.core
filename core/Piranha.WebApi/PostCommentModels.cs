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
/// A comment as the post Web API shows it. Only these members are ever
/// serialized, so the commenter's email address, user id, IP address
/// and user agent can not leak.
/// </summary>
public class PostCommentInfo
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
    /// Gets/sets the author's website.
    /// </summary>
    public string Url { get; set; }

    /// <summary>
    /// Gets/sets the comment text.
    /// </summary>
    public string Body { get; set; }

    /// <summary>
    /// Gets/sets when the comment was created.
    /// </summary>
    public DateTime Created { get; set; }
}

/// <summary>
/// One page of the approved comments of a post and the total number of
/// approved comments.
/// </summary>
public class PostCommentList
{
    /// <summary>
    /// Gets/sets the total number of approved comments, across all pages.
    /// </summary>
    public int Total { get; set; }

    /// <summary>
    /// Gets/sets the comments on the page, newest first.
    /// </summary>
    public IList<PostCommentInfo> Comments { get; set; } = new List<PostCommentInfo>();
}

/// <summary>
/// The fields a visitor may send when submitting a comment. Nothing else
/// of the request body is bound, so the id, created date, approval,
/// user id and post of the saved comment are always decided by the server.
/// </summary>
public class PostCommentRequest
{
    /// <summary>
    /// Gets/sets the author name.
    /// </summary>
    public string Author { get; set; }

    /// <summary>
    /// Gets/sets the author's email address.
    /// </summary>
    public string Email { get; set; }

    /// <summary>
    /// Gets/sets the author's website.
    /// </summary>
    public string Url { get; set; }

    /// <summary>
    /// Gets/sets the comment text.
    /// </summary>
    public string Body { get; set; }
}
