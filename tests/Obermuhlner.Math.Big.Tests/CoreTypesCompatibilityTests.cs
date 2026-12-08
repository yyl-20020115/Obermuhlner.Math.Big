using Xunit;

namespace Obermuhlner.Math.Big.Tests;

/// <summary>
/// Expected values generated from the original Java big-math library (precision 30).
/// Verifies BigRational, BigComplex, BigComplexMath and BigFloat parity.
/// </summary>
public class CoreTypesCompatibilityTests
{
    private static readonly MathContext MC = new(30);

    [Fact]
    public void BigRational_MatchesJava()
    {
        var r1 = BigRational.ValueOf(22, 7);
        var r2 = BigRational.ValueOf(3, 4);
        Assert.Equal("3.892857142857142857142857142857143", r1.Add(r2).ToString());
        Assert.Equal("2.392857142857142857142857142857143", r1.Subtract(r2).ToString());
        Assert.Equal("2.357142857142857142857142857142857", r1.Multiply(r2).ToString());
        Assert.Equal("4.190476190476190476190476190476190", r1.Divide(r2).ToString());
        Assert.Equal("3.142857142857142857142857142857143", r1.ToString());
    }

    [Fact]
    public void BigComplex_MatchesJava()
    {
        var c1 = BigComplex.ValueOf(new BigDecimal("3"), new BigDecimal("4"));
        var c2 = BigComplex.ValueOf(new BigDecimal("1"), new BigDecimal("2"));
        Assert.Equal("(4 + 6 i)", c1.Add(c2).ToString());
        Assert.Equal("(-5 + 10 i)", c1.Multiply(c2).ToString());
        Assert.Equal("(2.2 - 0.4 i)", c1.Divide(c2, MC).ToString());
        Assert.Equal("5.0", c1.Abs(MC).ToPlainString());
        Assert.Equal("(3 + 4 i)", c1.ToString());
    }

    [Fact]
    public void BigComplexMath_MatchesJava()
    {
        var c1 = BigComplex.ValueOf(new BigDecimal("3"), new BigDecimal("4"));
        Assert.Equal("(-13.1287830814621580803275551454 - 15.2007844630679545622034810233 i)", BigComplexMath.Exp(c1, MC).ToString());
        Assert.Equal("(3.85373803791937732161752894046 - 27.0168132580039344880975437550 i)", BigComplexMath.Sin(c1, MC).ToString());
    }

    [Fact]
    public void BigFloat_MatchesJava()
    {
        var ctx = BigFloat.CreateContext(MC);
        var f1 = ctx.ValueOf("1.5");
        var f2 = ctx.ValueOf("2");
        Assert.Equal("3.5", f1.Add(f2).ToString());
        Assert.Equal("3.0", f1.Multiply(f2).ToString());
        Assert.Equal("1.22474487139158904909864203735", BigFloat.Sqrt(f1).ToString());
        Assert.Equal("1.5", f1.ToString());
        Assert.Equal("3.14159265358979323846264338328", ctx.Pi().ToString());
    }
}
