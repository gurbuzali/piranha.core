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
[Route("api/page")]
public class PageApiController : Controller
{
    private readonly IApi _api;
    private readonly IAuthorizationService _auth;

    /// <summary>
    /// Default constructor.
    /// </summary>
    /// <param name="api">The current api</param>
    /// <param name="auth">The authorization service</param>
    public PageApiController(IApi api, IAuthorizationService auth)
    {
        _api = api;
        _auth = auth;
    }

    /// <summary>
    /// Gets the full page model for the page with
    /// the specified id.
    /// </summary>
    /// <param name="id">The page id</param>
    /// <returns>The page model</returns>
    [HttpGet]
    [Route("{id:Guid}")]
    public virtual async Task<IActionResult> GetById(Guid id)
    {
        if (!Module.AllowAnonymousAccess)
        {
            if (!(await _auth.AuthorizeAsync(User, Permissions.Pages)).Succeeded)
            {
                return Unauthorized();
            }
        }
        return Json(await _api.Pages.GetByIdAsync<PageBase>(id));
    }

    /// <summary>
    /// Gets the direct children of the page with the specified id.
    /// </summary>
    /// <param name="id">The parent page id</param>
    /// <returns>The children, ordered by sort order</returns>
    [HttpGet]
    [Route("children/{id:Guid}")]
    public virtual async Task<IActionResult> GetChildrenById(Guid id)
    {
        if (!Module.AllowAnonymousAccess)
        {
            if (!(await _auth.AuthorizeAsync(User, Permissions.Pages)).Succeeded)
            {
                return Unauthorized();
            }
        }

        var page = await _api.Pages.GetByIdAsync<PageBase>(id);
        if (page == null)
        {
            return NotFound();
        }

        var sitemap = await _api.Sites.GetSitemapAsync(page.SiteId, onlyPublished: false);
        var parent = FindItem(sitemap, id);
        if (parent == null)
        {
            return NotFound();
        }

        var children = new List<PageChildItem>();
        foreach (var item in parent.Items.OrderBy(i => i.SortOrder))
        {
            if (!await IsVisibleInMenuAsync(item))
            {
                continue;
            }
            children.Add(new PageChildItem
            {
                Id = item.Id,
                Title = item.Title,
                NavigationTitle = item.NavigationTitle,
                Permalink = item.Permalink,
                SortOrder = item.SortOrder
            });
        }
        return Json(children);
    }

    /// <summary>
    /// Checks if the item would be listed in the public site menu for
    /// the current caller: published, not hidden and every listed
    /// permission passes.
    /// </summary>
    private async Task<bool> IsVisibleInMenuAsync(SitemapItem item)
    {
        if (!item.Published.HasValue || item.Published.Value > DateTime.Now || item.IsHidden)
        {
            return false;
        }
        foreach (var permission in item.Permissions)
        {
            try
            {
                if (!(await _auth.AuthorizeAsync(User, permission)).Succeeded)
                {
                    return false;
                }
            }
            catch (InvalidOperationException)
            {
                // The permission has no policy (no longer registered),
                // so the caller cannot hold it.
                return false;
            }
        }
        return true;
    }

    private static SitemapItem FindItem(IEnumerable<SitemapItem> items, Guid id)
    {
        foreach (var item in items)
        {
            if (item.Id == id)
            {
                return item;
            }
            var found = FindItem(item.Items, id);
            if (found != null)
            {
                return found;
            }
        }
        return null;
    }

    /// <summary>
    /// Gets the full page model for the page with
    /// the specified slug in the default site.
    /// </summary>
    /// <param name="slug">The slug</param>
    /// <returns>The page model</returns>
    [HttpGet]
    [Route("{slug}")]
    public virtual async Task<IActionResult> GetBySlug(string slug)
    {
        if (!Module.AllowAnonymousAccess)
        {
            if (!(await _auth.AuthorizeAsync(User, Permissions.Pages)).Succeeded)
            {
                return Unauthorized();
            }
        }
        return Json(await _api.Pages.GetBySlugAsync<PageBase>(slug));
    }

    /// <summary>
    /// Gets the full page model for the page with
    /// the specified slug and site.
    /// </summary>
    /// <param name="siteId">The site id</param>
    /// <param name="slug">The slug</param>
    /// <returns>The page model</returns>
    [HttpGet]
    [Route("{siteId}/{slug}")]
    public virtual async Task<IActionResult> GetBySlugAndSite(Guid siteId, string slug)
    {
        if (!Module.AllowAnonymousAccess)
        {
            if (!(await _auth.AuthorizeAsync(User, Permissions.Pages)).Succeeded)
            {
                return Unauthorized();
            }
        }
        return Json(await _api.Pages.GetBySlugAsync<PageBase>(slug, siteId));
    }

    /// <summary>
    /// Gets the page info model for the page with
    /// the specified id.
    /// </summary>
    /// <param name="id">The page id</param>
    /// <returns>The page model</returns>
    [HttpGet]
    [Route("info/{id:Guid}")]
    public virtual async Task<IActionResult> GetInfoById(Guid id)
    {
        if (!Module.AllowAnonymousAccess)
        {
            if (!(await _auth.AuthorizeAsync(User, Permissions.Pages)).Succeeded)
            {
                return Unauthorized();
            }
        }
        return Json(await _api.Pages.GetByIdAsync<PageInfo>(id));
    }

    /// <summary>
    /// Gets the page info model for the page with
    /// the specified slug in the default site.
    /// </summary>
    /// <param name="slug">The slug</param>
    /// <returns>The page model</returns>
    [HttpGet]
    [Route("info/{slug}")]
    public virtual async Task<IActionResult> GetInfoBySlug(string slug)
    {
        if (!Module.AllowAnonymousAccess)
        {
            if (!(await _auth.AuthorizeAsync(User, Permissions.Pages)).Succeeded)
            {
                return Unauthorized();
            }
        }
        return Json(await _api.Pages.GetBySlugAsync<PageInfo>(slug));
    }

    /// <summary>
    /// Gets the page info model for the page with
    /// the specified slug and site.
    /// </summary>
    /// <param name="siteId">The site id</param>
    /// <param name="slug">The slug</param>
    /// <returns>The page model</returns>
    [HttpGet]
    [Route("info/{siteId}/{slug}")]
    public virtual async Task<IActionResult> GetInfoBySlugAndSite(Guid siteId, string slug)
    {
        if (!Module.AllowAnonymousAccess)
        {
            if (!(await _auth.AuthorizeAsync(User, Permissions.Pages)).Succeeded)
            {
                return Unauthorized();
            }
        }
        return Json(await _api.Pages.GetBySlugAsync<PageInfo>(slug, siteId));
    }
}
