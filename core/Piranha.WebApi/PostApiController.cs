/*
 * Copyright (c) .NET Foundation and Contributors
 *
 * This software may be modified and distributed under the terms
 * of the MIT license. See the LICENSE file for details.
 *
 * https://github.com/piranhacms/piranha.core
 *
 */

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Piranha.Models;

namespace Piranha.WebApi;

[ApiController]
[Route("api/post")]
public class PostApiController : Controller
{
    private const int DefaultPageSize = 10;
    private const int MinimumPageSize = 1;
    private const int DefaultRelatedTake = 3;

    private readonly IApi _api;
    private readonly IAuthorizationService _auth;

    /// <summary>
    /// Default constructor.
    /// </summary>
    /// <param name="api">The current api</param>
    /// <param name="auth">The authorization service</param>
    public PostApiController(IApi api, IAuthorizationService auth)
    {
        _api = api;
        _auth = auth;
    }

    /// <summary>
    /// Gets the full post model for the post with
    /// the specified id.
    /// </summary>
    /// <param name="id">The post id</param>
    /// <returns>The post model</returns>
    [HttpGet]
    [Route("{id:Guid}")]
    public virtual async Task<IActionResult> GetById(Guid id)
    {
        if (!Module.AllowAnonymousAccess)
        {
            if (!(await _auth.AuthorizeAsync(User, Permissions.Posts)).Succeeded)
            {
                return Unauthorized();
            }
        }
        return Json(await _api.Posts.GetByIdAsync<PostBase>(id));
    }

    /// <summary>
    /// Gets the full post model for the post with
    /// the specified archive and slug.
    /// </summary>
    /// <param name="archiveId">The archive id</param>
    /// <param name="slug">The slug</param>
    /// <returns>The post model</returns>
    [HttpGet]
    [Route("{archiveId}/{slug}")]
    public virtual async Task<IActionResult> GetBySlugAndArchive(Guid archiveId, string slug)
    {
        if (!Module.AllowAnonymousAccess)
        {
            if (!(await _auth.AuthorizeAsync(User, Permissions.Posts)).Succeeded)
            {
                return Unauthorized();
            }
        }
        return Json(await _api.Posts.GetBySlugAsync<PostBase>(archiveId, slug));
    }

    /// <summary>
    /// Gets the post info model for the post with
    /// the specified id.
    /// </summary>
    /// <param name="id">The post id</param>
    /// <returns>The post model</returns>
    [HttpGet]
    [Route("info/{id:Guid}")]
    public virtual async Task<IActionResult> GetInfoById(Guid id)
    {
        if (!Module.AllowAnonymousAccess)
        {
            if (!(await _auth.AuthorizeAsync(User, Permissions.Posts)).Succeeded)
            {
                return Unauthorized();
            }
        }
        return Json(await _api.Posts.GetByIdAsync<PostInfo>(id));
    }

    /// <summary>
    /// Gets the post info model for the post with
    /// the specified archive and slug.
    /// </summary>
    /// <param name="archiveId">The archive id</param>
    /// <param name="slug">The slug</param>
    /// <returns>The post model</returns>
    [HttpGet]
    [Route("info/{archiveId}/{slug}")]
    public virtual async Task<IActionResult> GetInfoBySlugAndSite(Guid archiveId, string slug)
    {
        if (!Module.AllowAnonymousAccess)
        {
            if (!(await _auth.AuthorizeAsync(User, Permissions.Posts)).Succeeded)
            {
                return Unauthorized();
            }
        }
        return Json(await _api.Posts.GetBySlugAsync<PostInfo>(archiveId, slug));
    }

    /// <summary>
    /// Gets one page of the published posts of the archive with the
    /// specified id as post info models, newest first.
    /// </summary>
    /// <param name="archiveId">The archive id</param>
    /// <param name="index">The zero-based page, 0 if omitted</param>
    /// <param name="pageSize">The page size, 10 if omitted</param>
    /// <returns>The post info models on the page</returns>
    [HttpGet]
    [Route("list/{archiveId:Guid}")]
    public virtual async Task<IActionResult> GetList(Guid archiveId, int index = 0, int pageSize = DefaultPageSize)
    {
        if (!Module.AllowAnonymousAccess)
        {
            if (!(await _auth.AuthorizeAsync(User, Permissions.Posts)).Succeeded)
            {
                return Unauthorized();
            }
        }

        if (index < 0 || pageSize < MinimumPageSize)
        {
            return BadRequest();
        }

        var archive = await _api.Pages.GetByIdAsync<PageInfo>(archiveId);
        if (archive == null || App.PageTypes.GetById(archive.TypeId)?.IsArchive != true)
        {
            return NotFound();
        }

        return Json(await _api.Posts.GetPublishedAsync<PostInfo>(archiveId, index, pageSize));
    }

