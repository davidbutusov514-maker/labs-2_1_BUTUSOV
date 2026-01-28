using System;
namespace labs_2_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Input r;");
            double r = double.Parse(Console.ReadLine());
            Console.Write("Input x;");
            double x = double.Parse(Console.ReadLine());
            double y = 0;
          
            if (x < r)
                y = Math.Sqrt((r * r) - (x * x));
            else if (x < -r && x >= -r * r)
                y = x + r;
            else if (x >= 0 && x < 8)
                y = (0.6 * x) - 1.8;
            else if (x < -r && x >= -5)
                y = (1 * x) + 3;
            else if (x < 10 && x >= 8)
                y = 3;
            else if (x < -5 && x >= -8)
                y = 1.0 / 2 * x - 1.0 / 2 * r;
            Console.WriteLine($"r={r} y={y} x={x}");
        }
    }
}
