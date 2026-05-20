using _12._3_OOPthirdLesson.modul;

internal class Program

{
    
    static void Main(string[] args)

    {

        BMW bmw = new BMW("M5", 2022, "Black");

        bmw.CarInfo();

        bmw.StartEngine();

        bmw.Drift();
        bmw.doldurulabilir();
        

        Console.WriteLine();

        Mercedes mercedes = new Mercedes("AMG", 2023, "White");

        mercedes.CarInfo();

        mercedes.StartEngine();

        mercedes.OpenSunroof();
        
        mercedes.doldurulabilir();
        Console.WriteLine();

        Tesla tesla = new Tesla("Model S", 2024, "Red");

        tesla.CarInfo();

        tesla.StartEngine();

        tesla.AutoPilot();
        
        tesla.doldurulabilir(); 

    }

}