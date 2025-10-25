using System;
using System.Diagnostics;

namespace BinarySearchTree
{
  //sorting algorithms with bubble sort 
    public class SortingAlgorithms
    {
      
        public static void OptimizedBubbleSort(int[] array)
        {
            int n = array.Length;
            bool swapped;

            for (int i = 0; i < n - 1; i++)
            {
                swapped = false; 

                for (int j = 0; j < n - i - 1; j++)
                {
                    if (array[j] > array[j + 1])
                    {
                        // Swap elements
                        Swap(array, j, j + 1);
                        swapped = true;
                    }
                }

                //If no swaps occurred, array is sorted
                if (!swapped)
                    break; //Exit 
            }
        }

        public static void InsertionSort(int[] array)
        {
            int n = array.Length;

            for (int i = 1; i < n; i++)
            {
                int key = array[i];
                int j = i - 1;

                // Move elements greater than key one position ahead
                while (j >= 0 && array[j] > key)
                {
                    array[j + 1] = array[j];
                    j--;
                }

                array[j + 1] = key;
            }
        }

        public static void SelectionSort(int[] array)
        {
            int n = array.Length;

            for (int i = 0; i < n - 1; i++)
            {
                // Find minimum element in remaining array
                int minIndex = i;
                for (int j = i + 1; j < n; j++)
                {
                    if (array[j] < array[minIndex])
                    {
                        minIndex = j;
                    }
                }

                // Swap minimum element with first element
                if (minIndex != i)
                {
                    Swap(array, i, minIndex);
                }
            }
        }
   
        private static void Swap(int[] array, int i, int j)
        {
            int temp = array[i];
            array[i] = array[j];
            array[j] = temp;
        }

        // Generates a random array for testing
        private static int[] GenerateRandomArray(int size)
        {
            Random random = new Random();
            int[] array = new int[size];

            for (int i = 0; i < size; i++)
            {
                array[i] = random.Next(1, 1000);
            }

            return array;
        }

        // Demonstrates all sorting algorithms with sample data
        public static void DemonstrateSortingAlgorithms()
        {
            Console.WriteLine("=== Sorting Algorithms Demonstration ===\n");

            // Sample data
            int[] originalArray = { 64, 34, 25, 12, 22, 11, 90, 5 };
            Console.WriteLine($"Original Array: [{string.Join(", ", originalArray)}]\n");

            // Optimized Bubble Sort
            int[] bubbleArray = (int[])originalArray.Clone();
            Console.WriteLine("Optimized Bubble Sort:");
            Console.WriteLine($"Before: [{string.Join(", ", bubbleArray)}]");
            OptimizedBubbleSort(bubbleArray);
            Console.WriteLine($"After:  [{string.Join(", ", bubbleArray)}]");
            Console.WriteLine("Time Complexity: O(n²) worst case, O(n) best case");
            Console.WriteLine("Space Complexity: O(1)");
            Console.WriteLine("Optimization: Early termination when no swaps occur\n");

            // Insertion Sort
            int[] insertionArray = (int[])originalArray.Clone();
            Console.WriteLine("Insertion Sort:");
            Console.WriteLine($"Before: [{string.Join(", ", insertionArray)}]");
            InsertionSort(insertionArray);
            Console.WriteLine($"After:  [{string.Join(", ", insertionArray)}]");
            Console.WriteLine("Time Complexity: O(n²) worst case, O(n) best case");
            Console.WriteLine("Space Complexity: O(1)");
            Console.WriteLine("Characteristics: Stable, adaptive, good for small datasets\n");

            // Selection Sort
            int[] selectionArray = (int[])originalArray.Clone();
            Console.WriteLine("Selection Sort:");
            Console.WriteLine($"Before: [{string.Join(", ", selectionArray)}]");
            SelectionSort(selectionArray);
            Console.WriteLine($"After:  [{string.Join(", ", selectionArray)}]");
            Console.WriteLine("Time Complexity: O(n²) in all cases");
            Console.WriteLine("Space Complexity: O(1)");
            Console.WriteLine("Characteristics: Not stable, minimum swaps, consistent performance\n");
        }

        //Compares sorting algorithms with different data patterns
        public static void CompareSortingAlgorithms()
        {
            Console.WriteLine("=== Sorting Algorithm Comparison ===\n");

            // Test with different data patterns
            TestDataPattern("Random Data", GenerateRandomArray(100));
            TestDataPattern("Already Sorted", GenerateSortedArray(100));
            TestDataPattern("Reverse Sorted", GenerateReverseSortedArray(100));
            TestDataPattern("Nearly Sorted", GenerateNearlySortedArray(100));
        }

        private static void TestDataPattern(string patternName, int[] array)
        {
            Console.WriteLine($"{patternName}:");
            Console.WriteLine(new string('-', 30));

            // Test each algorithm
            int[] testArray;

            testArray = (int[])array.Clone();

            Console.WriteLine();
        }

        private static int[] GenerateSortedArray(int size)
        {
            int[] array = new int[size];
            for (int i = 0; i < size; i++)
            {
                array[i] = i + 1;
            }
            return array;
        }

        private static int[] GenerateReverseSortedArray(int size)
        {
            int[] array = new int[size];
            for (int i = 0; i < size; i++)
            {
                array[i] = size - i;
            }
            return array;
        }

        private static int[] GenerateNearlySortedArray(int size)
        {
            Random random = new Random();
            int[] array = GenerateSortedArray(size);
            
            // Randomly swap a few elements
            for (int i = 0; i < size / 10; i++)
            {
                int index1 = random.Next(0, size);
                int index2 = random.Next(0, size);
                Swap(array, index1, index2);
            }
            
            return array;
        }
    }
}
