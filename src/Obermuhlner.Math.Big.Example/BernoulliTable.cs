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
            BigRational b = BigRational.Bernoulli(i).Reduce();
            Console.WriteLine("{0,-3},{1}", i, b.ToRationalString());
        }
    }

    private static void PrintBernoulliTableHtml(int n)
    {
        Console.Write("<table>\n");

        Console.Write("<thead>\n");
        Console.Write("<th>N</th>");
        Console.Write("<th>Bernoulli object</th>\n");
        Console.Write("</thead>\n");
        for (int i = 0; i < n; i++)
        {
            BigRational b = BigRational.Bernoulli(i).Reduce();
            Console.Write("<tr>");
            Console.WriteLine("<td>{0,-3}</td>", i);
            Console.WriteLine("<td>{0,-50}</td>", b.ToRationalString());
            Console.Write("</tr>\n");
        }
        Console.Write("</table>\n");
    }

    private static void PrintBernoulliTableHtml2(int n)
    {
        Console.Write("<table>\n");

        Console.Write("</thead>\n");
        for (int i = 0; i < n; i++)
        {
            BigRational b = BigRational.Bernoulli(i).Reduce();
            Console.Write("<tr>");
            Console.WriteLine("<td style=\"vertical-align: middle\">B<sub>{0}</sub>&nbsp;=</td>", i);
            Console.Write("<td>\n");

            Console.Write("<span style=\"display: block; text-align: center; vertical-align: middle\">\n");
            if (b.IsInteger)
            {
                Console.Write("{0}", b);
            }
            else
            {
                Console.Write("<span style=\"border-bottom:solid 1px black;\">&nbsp;{0}&nbsp;", b.NumeratorBigInteger);
                Console.Write("</span><br>\n");
                Console.Write("<span>&nbsp;{0}&nbsp;", b.DenominatorBigInteger);
                Console.Write("</span>\n");
            }
            Console.Write("</span>\n");

            Console.Write("<td/>\n");
            Console.Write("</tr>\n");
        }
        Console.Write("</table>\n");
    }
}

