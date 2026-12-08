using Obermuhlner.Math.Big.Stream;

namespace Obermuhlner.Math.Big.Example;

/// <summary>
/// Demonstrates the DefaultBigDecimalMath API, including local math contexts
/// (thread-local precision) and Chudnovsky pi computation.
/// </summary>
public static class DefaultBigDecimalMathExample
{
    public static void Main(string[] args)
    {
        RunDefaultExample();
        RunCreateLocalMathContextExample();
        RunWithLocalMathContextExample();
        RunWithLocalMathContextCompactExample();
        RunWithLocalMathContextParallelBadExample();
        RunWithLocalMathContextParallelGoodExample();
        RunPiChudnovskyExample();
    }

    private static void RunDefaultExample()
    {
        Console.WriteLine("Pi[default]: " + DefaultBigDecimalMath.Pi());
    }

    private static void RunPiChudnovskyExample()
    {
        DefaultBigDecimalMath.WithLocalMathContext(10, () =>
        {
            Console.WriteLine("Pi[" + DefaultBigDecimalMath.GetCurrentMathContext().Precision + "]: " + PiChudnovsky());
            Console.WriteLine("Pi[" + DefaultBigDecimalMath.GetCurrentMathContext().Precision + "]: " + PiChudnovskyMixedArithmetic());
        });
        DefaultBigDecimalMath.WithLocalMathContext(1000, () =>
        {
            Console.WriteLine("Pi[" + DefaultBigDecimalMath.GetCurrentMathContext().Precision + "]: " + PiChudnovsky());
            Console.WriteLine("Pi[" + DefaultBigDecimalMath.GetCurrentMathContext().Precision + "]: " + PiChudnovskyMixedArithmetic());
        });
    }

    private static BigDecimal PiChudnovsky()
    {
        var value24 = BigDecimal.ValueOf(24);
        var value640320 = BigDecimal.ValueOf(640320);
        var value13591409 = BigDecimal.ValueOf(13591409);
        var value545140134 = BigDecimal.ValueOf(545140134);
        var valueDivisor = DefaultBigDecimalMath.Divide(DefaultBigDecimalMath.Pow(value640320, 3), value24);

        var sumA = BigDecimal.One;
        var sumB = BigDecimal.Zero;
        var a = BigDecimal.One;
        long dividendTerm1 = 5;  // -(6*k - 5)
        long dividendTerm2 = -1; // 2*k - 1
        long dividendTerm3 = -1; // 6*k - 1

        long iterationCount = (DefaultBigDecimalMath.GetCurrentMathContext().Precision + 13) / 14;
        for (long k = 1; k <= iterationCount; k++)
        {
            var valueK = BigDecimal.ValueOf(k);
            dividendTerm1 += -6;
            dividendTerm2 += 2;
            dividendTerm3 += 6;
            var dividend = DefaultBigDecimalMath.Multiply(
                DefaultBigDecimalMath.Multiply(BigDecimal.ValueOf(dividendTerm1), BigDecimal.ValueOf(dividendTerm2)),
                BigDecimal.ValueOf(dividendTerm3));
            var kPower3 = DefaultBigDecimalMath.Pow(valueK, 3);
            var divisor = DefaultBigDecimalMath.Multiply(kPower3, valueDivisor);
            a = DefaultBigDecimalMath.Divide(DefaultBigDecimalMath.Multiply(a, dividend), divisor);
            var b = DefaultBigDecimalMath.Multiply(valueK, a);

            sumA = DefaultBigDecimalMath.Add(sumA, a);
            sumB = DefaultBigDecimalMath.Add(sumB, b);
        }

        var value426880 = BigDecimal.ValueOf(426880);
        var value10005 = BigDecimal.ValueOf(10005);
        var factor = DefaultBigDecimalMath.Multiply(value426880, DefaultBigDecimalMath.Sqrt(value10005));
        return DefaultBigDecimalMath.Divide(
            factor,
            DefaultBigDecimalMath.Add(
                DefaultBigDecimalMath.Multiply(value13591409, sumA),
                DefaultBigDecimalMath.Multiply(value545140134, sumB)));
    }

