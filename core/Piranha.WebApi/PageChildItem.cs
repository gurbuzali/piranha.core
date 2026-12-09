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
/// A direct child of a page, as returned by the children endpoint.
/// </summary>
public class PageChildItem
{
    /// <summary>
    /// Gets/sets the page id.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets/sets the main title.
    /// </summary>
    public string Title { get; set; }

    /// <summary>
    /// Gets/sets the navigation title as stored. Empty when the
    /// editor did not set one.
    /// </summary>
    public string NavigationTitle { get; set; }

    /// <summary>
    /// Gets/sets the permalink.
    /// </summary>
    public string Permalink { get; set; }

    /// <summary>
    /// Gets/sets the sort order.
    /// </summary>
    public int SortOrder { get; set; }
}
