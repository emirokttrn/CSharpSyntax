using System;
using System.Collections.Generic;
namespace _06_arrays
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region dizieler

            //degiskenturu [] dizi adi new = degiskenturu [dizi boyutu]
            //int [] sayilar = new int [5];
            // string[] dizieler = new string[5];
            // dizieler[0] = "I";
            // dizieler[1] = "II";
            // dizieler[2] = "III";
            // dizieler[3] = "IV";
            // dizieler[4] = "V";
            // Console.WriteLine(dizieler[0]);
            //
            // string[] colors = { "red", "blue", "green", "yellow" };
            // for (int i = 0; i < colors.Length; i++)
            // {
            //     Console.WriteLine(colors[i]);
            // }
            //
            // int[] numbers = { 132, 32123, 13123, 6546, 234, 245, 5325, 23, 234, 53, 657, 76585, 7563, 35345, 900 };
            // for (int i = 0; i < numbers.Length; i++)
            // {
            //     if (numbers[i] % 3 == 0)
            //     {
            //         Console.Write(numbers[i]+"   ");
            //     }
            //     
            //
            // }
            //
           
           
            // int maxvalue = buyugubul[0];
            // for (int i = 0; i < buyugubul.Length; i++)
            // {
            //     if (buyugubul[i] > maxvalue)
            //     {
            //         maxvalue = buyugubul[i];
            //     }
            //     
            // }
            //
            // Console.WriteLine("en buyuk deger: " + maxvalue);
            //      
            //      
                 
                 
                 #endregion
                 #region dizimethodlari
                 
                 // int[] dizi = { 12, 3, 323, 123, 123, 133, 424, 12, 346, 231, 123 };
                 // Array.Sort(dizi);//diziyi buyukten kucuge siralar
                 // Array.Reverse(dizi);//diziyi tersten yazdirir
                 // int index= Array.IndexOf(dizi, 123);//dizideki 123 sayisinin indexini verir
                 // Console.WriteLine(index);
                 //

                 
                 #endregion
                 #region kullancidan diziye deger atama
              
                 // string [] isimler = new string[5];
                 // for (int i = 0; i < isimler.Length; i++)
                 // {
                 //     Console.WriteLine($"{i+1} isim giriniz ");
                 //     isimler[i] = Console.ReadLine();
                 // }
                 //
                 // Console.WriteLine();
                 // Console.WriteLine("---------------");
                 //
                 // for (int i = 0; i < isimler.Length; i++)
                 // {
                 //     Console.WriteLine(isimler[i]);
                 // }
                 // HATALI !!! ALTAKI
                 // int n = int.Parse(Console.ReadLine());
                 // int [] numbers = new int[n];
                 // for (int i = 0; i < n; i++)
                 // {
                 //     numbers[i] = int.Parse(Console.ReadLine());
                 // }
                 //
                 // Console.WriteLine("-----------------");
                 // for (int i = 0; i < numbers.Length; i++)
                 // {
                 //     if (numbers[i] % 2 == 0)
                 //     {
                 //         int [] even = new int [numbers.Length / 2];
                 //            even[i] = numbers[i];
                 //            Console.WriteLine($"cift sayilar {even[i]}");
                 //     }
                 //     else
                 //     {
                 //         int [] odd = new int [numbers.Length / 2];
                 //         odd[i] = numbers[i];
                 //            Console.WriteLine($"tek sayilar {odd[i]}");
                 //     }
                 // }
                 //
                 int n = int.Parse(Console.ReadLine());
                 int[] numbers = new int[n];

                 for (int i = 0; i < n; i++)
                 {
                     numbers[i] = int.Parse(Console.ReadLine());
                 }

                 Console.WriteLine("-----------------");

                 List<int> even = new List<int>();
                 List<int> odd = new List<int>();

                 for (int i = 0; i < numbers.Length; i++)
                 {
                     if (numbers[i] % 2 == 0)
                         even.Add(numbers[i]);
                     else
                         odd.Add(numbers[i]);
                 }

                 Console.Write("Cift sayilar: ");
                 foreach (int x in even) Console.Write(x + " ");

                 Console.WriteLine();

                 Console.Write("Tek sayilar: ");
                 foreach (int x in odd) Console.Write(x + " ");
            
                 
                 
                 
                 
                 
                 #endregion
            Console.Read();
        }
    }
        
    
}