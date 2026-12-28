using System.Collections.Generic;
using System.Globalization;

namespace VDS.RDF.Wrapping;

public class WrappingDictionaryTest
{
    private readonly static NodeFactory factory = new();
    private readonly static INode predicate = factory.CreateUriNode(UriFactory.Create("http://example.com/p"));
    private readonly static CultureInfo english = CultureInfo.GetCultureInfo("en");
    private readonly static CultureInfo german = CultureInfo.GetCultureInfo("de");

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
    public void Count() => dictionary.Count.Should().Be(2);

    [Fact]
    public void Keys() => dictionary.Keys.Should().BeEquivalentTo([english, german]);

    [Fact]
    public void Values() => dictionary.Values.Should().BeEquivalentTo(["one", "eins"]);

    [Fact]
    public void IndexerGet() => dictionary[english].Should().Be("one");

    [Fact]
    public void IndexerSetReplaces()
    {
        dictionary[english] = "two";

        dictionary.Should().HaveCount(2);
        dictionary[english].Should().Be("two");
    }

    [Fact]
    public void RemoveKey()
    {
        dictionary.Remove(english).Should().BeTrue();
        dictionary.Remove(english).Should().BeFalse();

        dictionary.Keys.Should().BeEquivalentTo([german]);
    }

    [Fact]
    public void Clear()
    {
        dictionary.Clear();

        g.IsEmpty.Should().BeTrue();
    }
}
