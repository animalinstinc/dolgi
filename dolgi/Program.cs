using System;
namespace Lab5
{
    class Exercise5_4
    {
        static long Factorial(int n)
        {
            if (n <= 1)
            {
                return 1;
            }
            return n * Factorial(n - 1);
        }
        public static void Main()
        {
            Console.Write("Введите число: ");
            int n = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(n + "! = " + Factorial(n));
        }
    }
}
