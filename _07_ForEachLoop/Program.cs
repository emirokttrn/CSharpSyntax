using System;

namespace _07_ForEachLoop
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region MyRegion
            //(1:2:3:4)
            // 1.parametre degisken turu 
            // 2.degisken adi
            //3. in
            //4. liste, koleksiyon , dizi
            //                              GENEL ORNEK
            // string [] cities = { "Ankara", "Istanbul", "Izmir", "Adana" };
            // foreach (var VARIABLE in cities)
            // {
            //     Console.WriteLine(VARIABLE);
            // }
            // int [] numbers = { 12, 3, 323, 123, 123, 133, 424, 12, 346, 231, 123 };
            //
            //                TOTAL DEGERI BULMA VE 3'E BOLUNENLERI BULMA 
            // int total = 0;
            // foreach (int totalvalue in numbers)
            // {
            //     total += totalvalue;
            // }
            //
            // Console.WriteLine("toplam: "+total);
            //
            //
            // foreach (var VARIABLE in numbers)
            // {
            //     if (VARIABLE % 3 == 0)
            //     {
            //         Console.Write(VARIABLE+"   ");
            //     }
            // }  
            //                            LIST KULLANARAK YAZDIRMA
            // List<int> numbers = new List<int>() { 1, 3, 4, 55, 6, 7, 8, 5, 43, 2, 1, 12, 3, 32, 1, 1 };
            // foreach(int number in numbers)
            // {
            //     Console.WriteLine(number); 
            // }
            //                                HARF HARF AYIRMA
            // string selam = "selam";
            // foreach (char c in selam)
            // {
            //     Console.WriteLine(c);
            // }
            




            #endregion

            #region orneksinasistmei

            Console.WriteLine("OGRENCI SAYISINI GIRINIZ");
            int studentCount = int.Parse(Console.ReadLine());
            string [] studentsName = new string[studentCount];
            double [] grades = new double[studentCount];
           
            for (int i = 0; i < studentCount; i++)
            {
                double totalGrades = 0;
                Console.WriteLine("ogrencinnin adini girin");
                studentsName[i] = Console.ReadLine();
                //her ogrenci icin 3 sinav notu girisi
                for (int j = 0; j < 3; j++)
                {
                    Console.WriteLine($"{studentsName[i]} icin {j+1}. sinav notunu giriniz");
                    double value = double.Parse(Console.ReadLine());
                    totalGrades += value;
                }
                grades[i] = totalGrades / 3;
            }

            for (int i = 0; i < studentCount; i++)
            {
                Console.WriteLine($"{studentsName[i]} icin {grades[i]}.");
                if (grades[i] > 50)                {
                    Console.WriteLine($"{studentsName[i]} sinifi gecti");
                }
                else
                {
                    Console.WriteLine($"{studentsName[i]} sinifi gecemedi");
                }
            }

            #endregion
        }
    }
}
