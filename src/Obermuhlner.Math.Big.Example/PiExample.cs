namespace Obermuhlner.Math.Big.Example;

/**
 * This example shows how to calculate pi with different precisions.
 */
public class PiExample
{

    public static void Main(string[] args)
    {
        for (int precision = 1; precision < 2000; precision++)
        {
            var mathContext = new MathContext(precision);
            var pi = BigDecimalMath.Pi(mathContext);
            Console.WriteLine($"{precision} : {pi}\n");
        }
    }
}

