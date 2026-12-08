namespace Obermuhlner.Math.Big.Example;

/**
 * Example class for a fictive project that needs a specific precision in its calculations.
 */
public class HighPrecisionMath
{
    public static readonly MathContext MATH_CONTEXT = new (100);

    public static readonly BigDecimal PI = BigDecimalMath.Pi(MATH_CONTEXT);

    public static BigDecimal Pow(BigDecimal x, BigDecimal y) => BigDecimalMath.Pow(x, y, MATH_CONTEXT);

    public static BigDecimal Sin(BigDecimal x) => BigDecimalMath.Sin(x, MATH_CONTEXT);
}

