namespace _12._3_OOPthirdLesson.modul;

public abstract class Car

{

    protected string model;

    protected int year;

    protected string color;

    public Car(string model, int year, string color)

    {

        this.model = model;

        this.year = year;

        this.color = color;

    }

    public void CarInfo()

    {
        
        Console.WriteLine($"Model : {model}");

        Console.WriteLine($"Year  : {year}");

        Console.WriteLine($"Color : {color}");

    }

    public abstract void StartEngine();

}