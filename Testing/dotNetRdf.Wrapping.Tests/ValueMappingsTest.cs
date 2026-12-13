using System;
using VDS.RDF.Nodes;
using VDS.RDF.Parsing;

namespace VDS.RDF.Wrapping;

public class ValueMappingsTest
{
    [Fact]
    public void KnownNullIsNull()
    {
        ValueMappings.As<object>(null).Should().BeNull();
    }

    [Fact]
    public void UnkownNullIsNull()
    {
        ValueMappings.As<UnknownClass>(null).Should().BeNull();
    }

    [Fact]
    public void UnknownInstanceThrows()
    {
        var g = new Graph();
        var n = new LiteralNode("", new Uri("http://example.com/dt")).In(g);

        n.Invoking(n => ValueMappings.As<UnknownClass>(n)).Should().Throw<InvalidCastException>();
    }

    [Fact]
    public void IncompatibleThrows()
    {
        var g = new Graph();
        var n = new LiteralNode("0",new Uri( XmlSpecsHelper.XmlSchemaDataTypeInt)).In(g);

        n.Invoking(n => ValueMappings.As<string>(n)).Should().Throw<InvalidCastException>();
    }

    [Fact]
    public void CompatibleConverts()
    {
        var g = new Graph();
        var original = new LongNode(0);
        var n = original.In(g);

        ValueMappings.As<long>(n).Should().BeOfType(typeof(long)).And.Be(original.AsInteger());
    }

    [Fact]
    public void UrnUuidConvertsToGuid()
    {
        var g = new Graph();
        var n = new UriNode(new Uri("urn:uuid:f81d4fae-7dec-11d0-a765-00a0c91e6bf6")).In(g);

        ValueMappings.As<Guid>(n).Should().Be(Guid.Parse("f81d4fae-7dec-11d0-a765-00a0c91e6bf6"));
    }

    [Fact]
    public void OtherUrnConvertsToUri()
    {
        var g = new Graph();
        var uri = new Uri("urn:isbn:0451450523");
        var n = new UriNode(uri).In(g);

        ValueMappings.As<Uri>(n).Should().Be(uri);
    }

    [Fact]
    public void InvalidUrnUuidConvertsToUri()
    {
        var g = new Graph();
        var uri = new Uri("urn:uuid:bogus");
        var n = new UriNode(uri).In(g);

        ValueMappings.As<Uri>(n).Should().Be(uri);
    }

    class UnknownClass { }
}