using System;
namespace weeksdays
{
    enum Days
    {
        Monday = 1,
        Tuesday = 2,
        Wednesday = 3,
        Thursday = 4,
        Friday = 5,
        Saturday = 6,
        Sunday = 7
    }
    class Program
    {
        static void PrintDay(Days day)
        {
            switch (day)
            {
                case Days.Monday:
                    Console.WriteLine("понедельник");
                    break;
                case Days.Tuesday:
                    Console.WriteLine("вторник");
                    break;
                case Days.Wednesday:
                    Console.WriteLine("среда");
                    break;
                case Days.Thursday:
                    Console.WriteLine("четверг");
                    break;
                case Days.Friday:
                    Console.WriteLine("пятница");
                    break;
                case Days.Saturday:
                    Console.WriteLine("суббота");
                    break;
                case Days.Sunday:
                    Console.WriteLine("воскресенье");
                    break;
                default:
                    Console.WriteLine("Такого дня недели нет");
                    break;
            }
        }
        static void Main()
        {
            Console.WriteLine("Введите номер дня недели (1-7):");
            int dayNumber = Convert.ToInt32(Console.ReadLine());
            Days day = (Days)dayNumber;
            PrintDay(day);
        }
    }
}
        