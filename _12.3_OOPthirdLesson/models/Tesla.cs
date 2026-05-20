using _12._3_OOPthirdLesson.InterfaceForCar;

namespace _12._3_OOPthirdLesson.modul;



public class Tesla : Car , IYenidenDoldurulabilir
{
    public Tesla(string model, int year, string color)
        : base(model, year, color)
    {
    }

    public override void StartEngine()
    {
        Console.WriteLine("Tesla elektrik sistemi aktif");
    }

    public void AutoPilot()
    {
        Console.WriteLine("Otopilot aktif");
    }

  public  void doldurulabilir()
    {
        Console.WriteLine("sarj ediliyor...");  
        StartEngine();
    }
}