//using System;

namespace Lab9
{
    public class MenuLauncher
    {
        public static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("===== CS202 - Lab 9 =====");
                Console.WriteLine("1. Arithmetic & Even/Odd");
                Console.WriteLine("2. Loops & Factorial");
                Console.WriteLine("3. Bubble Sort");
                Console.WriteLine("4. 2D → 1D Conversion");
                Console.WriteLine("5. Matrix Multiplication");
                Console.WriteLine("6. Output Reasoning");
                Console.WriteLine("0. Exit");
                Console.Write("\nChoose option: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1": Task1_Arithmetic.Run(); break;
                    case "2": Task2_LoopsFactorial.Run(); break;
                    case "3": Task3_BubbleSort.Run(); break;
                    case "4": Task4_Flatten2D.Run(); break;
                    case "5": Task5_MatrixMul.Run(); break;
                    case "6": Task6_OutputReasoning.Run(); break;
                    case "0": return;
                    default:
                        Console.WriteLine("Invalid option. Press Enter...");
                        Console.ReadLine();
                        break;
                }
            }
        }
    }
}
