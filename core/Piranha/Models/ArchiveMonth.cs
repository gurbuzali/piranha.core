/*
 * Copyright (c) .NET Foundation and Contributors
 *
 * This software may be modified and distributed under the terms
 * of the MIT license. See the LICENSE file for details.
 *
 * https://github.com/piranhacms/piranha.core
 *
 */

namespace Piranha.Models;

/// <summary>
/// The number of published posts in a single month of an archive.
/// </summary>
[Serializable]
public class ArchiveMonth
{
    /// <summary>
    /// Gets/sets the year.
    /// </summary>
    public int Year { get; set; }

    /// <summary>
    /// Gets/sets the month, 1 to 12.
    /// </summary>
    public int Month { get; set; }

    /// <summary>
    /// Gets/sets the number of published posts.
    /// </summary>
    public int PostCount { get; set; }
}
