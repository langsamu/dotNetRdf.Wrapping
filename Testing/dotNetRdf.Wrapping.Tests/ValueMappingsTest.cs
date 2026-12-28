using System;
using System.Globalization;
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

    [Theory]
    [InlineData(XmlSpecsHelper.XmlSchemaDataTypeInt, typeof(int))]
    [InlineData(XmlSpecsHelper.XmlSchemaDataTypeLong, typeof(long))]
    [InlineData(XmlSpecsHelper.XmlSchemaDataTypeInteger, typeof(long))]
    public void IntegerDatatypeConvertsToClrType(string datatype, Type expected)
    {
        var g = new Graph();
        var n = new LiteralNode("42", new Uri(datatype)).In(g);

        ValueMappings.As<object>(n).Should().BeOfType(expected).And.Be(Convert.ChangeType(42, expected));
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

    [Theory]
    [InlineData("en-GB")]
    [InlineData("fi-FI")]
    [InlineData("th-TH")]
    [InlineData("ar-SA")]
    public void DateTimeOffsetFromStringLiteralIgnoresCurrentCulture(string culture)
    {
        var g = new Graph();
        var n = new LiteralNode("2025-06-07T08:09:10+02:00").In(g);
        var original = CultureInfo.CurrentCulture;

        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(culture);

            var value = ValueMappings.DateTimeOffsetFromStringLiteral(n);

            value.Should().BeExactly(new DateTimeOffset(2025, 6, 7, 8, 9, 10, TimeSpan.FromHours(2)));
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }

    [Fact]
    public void MissingStringFromIriIsNull() => Missing(ValueMappings.StringFromIri).Should().BeNull();

    [Fact]
    public void MissingUriFromStringLiteralIsNull() => Missing(ValueMappings.UriFromStringLiteral).Should().BeNull();

    [Fact]
    public void MissingRegexFromStringLiteralIsNull() => Missing(ValueMappings.RegexFromStringLiteral).Should().BeNull();

    [Fact]
    public void MissingGraphPatternFromGraphLiteralIsNull() => Missing(ValueMappings.GraphPatternFromGraphLiteral).Should().BeNull();

    [Fact]
    public void MissingDateTimeOffsetFromStringLiteralIsNull() => Missing(ValueMappings.DateTimeOffsetFromStringLiteral).Should().BeNull();

    [Fact]
    public void MissingToEnumIsNull() => Missing(ValueMappings.ToEnum<DayOfWeek>).Should().BeNull();

    [Fact]
    public void MissingEnumFromNameIsNull() => Missing(ValueMappings.EnumFromName<DayOfWeek>).Should().BeNull();

    [Fact]
    public void MissingEnumFromUriIsNull() => Missing(ValueMappings.EnumFromUri<DayOfWeek>("http://example.com/")).Should().BeNull();

    [Fact]
    public void ToEnumConverts()
    {
        var n = new LongNode(1).In(new Graph());

        ValueMappings.ToEnum<DayOfWeek>(n).Should().Be(DayOfWeek.Monday);
    }

    private static T? Missing<T>(ValueMapping<T> map)
    {
        var subject = new UriNode(new Uri("http://example.com/s")).In(new Graph());

        return subject.Singular("http://example.com/p", map);
    }

    class UnknownClass { }
}