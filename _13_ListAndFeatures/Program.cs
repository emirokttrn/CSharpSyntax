using _13_ListAndFeatures.Models;
using System;
namespace _13_ListAndFeatures;

    internal class Program
    {
        static void Main(string[] args)
        {
            
            List<Car> cars = new List<Car>();
            cars.Add(new Car("Toyota", "Camry", 2020));
            cars.Add(new Car("Honda", "Civic", 2019)); 
            cars.Add(new Car("Ford", "Mustang", 2021));
            cars.Add(new Car("Audi", "A5", 2022));
            cars.Add(new Car("BMW", "520", 2023));
           Console.WriteLine("Car details in the list:");
           foreach (var car in cars)
           {
               Console.WriteLine(car);
           }
           Console.WriteLine($"{cars.Count} cars in the list.");
           cars.Remove(cars[0]);
           cars.ForEach(car => Console.WriteLine(car));
           
           if (cars.Contains(cars[0]))
           {
               Console.WriteLine("The list contains the car.");
           }
           else
           {
               Console.WriteLine("The list does not contain the car.");
           }   
           
           
           
           
           
           
           cars.Clear();
           foreach (var car in cars)
           {
               Console.WriteLine(car);
           }

           Console.WriteLine($"Count after clearing: {cars.Count}");
            
            
            
            
            
            
            
            
            
            
            
            
            
            
           
            
            
            // List<string> names = new List<string>();
            // names.Add("Alice");
            // names.Add("Bob");
            // names.Add("Charlie");
            // Console.WriteLine("Names in the list:");
            // foreach (var name in names)
            // {
            //     Console.WriteLine(name);
            // }
            //
            // // List features
            // Console.WriteLine($"Count: {names.Count}");
            // Console.WriteLine($"Contains 'Bob': {names.Contains("Bob")}");
            // names.Remove("Alice");
            // Console.WriteLine("After removing 'Alice':");
            // foreach (var name in names)
            // {
            //     Console.WriteLine(name);
            // }
            
            
        }
    }
    
    