using System;
using System.Collections.Generic;
using System.Linq;

namespace Course_23__Coin_Change_Problem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // List of available paper denominations
            List<int> PaperDenominations = new List<int>() { 1, 5, 10, 20, 50, 100 };
            int changeToReturn = 33;

            List<int> result = MinToReturn(PaperDenominations, changeToReturn);

            Console.WriteLine("\nChange:\n");
            foreach (int Paper in result)
            {
                Console.WriteLine($"{Paper} ");
            }
            Console.WriteLine($"Total paper used: {result.Count}");
        }

        public static List<int> MinToReturn(List<int> PaperDenominations, int changeToReturn)
        {
            List<int> result = new List<int>();
            int remaining = changeToReturn; // Remaining amount to return

            // Sort papers from largest to smallest
            var sortedPapers = PaperDenominations.OrderByDescending(x => x);

            foreach (int Paper in sortedPapers)
            {
                // Keep adding the paper while it does not exceed the remaining amount
                while (Paper <= remaining)
                {
                    result.Add(Paper);
                    remaining -= Paper; // Subtract paper from remaining
                }

                if (remaining == 0) // Stop if exact change has been made
                    break;
            }

            return result;
        }
    }
}
