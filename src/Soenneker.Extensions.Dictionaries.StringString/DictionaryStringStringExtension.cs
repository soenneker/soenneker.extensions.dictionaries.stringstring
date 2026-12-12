using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Runtime.CompilerServices;

namespace Soenneker.Extensions.Dictionaries.StringString;

/// <summary>
/// A collection of helpful Dictionary{string, string} extension methods
/// </summary>
public static class DictionaryStringStringExtension
{
    /// <summary>
    /// Creates a new Dictionary&lt;string, object&gt; with the same entries as the source,
    /// pre‐sized to avoid rehashed buckets and without any LINQ overhead.
    /// </summary>
    /// <returns>Creates a new Dictionary&lt;string, object&gt; with the same entries as the source, pre‐sized to avoid rehashed buckets and without any LINQ overhead.</returns>
    [Pure, MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Dictionary<string, object> ToObjectDictionary(this IDictionary<string, string> source)
    {
        if (source is null)
            throw new ArgumentNullException(nameof(source));

        // Reuse the source comparer when available (important if it's OrdinalIgnoreCase, etc.)
        var dictionary = source as Dictionary<string, string>;
        var result = new Dictionary<string, object>(source.Count, dictionary?.Comparer);

        if (dictionary is not null)
        {
            foreach (KeyValuePair<string, string> entry in dictionary)
                result.Add(entry.Key, entry.Value);

            return result;
        }

        foreach (var kvp in source)
            result.Add(kvp.Key, kvp.Value); // no boxing; string is already a reference type

        return result;
    }
}