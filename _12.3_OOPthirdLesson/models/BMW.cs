using _12._3_OOPthirdLesson.InterfaceForCar;

namespace _12._3_OOPthirdLesson.modul;



public class BMW : Car, IYenidenDoldurulabilir

{

    public BMW(string model, int year, string color)

        : base(model, year, color)

    {

    }

    public override void StartEngine()

    {

        Console.WriteLine("BMW motoru calisti");

    }

    public void Drift()

    {

        Console.WriteLine("BMW drift yapti");

    }
    public void doldurulabilir()
    {
        Console.WriteLine("benzın dolduruluyor...");
        StartEngine();
    }

}