    /// <summary>
    /// Searches the published posts of the archive with the specified
    /// id for the given text and returns one page of matches as post
    /// info models together with the total number of matches.
    /// </summary>
    /// <param name="archiveId">The archive id</param>
    /// <param name="q">The search text</param>
    /// <param name="index">The zero-based page, 0 if omitted</param>
    /// <param name="pageSize">The page size, 10 if omitted</param>
    /// <returns>The total match count and the post info models on the page</returns>
    [HttpGet]
    [Route("search/{archiveId:Guid}")]
    public virtual async Task<IActionResult> Search(Guid archiveId, string q = null, int index = 0, int pageSize = DefaultPageSize)
    {
        if (!Module.AllowAnonymousAccess)
        {
            if (!(await _auth.AuthorizeAsync(User, Permissions.Posts)).Succeeded)
            {
                return Unauthorized();
            }
        }

        if (index < 0 || pageSize < MinimumPageSize)
        {
            return BadRequest();
        }

        if (PostSearch.GetTerms(q).Length == 0)
        {
            return BadRequest();
        }

        var archive = await _api.Pages.GetByIdAsync<PageInfo>(archiveId);
        if (archive == null || App.PageTypes.GetById(archive.TypeId)?.IsArchive != true)
        {
            return NotFound();
        }

        var hidden = await GetHiddenPermissionsAsync();

        return Json(await _api.Posts.SearchPublishedAsync<PostInfo>(archiveId, q, index, pageSize, hidden));
    }

    /// <summary>
    /// Gets the names of the registered public permissions the current
    /// user is not authorized for.
    /// </summary>
    /// <returns>The hidden permission names</returns>
    private async Task<IList<string>> GetHiddenPermissionsAsync()
    {
        var hidden = new List<string>();

        foreach (var permission in App.Permissions.GetPublicPermissions())
        {
            if (!(await _auth.AuthorizeAsync(User, permission.Name)).Succeeded)
            {
                hidden.Add(permission.Name);
            }
        }

        return hidden;
    }

    /// <summary>
    /// Gets the posts related to the post with the specified id as
    /// post info models.
    /// </summary>
    /// <param name="id">The post id</param>
    /// <param name="take">The maximum number of posts to return, 3 if omitted. Values below 1 are raised to 1.</param>
    /// <returns>The related post info models</returns>
    [HttpGet]
    [Route("related/{id:Guid}")]
    public virtual async Task<IActionResult> GetRelated(Guid id, int take = DefaultRelatedTake)
    {
        if (!Module.AllowAnonymousAccess)
        {
            if (!(await _auth.AuthorizeAsync(User, Permissions.Posts)).Succeeded)
            {
                return Unauthorized();
            }
        }

        if (take < 1)
        {
            take = 1;
        }

        if (await _api.Posts.GetByIdAsync<PostInfo>(id) == null)
        {
            return NotFound();
        }

        return Json(await _api.Posts.GetRelatedAsync<PostInfo>(id, take));
    }

    /// <summary>
    /// Gets the published posts directly before (older) and after (newer) the
    /// post with the specified id in its archive, as post info models. Posts the
    /// caller may not see are skipped. An unknown, draft, future-dated or hidden
    /// post answers 404.
    /// </summary>
    /// <param name="id">The post id</param>
    /// <returns>The previous and next post info models, null where missing</returns>
    [HttpGet]
    [Route("adjacent/{id:Guid}")]
    public virtual async Task<IActionResult> GetAdjacent(Guid id)
    {
        if (!Module.AllowAnonymousAccess)
        {
            if (!(await _auth.AuthorizeAsync(User, Permissions.Posts)).Succeeded)
            {
                return Unauthorized();
            }
        }

        var post = await _api.Posts.GetByIdAsync<PostInfo>(id);
        if (post == null || !post.IsPublished)
        {
            return NotFound();
        }

        var hidden = await GetHiddenPermissionsAsync();
        if (post.Permissions.Any(p => hidden.Contains(p)))
        {
            return NotFound();
        }

        return Json(await _api.Posts.GetAdjacentAsync<PostInfo>(id, hidden));
    }

