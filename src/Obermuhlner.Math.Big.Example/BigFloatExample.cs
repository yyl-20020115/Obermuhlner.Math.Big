namespace Obermuhlner.Math.Big.Example;

public class BigFloatExample
{

    public static void Main(string[] args)
    {
        ExamplePi();
    }

    private static void ExamplePi()
    {
        Console.WriteLine(PiChudnovski(100));
    }

    private static BigFloat PiChudnovski(int precision)
    {
        var context = BigFloat.CreateContext(precision + 10);

        var valueDivisor = context.ValueOf(640320).Pow(3).Divide(24);

        var sumA = context.ValueOf(1);
        var sumB = context.ValueOf(0);

        var a = context.ValueOf(1);
        var dividendTerm1 = context.ValueOf(5); // -(6*k - 5)
        var dividendTerm2 = context.ValueOf(-1); // 2*k - 1
        var dividendTerm3 = context.ValueOf(-1); // 6*k - 1

        long iterationCount = (context.Precision + 13) / 14;
        for (long k = 1; k <= iterationCount; k++)
        {
            var valueK = context.ValueOf(k);
            dividendTerm1 = dividendTerm1.Add(-6);
            dividendTerm2 = dividendTerm2.Add(2);
            dividendTerm3 = dividendTerm3.Add(6);

            var dividend = dividendTerm1.Multiply(dividendTerm2).Multiply(dividendTerm3);
            var kPower3 = valueK.Pow(3);
            var divisor = kPower3.Multiply(valueDivisor);
            a = a.Multiply(dividend).Divide(divisor);
            var b = valueK.Multiply(a);

            sumA = sumA.Add(a);
            sumB = sumB.Add(b);
        }

        var factor = BigFloat.Sqrt(context.ValueOf(10005)).Multiply(426880);
        var pi = factor.Divide(sumA.Multiply(13591409).Add(sumB.Multiply(545140134)));

        return BigFloat.CreateContext(precision).ValueOf(pi);
    }
}

