using System;

class Program
{
    static void Main()
    {
        double[] data = { 115, 182, 191, 31, 196, 1099, 5, 172, 10, 179,
                           83, 21, 20, 21, 186, 177, 195, 193, 188, 199,
                           62, 109, 105, 183, 110 };

        int n = data.Length;

        double sum = 0;
        for (int i = 0; i < n; i++)
            sum += data[i];
        double mean = sum / n;

        double sumSq = 0;
        for (int i = 0; i < n; i++)
            sumSq += (data[i] - mean) * (data[i] - mean);
        double std = Math.Sqrt(sumSq / n);

        double[] s = (double[])data.Clone();
        Array.Sort(s);
        double q1 = s[n / 4];
        double q3 = s[3 * n / 4];
        double iqr = q3 - q1;
        double lower = q1 - 1.5 * iqr;
        double upper = q3 + 1.5 * iqr;

        Console.WriteLine("Mean = " + mean.ToString("F2"));
        Console.WriteLine("Std  = " + std.ToString("F2"));
        Console.WriteLine("Q1=" + q1 + "  Q3=" + q3 + "  IQR=" + iqr);
        Console.WriteLine("Lower Fence=" + lower + "  Upper Fence=" + upper);
        Console.WriteLine("{0,-8} {1,-8} {2}", "Value", "Z-Score", "Result");


        for (int i = 0; i < n; i++)
        {
            double z = (data[i] - mean) / std;
            bool outlier = Math.Abs(z) > 3 || data[i] < lower || data[i] > upper;
            Console.WriteLine("{0,-8} {1,-8} {2}",
                data[i], z.ToString("F2"), outlier ? "OUTLIER" : "Normal");
        }

    }
}