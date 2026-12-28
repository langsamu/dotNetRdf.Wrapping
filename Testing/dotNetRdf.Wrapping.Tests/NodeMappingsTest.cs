using System;
using System.Globalization;
using VDS.RDF.Parsing;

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
    public void FromIntCreatesXsdInt()
    {
        var node = (ILiteralNode)NodeMappings.From(42, g);

        node.Value.Should().Be("42");
        node.DataType.Should().Be(new Uri(XmlSpecsHelper.XmlSchemaDataTypeInt));
    }

    [Fact]
    public void FromLongCreatesXsdLong()
    {
        var node = (ILiteralNode)NodeMappings.From(42L, g);

        node.Value.Should().Be("42");
        node.DataType.Should().Be(new Uri(XmlSpecsHelper.XmlSchemaDataTypeLong));
    }

    [Fact]
    public void IntRoundTrips()
    {
        ValueMappings.As<int>(NodeMappings.From(int.MaxValue, g)).Should().Be(int.MaxValue);
    }

    [Fact]
    public void LongRoundTrips()
    {
        ValueMappings.As<long>(NodeMappings.From(long.MaxValue, g)).Should().Be(long.MaxValue);
    }

    [Fact]
    public void FromGuidIsInGraph()
    {
        var node = NodeMappings.From(Guid.NewGuid(), g);

        node.Graph.Should().BeSameAs(g);
    }

    [Theory]
    [InlineData("http://example.com/ns#", "http://example.com/ns#Monday")]
    [InlineData("http://example.com/ns/", "http://example.com/ns/Monday")]
    public void UriFromEnumAppendsNameToPrefix(string prefix, string expected)
    {
        var node = (IUriNode)NodeMappings.UriFromEnum<DayOfWeek>(prefix)(DayOfWeek.Monday, g);

        node.Uri.AbsoluteUri.Should().Be(expected);
    }

    [Theory]
    [InlineData("http://example.com/ns#")]
    [InlineData("http://example.com/ns/")]
    public void EnumRoundTripsThroughUri(string prefix)
    {
        var node = NodeMappings.UriFromEnum<DayOfWeek>(prefix)(DayOfWeek.Monday, g);

        ValueMappings.EnumFromUri<DayOfWeek>(prefix)(node).Should().Be(DayOfWeek.Monday);
    }

    [Theory]
    [InlineData("en-GB")]
    [InlineData("fi-FI")]
    [InlineData("th-TH")]
    [InlineData("ar-SA")]
    public void StringLiteralFromDateTimeOffsetIgnoresCurrentCulture(string culture)
    {
        var value = new DateTimeOffset(2025, 6, 7, 8, 9, 10, TimeSpan.FromHours(2));
        var original = CultureInfo.CurrentCulture;

        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(culture);

            var node = (ILiteralNode)NodeMappings.StringLiteralFromDateTimeOffset(value, g);

            node.Value.Should().Be("2025-06-07T08:09:10+02:00");
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }

    [Theory]
    [InlineData("en-GB")]
    [InlineData("fi-FI")]
    [InlineData("th-TH")]
    [InlineData("ar-SA")]
    public void FromDateIgnoresCurrentCulture(string culture)
    {
        var unspecified = new DateTime(2025, 6, 7, 8, 9, 10);
        var utc = DateTime.SpecifyKind(unspecified, DateTimeKind.Utc);
        var offset = new DateTimeOffset(unspecified, TimeSpan.FromHours(2));
        var original = CultureInfo.CurrentCulture;

        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(culture);

            NodeMappings.From(unspecified, g).Should().Be(DateTimeLiteral("2025-06-07T08:09:10.000000"));
            NodeMappings.From(utc, g).Should().Be(DateTimeLiteral("2025-06-07T08:09:10.000000Z"));
            NodeMappings.From(offset, g).Should().Be(DateTimeLiteral("2025-06-07T08:09:10.000000+02:00"));
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }

    private static LiteralNode DateTimeLiteral(string value) => new(value, new Uri(XmlSpecsHelper.XmlSchemaDataTypeDateTime));
}
