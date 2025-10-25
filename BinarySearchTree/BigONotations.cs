using System;
using System.Collections.Generic;

namespace BinarySearchTree
{

    // Demonstrates 5 different Big O notations with practical code examples
    public class BigONotations
    {
        // Time complexity remains constant regardless of input size
        public static int GetFirstElement(int[] array)
        {
            if (array.Length == 0)
                throw new ArgumentException("Array is empty");
            
            return array[0]; //Alwlays takes the same amount of time
        }

        // O(log n) - Logarithmic Time
        // Time complexity grows logarithmically with input size
        public static int BinarySearch(int[] sortedArray, int target)
        {
            int left = 0;
            int right = sortedArray.Length - 1;

            while (left <= right)
            {
                int mid = left + (right - left) / 2;
                
                if (sortedArray[mid] == target)
                    return mid;
                else if (sortedArray[mid] < target)
                    left = mid + 1;
                else
                    right = mid - 1;
            }
            
            return -1; //Not found
        }

        // O(n) - Linear Time
        // Time complexity grows linearly with input size
        public static int FindMax(int[] array)
        {
            if (array.Length == 0)
                throw new ArgumentException("Array is empty");

            int max = array[0];
            for (int i = 1; i < array.Length; i++)
            {
                if (array[i] > max)
                    max = array[i];
            }
            return max;
        }

        // O(n log n) - Linearithmic Time
        // Time complexity grows as n multiplied by log n
        public static void MergeSort(int[] array, int left, int right)
        {
            if (left < right)
            {
                int mid = left + (right - left) / 2;
                
                //Recursively sort both halves
                MergeSort(array, left, mid);
                MergeSort(array, mid + 1, right);
                
                //Merge the sorted halves
                Merge(array, left, mid, right);
            }
        }

        private static void Merge(int[] array, int left, int mid, int right)
        {
            int n1 = mid - left + 1;
            int n2 = right - mid;

            int[] leftArray = new int[n1];
            int[] rightArray = new int[n2];

            Array.Copy(array, left, leftArray, 0, n1);
            Array.Copy(array, mid + 1, rightArray, 0, n2);

            int i = 0, j = 0, k = left;

            while (i < n1 && j < n2)
            {
                if (leftArray[i] <= rightArray[j])
                {
                    array[k] = leftArray[i];
                    i++;
                }
                else
                {
                    array[k] = rightArray[j];
                    j++;
                }
                k++;
            }

            while (i < n1)
            {
                array[k] = leftArray[i];
                i++;
                k++;
            }

            while (j < n2)
            {
                array[k] = rightArray[j];
                j++;
                k++;
            }
        }

        // O(n²) - Quadratic Time
        // Time complexity grows quadratically with input size
        public static void BubbleSort(int[] array)
        {
            int n = array.Length;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (array[j] > array[j + 1])
                    {
                        // Swap elements
                        int temp = array[j];
                        array[j] = array[j + 1];
                        array[j + 1] = temp;
                    }
                }
            }
        }

        //Demonstrates all Big O notations with example arrays
        public static void DemonstrateBigONotations()
        {
            Console.WriteLine("=== Big O Notations Demonstration ===\n");

            // Test data
            int[] testArray = { 64, 34, 25, 12, 22, 11, 90 };
            int[] sortedArray = { 1, 3, 5, 7, 9, 11, 13, 15, 17, 19 };

            // O(1) - Constant Time
            Console.WriteLine("O(1) - Constant Time:");
            Console.WriteLine($"First element: {GetFirstElement(testArray)}");
            Console.WriteLine();

            // O(log n) - Logarithmic Time
            Console.WriteLine("O(log n) - Logarithmic Time:");
            int target = 7;
            int index = BinarySearch(sortedArray, target);
            Console.WriteLine($"Binary search for {target}: {(index != -1 ? $"Found at index {index}" : "Not found")}");
            Console.WriteLine();

            // O(n) - Linear Time
            Console.WriteLine("O(n) - Linear Time:");
            Console.WriteLine($"Maximum element: {FindMax(testArray)}");
            Console.WriteLine();

            // O(n log n) - Linearithmic Time
            Console.WriteLine("O(n log n) - Linearithmic Time:");
            int[] mergeArray = (int[])testArray.Clone();
            Console.WriteLine($"Before Merge Sort: [{string.Join(", ", mergeArray)}]");
            MergeSort(mergeArray, 0, mergeArray.Length - 1);
            Console.WriteLine($"After Merge Sort: [{string.Join(", ", mergeArray)}]");
            Console.WriteLine();

            // O(n²) - Quadratic Time
            Console.WriteLine("O(n²) - Quadratic Time:");
            int[] bubbleArray = (int[])testArray.Clone();
            Console.WriteLine($"Before Bubble Sort: [{string.Join(", ", bubbleArray)}]");
            BubbleSort(bubbleArray);
            Console.WriteLine($"After Bubble Sort: [{string.Join(", ", bubbleArray)}]");
            Console.WriteLine();
        }
    }
}
