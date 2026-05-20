using System;

namespace _10_ExceptionHandling
{
    internal class Program
    {
        static void Main(string[] args)
        {
//             int  x = int.Parse(Console.ReadLine());
//             int  y = int.Parse(Console.ReadLine());       
// throw new Exception();

            try
            {
                int x = int.Parse(Console.ReadLine());
                int y = int.Parse(Console.ReadLine());
                Console.WriteLine(Program.bolme(x, y));
                
            }
            catch (DivideByZeroException e) //0'a bolme biliyom zatne
            {
                Console.WriteLine(e.Message);
            }
            catch (FormatException e) // dogru formatta girme
            {
                Console.WriteLine(e.Message);
            }
            catch (OverflowException e) //overflow hatasi bir datatypenin belirli bi boundu olur
            {
                Console.WriteLine(e.Message);
            }
            catch (ArgumentNullException e) //method veya func bos gonderilirse bu hata atilir
            {
                Console.WriteLine(e.Message);
            }
            finally
            {
                Console.WriteLine("Good bye");
            }
            
        }
        static int bolme(int x, int y)
        {
            int sonuc = x / y;
            return sonuc;
        }
    }
}

