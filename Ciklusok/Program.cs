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
    }
}
