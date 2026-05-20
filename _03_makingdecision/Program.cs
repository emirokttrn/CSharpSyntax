namespace _03_makingdecision
{
    class Program
    {

        public static void Main(string[] args)
        {
            #region ifelse
            // string password=Console.ReadLine();
            // if(password=="a")
            // {
            //     Console.WriteLine(cevap());
            //     
            //     Console.WriteLine("sifre dogru");
            //     
            // }
            // else if (password == "b")
            // {
            //     Console.WriteLine("yanlis");
            // }

            // string capital=Console.ReadLine().ToUpper();
            // string country = Console.ReadLine().ToLower();
            // if (capital == "I" && country == "q")
            // {
            //     Console.WriteLine("I'm an Italian");
            // }
            // else if (capital == "O" || country == "acac")
            // {
            //     Console.WriteLine("I'm a small Italian");
            // }100
            // else
            // {
            //     Console.WriteLine("I'm an");
            // }
            // int sinav1=int.Parse(Console.ReadLine());
            // int sinav2=int.Parse(Console.ReadLine());
            // int sinav3=int.Parse(Console.ReadLine());
            // int average=(sinav1+sinav2+sinav3)/3;
            // if (average > 90)
            // {
            //     average = average - 90;
            //     Console.WriteLine(average);
            // }
            // else if (average < 90 && average > 70)
            // {
            //     average = average - 70;
            // }
            // else
            // {
            //     average = average - 100;
            // }
            #endregion
#region modmedian
// int number= int.Parse(Console.ReadLine());
// int number2 = int.Parse(Console.ReadLine());
// if (number % number2 == 0)
// {
//     Console.WriteLine("sayi cifttir");
// }
// else
// {
//     Console.WriteLine("sayi tektir");
// }
#endregion
#region switch
// int aynumaarasi = int.Parse(Console.ReadLine());
// switch (aynumaarasi)
// {
//     case 1: 
//         Console.WriteLine("ocak");
//         break;
//     case 2:
//         Console.WriteLine("subat");
//         break;
//     case 3:
//         Console.WriteLine("mart");
//         break;
//     case 4:
//         Console.WriteLine("nisan");
//         break;
//     default:
//         Console.WriteLine("yok");
//         break;
// }
#endregion
            
#region TERNARY OPERATORU

int yas = 20;
string sonuc = yas >= 18 ? "yetiskin" : "cocuk";
Console.WriteLine(sonuc);

int x = int.Parse(Console.ReadLine());
int y =int.Parse(Console.ReadLine());
string z = x>y ? "x daha buyuk" : "y daha buyuk";
Console.WriteLine(z);



        }

        // public static string cevap()
        // {
        //     return "cevap dogru";
        // }
        


        #endregion
    }
}