using System;
namespace _04_loops
{

    internal class Program
    {
         static void Main(string[] args)
        {
            Console.WriteLine("LOOPS");

            #region fordongusu

            // for (int i = 1; i <= 10; i++)
            // {
            //     for (int j = 1; j <= 10; j++)
            //     {
            //         int sum = i * j;
            //         Console.WriteLine($"{i} x {j} = {sum}");
            //     }
            //     Console.WriteLine(i + " carpanlari");
            // }
            // int finishvalue = int.Parse(Console.ReadLine());
            // for (int i = 1; i <= finishvalue; i++)
            // {
            //     Console.WriteLine(i);
            // }  
            #endregion
            
            #region forfongusunkararyapisi

            // int count = 0;
            // int totalvalue = 0;
            // for (int i = 1; i <= 100; i++)
            // {
            //     if (i % 5 == 0)
            //     {
            //         totalvalue += i;
            //         Console.WriteLine(i);
            //         count++;
            //     } 
            //      
            // }
            // Console.WriteLine(totalvalue);
            // Console.WriteLine(count);
         //    int totalbacterium = 1;
         //    for (int i = 1; i <= 24; i++)
         //    {
         // totalbacterium *= 2;
         // Console.WriteLine($"bu saate {i} kadar {totalbacterium} bakteri oldu");
         //    }
         //    
            
            #endregion

            #region whiledongusu

            /*
             while(sart)
             {
             islemler
             }
             */
            // int i = 1;
            // while (i < 10)
            // {
            //     Console.WriteLine(i);
            //     i++;
            // }
            // int i = 1;
            // int sum = 0;
            // while (i <= 10)
            // {
            //     sum += i;
            //     i++;
            //     Console.WriteLine(sum);
            // }
            // Console.WriteLine(sum);
            int number =int.Parse(Console.ReadLine());
            int yuzlerbasamagi = number / 100;
            int onlarbasamagi = (number%100) / 10;
            int birlerbasamagi = number % 10;
            int sum=yuzlerbasamagi+birlerbasamagi+onlarbasamagi;
            Console.WriteLine(sum);
        
            

            #endregion


            Console.Read();
        }
    }
    
}