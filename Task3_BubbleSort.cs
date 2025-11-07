using System;

namespace Lab9
{
    public static class Task3_BubbleSort
    {
        public static void Run()
        {
            int[] arr = { 64, 34, 25, 12, 22, 11, 90 };
            Console.WriteLine("Original array: " + string.Join(", ", arr));
            BubbleSort(arr);
            Console.WriteLine("Sorted array:   " + string.Join(", ", arr));

            Console.WriteLine("\nPress Enter to return to menu...");
            Console.ReadLine();
        }

        static void BubbleSort(int[] arr)
        {
            for (int i = 0; i < arr.Length - 1; i++)
                for (int j = 0; j < arr.Length - 1 - i; j++)
                    if (arr[j] > arr[j + 1])
                        (arr[j], arr[j + 1]) = (arr[j + 1], arr[j]);
        }
    }
}
