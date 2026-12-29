using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using VDS.RDF.Parsing;
using VDS.RDF.Writing;

namespace VDS.RDF.Wrapping;

public class NodeSetTest
{
    private readonly static NodeFactory factory = new();
    private readonly static INode predicate = factory.CreateUriNode(UriFactory.Create("http://example.com/p"));
    private readonly static TripleSegment segment = TripleSegment.Subject;

    private readonly Graph g = new();
    private readonly GraphWrapperNode anchor;

    public NodeSetTest()
    {
        anchor = factory.CreateUriNode(UriFactory.Create("http://example.com/s")).In(g);
    }

    public static IEnumerable<TheoryDataRow<IEnumerable<string>, IEnumerable<string>, bool>> SubsetData => [
        new([], [], true),
        new([], ["b"], true),
        new([], ["a"], true),
        new([], ["a", "b"], true),
        new([], ["b", "a"], true),

        new(["b"], [], false),
        new(["b"], ["b"], true),
        new(["b"], ["a"], false),
        new(["b"], ["a", "b"], true),
        new(["b"], ["b", "a"], true),

        new(["a"], [], false),
        new(["a"], ["b"], false),
        new(["a"], ["a"], true),
        new(["a"], ["a", "b"], true),
        new(["a"], ["b", "a"], true),

        new(["a", "b"], [], false),
        new(["a", "b"], ["b"], false),
        new(["a", "b"], ["a"], false),
        new(["a", "b"], ["a", "b"], true),
        new(["a", "b"], ["b", "a"], true),

        new(["b", "a"], [], false),
        new(["b", "a"], ["b"], false),
        new(["b", "a"], ["a"], false),
        new(["b", "a"], ["a", "b"], true),
        new(["b", "a"], ["b", "a"], true),
    ];

    [Theory]
    [MemberData(nameof(SubsetData))]
    public void Subset(IEnumerable<string> items, IEnumerable<string> other, bool result) => NodeSetFrom(items).IsSubsetOf(other).Should().Be(result);

    public static IEnumerable<TheoryDataRow<IEnumerable<string>, IEnumerable<string>, bool>> ProperSubsetData => [
        new([], [], false),
        new([], ["b"], true),
        new([], ["a"], true),
        new([], ["a", "b"], true),
        new([], ["b", "a"], true),

        new(["b"], [], false),
        new(["b"], ["b"], false),
        new(["b"], ["a"], false),
        new(["b"], ["a", "b"], true),
        new(["b"], ["b", "a"], true),

        new(["a"], [], false),
        new(["a"], ["b"], false),
        new(["a"], ["a"], false),
        new(["a"], ["a", "b"], true),
        new(["a"], ["b", "a"], true),

        new(["a", "b"], [], false),
        new(["a", "b"], ["b"], false),
        new(["a", "b"], ["a"], false),
        new(["a", "b"], ["a", "b"], false),
        new(["a", "b"], ["b", "a"], false),

        new(["b", "a"], [], false),
        new(["b", "a"], ["b"], false),
        new(["b", "a"], ["a"], false),
        new(["b", "a"], ["a", "b"], false),
        new(["b", "a"], ["b", "a"], false),
    ];

    [Theory]
    [MemberData(nameof(ProperSubsetData))]
    public void ProperSubset(IEnumerable<string> items, IEnumerable<string> other, bool result) => NodeSetFrom(items).IsProperSubsetOf(other).Should().Be(result);

    public static IEnumerable<TheoryDataRow<IEnumerable<string>, IEnumerable<string>, bool>> SupersetData => [
        new([], [], true),
        new([], ["b"], false),
        new([], ["a"], false),
        new([], ["a", "b"], false),
        new([], ["b", "a"], false),

        new(["b"], [], true),
        new(["b"], ["b"], true),
        new(["b"], ["a"], false),
        new(["b"], ["a", "b"], false),
        new(["b"], ["b", "a"], false),

        new(["a"], [], true),
        new(["a"], ["b"], false),
        new(["a"], ["a"], true),
        new(["a"], ["a", "b"], false),
        new(["a"], ["b", "a"], false),

        new(["a", "b"], [], true),
        new(["a", "b"], ["b"], true),
        new(["a", "b"], ["a"], true),
        new(["a", "b"], ["a", "b"], true),
        new(["a", "b"], ["b", "a"], true),

        new(["b", "a"], [], true),
        new(["b", "a"], ["b"], true),
        new(["b", "a"], ["a"], true),
        new(["b", "a"], ["a", "b"], true),
        new(["b", "a"], ["b", "a"], true),
    ];