    private static BigDecimal PiChudnovskyMixedArithmetic()
    {
        var value24 = BigDecimal.ValueOf(24);
        var value640320 = BigDecimal.ValueOf(640320);
        var value13591409 = BigDecimal.ValueOf(13591409);
        var value545140134 = BigDecimal.ValueOf(545140134);
        var valueDivisor = DefaultBigDecimalMath.Pow(value640320, 3).Divide(value24, DefaultBigDecimalMath.GetCurrentMathContext());

        var sumA = BigDecimal.One;
        var sumB = BigDecimal.Zero;
        var a = BigDecimal.One;
        long dividendTerm1 = 5;
        long dividendTerm2 = -1;
        long dividendTerm3 = -1;

        long iterationCount = (DefaultBigDecimalMath.GetCurrentMathContext().Precision + 13) / 14;
        for (long k = 1; k <= iterationCount; k++)
        {
            var valueK = BigDecimal.ValueOf(k);
            dividendTerm1 += -6;
            dividendTerm2 += 2;
            dividendTerm3 += 6;
            var dividend = BigDecimal.ValueOf(dividendTerm1)
                .Multiply(BigDecimal.ValueOf(dividendTerm2))
                .Multiply(BigDecimal.ValueOf(dividendTerm3));
            var kPower3 = DefaultBigDecimalMath.Pow(valueK, 3);
            var divisor = kPower3.Multiply(valueDivisor);
            a = a.Multiply(dividend).Divide(divisor, DefaultBigDecimalMath.GetCurrentMathContext());
            var b = valueK.Multiply(a);

            sumA = sumA.Add(a);
            sumB = sumB.Add(b);
        }

        var value426880 = BigDecimal.ValueOf(426880);
        var value10005 = BigDecimal.ValueOf(10005);
        var factor = value426880.Multiply(DefaultBigDecimalMath.Sqrt(value10005));
        return factor.Divide(
            value13591409.Multiply(sumA).Add(value545140134.Multiply(sumB)),
            DefaultBigDecimalMath.GetCurrentMathContext());
    }

    private static void RunCreateLocalMathContextExample()
    {
        Console.WriteLine("Pi[default]: " + DefaultBigDecimalMath.Pi());
        using (var context = DefaultBigDecimalMath.CreateLocalMathContext(5))
        {
            Console.WriteLine("Pi[5]: " + DefaultBigDecimalMath.Pi());
            using (var context2 = DefaultBigDecimalMath.CreateLocalMathContext(10))
            {
                Console.WriteLine("Pi[10]: " + DefaultBigDecimalMath.Pi());
            }
            Console.WriteLine("Pi[5]: " + DefaultBigDecimalMath.Pi());
        }
        Console.WriteLine("Pi[default]: " + DefaultBigDecimalMath.Pi());
    }

    private static void RunWithLocalMathContextExample()
    {
        Console.WriteLine("Pi[default]: " + DefaultBigDecimalMath.Pi());
        DefaultBigDecimalMath.WithLocalMathContext(5, () =>
        {
            Console.WriteLine("Pi[5]: " + DefaultBigDecimalMath.Pi());
            DefaultBigDecimalMath.WithLocalMathContext(10, () =>
            {
                Console.WriteLine("Pi[10]: " + DefaultBigDecimalMath.Pi());
            });
            Console.WriteLine("Pi[5]: " + DefaultBigDecimalMath.Pi());
        });
        Console.WriteLine("Pi[default]: " + DefaultBigDecimalMath.Pi());
    }

    private static void RunWithLocalMathContextCompactExample()
    {
        Console.WriteLine("Pi[default]: " + DefaultBigDecimalMath.Pi());
        DefaultBigDecimalMath.WithLocalMathContext(5, () =>
        {
            Console.WriteLine("Pi[5]: " + DefaultBigDecimalMath.Pi());
            DefaultBigDecimalMath.WithLocalMathContext(10, () =>
            {
                Console.WriteLine("Pi[10]: " + DefaultBigDecimalMath.Pi());
            });
            Console.WriteLine("Pi[5]: " + DefaultBigDecimalMath.Pi());
        });
        Console.WriteLine("Pi[default]: " + DefaultBigDecimalMath.Pi());
    }

    private static void RunWithLocalMathContextParallelBadExample()
    {
        DefaultBigDecimalMath.WithLocalMathContext(5, () =>
        {
            foreach (var b in BigDecimalStream.Range(0.0, 1.0, 0.01, DefaultBigDecimalMath.GetCurrentMathContext())
                .Select(x => DefaultBigDecimalMath.Cos(x)))
            {
                Console.WriteLine("sequential " + Thread.CurrentThread.Name + " [5]: " + b);
            }

            foreach (var b in BigDecimalStream.Range(0.0, 1.0, 0.01, DefaultBigDecimalMath.GetCurrentMathContext())
                .AsParallel()
                .Select(x => DefaultBigDecimalMath.Cos(x)))
            {
                Console.WriteLine("parallel " + Thread.CurrentThread.Name + " [?]: " + b);
            }
        });
    }

    private static void RunWithLocalMathContextParallelGoodExample()
    {
        using var context = DefaultBigDecimalMath.CreateLocalMathContext(5);
        foreach (var b in BigDecimalStream.Range(0.0, 1.0, 0.01, DefaultBigDecimalMath.GetCurrentMathContext())
            .Select(x => DefaultBigDecimalMath.Cos(x)))
        {
            Console.WriteLine("sequential " + Thread.CurrentThread.Name + " [5]: " + b);
        }

        foreach (var b in BigDecimalStream.Range(0.0, 1.0, 0.01, DefaultBigDecimalMath.GetCurrentMathContext())
            .AsParallel()
            .Select(x =>
            {
                using var context2 = DefaultBigDecimalMath.CreateLocalMathContext(5);
                return DefaultBigDecimalMath.Cos(x);
            }))
        {
            Console.WriteLine("parallel " + Thread.CurrentThread.Name + " [5]: " + b);
        }
    }
}
