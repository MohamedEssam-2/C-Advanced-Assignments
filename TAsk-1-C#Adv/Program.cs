using System;

namespace TAsk_1_C_Adv
{
    internal class Program
    {
        static void Main(string[] args)
        {
        #region Q1

        //The Bubble Sort algorithm has a time complexity of O(n^2) in its worst and average cases, which makes it inefficient for large datasets. How we can optimize the Bubble Sort algorithm 
        //And implement the code of this optimized bubble sort algorithm

        //which makes it inefficient for large datasets. 
        // cant stop the algorithm early if the array is already sorted 

        //How we can optimize the Bubble Sort algorithm 
        // stop the algorithm early if the array is already sorted

        //implemention
        //public static void OptimizedBubbleSort(int[] arr)
        //{
        //    int n = arr.Length;
        //    for (int i = 0; i < n - 1; i++)
        //    {
        //        bool swapped = false;

        //        for (int j = 0; j < n - i - 1; j++)
        //        {
        //            if (arr[j] > arr[j + 1])
        //            {
        //                // Swap arr[j] and arr[j + 1]
        //                int temp = arr[j];
        //                arr[j] = arr[j + 1];
        //                arr[j + 1] = temp;

        //                swapped = true;
        //            }
        //        }

        //       
        //        if (!swapped)
        //            break;
        //    }
        //}
        // // if no two elements were swapped in the inner loop the loop is stopped 

        #endregion
        #region Q2
//create a generic Range<T> class that represents a range of values from a minimum value to a maximum value. The range should support basic operations such as checking if a value is within the range and determining the length of the range.
//  Requirements:
//  Create a generic class named Range<T> where T represents the type of values.
//  Implement a constructor that takes the minimum and maximum values to define the range.
//  Implement a method IsInRange(T value) that returns true if the given  value is within the range, otherwise false.
//Implement a method Length() that returns the length of the range (the difference between the maximum and minimum values).
//Note: You can assume that the type T used in the Range<T> class implements the IComparable<T> interface to allow for comparison


            Range<int> range1 = new Range<int>(1, 14);
            Range<int> range2 = new Range<int>(5, 15);
            Range<int> range3 = new Range<int>(1, 12);
            range1.IsInRange(99);
            Console.WriteLine(range1.IsInRange(9));
            Console.WriteLine(range1.Length());


            #endregion

        }
    }
}
