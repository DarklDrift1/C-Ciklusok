using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ciklusok
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
            Feladat1();
            Feladat2();
            Feladat3();
            Feladat4();
            Feladat5();
            Feladat6();
            Feladat7();
            Feladat8();
            Feladat9();
            */
            Feladat10();

        }
        static void Feladat1()
        {
            Console.WriteLine("1. feladat");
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
            Console.WriteLine("2. feladat");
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
        static void Feladat3()
        {
            Console.WriteLine("3. feladat.");
            int num;
            List<int> listEvens = new List<int>();
            List<int> listOdds = new List<int>();

            for (int i = 0; i < 10; i++)
            {
                num = int.Parse(Console.ReadLine());
                if (num % 2 == 0)
                {
                    listEvens.Add(num);
                }
                else
                {
                    listOdds.Add(num);
                }
            }
            Console.WriteLine($"Összesen van {listEvens.Count()} db páros szám és {listOdds.Count()} db páratlan szám.");
            Console.Write("A páros számok:");
            foreach (int number in listEvens)
            {
                Console.Write($" {number}");
            }
            Console.WriteLine();
            Console.Write("A páratlan számok:");
            foreach(int number in listOdds)
            {
                Console.Write($" {number}");
            }
        }
        static void Feladat4()
        {
            Console.WriteLine("4. feladat");
            string text;
            int num = 0;

            while (true)
            {
                text = Console.ReadLine();
                if (text == "vége")
                {
                    break;
                }
                else if (text.Length > 5)
                {
                    num++;
                }
            }
            Console.WriteLine($"5 karakternél hosszabb szavakból: {num} db van.");
        }
        static void Feladat5()
        {
            Console.WriteLine("5. feladat.");
            int num;
            double avg = 0;
            List<int> list = new List<int>();

            while (true)
            {
                num = int.Parse(Console.ReadLine());

                if (num == -1)
                {
                    break;
                }
                else if (0 > num || num > 5)
                { Console.WriteLine("A jegy nem lehet nullánál kisebb se öt-nél nagyobb!!!"); }
                else
                {
                    list.Add(num);
                }
            }
            foreach (int number in list)
            {
                avg += number;
            }
            avg /= list.Count();

            Console.WriteLine($"Az átlag: {avg}");

            foreach (var number in list.GroupBy(x => x))
            {
                Console.WriteLine($"{number.Key}: {number.Count()} db van.");
            }

        }
        static void Feladat6()
        {
            Console.WriteLine("6. feladat.");

            int num;
            num = int.Parse(Console.ReadLine());

            for (int i = 0; i < 10; i++)
            {
                if ((num * (i+1)) % 3 == 0)
                {
                    Console.WriteLine($"{num * i}");
                }
            }
        }
        static void Feladat7()
        {
            Console.WriteLine("7. feladat");
            int num;

            for (int i = 0;i < 10;i++)
            {
                num = int.Parse(Console.ReadLine());

                if (num > 0)
                {
                    Console.WriteLine("Pozitív");
                }
                else
                {
                    Console.WriteLine(("Negatív"));
                }

                if (num % 2 == 0)
                {
                    Console.WriteLine("Páros");
                }
                else
                {
                    Console.WriteLine("Páratlan");
                }

                if (num % 3 == 0)
                {
                    Console.WriteLine("Osztható 3-al");
                }
                else
                {
                    Console.WriteLine("Nem osztható 3-al");
                }
            }
        }
        static void Feladat8()
        {
            Console.WriteLine("8. Feladat");
            string pass;
            string passconf;

            while (true)
            {
                Console.Write("Kérem adjon meg egy jelszót: ");
                pass = Console.ReadLine();

                Console.Write("Kérem adja meg mégegyszer a jelszót: ");
                passconf = Console.ReadLine();

                if (passconf == pass)
                {
                    Console.WriteLine("Helyes jelszó!");
                    break;
                }
                else
                {
                    pass = null;
                    passconf = null;
                }
            }

            Console.Write("Kérem adjon meg egy tetszőleges szavat: ");
            string text = Console.ReadLine();
            char[] charArray = text.ToCharArray();
            Array.Reverse(charArray);
            string reversed = new string(charArray);

            Console.WriteLine($"A szó visszafele: {reversed}");
        }
        static void Feladat9()
        {
            Console.WriteLine("9. feladat");
            int num = int.Parse(Console.ReadLine());
            List<int> list = new List<int>();

            if (num <= 2)
            {
                Console.WriteLine("A megadott szám nem lehet 2 vagy annál kisebb érték!");
            }
            for (int i = 0; i < num; i++)
            {
                if (IsPrime(i))
                {
                    list.Add(i);
                }
            }
            Console.Write($"1 és {num} közötti PRÍM számok:");
            foreach (int i in list)
            {
                Console.Write($" {i}");
            }
        }

        static void Feladat10()
        {
            Console.WriteLine("10. feladat");

            string inputPlayer, Computer;
            int randomnum;
            string loop;

            int wins = 0;
            int Loses = 0;
            int ties = 0;


            Random myRandomObject = new Random();

            
            for (int i = 0; i < 5; i++)
            {
                randomnum = myRandomObject.Next(1, 4);
                Console.Write("To play: enter R for Rock, S for Scissors, P for Paper. ");
                inputPlayer = Console.ReadLine();
                inputPlayer = inputPlayer.ToUpper();

                switch (randomnum)
                {

                    case 1:
                        Computer = "Rock";
                        Console.WriteLine("The computer played Rock");
                        if (inputPlayer == "R")
                        {
                            Console.WriteLine("Tie!!\n\n");
                            ties++;
                        }
                        else if (inputPlayer == "P")
                        {
                            Console.WriteLine("You win!!\n\n");
                            wins++;
                        }
                        else if (inputPlayer == "S")
                        {
                            Console.WriteLine("Computer wins!!\n\n");
                            Loses++;
                        }
                        break;
                    case 2:
                        Computer = "Paper";
                        Console.WriteLine("The computer played Paper");
                        if (inputPlayer == "P")
                        {
                            Console.WriteLine("Tie!!\n\n");
                            ties++;
                        }
                        else if (inputPlayer == "R")
                        {
                            Console.WriteLine("Computer wins!!\n\n");
                            Loses++;
                        }
                        else if (inputPlayer == "S")
                        {
                            Console.WriteLine("You win!!\n\n");
                            wins++;
                        }
                        break;
                    case 3:
                        Computer = "Scissors";
                        Console.WriteLine("The computer played Scissors");
                        if (inputPlayer == "S")
                        {
                            Console.WriteLine("Tie!!\n\n");
                            ties++;
                        }
                        else if (inputPlayer == "R")

                        {
                            Console.WriteLine("You win!!\n\n");
                            wins++;
                        }
                        else if (inputPlayer == "P")
                        {
                            Console.WriteLine("Computer wins!!\n\n");
                            Loses++;
                        }
                        break;
                    default:
                        Console.WriteLine("Please enter a correct entry");
                        break;
                }

                Console.WriteLine("Scores:\tWins:\t{0},\tLoses:\t{1},\tties:\t{2}", wins, Loses, ties);
            }
        }
            
            
        public static bool IsPrime(int num)
        {
            if (num <= 1) return false;
            if (num == 2) return true;
            for (int i = 2; i * i <= num; i++)
                if (num % i == 0) return false;
            return true;
        }
    }
}
