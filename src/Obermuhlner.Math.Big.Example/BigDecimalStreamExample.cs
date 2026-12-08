using Obermuhlner.Math.Big.Stream;

namespace Obermuhlner.Math.Big.Example;

public class BigDecimalStreamExample
{

    public static void Main(string[] args)
    {
        var mathContext = MathContext.Decimal128;

        Console.WriteLine("Range [0, 10) step 1 (using BigDecimal as input parameters)");
        BigDecimalStream.Range(BigDecimal.ValueOf(0), BigDecimal.ValueOf(10), BigDecimal.One, mathContext)
            .ToList().ForEach(Console.WriteLine);
        Console.WriteLine();

        Console.WriteLine("Range [0, 12] step 3 (using long as input parameters)");
        BigDecimalStream.RangeClosed(0, 12, 3, mathContext)
            .ToList().ForEach(Console.WriteLine);
        Console.WriteLine();

        Console.WriteLine("Range [0, 10) step 3 (using double as input parameters)");
        BigDecimalStream.Range(0.0, 10.0, 3.0, mathContext)
            .ToList().ForEach(Console.WriteLine);
        Console.WriteLine();

        Console.WriteLine("Range [10, 0) step -1");
        BigDecimalStream.Range(10, 0, -1, mathContext)
            .ToList().ForEach(Console.WriteLine);
        Console.WriteLine();

        Console.WriteLine("Range [10, 0] step -1");
        BigDecimalStream.RangeClosed(10, 0, -1, mathContext)
            .ToList().ForEach(Console.WriteLine);
        Console.WriteLine();

        Console.WriteLine("Range [0, 10] step 1 parallel");
        BigDecimalStream.RangeClosed(0, 10, 1, mathContext)
            .AsParallel()
            .ToList().ForEach(Console.WriteLine);
        Console.WriteLine();

    }
}

