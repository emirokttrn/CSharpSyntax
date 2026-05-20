using System;

namespace _08_typecasting
{
    internal class Program
    {
        static void Main(string[] args)
        {

            double ortlama = double.Parse(Console.ReadLine());
            int kusuratiz = (int)ortlama;
            Console.WriteLine(kusuratiz);
            double sayi = (double) 5 / 2;
            Console.WriteLine(sayi);
            double sayi2 = 1.0 * 5 / 3 ;
            Console.WriteLine(sayi2);



        }
    }

}
