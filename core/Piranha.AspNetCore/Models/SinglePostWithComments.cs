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
    private const string CommentHeldKey = "CommentHeld";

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
    /// Gets/sets if the comment that was just submitted is held for
    /// approval. Read once from <c>TempData["CommentHeld"]</c> in
    /// <see cref="OnGet"/>.
    /// </summary>
    public bool IsCommentHeld { get; set; }

    /// <summary>
    /// Gets the TempData of the request, or null when none is available
    /// (for example a page model built without a request context).
    /// </summary>
    private Microsoft.AspNetCore.Mvc.ViewFeatures.ITempDataDictionary SafeTempData
    {
        get
        {
            try
            {
                return TempData;
            }
            catch (Exception ex) when (ex is NullReferenceException || ex is InvalidOperationException)
            {
                return null;
            }
        }
    }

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

        if (SafeTempData is { } tempData && tempData.ContainsKey(CommentHeldKey))
        {
            IsCommentHeld = true;
            tempData.Remove(CommentHeldKey);
        }

        if (Data != null)
        {
            Comments = await _api.Posts.GetAllCommentsAsync(Data.Id);
        }
        return result;
    }

    /// <summary>
    /// Saves a comment submitted from the web application. A post that does
    /// not accept comments (unpublished, disabled or closed) is refused with 403
    /// and nothing is saved. A comment that is held for approval sets
    /// <c>TempData["CommentHeld"]</c> for the next <see cref="OnGet"/>.
    /// </summary>
    /// <param name="id">The requested model id</param>
    /// <param name="draft">If the draft should be fetched</param>
    public virtual async Task<IActionResult> OnPostSaveComment(Guid id, bool draft = false)
    {
        var post = await _api.Posts.GetByIdAsync<PostInfo>(id);

        if (!PostCommentRule.AcceptsComments(post))
        {
            return StatusCode(403);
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
            return StatusCode(403);
        }

        if (!comment.IsApproved && SafeTempData is { } tempData)
        {
            tempData[CommentHeldKey] = true;
        }

        Data = await _loader.GetPostAsync<T>(id, HttpContext.User, draft);

        return Redirect(Data.Permalink + "#comments");
    }
}
