using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Th_L.Act10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            float[] heights = new float[6];
                int shortCount = 0, averageCount = 0, tallCount = 0;

                Console.WriteLine("Height Classification");

                for (int i = 0; i < heights.Length; i++)
                {
                    Console.Write($"Enter height of person #{i + 1} in cm: ");
                    while (!float.TryParse(Console.ReadLine(), out heights[i]) || heights[i] <= 0)
                    {
                        Console.Write("❌ Invalid input. Please enter a positive number: ");
                    }

                    if (heights[i] < 150)
                        shortCount++;
                    else if (heights[i] <= 170)
                        averageCount++;
                    else
                        tallCount++;
                }

                Console.WriteLine("\n Height Classification Summary:");
                Console.WriteLine($"Short (<150 cm):     {shortCount}");
                Console.WriteLine($"Average (150–170 cm): {averageCount}");
                Console.WriteLine($"Tall (>170 cm):       {tallCount}");
            
        }

    }
}

