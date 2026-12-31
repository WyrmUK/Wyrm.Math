using Shouldly;
using System.Globalization;
using System.Text;
using Wyrm.Math.ComplexNumbers;

namespace Wyrm.Math.UnitTests.ComplexNumbers;

public class GeneralComplexNumberDecimalSpanTests
{
    [Fact]
    public void TryFormat_Should_Respect_Format_Provider_And_Destination_Size()
    {
        var number = new GeneralComplexNumberDecimal(1.25M, -3.5M);
        var provider = new NumberFormatInfo { NumberDecimalSeparator = "٫" };
        var expected = number.ToString("F2", provider);
        var chars = new char[expected.Length];
        var bytes = new byte[Encoding.UTF8.GetByteCount(expected)];

        ISpanFormattable text = number;
        text.TryFormat(chars, out var charsWritten, "F2", provider).ShouldBeTrue();
        charsWritten.ShouldBe(chars.Length);
        new string(chars).ShouldBe(expected);
        text.TryFormat(chars.AsSpan(1), out charsWritten, "F2", provider).ShouldBeFalse();
        charsWritten.ShouldBe(0);

        IUtf8SpanFormattable utf8 = number;
        utf8.TryFormat(bytes, out var bytesWritten, "F2", provider).ShouldBeTrue();
        bytesWritten.ShouldBe(bytes.Length);
        Encoding.UTF8.GetString(bytes).ShouldBe(expected);
        GeneralComplexNumberDecimal.Parse(bytes, provider).ShouldBe(number);
        utf8.TryFormat(bytes.AsSpan(1), out bytesWritten, "F2", provider).ShouldBeFalse();
        bytesWritten.ShouldBe(0);
    }

    [Fact]
    public void TryParse_Utf8_Should_Handle_Real_Imaginary_And_Complex_Values()
    {
        GeneralComplexNumberDecimal.TryParse("2"u8, CultureInfo.InvariantCulture, out var real).ShouldBeTrue();
        real.ShouldBe(new GeneralComplexNumberDecimal(2M, 0M));
        GeneralComplexNumberDecimal.TryParse("-2.5i"u8, CultureInfo.InvariantCulture, out var imaginary).ShouldBeTrue();
        imaginary.ShouldBe(new GeneralComplexNumberDecimal(0M, -2.5M));
        GeneralComplexNumberDecimal.TryParse("(1+2i)"u8, CultureInfo.InvariantCulture, out var complex).ShouldBeTrue();
        complex.ShouldBe(new GeneralComplexNumberDecimal(1M, 2M));
    }

    [Fact]
    public void TryParse_Utf8_Should_Reject_Invalid_Input()
    {
        GeneralComplexNumberDecimal.TryParse(new byte[] { 0xff }, null, out _).ShouldBeFalse();
        GeneralComplexNumberDecimal.TryParse("i"u8, null, out _).ShouldBeFalse();
        GeneralComplexNumberDecimal.TryParse("(1+)"u8, null, out _).ShouldBeFalse();
        Should.Throw<FormatException>(() => GeneralComplexNumberDecimal.Parse("i"u8, null));
    }
}
