using System;

class Program
{
    static void Main()
    {
        double[] numbers = { 115, 182, 191, 31, 196, 1099, 5, 172, 10, 179,
                              83, 21, 20, 21, 186, 177, 195, 193, 188, 199,
                              62, 109, 105, 183, 110 };

        int n = numbers.Length;

        double[] sorted = new double[n];
        for (int i = 0; i < n; i++)
            sorted[i] = numbers[i];

        for (int i = 0; i < n - 1; i++)
        {
            for (int j = 0; j < n - i - 1; j++)
            {
                if (sorted[j] > sorted[j + 1])
                {
                    double temp = sorted[j];
                    sorted[j] = sorted[j + 1];
                    sorted[j + 1] = temp;
                }
            }
        }

        //  Mean
        double sum = 0;
        foreach (double x in numbers)
            sum += x;

        double mean = sum / n;

        // Mode
        double mode = numbers[0];
        int maxCount = 0;

        foreach (double x in numbers)
        {
            int count = 0;
            foreach (double y in numbers)
            {
                if (y == x)
                    count++;
            }
            if (count > maxCount)
            {
                maxCount = count;
                mode = x;
            }
        }

        //  Median
        double median;
        if (n % 2 == 0)
            median = (sorted[n / 2 - 1] + sorted[n / 2]) / 2.0;
        else
            median = sorted[n / 2];

        // Variance
        double sumDiff = 0;
        foreach (double x in numbers)
            sumDiff += (x - mean) * (x - mean);

        double variance = sumDiff / n;

        // P20
        double p20index = (20.0 / 100.0) * n;
        double p20;
        int lo20 = (int)Math.Floor(p20index);
        int hi20 = lo20 + 1;
        double frac20 = p20index - lo20;
        if (frac20 == 0)
            p20 = sorted[lo20];
        else if (hi20 >= n)
            p20 = sorted[n - 1];
        else
            p20 = sorted[lo20] + frac20 * (sorted[hi20] - sorted[lo20]);

        // P50
        double p50index = (50.0 / 100.0) * n;
        double p50;
        int lo50 = (int)Math.Floor(p50index);
        int hi50 = lo50 + 1;
        double frac50 = p50index - lo50;
        if (frac50 == 0)
            p50 = sorted[lo50];
        else if (hi50 >= n)
            p50 = sorted[n - 1];
        else
            p50 = sorted[lo50] + frac50 * (sorted[hi50] - sorted[lo50]);

        // Third Quartile 
        double q3index = (75.0 / 100.0) * n;
        double q3;
        int lo75 = (int)Math.Floor(q3index);
        int hi75 = lo75 + 1;
        double frac75 = q3index - lo75;
        if (frac75 == 0)
            q3 = sorted[lo75];
        else if (hi75 >= n)
            q3 = sorted[n - 1];
        else
            q3 = sorted[lo75] + frac75 * (sorted[hi75] - sorted[lo75]);

        // Second Quartile 
        double q2 = median;

        // First Quartile 
        double q1index = (25.0 / 100.0) * n;
        double q1;
        int lo25 = (int)Math.Floor(q1index);
        int hi25 = lo25 + 1;
        double frac25 = q1index - lo25;
        if (frac25 == 0)
            q1 = sorted[lo25];
        else if (hi25 >= n)
            q1 = sorted[n - 1];
        else
            q1 = sorted[lo25] + frac25 * (sorted[hi25] - sorted[lo25]);

        // Range
        double range = sorted[n - 1] - sorted[0];

        // Interquartile Range
        double iqr = q3 - q1;

        // Standard Deviation
        double stdDev = Math.Sqrt(variance);

        // Summation of Deviations
        double sumDeviations = 0;
        foreach (double x in numbers)
            sumDeviations += x - mean;


        Console.WriteLine("  Mean = " + Math.Round(mean, 4));
        Console.WriteLine("  Mode = " + mode);
        Console.WriteLine("  Median = " + Math.Round(median, 4));
        Console.WriteLine("  Variance = " + Math.Round(variance, 4));
        Console.WriteLine("  P20  = " + Math.Round(p20, 4));
        Console.WriteLine("  P50 = " + Math.Round(p50, 4));
        Console.WriteLine(" Third Quartile = " + Math.Round(q3, 4));
        Console.WriteLine(" Second Quartile  = " + Math.Round(q2, 4));
        Console.WriteLine(" First Quartile = " + Math.Round(q1, 4));
        Console.WriteLine(" Range= " + Math.Round(range, 4));
        Console.WriteLine(" Interquartile Range  = " + Math.Round(iqr, 4));
        Console.WriteLine(" Standard Deviation   = " + Math.Round(stdDev, 4));
        Console.WriteLine(" Summation Deviations = " + Math.Round(sumDeviations, 4));

        double lowerFence = q1 - 1.5 * iqr;
        double upperFence = q3 + 1.5 * iqr;

        Console.WriteLine("Lower Fence = " + Math.Round(lowerFence, 4));
        Console.WriteLine("Upper Fence = " + Math.Round(upperFence, 4));
        Console.WriteLine();

        foreach (double x in numbers)
        {
            if (x < lowerFence || x > upperFence)
                Console.WriteLine(x + " --> Outlier");
            else
                Console.WriteLine(x + " --> Not Outlier");
        }
    }
}
