using System.Collections;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Xml.Linq;
using System.Diagnostics.Metrics;
using System;

namespace Task_2_C__Adv
{

    internal class Program
    {
        #region Q1-Reverse-Function
        //public static void ReverseArrayList(ArrayList arrayList)
        //{
        //    if (arrayList == null) return;

        //    int start = 0;
        //    int end = arrayList.Count - 1;

        //    while (start < end)
        //    {
        //        object temp = arrayList[start];
        //        arrayList[start] = arrayList[end];
        //        arrayList[end] = temp;

        //        start++;
        //        end--;
        //    }
        //}

        #endregion

        #region Q6-Function
        //public static int RemoveDuplicatesInPlace(int[] arr)
        //{
        //    int newindex = 0;

        //    for (int i = 0; i < arr.Length; i++)
        //    {
        //        bool isDuplicate = false;
        //        for (int j = 0; j < newindex; j++)
        //        {
        //            if (arr[i] == arr[j])
        //            {
        //                isDuplicate = true;
        //                break;
        //            }
        //        }

        //        if (!isDuplicate)
        //        {
        //            arr[newindex] = arr[i];
        //            newindex++;
        //        }
        //    }

        //    return newindex; 
        //}




        #endregion
        #region Q7-Function
        //public static void Remove_All_Odd_Numbers(ArrayList arrayList)
        //{
        //    if (arrayList is not null)
        //    {
        //        for (int i = 0; i<arrayList.Count; i++)
        //        {
        //            if ((int)arrayList[i] % 2 != 0)
        //            {
        //                arrayList.RemoveAt(i);
        //            }
        //        }
        //    }
        //}
        #endregion
        static void Main(string[] args)
        {
            #region Q1 
            //You are given an ArrayList containing a sequence of elements. try to reverse the order of elements in the ArrayList in-place(in the same arrayList) without using the built-in Reverse. Implement a function that takes the ArrayList as input and modifies it to have the reversed order of elements.


            //ArrayList arrayList = new ArrayList() { 1, 2, 3, 4, 5, 6 };
            //Console.WriteLine("Before Reverse");
            //foreach (var item in arrayList)
            //{
            //    Console.WriteLine(item);
            //}
            //Console.WriteLine("-----------------------------");
            //Console.WriteLine("After Reverse");
            //ReverseArrayList(arrayList);
            //foreach (var item in arrayList)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region Q2
            //You are given a list of integers. Your task is to find and return a new list containing only the even numbers from the given list.
            //ArrayList arrayList = new ArrayList() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            //ArrayList arrayList2 = new ArrayList();
            //if(arrayList is not null)
            //for (int i = 0; i < arrayList?.Count; i++)
            //{

            //        if ((int)arrayList?[i] % 2 == 0)
            //        {
            //            arrayList2.Add(arrayList[i]);
            //        }

            //}
            //Console.WriteLine("Even Numbers:");
            //for (int i = 0; i < arrayList2?.Count; i++)
            //{

            //    Console.WriteLine(arrayList2[i]);
            //}
            #endregion

            #region Q3
            //            implement a custom list called FixedSizeList<T> with a predetermined capacity. This list should not allow more elements than its capacity and should provide clear messages if one tries to exceed it or access invalid indices.Requirements:
            //            Create a generic class named FixedSizeList<T>.
            //            Implement a constructor that takes the fixed capacity of the list as a
            //            parameter.
            //            Implement an Add method that adds an element to the list, but throws an exception if the list is already full.
            //Implement a Get method that retrieves an element at a specific index in the list but throws an exception for invalid indices.

            //FixedSizeList<int> fixedList = new FixedSizeList<int>(3);
            //List<int> myList = new List<int>();

            //fixedList.add(10, myList);
            //fixedList.add(20, myList);
            //fixedList.add(30, myList);
            //fixedList.add(40, myList); //cannot add list is full


            //fixedList.get(0, myList); //Item at index 0: 10
            //fixedList.get(13, myList); //Item at index 13 : NotFound 
            #endregion

            #region Q4
            //Given an array consists of numbers with size N and number of queries, in each query you will be given an integer X, and you should print how many numbers in array that is greater than  X.
            //int size = 0;
            //bool isvalid;
            //Console.WriteLine("Enter the size of the Array");
            //do
            //{

            //    isvalid = int.TryParse(Console.ReadLine(), out size);
            //} while (!isvalid || size <= 0);
            //int[] arr = new int[size];

            //if (arr is not null)
            //{
            //    for (int i = 0; i < arr.Length; i++)
            //    {
            //        Console.WriteLine("Enter element " + (i + 1) + ":");
            //        int.TryParse(Console.ReadLine(), out arr[i]);
            //    }
            //}
            //int queriesCount = 0;
            //Console.WriteLine("Enter number of queries");

            //do
            //{
            //    isvalid = int.TryParse(Console.ReadLine(), out queriesCount);
            //} while (!isvalid || queriesCount <= 0);


            //int[] queries = new int[queriesCount];
            //for (int j = 0; j < queriesCount; j++)
            //{
            //    Console.WriteLine($"Enter query {j + 1}:");
            //    int.TryParse(Console.ReadLine(), out queries[j]);
            //}

            //if (arr is not null)
            //{
            //    for (int j = 0; j < queries.Length; j++)
            //    {
            //        int count = 0;
            //        for (int i = 0; i < arr.Length; i++)
            //        {
            //            if (arr[i] > queries[j])
            //            {
            //                count++;
            //            }
            //        }
            //        Console.WriteLine(count);
            //    }

            //} 
            #endregion

            #region Q5
            //int size = 0;
            //bool isvalid;
            //Console.WriteLine("Enter the size of the Array");

            //do
            //{

            //    isvalid = int.TryParse(Console.ReadLine(), out size);
            //} while (!isvalid || size <= 0);
            //int[] arr = new int[size];

            //if (arr is not null)
            //{
            //    for (int i = 0; i < arr.Length; i++)
            //    {
            //        Console.WriteLine("Enter element " + (i + 1) + ":");
            //        int.TryParse(Console.ReadLine(), out arr[i]);
            //    }
            //}
            //int firstindex = arr[0];
            //int lastindex = arr[arr.Length - 1];
            //Console.WriteLine("Is this array is  palindrome or not ?");
            //if (arr is not null)
            //{
            //    for (int i = 0; i < arr.Length; i++)
            //    {

            //        if (firstindex == lastindex)
            //        {
            //            Console.WriteLine("YES.");
            //            break;
            //        }
            //        else
            //        {
            //            Console.WriteLine("no");
            //            break;
            //        }
            //    }
            //}
            #endregion

            #region Q6
            //Given an array, implement a function to remove duplicate elements from an array.
            //int[] arr = { 1, 1, 2, 2, 3, 3, 4,4 ,4 };
            //int newLength = RemoveDuplicatesInPlace(arr);

            //for (int i = 0; i < newLength; i++)
            //{
            //    Console.WriteLine(arr[i]);
            //}


            #endregion

            #region Q7
            //Given an array list , implement a function to remove all odd numbers from it.
            //ArrayList arrayList = new ArrayList() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            //Console.WriteLine("Before remove odd numbers");
            //foreach (var item in arrayList)
            //{
            //    Console.WriteLine(item);
            //}
            //Console.WriteLine("-----------------------------");
            //Remove_All_Odd_Numbers(arrayList);
            //Console.WriteLine("After remove odd numbers");
            //foreach (var item in arrayList)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
        }
    }
}

