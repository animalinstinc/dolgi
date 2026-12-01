using System;
namespace Sort
{
    class Program
    {
        static void Main()
        {
            bool sorted = true;
            int[] numbers = { 2, 3, 4, 6, 7, 9, 11, 10, 43, 100 };
            for (int i = 0; i < numbers.Length - 1; i++)
            {
                if (numbers[i] > numbers[i + 1])
                {
                    Console.WriteLine("Испортил под номером: " + (i + 2));
                    sorted = false;
                    break;
                }
            }
            if (sorted)
            {
                Console.WriteLine("последовательность отсортирована");
            }
        }
    }
}