    [Theory]
    [MemberData(nameof(SupersetData))]
    public void Superset(IEnumerable<string> items, IEnumerable<string> other, bool result) => NodeSetFrom(items).IsSupersetOf(other).Should().Be(result);

    public static IEnumerable<TheoryDataRow<IEnumerable<string>, IEnumerable<string>, bool>> ProperSupersetData => [
        new([], [], false),
        new([], ["b"], false),
        new([], ["a"], false),
        new([], ["a", "b"], false),
        new([], ["b", "a"], false),

        new(["b"], [], true),
        new(["b"], ["b"], false),
        new(["b"], ["a"], false),
        new(["b"], ["a", "b"], false),
        new(["b"], ["b", "a"], false),

        new(["a"], [], true),
        new(["a"], ["b"], false),
        new(["a"], ["a"], false),
        new(["a"], ["a", "b"], false),
        new(["a"], ["b", "a"], false),

        new(["a", "b"], [], true),
        new(["a", "b"], ["b"], true),
        new(["a", "b"], ["a"], true),
        new(["a", "b"], ["a", "b"], false),
        new(["a", "b"], ["b", "a"], false),

        new(["b", "a"], [], true),
        new(["b", "a"], ["b"], true),
        new(["b", "a"], ["a"], true),
        new(["b", "a"], ["a", "b"], false),
        new(["b", "a"], ["b", "a"], false),
    ];

    [Theory]
    [MemberData(nameof(ProperSupersetData))]
    public void ProperSuperset(IEnumerable<string> items, IEnumerable<string> other, bool result) => NodeSetFrom(items).IsProperSupersetOf(other).Should().Be(result);

    public static IEnumerable<TheoryDataRow<IEnumerable<string>, IEnumerable<string>, bool>> OverlapsData => [
        new([], [], false),
        new([], ["b"], false),
        new([], ["a"], false),
        new([], ["a", "b"], false),
        new([], ["b", "a"], false),

        new(["b"], [], false),
        new(["b"], ["b"], true),
        new(["b"], ["a"], false),
        new(["b"], ["a", "b"], true),
        new(["b"], ["b", "a"], true),

        new(["a"], [], false),
        new(["a"], ["b"], false),
        new(["a"], ["a"], true),
        new(["a"], ["a", "b"], true),
        new(["a"], ["b", "a"], true),

        new(["a", "b"], [], false),
        new(["a", "b"], ["b"], true),
        new(["a", "b"], ["a"], true),
        new(["a", "b"], ["a", "b"], true),
        new(["a", "b"], ["b", "a"], true),

        new(["b", "a"], [], false),
        new(["b", "a"], ["b"], true),
        new(["b", "a"], ["a"], true),
        new(["b", "a"], ["a", "b"], true),
        new(["b", "a"], ["b", "a"], true),
    ];

    [Theory]
    [MemberData(nameof(OverlapsData))]
    public void Overlaps(IEnumerable<string> items, IEnumerable<string> other, bool result) => NodeSetFrom(items).Overlaps(other).Should().Be(result);

