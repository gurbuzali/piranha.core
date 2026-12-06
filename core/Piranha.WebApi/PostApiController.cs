/*
 * Copyright (c) .NET Foundation and Contributors
 *
 * This software may be modified and distributed under the terms
 * of the MIT license. See the LICENSE file for details.
 *
 * https://github.com/piranhacms/piranha.core
 *
 */

using Microsoft.AspNetCore.Authorization;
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
    /// Searches the published posts of the archive with the specified id and gets one
    /// page of the matches as post info models, newest first, with the number of all
    /// matches. A post matches when every word of the text is contained, ignoring case,
    /// in its title, excerpt, category or tags. Posts the caller may not see are left out.
    /// </summary>
    /// <param name="archiveId">The archive id</param>
    /// <param name="q">The text to search for, at least 2 characters after trimming</param>
    /// <param name="index">The zero-based page, 0 if omitted</param>
    /// <param name="pageSize">The page size, 10 if omitted</param>
    /// <returns>The total number of matches and the post info models on the page</returns>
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
        var result = await _api.Posts.SearchPublishedAsync<PostInfo>(archiveId, q, index, pageSize, hidden);

        return Json(new { total = result.Total, posts = result.Posts });
    }

    /// <summary>
    /// Gets the public permissions the current caller does not hold, the same
    /// way the model loader checks a post's permissions.
    /// </summary>
    /// <returns>The names of the permissions that hide a post from the caller</returns>
    private async Task<IList<string>> GetHiddenPermissionsAsync()
    {
        var hidden = new List<string>();

        foreach (var permission in App.Permissions.GetPublicPermissions().Select(p => p.Name))
        {
            if (!(await _auth.AuthorizeAsync(User, permission)).Succeeded)
            {
                hidden.Add(permission);
            }
        }
        return hidden;
    }
}
