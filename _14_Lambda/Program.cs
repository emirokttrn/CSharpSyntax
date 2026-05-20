using System;

namespace _14_Lambda
{
    internal class Program
    {
        
        
        static void Main(string[] args)
        {
            Func<int,int,int> toplayalim = (a,b) => a + b;
            Console.WriteLine(toplayalim(5, 10));
            Func<string, string,string> merhaba = (a,b) => $"Merhaba {a} {b}";
            Console.WriteLine(merhaba("Ahmet", "Yılmaz"));
            Func<int, int> kare = a => a * a;
            Console.WriteLine(kare(5));
            
          Action carpma = () =>
          {
              int a = 5;
              int b = 10;
              Console.WriteLine(a * b);
          }; 
          carpma();
          
          Predicate<int> tekMi = a => a % 2 != 0;
          Console.WriteLine(tekMi(5));
          Predicate<int>ciftmi = n=>n % 2 == 0;
          Console.WriteLine(ciftmi(5));
          
          
          
          
          
          
          
          
        }
    }
}