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
using Microsoft.Extensions.DependencyInjection;
using Piranha.AspNetCore.Services;
using Piranha.Models;

namespace Piranha.AspNetCore.Models;

/// <summary>
/// Razor Page model for a single post.
/// </summary>
/// <typeparam name="T">The post type</typeparam>
public class SinglePost<T> : Microsoft.AspNetCore.Mvc.RazorPages.PageModel where T : PostBase
{
    /// <summary>
    /// The current api.
    /// </summary>
    protected readonly IApi _api;

    /// <summary>
    /// The current model loader.
    /// </summary>
    protected readonly IModelLoader _loader;

    /// <summary>
    /// Gets/sets the model data.
    /// </summary>
    public T Data { get; set; }

    /// <summary>
    /// Default constructor.
    /// </summary>
    /// <param name="api">The current api</param>
    /// <param name="loader">The model loader</param>
    public SinglePost(IApi api, IModelLoader loader)
    {
        _api = api;
        _loader = loader;
    }

    /// <summary>
    /// Gets the model data.
    /// </summary>
    /// <param name="id">The requested model id</param>
    /// <param name="draft">If the draft should be fetched</param>
    public virtual async Task<IActionResult> OnGet(Guid id, bool draft = false)
    {
        try
        {
            Data = await _loader.GetPostAsync<T>(id, HttpContext.User, draft);

            if (Data == null)
            {
                return NotFound();
            }
            return Page();
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized();
        }
    }

    /// <summary>
    /// Gets the published posts directly before and after the current post in its
    /// archive as post info models. A neighbour the current user may not see is
    /// skipped. This is not part of <see cref="OnGet"/>, so pages that do not show
    /// the links do not pay for the query.
    /// </summary>
    /// <returns>The previous (older) and next (newer) post, null where there is none</returns>
    public virtual async Task<AdjacentPosts<PostInfo>> GetAdjacentPostsAsync()
    {
        if (Data == null)
        {
            return new AdjacentPosts<PostInfo>();
        }
        return await _api.Posts.GetAdjacentAsync<PostInfo>(Data.Id, await GetHiddenPermissionsAsync());
    }

    /// <summary>
    /// Gets the names of the public permissions the current user lacks. Posts that
    /// require any of them must not be offered to the user as neighbours.
    /// </summary>
    /// <returns>The hidden permission names</returns>
    protected virtual async Task<IList<string>> GetHiddenPermissionsAsync()
    {
        var auth = HttpContext.RequestServices.GetRequiredService<IAuthorizationService>();
        var hidden = new List<string>();

        foreach (var permission in App.Permissions.GetPublicPermissions())
        {
            var result = await auth.AuthorizeAsync(HttpContext.User, permission.Name);

            if (!result.Succeeded)
            {
                hidden.Add(permission.Name);
            }
        }
        return hidden;
    }
}
