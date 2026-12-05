using System;
namespace Lab5
{
    class Exercise5_3
    {
        static bool Factorial(int n, out long result)
        {
            result = 1;
            try
            {
                checked
                {
                    for (int i = 1; i <= n; i++)
                    {
                        result = result * i;
                    }
                }
                return true;
            }
            catch (OverflowException)
            {
                result = 0;
                return false;
            }
        }
        public static void Main()
        {
            Console.Write("Введите число: ");
            int n = Convert.ToInt32(Console.ReadLine());
            long res;
            if (Factorial(n, out res))
            {
                Console.WriteLine(n + "! = " + res);
            }
            else
            {
                Console.WriteLine("Переполнение");
            }
        }
    }
}
