namespace Obermuhlner.Math.Big.Example;

public class BigDecimalMathExample
{
    public static void Main(string[] args)
    {
        ExampleForDocu();

        ExampleForJavaDoc_roundTrailingZeroes();
    }

    public static void ExampleForDocu()
    {
        var mathContext = new MathContext(100);

        Console.WriteLine("All calculations with a precision of " + mathContext.Precision + " digits.");
        Console.WriteLine();
        Console.WriteLine("Advanced functions:");
        Console.WriteLine("  sqrt(2)        = " + BigDecimalMath.Sqrt(BigDecimal.ValueOf(2), mathContext));
        Console.WriteLine("  root(2, 3)     = " + BigDecimalMath.Root(BigDecimal.ValueOf(2), BigDecimal.ValueOf(3), mathContext));
        Console.WriteLine("  pow(2, 3)      = " + BigDecimalMath.Pow(BigDecimal.ValueOf(2), BigDecimal.ValueOf(3), mathContext));
        Console.WriteLine("  pow(2.1, 3.4)  = " + BigDecimalMath.Pow(BigDecimal.ValueOf(2.1), BigDecimal.ValueOf(3.4), mathContext));
        Console.WriteLine("  log(2)         = " + BigDecimalMath.Log(BigDecimal.ValueOf(2), mathContext));
        Console.WriteLine("  log2(2)        = " + BigDecimalMath.Log2(BigDecimal.ValueOf(2), mathContext));
        Console.WriteLine("  log10(2)       = " + BigDecimalMath.Log10(BigDecimal.ValueOf(2), mathContext));
        Console.WriteLine("  exp(2)         = " + BigDecimalMath.Exp(BigDecimal.ValueOf(2), mathContext));
        Console.WriteLine("  sin(2)         = " + BigDecimalMath.Sin(BigDecimal.ValueOf(2), mathContext));
        Console.WriteLine("  cos(2)         = " + BigDecimalMath.Cos(BigDecimal.ValueOf(2), mathContext));
        Console.WriteLine("  tan(2)         = " + BigDecimalMath.Tan(BigDecimal.ValueOf(2), mathContext));
        Console.WriteLine("  cot(2)         = " + BigDecimalMath.Cot(BigDecimal.ValueOf(2), mathContext));
        Console.WriteLine("  asin(0.1)      = " + BigDecimalMath.Asin(BigDecimal.ValueOf(0.1), mathContext));
        Console.WriteLine("  acos(0.1)      = " + BigDecimalMath.Acos(BigDecimal.ValueOf(0.1), mathContext));
        Console.WriteLine("  atan(0.1)      = " + BigDecimalMath.Atan(BigDecimal.ValueOf(0.1), mathContext));
        Console.WriteLine("  acot(0.1)      = " + BigDecimalMath.Acot(BigDecimal.ValueOf(0.1), mathContext));
        Console.WriteLine("  sinh(2)        = " + BigDecimalMath.Sinh(BigDecimal.ValueOf(2), mathContext));
        Console.WriteLine("  cosh(2)        = " + BigDecimalMath.Cosh(BigDecimal.ValueOf(2), mathContext));
        Console.WriteLine("  tanh(2)        = " + BigDecimalMath.Tanh(BigDecimal.ValueOf(2), mathContext));
        Console.WriteLine("  asinh(0.1)     = " + BigDecimalMath.Asinh(BigDecimal.ValueOf(0.1), mathContext));
        Console.WriteLine("  acosh(2)       = " + BigDecimalMath.Acosh(BigDecimal.ValueOf(2), mathContext));
        Console.WriteLine("  atanh(0.1)     = " + BigDecimalMath.Atanh(BigDecimal.ValueOf(0.1), mathContext));
        Console.WriteLine("  factorial(6)   = " + BigDecimalMath.Factorial(6));
        Console.WriteLine();
        Console.WriteLine("Constants:");
        Console.WriteLine("  pi             = " + BigDecimalMath.Pi(mathContext));
        Console.WriteLine("  e              = " + BigDecimalMath.E(mathContext));
        Console.WriteLine();
        Console.WriteLine("Useful BigDecimal methods:");
        Console.WriteLine("  mantissa(1.456E99)      = " + BigDecimalMath.Mantissa(BigDecimal.ValueOf(1.456E99)));
        Console.WriteLine("  exponent(1.456E99)      = " + BigDecimalMath.Exponent(BigDecimal.ValueOf(1.456E99)));
        Console.WriteLine("  integralPart(123.456)   = " + BigDecimalMath.IntegralPart(BigDecimal.ValueOf(123.456)));
        Console.WriteLine("  fractionalPart(123.456) = " + BigDecimalMath.FractionalPart(BigDecimal.ValueOf(123.456)));
        Console.WriteLine("  isIntValue(123)         = " + BigDecimalMath.IsIntValue(BigDecimal.ValueOf(123)));
        Console.WriteLine("  isIntValue(123.456)     = " + BigDecimalMath.IsIntValue(BigDecimal.ValueOf(123.456)));
    }

    private static void ExampleForJavaDoc_roundTrailingZeroes()
    {
        var mc = new MathContext(5);
        Console.WriteLine(BigDecimalMath.RoundWithTrailingZeroes(new BigDecimal("1.234567"), mc));    // 1.2346
        Console.WriteLine(BigDecimalMath.RoundWithTrailingZeroes(new BigDecimal("123.4567"), mc));    // 123.46
        Console.WriteLine(BigDecimalMath.RoundWithTrailingZeroes(new BigDecimal("0.001234567"), mc)); // 0.0012346
        Console.WriteLine(BigDecimalMath.RoundWithTrailingZeroes(new BigDecimal("1.23"), mc));        // 1.2300
        Console.WriteLine(BigDecimalMath.RoundWithTrailingZeroes(new BigDecimal("1.230000"), mc));    // 1.2300
        Console.WriteLine(BigDecimalMath.RoundWithTrailingZeroes(new BigDecimal("0.00123"), mc));     // 0.0012300
        Console.WriteLine(BigDecimalMath.RoundWithTrailingZeroes(new BigDecimal("0"), mc));           // 0.0000
        Console.WriteLine(BigDecimalMath.RoundWithTrailingZeroes(new BigDecimal("0.00000000"), mc));  // 0.0000
    }
}

