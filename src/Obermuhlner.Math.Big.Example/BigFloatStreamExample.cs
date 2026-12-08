using Obermuhlner.Math.Big.Stream;

namespace Obermuhlner.Math.Big.Example;

public class BigFloatStreamExample
{

    public static void Main(string[] args)
    {
        var context = BigFloat.CreateContext(20);

        Console.WriteLine("Range [0, 10) step 1 (using BigDecimal as input parameters)");
        BigFloatStream.Range(context.ValueOf(0), context.ValueOf(10), context.ValueOf(1))
            .ToList().ForEach(Console.WriteLine);
        Console.WriteLine();

        Console.WriteLine("Range [0, 12] step 3 (using long as input parameters)");
        BigFloatStream.RangeClosed(0, 12, 3, context)
            .ToList().ForEach(Console.WriteLine);
        Console.WriteLine();

        Console.WriteLine("Range [0, 12] step 3 (using double as input parameters)");
        BigFloatStream.RangeClosed(0.0, 12.0, 3.0, context)
            .ToList().ForEach(Console.WriteLine);
        Console.WriteLine();

        Console.WriteLine("Range [10, 0) step -1");
        BigFloatStream.Range(10, 0, -1, context)
            .ToList().ForEach(Console.WriteLine);
        Console.WriteLine();

        Console.WriteLine("Range [10, 0] step -1");
        BigFloatStream.RangeClosed(10, 0, -1, context)
            .ToList().ForEach(Console.WriteLine);
        Console.WriteLine();

        Console.WriteLine("Range [0, 10] step 1 parallel");
        BigFloatStream.RangeClosed(0, 10, 1, context)
            .AsParallel()
            .ToList().ForEach(Console.WriteLine);
        Console.WriteLine();
    }
}

