namespace Obermuhlner.Math.Big.Example;

/// <summary>
/// Prints function tables to compare System.Math and BigDecimalMath functions.
/// </summary>
public static class FunctionTable
{
    public static void Main(string[] args)
    {
        // PrintTableLog();
        // PrintTableLog10();
        // PrintTableExp();
        PrintTableSin();
        // PrintTableAsin();
        // PrintTableAcos();
        // PrintTableAtan();
    }

    public static void PrintTableLog()
    {
        var mathContext = new MathContext(20);
        PrintTable(0, 10, 0.1,
            ["BigDecimalMath.Log", "Math.Log"],
            [
                x => BigDecimalMath.Log(x, mathContext),
                x => BigDecimal.ValueOf(System.Math.Log(x.ToDouble()))
            ]);
    }

    public static void PrintTableLog10()
    {
        var mathContext = new MathContext(5);
        PrintTable(0, 100, 1,
            ["BigDecimalMath.Log10", "Math.Log10"],
            [
                x => BigDecimalMath.Log10(x, mathContext),
                x => BigDecimal.ValueOf(System.Math.Log10(x.ToDouble()))
            ]);
    }

    public static void PrintTableExp()
    {
        var mathContext = new MathContext(20);
        PrintTable(0, 10, 0.1,
            ["BigDecimalMath.Exp", "Math.Exp"],
            [
                x => BigDecimalMath.Exp(x, mathContext),
                x => BigDecimal.ValueOf(System.Math.Exp(x.ToDouble()))
            ]);
    }

    public static void PrintTableSin()
    {
        var mathContext = new MathContext(20);
        PrintTable(0, 10, 0.1,
            ["BigDecimalMath.Sin", "Math.Sin"],
            [
                x => BigDecimalMath.Sin(x, mathContext),
                x => BigDecimal.ValueOf(System.Math.Sin(x.ToDouble()))
            ]);
    }

    public static void PrintTableAsin()
    {
        var mathContext = new MathContext(20);
        PrintTable(-1, 1, 0.01,
            ["BigDecimalMath.Asin", "Math.Asin"],
            [
                x => BigDecimalMath.Asin(x, mathContext),
                x => BigDecimal.ValueOf(System.Math.Asin(x.ToDouble()))
            ]);
    }

    public static void PrintTableAcos()
    {
        var mathContext = new MathContext(20);
        PrintTable(-1, 1, 0.01,
            ["BigDecimalMath.Acos", "Math.Acos"],
            [
                x => BigDecimalMath.Acos(x, mathContext),
                x => BigDecimal.ValueOf(System.Math.Acos(x.ToDouble()))
            ]);
    }

    public static void PrintTableAtan()
    {
        var mathContext = new MathContext(20);
        PrintTable(-1, 1, 0.01,
            ["BigDecimalMath.Atan", "Math.Atan"],
            [
                x => BigDecimalMath.Atan(x, mathContext),
                x => BigDecimal.ValueOf(System.Math.Atan(x.ToDouble()))
            ]);
    }

    private static void PrintTable(double startX, double endX, double deltaX,
        List<string> names, List<Func<BigDecimal, BigDecimal>> functions)
    {
        PrintTable(BigDecimal.ValueOf(startX), BigDecimal.ValueOf(endX), BigDecimal.ValueOf(deltaX), names, functions);
    }

    private static void PrintTable(BigDecimal startX, BigDecimal endX, BigDecimal deltaX,
        List<string> names, List<Func<BigDecimal, BigDecimal>> functions)
    {
        // print names
        Console.Write("{0,10}", "x");
        foreach (var name in names)
            Console.Write(",{0,30}", name);
        Console.WriteLine();

        // print types
        Console.Write("{0,10}", "number");
        foreach (var name in names)
            Console.Write(",{0,30}", "number");
        Console.WriteLine();

        // print values
        for (var x = startX; x.CompareTo(endX) <= 0; x = x.Add(deltaX))
        {
            Console.Write("{0,10}", x);
            foreach (var function in functions)
            {
                try
                {
                    var y = function(x);
                    Console.Write(",{0,30}", y);
                }
                catch (Exception)
                {
                    Console.Write(",{0,30}", "NaN");
                    // ignore
                }
            }
            Console.WriteLine();
        }
    }
}
