namespace egitimserisi // projeye verilen ad
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //komutlari saklayip gostermeye yarar region
            #region yazdirma komutlari  
            // Console.WriteLine("Hello World!");
            // Console.Read(); // ekranin beklemesi icin yazilan komut
            // Console.WriteLine("YEMEK KATOGORILERI");
            // Console.WriteLine("1-ana yemek"); 
            #endregion

            #region string
// string degisken = "Hello World!";
// string customername;
// string email="mail@mail.com";
// string customerphone, surname;
// customername = "emir";
// customerphone = "123";
// surname = "deneme";
// Console.WriteLine(degisken);
// Console.WriteLine(customername + " " + customerphone + " " + surname + " " + email);
//             Console.WriteLine($"{degisken}");
//
            #endregion
            #region intdegiskenler

            int number;
            int yemekprice = 100;
            int limonata = 200;
            int total = limonata + yemekprice;
            Console.WriteLine(yemekprice);
            Console.WriteLine(limonata);
           Console.WriteLine(total); 
            #endregion
            stringdeneme avo = new stringdeneme();
            avo.sayac();
        }
    }
}