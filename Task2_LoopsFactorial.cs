using System;
using System.Collections.Generic;

namespace Lab9
{
    public static class Task2_LoopsFactorial
    {
        public static void Run()
        {
            Console.WriteLine("For loop (1–10):");
            for (int i = 1; i <= 10; i++) Console.Write(i + " ");
            Console.WriteLine("\n\nForeach loop:");
            var list = new List<int>();
            for (int i = 1; i <= 10; i++) list.Add(i);
            foreach (var n in list) Console.Write(n + " ");

            Console.WriteLine("\n\nDo-while (type 'exit' to stop):");
            string input;
            do
            {
                Console.Write("Type something: ");
                input = Console.ReadLine();
                Console.WriteLine("You typed: " + input);
            } while (input.ToLower() != "exit");

            Console.Write("\nEnter number for factorial: ");
            int num = int.Parse(Console.ReadLine());
            Console.WriteLine($"{num}! = {Factorial(num)}");

            Console.WriteLine("\nPress Enter to return to menu...");
            Console.ReadLine();
        }

        static long Factorial(int n)
        {
            long result = 1;
            for (int i = 2; i <= n; i++) result *= i;
            return result;
        }
    }
}
