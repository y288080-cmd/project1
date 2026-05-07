using System;
using System.Linq;

class Stats
{
    static double[] d = { 115, 182, 191, 31, 196, 1099, 5, 172, 10, 179, 83, 21, 20, 21, 186, 177, 195, 193, 188, 199, 62, 109, 105, 183, 110 };

    static void Main()
    {
        double[] s = d.OrderBy(x => x).ToArray();
        int n = d.Length;
        double mean = d.Average();
        double variance = d.Average(x => Math.Pow(x - mean, 2));

        Console.WriteLine($"n       = {n}");
        Console.WriteLine($"Mean    = {mean:F4}");
        Console.WriteLine($"Mode    = {Mode()}");
        Console.WriteLine($"Median  = {P(s, 50):F4}");
        Console.WriteLine($"Var     = {variance:F4}");
        Console.WriteLine($"P20     = {P(s, 20):F4}");
        Console.WriteLine($"P50     = {P(s, 50):F4}");
        Console.WriteLine($"Q1      = {P(s, 25):F4}");
        Console.WriteLine($"Q2      = {P(s, 50):F4}");
        Console.WriteLine($"Q3      = {P(s, 75):F4}");
        Console.WriteLine($"Range   = {s[n - 1] - s[0]:F4}");
        Console.WriteLine($"IQR     = {P(s, 75) - P(s, 25):F4}");
        Console.WriteLine($"StdDev  = {Math.Sqrt(variance):F4}");
        Console.WriteLine($"SumDev  = {d.Sum(x => x - mean):F4}");
    }

    static double P(double[] s, double p)
    {
        double r = p / 100.0 * (s.Length - 1);
        int lo = (int)r;
        return s[lo] + (r - lo) * (s[(int)Math.Ceiling(r)] - s[lo]);
    }

    static string Mode()
    {
        var f = d.GroupBy(x => x).OrderByDescending(g => g.Count());
        int max = f.First().Count();
        if (max == 1) return "No mode";
        return string.Join(", ", f.Where(g => g.Count() == max).Select(g => g.Key));
    }
}
