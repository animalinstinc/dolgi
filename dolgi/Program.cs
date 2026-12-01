using System;
namespace Kalendar
{
    class Program
    {
        static void Main()
        {
            int[] DMonth = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
            string[] MName = { "Январь", "Февраль", "Март", "Апрель", "Май", "Июнь", "Июль", "Август", "Сентябрь", "Октябрь", "Ноябрь", "Декабрь" };
            Console.Write("Введите год: ");
            int year = Convert.ToInt32(Console.ReadLine());
            Console.Write("Введите номер дня: ");
            int DYear = Convert.ToInt32(Console.ReadLine());

            int maxDays = 365;
            if (year % 4 == 0 && year % 100 != 0 || year % 400 == 0)
            {
                DMonth[1] = 29;
                maxDays = 366;
            }
            try
            {
                if (DYear < 1 || DYear > maxDays)
                {
                    throw new Exception("Номер дня вне допустимого диапазона");
                }

                int month = 0;
                while (DYear > DMonth[month])
                {
                    DYear -= DMonth[month];
                    month++;
                }
                Console.WriteLine($"Month: {MName[month]}, Day: {DYear}");
            }
            catch (Exception error)
            {
                Console.WriteLine("Ошибка: " + error.Message);
            }
        }
    }
}