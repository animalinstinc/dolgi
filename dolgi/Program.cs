using System;
namespace Project3
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Введите слово: ");
            string input = Console.ReadLine().ToLower();
            string result;
            switch (input)
            {
                case "jabroni": result = "Patron Tequila"; break;
                case "school counselor": result = "Anything with Alcohol"; break;
                case "programmer": result = "Hipster Craft Beer"; break;
                case "bike gang member": result = "Moonshine"; break;
                case "politician": result = "Your tax dollars"; break;
                case "rapper": result = "Cristal"; break;
                default: result = "Beer"; break;
            }
            Console.WriteLine(result);
        }
    }
}