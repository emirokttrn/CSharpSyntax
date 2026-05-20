using System;

namespace _09_functions_methods
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            
           // string isim = "Emir";
           // int age = 27;
           // Program.Method1(isim, age);
            
            Program program = new Program();
           // program.metgod2();
           // Console.WriteLine();
           // toplama(12, 23);
           // Console.WriteLine();
            program.bulma(12);
            Program.AsalSayi(13);
            
        }

// non instance method class adi ile cagrilir
        static void Method1(string name, int yas)
        {
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine("Hello my gang"+name + " " + yas);
                Console.WriteLine();
            }
        }
//instance method - object olusturularak cagrilir
        void metgod2()
        {
            Console.WriteLine("Hell0000 my gang");
        }

        static int toplama(int x, int y)
        {
            return x + y;
        }

        bool bulma(int x)
        {
            if (x % 5 == 0)
            {
                Console.WriteLine(" bolunur");
                return true;
            }
            else
            {
                Console.WriteLine("bolunmez");
                return false;
            }
        }

        static bool AsalSayi(int x)
        {
            if (x <= 1) return false;
            if (x==2) return true;
            for (int i = 2; i < Math.Sqrt(x); i++)
            {
                if (x % i == 0)
                {
                    Console.WriteLine("asal sayi degil");
                    return false;
                }
                else
                {
                    Console.WriteLine("asal sayi");
                    return true;
                }
            }
            return true;
        }
        
    }
}


