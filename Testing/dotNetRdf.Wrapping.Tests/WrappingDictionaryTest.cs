using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace VDS.RDF.Wrapping;

public class WrappingDictionaryTest
{
    private readonly static NodeFactory factory = new();
    private readonly static INode predicate = factory.CreateUriNode(UriFactory.Create("http://example.com/p"));
    private readonly static CultureInfo english = CultureInfo.GetCultureInfo("en");
    private readonly static CultureInfo german = CultureInfo.GetCultureInfo("de");
    private readonly static CultureInfo french = CultureInfo.GetCultureInfo("fr");

    private readonly Graph g = new();
    private readonly GraphWrapperNode subject;
    private readonly IDictionary<CultureInfo, string> dictionary;

    public WrappingDictionaryTest()
    {
        subject = factory.CreateUriNode(UriFactory.Create("http://example.com/s")).In(g);
        g.Assert(subject, predicate, factory.CreateLiteralNode("one", "en"));
        g.Assert(subject, predicate, factory.CreateLiteralNode("eins", "de"));

        dictionary = subject.Dictionary<CultureInfo, string>(predicate, NodeMappings.FromLangStringPair, ValueMappings.AsLangStringPair);
    }

    [Fact]
    public void IsReadOnly() => dictionary.IsReadOnly.Should().BeFalse();

    [Fact]
    public void Count() => dictionary.Count.Should().Be(2);

    [Fact]
    public void Keys() => dictionary.Keys.Should().BeEquivalentTo([english, german]);

    [Fact]
    public void Values() => dictionary.Values.Should().BeEquivalentTo(["one", "eins"]);

    [Fact]
    public void GetEnumerator() => dictionary.ToArray().Should().BeEquivalentTo([Pair(english, "one"), Pair(german, "eins")]);

    [Fact]
    public void GetEnumeratorNonGeneric() => ((IEnumerable)dictionary).Cast<KeyValuePair<CultureInfo, string>>().Should().HaveCount(2);

    [Fact]
    public void IndexerGet() => dictionary[english].Should().Be("one");

    [Fact]
    public void IndexerGetMissing() => dictionary
        .Invoking(d => d[french])
        .Should().ThrowExactly<KeyNotFoundException>();

    [Fact]
    public void IndexerSetReplaces()
    {
        dictionary[english] = "two";

        dictionary.Should().HaveCount(2);
        dictionary[english].Should().Be("two");
    }

    [Fact]
    public void TryGetValue()
    {
        dictionary.TryGetValue(english, out var value).Should().BeTrue();
        value.Should().Be("one");
    }

    [Fact]
    public void TryGetValueMissing()
    {
        dictionary.TryGetValue(french, out var value).Should().BeFalse();
        value.Should().BeNull();
    }

    [Fact]
    public void Add()
    {
        dictionary.Add(french, "un");

        g.ContainsTriple(new Triple(subject, predicate, factory.CreateLiteralNode("un", "fr"))).Should().BeTrue();
    }

    [Fact]
    public void AddExistingKey()
    {
        dictionary
            .Invoking(d => d.Add(english, "two"))
            .Should().ThrowExactly<ArgumentException>();

        dictionary[english].Should().Be("one");
    }

    [Fact]
    public void AddPairWithExistingKey() => dictionary
        .Invoking(d => d.Add(Pair(english, "two")))
        .Should().ThrowExactly<ArgumentException>();

    [Theory]
    [InlineData("en", "one", true)]
    [InlineData("en", "two", false)]
    [InlineData("fr", "one", false)]
    public void ContainsPair(string language, string value, bool expected) => dictionary
        .Contains(Pair(CultureInfo.GetCultureInfo(language), value))
        .Should().Be(expected);

    [Theory]
    [InlineData("en", "one", true, 1)]
    [InlineData("en", "two", false, 2)]
    [InlineData("fr", "one", false, 2)]
    public void RemovePair(string language, string value, bool expected, int count)
    {
        dictionary.Remove(Pair(CultureInfo.GetCultureInfo(language), value)).Should().Be(expected);

        dictionary.Count.Should().Be(count);
    }

    [Fact]
    public void RemoveKey()
    {
        dictionary.Remove(english).Should().BeTrue();
        dictionary.Remove(english).Should().BeFalse();

        dictionary.Keys.Should().BeEquivalentTo([german]);
    }

    [Fact]
    public void CopyTo()
    {
        var array = new KeyValuePair<CultureInfo, string>[4];

        dictionary.CopyTo(array, 1);

        array[0].Should().Be(default(KeyValuePair<CultureInfo, string>));
        array[1..3].Should().BeEquivalentTo([Pair(english, "one"), Pair(german, "eins")]);
        array[3].Should().Be(default(KeyValuePair<CultureInfo, string>));
    }

    [Fact]
    public void Clear()
    {
        dictionary.Clear();

        g.IsEmpty.Should().BeTrue();
    }

    private static KeyValuePair<CultureInfo, string> Pair(CultureInfo key, string value) => new(key, value);
}
