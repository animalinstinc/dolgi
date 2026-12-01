using System;
namespace Cards
{
    class Program
    {
        static void Main()
        {
            try
            {
                Console.Write("Введите номер карты: ");
                int k = int.Parse(Console.ReadLine());
                if (k < 6 || k > 14)
                {
                    throw new ArgumentOutOfRangeException("Номер карты должен быть от 6 до 14.");
                }
                string name;
                switch (k)
                {
                    case 6: name = "шестерка"; break;
                    case 7: name = "семерка"; break;
                    case 8: name = "восьмерка"; break;
                    case 9: name = "девятка"; break;
                    case 10: name = "десятка"; break;
                    case 11: name = "валет"; break;
                    case 12: name = "дама"; break;
                    case 13: name = "король"; break;
                    default: name = "туз"; break;
                }
                Console.WriteLine($"Карта: {name}");
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка: введено не число.");
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Ошибка: введенное число слишком большое или слишком маленькое.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Произошла ошибка: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("Программа завершена.");
            }
        }
    }
}