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

        if (source is Dictionary<string, string> dictionary)
        {
            var copy = new Dictionary<string, object>(dictionary.Count, dictionary.Comparer);
            if (dictionary.Count == 0)
                return copy;

            foreach (KeyValuePair<string, string> entry in dictionary)
                copy.Add(entry.Key, entry.Value);

            return copy;
        }

        int count = source.Count;
        var result = new Dictionary<string, object>(count);
        if (count != 0)
        {
            foreach (KeyValuePair<string, string> entry in source)
                result.Add(entry.Key, entry.Value);
        }

        return result;
    }
}
