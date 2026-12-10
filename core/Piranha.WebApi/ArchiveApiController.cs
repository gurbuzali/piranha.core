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

namespace Piranha.WebApi;

[ApiController]
[Route("api/archive")]
public class ArchiveApiController : Controller
{
    private readonly IApi _api;
    private readonly IAuthorizationService _auth;

    /// <summary>
    /// Default constructor.
    /// </summary>
    /// <param name="api">The current api</param>
    /// <param name="auth">The authorization service</param>
    public ArchiveApiController(IApi api, IAuthorizationService auth)
    {
        _api = api;
        _auth = auth;
    }

    /// <summary>
    /// Gets the months having published posts in the specified
    /// archive, newest first, with the number of posts in each.
    /// </summary>
    /// <param name="archiveId">The archive id</param>
    /// <param name="category">The optional category id</param>
    /// <param name="tag">The optional tag id</param>
    /// <returns>The months</returns>
    [HttpGet]
    [Route("{archiveId:Guid}/months")]
    public virtual async Task<IActionResult> GetMonths(Guid archiveId,
        [FromQuery(Name = "category")] Guid? category = null,
        [FromQuery(Name = "tag")] Guid? tag = null)
    {
        if (!Module.AllowAnonymousAccess)
        {
            if (!(await _auth.AuthorizeAsync(User, Permissions.Posts)).Succeeded)
            {
                return Unauthorized();
            }
        }
        var months = await _api.Archives.GetMonthsAsync(archiveId, category, tag);
        if (months == null)
        {
            return NotFound();
        }
        return Json(months);
    }
}
