namespace Obermuhlner.Math.Big.Example;

public class BernoulliTable
{
    public static void Main(string[] args)
    {
        PrintBernoulliTableSimple(500);
    }

    private static void PrintBernoulliTableSimple(int n)
    {
        Console.WriteLine("{0,-3},{1}", "N", "Bernoulli");
        for (int i = 0; i < n; i++)
        {
            var b = BigRational.Bernoulli(i).Reduce();
            Console.WriteLine("{0,-3},{1}", i, b.ToRationalString());
        }
    }

    private static void PrintBernoulliTableHtml(int n)
    {
        Console.WriteLine("<table>");
        Console.WriteLine("<thead>");
        Console.WriteLine("<th>N</th>");
        Console.WriteLine("<th>Bernoulli object</th>");
        Console.WriteLine("</thead>");
        for (int i = 0; i < n; i++)
        {
            var b = BigRational.Bernoulli(i).Reduce();
            Console.WriteLine("<tr>");
            Console.WriteLine($"<td>{i,-3}</td>");
            Console.WriteLine($"<td>{b.ToRationalString(),-50}</td>");
            Console.WriteLine("</tr>");
        }
        Console.WriteLine("</table>");
    }

    private static void PrintBernoulliTableHtml2(int n)
    {
        Console.WriteLine("<table>");
        Console.WriteLine("<thead>");
        Console.WriteLine("<th>N</th>");
        Console.WriteLine("<th>Bernoulli object</th>");
        Console.WriteLine("</thead>");
        for (int i = 0; i < n; i++)
        {
            var b = BigRational.Bernoulli(i).Reduce();
            Console.WriteLine("<tr>");
            Console.WriteLine($"<td style=\"vertical-align: middle\">B<sub>{i}</sub>&nbsp;=</td>");
            Console.WriteLine("<td>");

            Console.WriteLine("<span style=\"display: block; text-align: center; vertical-align: middle\">");
            if (b.IsInteger)
            {
                Console.WriteLine($"{b}");
            }
            else
            {
                Console.WriteLine("<span style=\"border-bottom:solid 1px black;\">&nbsp;{0}&nbsp;", b.NumeratorBigInteger);
                Console.WriteLine("</span><br>");
                Console.WriteLine($"<span>&nbsp;{b.DenominatorBigInteger}&nbsp;");
                Console.WriteLine("</span>");
            }
            Console.WriteLine("</span>");

            Console.WriteLine("</td>");
            Console.WriteLine("</tr>");
        }
        Console.WriteLine("</table>");
    }
}

