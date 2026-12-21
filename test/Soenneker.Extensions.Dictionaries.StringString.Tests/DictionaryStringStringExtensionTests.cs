using Soenneker.Tests.Unit;

namespace Soenneker.Extensions.Dictionaries.StringString.Tests;

public sealed class DictionaryStringStringExtensionTests : UnitTest
{
    [Test]
    public void Default()
    {

    }

    [Test]
    public void Comparer_survives_empty_and_populated_copies()
    {
        var source = new System.Collections.Generic.Dictionary<string, string>(System.StringComparer.OrdinalIgnoreCase);
        var empty = source.ToObjectDictionary();
        empty.Add("a", "1");
        source.Add("b", "2");
        if (!empty.ContainsKey("A") || !source.ToObjectDictionary().ContainsKey("B") || source.Count != 1)
            throw new System.InvalidOperationException();
    }

    [Test]
    public void Sorted_sources_preserve_entry_order_and_default_destination_comparer()
    {
        var list = new System.Collections.Generic.SortedList<string, string>(System.StringComparer.OrdinalIgnoreCase) { ["b"] = "2", ["a"] = "1" };
        var tree = new System.Collections.Generic.SortedDictionary<string, string>(list);
        foreach (var copy in new[] { list.ToObjectDictionary(), tree.ToObjectDictionary() })
        {
            if (copy.Count != 2 || copy.ContainsKey("A") || string.Join(",", copy.Keys) != "a,b")
                throw new System.InvalidOperationException();
        }
    }
}
