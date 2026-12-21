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
}
