using System;

namespace VDS.RDF.Wrapping;

public class NodeMappingsTest
{
    private readonly Graph g = new();

    [Fact]
    public void FromGuidCreatesUrnUuid()
    {
        var guid = Guid.Parse("f81d4fae-7dec-11d0-a765-00a0c91e6bf6");

        var node = NodeMappings.From(guid, g);

        node.NodeType.Should().Be(NodeType.Uri);
        ((IUriNode)node).Uri.Should().Be(new Uri("urn:uuid:f81d4fae-7dec-11d0-a765-00a0c91e6bf6"));
    }

    [Fact]
    public void FromGuidIsInGraph()
    {
        var node = NodeMappings.From(Guid.NewGuid(), g);

        node.Graph.Should().BeSameAs(g);
    }
}
