using System;

namespace Lab9
{
    public static class Task5_MatrixMul
    {
        public static void Run()
        {
            int[,] A = { { 1, 2 }, { 3, 4 } };
            int[,] B = { { 5, 6 }, { 7, 8 } };
            int[,] C = new int[2, 2];

            for (int i = 0; i < 2; i++)
                for (int j = 0; j < 2; j++)
                    for (int k = 0; k < 2; k++)
                        C[i, j] += A[i, k] * B[k, j];

            Console.WriteLine("Result matrix:");
            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 2; j++) Console.Write(C[i, j] + " ");
                Console.WriteLine();
            }

            Console.WriteLine("\nPress Enter to return to menu...");
            Console.ReadLine();
        }
    }
}
