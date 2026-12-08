using Xunit;

namespace Obermuhlner.Math.Big.Tests;

public class BigDecimalCompatibilityTests
{
    [Theory]
    [InlineData("10", "2", 7, "5")]
    [InlineData("1", "2", 7, "0.5")]
    [InlineData("1.00", "2", 7, "0.50")]
    [InlineData("1", "3", 7, "0.3333333")]
    [InlineData("2", "3", 7, "0.6666667")]
    [InlineData("1", "7", 16, "0.1428571428571429")]
    public void Divide_WithMathContext_MatchesJava(string a, string b, int precision, string expected)
    {
        var result = new BigDecimal(a).Divide(new BigDecimal(b), new MathContext(precision));
        Assert.Equal(expected, result.ToString());
    }

    [Theory]
    [InlineData("2", 7, "1.414214")]
    [InlineData("2", 20, "1.4142135623730950488")]
    [InlineData("0.25", 10, "0.5")]
    [InlineData("9", 5, "3")]
    public void Sqrt_WithMathContext_MatchesJava(string a, int precision, string expected)
    {
        var result = new BigDecimal(a).Sqrt(new MathContext(precision));
        Assert.Equal(expected, result.ToString());
    }

    [Theory]
    [InlineData("12345", 3, "1.23E+4")]
    [InlineData("12500", 3, "1.25E+4")]
    [InlineData("125", 2, "1.3E+2")]
    [InlineData("1.25", 2, "1.3")]
    public void Round_WithMathContext_MatchesJava(string a, int precision, string expected)
    {
        var result = new BigDecimal(a).Round(new MathContext(precision));
        Assert.Equal(expected, result.ToString());
    }

    [Theory]
    [InlineData("1.23", "0.01")]
    [InlineData("0", "1")]
    public void Ulp_MatchesJava(string a, string expected)
    {
        Assert.Equal(expected, new BigDecimal(a).Ulp().ToString());
    }

    [Theory]
    [InlineData("1.2300", "1.23")]
    [InlineData("100", "1E+2")]
    [InlineData("0.00100", "0.001")]
    public void StripTrailingZeros_MatchesJava(string a, string expected)
    {
        Assert.Equal(expected, new BigDecimal(a).StripTrailingZeros().ToString());
    }

    [Theory]
    [InlineData("1E+3", "1E+3")]
    [InlineData("1E-7", "1E-7")]
    [InlineData("0.001", "0.001")]
    [InlineData("123.456", "123.456")]
    public void ToString_MatchesJava(string input, string expected)
    {
        Assert.Equal(expected, new BigDecimal(input).ToString());
    }

    [Fact]
    public void Pow_WithMathContext_MatchesJava()
    {
        var result = new BigDecimal("2").Pow(10, MathContext.Decimal64);
        Assert.Equal("1024", result.ToString());
    }
}
