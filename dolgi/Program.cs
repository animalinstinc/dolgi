using System;
using System.Collections.Concurrent;
namespace Dolls
{
    class Program
    {
        static void Main()
        {
            string[] Bag = { "Barbie doll", "Hot Wheels", "Hello Kitty","Barbie doll", "Lego",
                "Transformers", "Sponge Bob", "Patric", "Barbie doll" };
            int count = 0;
            foreach (string toys in Bag)
            {
                if (toys == "Barbie doll" || toys == "Hello Kitty")
                {
                    count++;
                }
            }
            Console.WriteLine($"Кол-во Barbie doll || Hello Kitty в Bag: {count}");
        }
    }
}