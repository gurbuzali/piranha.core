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
/// Helper for the text a reader searches the posts of an archive for.
/// </summary>
public static class PostSearch
{
    /// <summary>
    /// The minimum length, after trimming, a search text needs to match anything.
    /// </summary>
    public const int MinimumTextLength = 2;

    /// <summary>
    /// Splits a search text into its lower-cased, distinct terms. A text that is
    /// shorter than <see cref="MinimumTextLength"/> after trimming has no terms.
    /// </summary>
    /// <param name="text">The text typed by the reader, may be null</param>
    /// <returns>The terms, empty when the text is too short</returns>
    public static string[] GetTerms(string text)
    {
        var trimmed = text?.Trim();
        if (string.IsNullOrEmpty(trimmed) || trimmed.Length < MinimumTextLength)
        {
            return Array.Empty<string>();
        }

        return trimmed
            .Split((char[])null, StringSplitOptions.RemoveEmptyEntries)
            .Select(t => t.ToLowerInvariant())
            .Distinct()
            .ToArray();
    }
}
