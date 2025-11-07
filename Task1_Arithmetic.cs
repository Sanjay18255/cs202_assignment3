using System;

namespace Lab9
{
    public static class Task1_Arithmetic
    {
        public static void Run()
        {
            Console.Write("Enter first number: ");
            int a = int.Parse(Console.ReadLine());
            Console.Write("Enter second number: ");
            int b = int.Parse(Console.ReadLine());

            Console.WriteLine($"Addition: {a + b}");
            Console.WriteLine($"Subtraction: {a - b}");
            Console.WriteLine($"Multiplication: {a * b}");
            Console.WriteLine(b != 0 ? $"Division: {(float)a / b}" : "Division: Cannot divide by zero");

            int sum = a + b;
            Console.WriteLine(sum % 2 == 0 ? "Sum is Even" : "Sum is Odd");

            Console.WriteLine("\nPress Enter to return to menu...");
            Console.ReadLine();
        }
    }
}