    public static IEnumerable<TheoryDataRow<IEnumerable<string>, IEnumerable<string>, bool>> SetEqualsData => [
        new([], [], true),
        new([], ["b"], false),
        new([], ["a"], false),
        new([], ["a", "b"], false),
        new([], ["b", "a"], false),

        new(["b"], [], false),
        new(["b"], ["b"], true),
        new(["b"], ["a"], false),
        new(["b"], ["a", "b"], false),
        new(["b"], ["b", "a"], false),

        new(["a"], [], false),
        new(["a"], ["b"], false),
        new(["a"], ["a"], true),
        new(["a"], ["a", "b"], false),
        new(["a"], ["b", "a"], false),

        new(["a", "b"], [], false),
        new(["a", "b"], ["b"], false),
        new(["a", "b"], ["a"], false),
        new(["a", "b"], ["a", "b"], true),
        new(["a", "b"], ["b", "a"], true),

        new(["b", "a"], [], false),
        new(["b", "a"], ["b"], false),
        new(["b", "a"], ["a"], false),
        new(["b", "a"], ["a", "b"], true),
        new(["b", "a"], ["b", "a"], true),
    ];

    [Theory]
    [MemberData(nameof(SetEqualsData))]
    public void SetEquals(IEnumerable<string> items, IEnumerable<string> other, bool result) => NodeSetFrom(items).SetEquals(other).Should().Be(result);

    public static IEnumerable<TheoryDataRow<string, string[]>> MutationData => [
        new(nameof(ISet<>.UnionWith), ["a", "b", "c"]),
        new(nameof(ISet<>.ExceptWith), ["a"]),
        new(nameof(ISet<>.IntersectWith), ["b"]),
        new(nameof(ISet<>.SymmetricExceptWith), ["a", "c"]),
    ];

    [Theory]
    [MemberData(nameof(MutationData))]
    public void MutateWithPlainCollection(string operation, string[] expected)
    {
        var items = NodeSetFrom(["a", "b"]);

        Mutate(items, operation, ["b", "c"]);

        items.Should().BeEquivalentTo(expected);
    }

    [Theory]
    [MemberData(nameof(MutationData))]
    public void MutateWithNodeSetOfOtherSubject(string operation, string[] expected)
    {
        var items = NodeSetFrom(["a", "b"]);
        var other = NodeSetFrom(["b", "c"], OtherAnchorIn(g));

        Mutate(items, operation, other);

        items.Should().BeEquivalentTo(expected);
        other.Should().BeEquivalentTo(["b", "c"]);
    }

    [Theory]
    [MemberData(nameof(MutationData))]
    public void MutateWithNodeSetOfOtherGraph(string operation, string[] expected)
    {
        var items = NodeSetFrom(["a", "b"]);
        var other = NodeSetFrom(["b", "c"], OtherAnchorIn(new Graph()));

        Mutate(items, operation, other);

        items.Should().BeEquivalentTo(expected);
        other.Should().BeEquivalentTo(["b", "c"]);
    }

    [Theory]
    [InlineData(nameof(ISet<>.UnionWith), new[] { "a", "b" })]
    [InlineData(nameof(ISet<>.ExceptWith), new string[0])]
    [InlineData(nameof(ISet<>.IntersectWith), new[] { "a", "b" })]
    [InlineData(nameof(ISet<>.SymmetricExceptWith), new string[0])]
    public void MutateWithSelf(string operation, string[] expected)
    {
        var items = NodeSetFrom(["a", "b"]);

        Mutate(items, operation, items);

        items.Should().BeEquivalentTo(expected);
    }

    [Fact]
    public void UnionWithNodeSetPreservesDatatype()
    {
        var integer = factory.CreateLiteralNode("1", UriFactory.Create(XmlSpecsHelper.XmlSchemaDataTypeInteger));
        var otherAnchor = OtherAnchorIn(g);
        g.Assert(otherAnchor, predicate, integer);
        var items = new NodeSet<long>(anchor, predicate, segment, NodeMappings.From, ValueMappings.As<long>);
        var other = new NodeSet<long>(otherAnchor, predicate, segment, NodeMappings.From, ValueMappings.As<long>);

        items.UnionWith(other);

        g.ContainsTriple(new Triple(anchor, predicate, integer)).Should().BeTrue();
    }

