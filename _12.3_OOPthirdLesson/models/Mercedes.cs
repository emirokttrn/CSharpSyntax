using _12._3_OOPthirdLesson.InterfaceForCar;

namespace _12._3_OOPthirdLesson.modul;

public class Mercedes : Car, IYenidenDoldurulabilir

{

    public Mercedes(string model, int year, string color)

        : base(model, year, color)

    {

    }

    public override void StartEngine()

    {

        Console.WriteLine("Mercedes sessiz sekilde calisti");

    }

    public void OpenSunroof()

    {

        Console.WriteLine("Sunroof acildi");

    }
    public void doldurulabilir()
    {
        Console.WriteLine("benzın dolduruluyor...");
        StartEngine();
    }

}