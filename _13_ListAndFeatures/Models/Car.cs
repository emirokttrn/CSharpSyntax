using System.Reflection.Emit;

namespace _13_ListAndFeatures.Models;


public class Car
{
    protected string brand;
    protected string model;
    protected int year;


    public Car(string brand, string model, int year)
    {
        this.brand = brand;
        this.model = model;
        this.year = year;
    }

    public void CarDetails()
    {
        Console.WriteLine($"Brand: {brand}");
        Console.WriteLine($"Model: {model}");
        Console.WriteLine($"Year: {year}");
    }

    public override string ToString()

    {

        return $"Brand: {brand} Model: {model} Year: {year}";

    }
}