    [Fact]
    public void UnionWithNodeSetOfOtherMappingUsesOwnMapping()
    {
        var uri = new Uri("http://example.com/o");
        var items = new NodeSet<Uri>(anchor, predicate, segment, NodeMappings.From, ValueMappings.As<Uri>);
        var other = new NodeSet<Uri>(OtherAnchorIn(g), predicate, segment, NodeMappings.StringLiteralFromUri, ValueMappings.UriFromStringLiteral) { uri };

        items.UnionWith(other);

        g.ContainsTriple(new Triple(anchor, predicate, factory.CreateUriNode(uri))).Should().BeTrue();
    }

    [Fact]
    public void RemoveFindsNodeOfEqualValue()
    {
        var items = NodeSetWithInteger();

        items.Remove(42).Should().BeTrue();

        items.Should().BeEmpty();
    }

    [Fact]
    public void AddIgnoresEqualValue()
    {
        var items = NodeSetWithInteger();

        items.Add(42).Should().BeFalse();

        items.Should().ContainSingle();
    }

    [Theory]
    [InlineData(nameof(ISet<>.UnionWith), 1)]
    [InlineData(nameof(ISet<>.ExceptWith), 0)]
    [InlineData(nameof(ISet<>.IntersectWith), 1)]
    [InlineData(nameof(ISet<>.SymmetricExceptWith), 0)]
    public void MutateFindsNodeOfEqualValue(string operation, int expected)
    {
        var items = NodeSetWithInteger();

        Mutate(items, operation, [42]);

        items.Should().HaveCount(expected);
    }

    [Theory]
    [InlineData(nameof(ISet<>.UnionWith), 1)]
    [InlineData(nameof(ISet<>.ExceptWith), 0)]
    [InlineData(nameof(ISet<>.IntersectWith), 1)]
    [InlineData(nameof(ISet<>.SymmetricExceptWith), 0)]
    public void MutateWithNodeSetFindsNodeOfEqualValue(string operation, int expected)
    {
        var items = NodeSetWithInteger();
        var other = new NodeSet<long>(OtherAnchorIn(g), predicate, segment, NodeMappings.From, ValueMappings.As<long>) { 42 };

        Mutate(items, operation, other);

        items.Should().HaveCount(expected);
        other.Should().Equal(42);
    }

    [Fact]
    public void RemoveFindsEqualNodeWithoutValueEquality()
    {
        var items = new NodeSet<Regex>(anchor, predicate, segment, (regex, graph) => NodeMappings.From(regex.ToString(), graph), ValueMappings.RegexFromStringLiteral) { new("a") };

        items.Remove(new("a")).Should().BeTrue();

        items.Should().BeEmpty();
    }

    private ISet<long> NodeSetWithInteger()
    {
        g.Assert(anchor, predicate, factory.CreateLiteralNode("42", UriFactory.Create(XmlSpecsHelper.XmlSchemaDataTypeInteger)));

        return new NodeSet<long>(anchor, predicate, segment, NodeMappings.From, ValueMappings.As<long>);
    }

    private static void Mutate<T>(ISet<T> items, string operation, IEnumerable<T> other)
    {
        Action<IEnumerable<T>> mutate = operation switch
        {
            nameof(ISet<>.UnionWith) => items.UnionWith,
            nameof(ISet<>.ExceptWith) => items.ExceptWith,
            nameof(ISet<>.IntersectWith) => items.IntersectWith,
            nameof(ISet<>.SymmetricExceptWith) => items.SymmetricExceptWith,
            _ => throw new ArgumentOutOfRangeException(nameof(operation)),
        };

        mutate(other);
    }

    private static GraphWrapperNode OtherAnchorIn(IGraph graph) => factory.CreateUriNode(UriFactory.Create("http://example.com/other")).In(graph);

    private ISet<string> NodeSetFrom(IEnumerable<string> items) => NodeSetFrom(items, anchor);

    private static ISet<string> NodeSetFrom(IEnumerable<string> items, GraphWrapperNode anchor)
    {
        var nodes = new NodeSet<string>(anchor, predicate, segment, NodeMappings.From, ValueMappings.As<string>);

        foreach (var item in items)
        {
            nodes.Add(item);
        }

        return nodes;
    }
}