    /// <summary>
    /// Gets one page of the approved comments of the published post with
    /// the specified id, newest first.
    /// </summary>
    /// <param name="postId">The post id</param>
    /// <param name="index">The zero-based page, 0 if omitted</param>
    /// <param name="pageSize">The optional page size, 1 to 100</param>
    /// <returns>The total comment count and the comments on the page</returns>
    [HttpGet]
    [Route("comments/{postId:Guid}")]
    public virtual async Task<IActionResult> GetComments(Guid postId, int index = 0, int? pageSize = null)
    {
        if (!Module.AllowAnonymousAccess)
        {
            if (!(await _auth.AuthorizeAsync(User, Permissions.Posts)).Succeeded)
            {
                return Unauthorized();
            }
        }

        if (index < 0 || (pageSize.HasValue && (pageSize < 1 || pageSize > 100)))
        {
            return BadRequest();
        }

        var post = await _api.Posts.GetByIdAsync<PostInfo>(postId);
        if (post == null || !post.IsPublished)
        {
            return NotFound();
        }

        if (post.Permissions.Count > 0)
        {
            var hidden = await GetHiddenPermissionsAsync();
            if (post.Permissions.Any(p => hidden.Contains(p)))
            {
                return NotFound();
            }
        }

        if (!post.EnableComments)
        {
            return Json(new PostCommentList());
        }

        var page = await _api.Posts.GetApprovedCommentsPageAsync(postId, index, pageSize);

        return Json(new PostCommentList
        {
            Total = page.Total,
            Comments = page.Comments.Select(c => new PostCommentInfo
            {
                Id = c.Id,
                Author = c.Author,
                Url = c.Url,
                Body = c.Body,
                Created = c.Created
            }).ToList()
        });
    }

    /// <summary>
    /// Submits a comment to the published post with the specified id.
    /// Returns 201 with the comment when it is approved, 202 without a
    /// body when it is held for moderation.
    /// </summary>
    /// <param name="postId">The post id</param>
    /// <param name="request">The comment to submit</param>
    /// <returns>The created comment or an empty accepted result</returns>
    [HttpPost]
    [Route("comments/{postId:Guid}")]
    public virtual async Task<IActionResult> PostComment(Guid postId, [FromBody] PostCommentRequest request)
    {
        if (!Module.AllowAnonymousAccess)
        {
            if (!(await _auth.AuthorizeAsync(User, Permissions.Posts)).Succeeded)
            {
                return Unauthorized();
            }
        }

        if (request == null)
        {
            return BadRequest();
        }

        var post = await _api.Posts.GetByIdAsync<PostInfo>(postId);
        if (post == null || !post.IsPublished)
        {
            return NotFound();
        }

        if (post.Permissions.Count > 0)
        {
            var hidden = await GetHiddenPermissionsAsync();
            if (post.Permissions.Any(p => hidden.Contains(p)))
            {
                return NotFound();
            }
        }

        if (!PostCommentRule.AcceptsComments(post))
        {
            return StatusCode(StatusCodes.Status403Forbidden);
        }

        var comment = new PostComment
        {
            Author = request.Author,
            Email = request.Email,
            Url = request.Url,
            Body = request.Body,
            IpAddress = Request.HttpContext.Connection.RemoteIpAddress?.ToString(),
            UserAgent = Request.Headers["User-Agent"].ToString()
        };

        try
        {
            await _api.Posts.SaveCommentAndVerifyAsync(postId, comment);
        }
        catch (ValidationException)
        {
            return BadRequest();
        }
        catch (CommentsNotAcceptedException)
        {
            return StatusCode(StatusCodes.Status403Forbidden);
        }

        if (!comment.IsApproved)
        {
            return StatusCode(StatusCodes.Status202Accepted);
        }

        return StatusCode(StatusCodes.Status201Created, new PostCommentInfo
        {
            Id = comment.Id,
            Author = comment.Author,
            Url = comment.Url,
            Body = comment.Body,
            Created = comment.Created
        });
    }
}
