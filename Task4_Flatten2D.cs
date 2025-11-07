using System;

namespace Lab9
{
    public static class Task4_Flatten2D
    {
        public static void Run()
        {
            int[,] mat = {
                { 1, 2, 3 },
                { 4, 5, 6 }
            };

            int rows = mat.GetLength(0), cols = mat.GetLength(1);

            int[] rowMajor = new int[rows * cols];
            int[] colMajor = new int[rows * cols];

            int k = 0;
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    rowMajor[k++] = mat[i, j];

            k = 0;
            for (int j = 0; j < cols; j++)
                for (int i = 0; i < rows; i++)
                    colMajor[k++] = mat[i, j];

            Console.WriteLine("Row-major: " + string.Join(", ", rowMajor));
            Console.WriteLine("Column-major: " + string.Join(", ", colMajor));

            Console.WriteLine("\nPress Enter to return to menu...");
            Console.ReadLine();
        }
    }
}
