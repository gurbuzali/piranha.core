/*
 * Copyright (c) .NET Foundation and Contributors
 *
 * This software may be modified and distributed under the terms
 * of the MIT license. See the LICENSE file for details.
 *
 * https://github.com/piranhacms/piranha.core
 *
 */

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Piranha.AspNetCore.Services;
using Piranha.Models;

namespace Piranha.AspNetCore.Models;

/// <summary>
/// Razor Page model for a single post with comment helpers.
/// </summary>
/// <typeparam name="T">The post type</typeparam>
public class SinglePostWithComments<T> : SinglePost<T> where T : PostBase
{
    /// <summary>
    /// Gets/sets the available comments.
    /// </summary>
    public IEnumerable<Comment> Comments { get; set; } = new List<Comment>();

    /// <summary>
    /// Author name when a new comment is submitted from
    /// the web application.
    /// </summary>
    [BindProperty]
    public string CommentAuthor { get; set; }

    /// <summary>
    /// Author email when a new comment is submitted from
    /// the web application.
    /// </summary>
    [BindProperty]
    public string CommentEmail { get; set; }

    /// <summary>
    /// Author url when a new comment is submitted from
    /// the web application.
    /// </summary>
    [BindProperty]
    public string CommentUrl { get; set; }

    /// <summary>
    /// Main body when a new comment is submitted from
    /// the web application.
    /// </summary>
    [BindProperty]
    public string CommentBody { get; set; }

    /// <summary>
    /// Gets if the comment submitted just before this page was shown is
    /// held for approval. It is true only once, so the page can show a
    /// notice after the redirect.
    /// </summary>
    public bool IsCommentHeld { get; set; }

    private const string CommentHeldKey = "CommentHeld";

    /// <summary>
    /// Default constructor.
    /// </summary>
    /// <param name="api">The current api</param>
    /// <param name="loader">The model loader</param>
    public SinglePostWithComments(IApi api, IModelLoader loader) : base(api, loader) { }

    /// <summary>
    /// Gets the model data.
    /// </summary>
    /// <param name="id">The requested model id</param>
    /// <param name="draft">If the draft should be fetched</param>
    public override async Task<IActionResult> OnGet(Guid id, bool draft = false)
    {
        var result = await base.OnGet(id, draft);

        if (Data != null)
        {
            Comments = await _api.Posts.GetAllCommentsAsync(Data.Id);
        }

        // Show the held notice once: the flag is removed as it is read
        IsCommentHeld = false;
        var tempData = TempData;
        if (tempData != null && tempData.ContainsKey(CommentHeldKey))
        {
            IsCommentHeld = tempData[CommentHeldKey] is true;
            tempData.Remove(CommentHeldKey);
        }
        return result;
    }

    /// <summary>
    /// Saves the comment posted from the comment form. A post that does not
    /// accept comments (it is not published, or its comments are disabled or
    /// closed) answers 403 and nothing is saved.
    /// </summary>
    /// <param name="id">The requested model id</param>
    /// <param name="draft">If the draft should be fetched</param>
    public virtual async Task<IActionResult> OnPostSaveComment(Guid id, bool draft = false)
    {
        // The form is only shown for a post that accepts comments, so this is a forged or stale request
        var post = await _api.Posts.GetByIdAsync<PostInfo>(id);
        if (post != null && !PostCommentRule.AcceptsComments(post))
        {
            return StatusCode(StatusCodes.Status403Forbidden);
        }

        // Create the comment
        var comment = new PostComment
        {
            IpAddress = Request.HttpContext.Connection.RemoteIpAddress?.ToString(),
            UserAgent = Request.Headers.ContainsKey("User-Agent") ? Request.Headers["User-Agent"].ToString() : "",
            Author = CommentAuthor,
            Email = CommentEmail,
            Url = CommentUrl,
            Body = CommentBody
        };

        try
        {
            await _api.Posts.SaveCommentAndVerifyAsync(id, comment);
        }
        catch (CommentsNotAcceptedException)
        {
            return StatusCode(StatusCodes.Status403Forbidden);
        }

        // Tell the page after the redirect that the comment waits for approval
        if (!comment.IsApproved)
        {
            var tempData = TempData;
            if (tempData != null)
            {
                tempData[CommentHeldKey] = true;
            }
        }

        Data = await _loader.GetPostAsync<T>(id, HttpContext.User, draft);

        return Redirect(Data.Permalink + "#comments");
    }
}
