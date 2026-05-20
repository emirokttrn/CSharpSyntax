using System;


using OPPfirstlesson.EnumMotorType;

namespace OPPfirstlesson.model;

public class Car
{
    public string model {get; private set;}
    public string color {get; set;}
    public string owner {get; set;}
    private int year;
    private Random random = new Random();
    
    private int km;
    private bool serviceTime = false;
    private MotorType motorType {get;}
    private DiskStuations diskStuation {get;}

    public Car(string model, string color,string owner, int year, int km ,MotorType motorType)
    {
        this.model = model;
        this.color = color;
        this.owner = owner;
        this.year = year;
        this.km = km;
        this.motorType = motorType;
    }

    public Car()
    {
        
    }
    
    public int Year
    {
        get => year;
        set => year = value;
    }

    public int Km
    {
        get => km;
        set
        {
            km=random.Next(0, 1000);
            if (km >= 0)
            {
                km = value;
            }
            else
            {
                Console.WriteLine("Km negatif olamaz");
            }
        }
    }

    public void PrintCar()
    {
        Console.WriteLine($"Model: {model}, Color: {color}, Year: {year}");
    }
    

    public bool ServiceTime()
    {
        Random random = new Random();
        km = random.Next(0,1000);
        if (km > 400)
        {
            km = random.Next(0, 1000);
            
            serviceTime = true;
            Console.WriteLine("Aracinizin km si 400 uzerinde oldugu icin servis zamani geldi aracin kilometresi: " + km );
            return serviceTime;
        }
        else
        {
            Console.WriteLine("Aracinizin km si 400 uzerinde olmadigi icin servis zamani gelmedi");
            return serviceTime;
        }
    }
    public void BenzinHesaplama(double benzin)
    {
        Console.WriteLine($"Benzin Litresi: {benzin} ve gideceginiz km de su kadar {km} size toplam gelen method cok sacma btw {km*benzin}");
    }

    public DiskStuations GetDiskStuation()
    {
        int value = random.Next(0,3);
        return (DiskStuations) value;
    }
}