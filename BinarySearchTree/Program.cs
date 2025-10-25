using System;

namespace BinarySearchTree
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.WriteLine(new string('=', 60) + "\n");

            // Demonstrate Big O Notations
            BigONotations.DemonstrateBigONotations();

            // Demonstrate Jagged Arrays
            StudentScoreManager.DemonstrateJaggedArray();

            // Demonstrate Sorting Algorithms
            SortingAlgorithms.DemonstrateSortingAlgorithms();

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}