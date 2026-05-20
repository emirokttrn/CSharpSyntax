using System;
using OPPfirstlesson.EnumMotorType;
using OPPfirstlesson.model;

namespace OPPfirstlesson;

    internal class Program
    {
        static void Main(string[] args)
        {
             
            Car car = new Car("bmw","red","emir",2021,500,MotorType.Hybrid);
            Car car1 = new Car("mercedes","blue","demir",2023,500,MotorType.Electric);
          car.PrintCar();
          Console.WriteLine();
          Console.WriteLine();
     
          car1.ServiceTime();
          car1.BenzinHesaplama(50.31);
          Console.WriteLine(car1.GetDiskStuation());
        }
        
              
        
        
    }


