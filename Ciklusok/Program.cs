using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ciklusok
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Feladat1();
            Feladat2();

        }
        static void Feladat1()
        {
            int num;
            List<int> list = new List<int>();

            Console.WriteLine("Kérem adjon meg kettő számot: ");
            for (int _ = 0; _ < 2; _++)
            {
                num = int.Parse(Console.ReadLine());
                list.Add(num);
            }
            list.Sort(); list.Reverse();
            Console.WriteLine($"A nagyobb szám a {list[0]} és a két szám között a különbség {list[0] - list[1]}!");
        }
        static void Feladat2()
        {
            int num;
            List<int> list = new List<int>();
            int highestNum = 0;
            int highestCount = 0;

            while (true)
            {
                num = int.Parse(Console.ReadLine());
                if (num == 0)
                {
                    break;
                }
                list.Add(num);
            }
            foreach (var number in list.GroupBy(x => x))
            {
                if (number.Count() > highestCount)
                {
                    highestCount = number.Count();
                    highestNum = number.Key;
                }
            }
            Console.WriteLine($"A legtöbbet megadott szám a {highestNum}");
        }
    }
}
