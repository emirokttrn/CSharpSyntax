using System;

namespace _11_StringMethods
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string name = " Emir okutturan";

            // String uzunluğunu verir
            Console.WriteLine("Length Methodu");
            Console.WriteLine(name.Length);
            Console.WriteLine();

            // Tüm harfleri büyük yapar
            Console.WriteLine("ToUpper Methodu");
            Console.WriteLine(name.ToUpper());
            Console.WriteLine();

            // Tüm harfleri küçük yapar
            Console.WriteLine("ToLower Methodu");
            Console.WriteLine(name.ToLower());
            Console.WriteLine();

            // Baştaki ve sondaki boşlukları siler
            Console.WriteLine("Trim Methodu");
            Console.WriteLine(name.Trim());
            Console.WriteLine();

            // Belirli indexten başlayıp belirli karakter sayısı alır
            Console.WriteLine("Substring(0,4) Methodu");
            Console.WriteLine(name.Substring(0, 4));
            Console.WriteLine();

            // Belirli indexten başlayıp sonuna kadar alır
            Console.WriteLine("Substring(4) Methodu");
            Console.WriteLine(name.Substring(4));
            Console.WriteLine();

            // Bir stringi başka string ile değiştirir
            Console.WriteLine("Replace Methodu");
            Console.WriteLine(name.Replace("Emir", "Ahmet"));
            Console.WriteLine();

            // İçinde belirtilen değer var mı kontrol eder
            Console.WriteLine("Contains Methodu");
            Console.WriteLine(name.Contains("okutturan"));
            Console.WriteLine();

            // Belirtilen ifade ile başlıyor mu kontrol eder
            Console.WriteLine("StartsWith Methodu");
            Console.WriteLine(name.StartsWith("Emir"));
            Console.WriteLine();

            // Belirtilen ifade ile bitiyor mu kontrol eder
            Console.WriteLine("EndsWith Methodu");
            Console.WriteLine(name.EndsWith("okutturan "));
            Console.WriteLine();

            // İfadenin başladığı ilk indexi verir
            Console.WriteLine("IndexOf Methodu");
            Console.WriteLine(name.IndexOf("okutturan"));
            Console.WriteLine();

            // İfadenin başladığı son indexi verir
            Console.WriteLine("LastIndexOf Methodu");
            Console.WriteLine(name.LastIndexOf("okutturan"));
            Console.WriteLine();

            // Belirli indexten sonrasını siler
            Console.WriteLine("Remove Methodu");
            Console.WriteLine(name.Remove(name.LastIndexOf("okutturan")));
            Console.WriteLine();
            //terse cevirir
            Console.WriteLine("Reverse Methodu");
            Console.WriteLine(name.Reverse());
            Console.WriteLine();
//ayirma islemi
            Console.WriteLine("Split Methodu");
            string users =  "emir,ali,veli" ;
            string[] words = users.Split(','); // Boşluk karakterine göre bölme
            foreach (string word in words)
            {
                Console.WriteLine(word);
            }
            
            
            
            
        }
    }
}