using System;

namespace subject2
{
    class Program
    {
        public static void Main(string[] args)
        {
            #region double
     //        double number;
     //        number = 4.3;
     //        Console.WriteLine(number);
     // Console.WriteLine("fiyat listesi");
     // Console.WriteLine();
     // double apple, orange, tomato;
     // apple = 10.2;
     // orange = 20.43;
     // tomato = 10.63;
     // Console.WriteLine(apple + " " + orange + " " + tomato);
     // Console.WriteLine($"elma fiyati: {apple} , portakal fiyati {orange} , domates fiyati {tomato}");
     // double applegram,orangegram,tomatogram;
     // applegram = 1.23;
     // orangegram = 2.43;
     // tomatogram = 4.56;
     // double appletotalprice = apple * applegram;
     // Console.WriteLine(applegram + " " + orangegram + " " + tomatogram);
     // Console.WriteLine($"elma hesap {apple * applegram}");
     // Console.WriteLine($"portakal hesap {orangegram * orangegram}");
     // Console.WriteLine($"domates hesap {tomato * tomato}");
     // Console.WriteLine($"appletotal price {appletotalprice}");
     #endregion
     #region char
     // char letter = 'a';
     // Console.WriteLine(letter);
     #endregion
     #region input
     
     Console.WriteLine("hava yollari yolcu bilgisi");
     Console.WriteLine("isi,");
     string name = Console.ReadLine();
     Console.WriteLine(name);
     Console.WriteLine("surname");
     string surname = Console.ReadLine();
     Console.WriteLine(surname);
     Console.WriteLine("yas");
     int age = int.Parse(Console.ReadLine());
     Console.WriteLine(age);
     Console.WriteLine("kilo");
     double weight = double.Parse(Console.ReadLine());
     Console.WriteLine(weight);
     char alfabe = char.Parse(Console.ReadLine());
     Console.WriteLine(alfabe);
     float cokuzun = float.Parse(Console.ReadLine());
     Console.WriteLine(cokuzun);
     #endregion

        }
    }
}
