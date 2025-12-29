using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace leb2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter numbers separated by spaces:");
            string input = Console.ReadLine();

            List<int> numbers = input
                .Split(' ')
                .Select(int.Parse)
                .ToList();

            Console.WriteLine("Average: " + CalculateAverage(numbers));
            Console.WriteLine("Maximum: " + FindMax(numbers));
            Console.WriteLine("Minimum: " + FindMin(numbers));
            Console.WriteLine("Median: " + CalculateMedian(numbers));

            Console.WriteLine("\nSorted from High to Low:");
            DisplayDescending(numbers);

            Console.WriteLine("\nSorted from Low to High:");
            DisplayAscending(numbers);
        }

        // ค่าเฉลี่ย
        static double CalculateAverage(List<int> numbers)
        {
            return numbers.Average();
        }

        // ค่าสูงสุด
        static int FindMax(List<int> numbers)
        {
            return numbers.Max();
        }

        // ค่าต่ำสุด
        static int FindMin(List<int> numbers)
        {
            return numbers.Min();
        }

        // ค่ากลาง 
        static double CalculateMedian(List<int> numbers)
        {
            var sorted = numbers.OrderBy(n => n).ToList();
            int count = sorted.Count;

            if (count % 2 == 0)
            {
                return (sorted[count / 2 - 1] + sorted[count / 2]) / 2.0;
            }
            else
            {
                return sorted[count / 2];
            }
        }

        // เรียงจากมากไปน้อย
        static void DisplayDescending(List<int> numbers)
        {
            var result = numbers.OrderByDescending(n => n);
            foreach (var n in result)
            {
                Console.Write(n + " ");
            }
        }

        // เรัยงจากน้อยไปมาก
        static void DisplayAscending(List<int> numbers)
        {
            var result = numbers.OrderBy(n => n);
            foreach (var n in result)
            {
                Console.Write(n + " ");
            }
        }
    }

}
    