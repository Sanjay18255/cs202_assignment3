using System;

namespace Lab9
{
    public static class Task6_OutputReasoning
    {
        public static void Run()
        {
            Console.WriteLine("Level 0 Snippet 1 → Output: 0 (post-increment returns old value)");
            Console.WriteLine("Level 0 Snippet 2 → Non-static Main: not valid entry point");
            Console.WriteLine("Level 1 → Outputs: 1 ; 4-5 ; -1 (increment + bitwise complement)");
            Console.WriteLine("Bitwise Example → x=4,y=6 ; x=12,y=5 ; x=-13,y=-6");
            Console.WriteLine("Overflow Example → prints 1 then infinite loop");
            Console.WriteLine("\nPress Enter to return to menu...");
            Console.ReadLine();
        }
    }
}
