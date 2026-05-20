using System;
using _15_LINQ.models;

namespace _15_LINQ;

internal class Program {

    static void Main(string[] args)
    {

        List<User> users = new List<User>();
        users.Add(new User(1, "Alice", "a@gmail.com",21));
        users.Add(new User(2, "job", "b@utlook.com", 22));
        users.Add(new User(3, "Charlie", "c@gmail.com", 23));
        users.Add(new User(4, "Chaq", "d@edu.com", 24));
        // WHERE ORNEGI
        users.Where(u => u.Age >= 22).ToList().ForEach(u => Console.WriteLine(u));
        Console.WriteLine();
       users.Where(a=>a.Email.Contains("@gmail.com")).ToList().ForEach(a=>Console.WriteLine(a));
       Console.WriteLine();
       users.Where(user=>user.Name.Contains("a") || user.Name.Contains("A")).ToList().ForEach(user=>Console.WriteLine(user));
       Console.WriteLine(); 
       
       var liste = new List<int> { 1, 2, 3, 4, 5, 6 };
       liste.Where(a=>a>=4).ToList().ForEach(a=>Console.WriteLine(a));
       
       // ORDERBY ORNEGI
       
       users.OrderBy(u=>u.Name).ToList().ForEach(a=>Console.WriteLine(a));// kucuktenbuyuge
       Console.WriteLine();
       users.Where(user => user.Email.Contains("@gmail.com")).ToList().OrderBy(u => u.Email).ToList().ForEach(a=>Console.WriteLine(a));
       Console.WriteLine();
       users.OrderByDescending(u=>u.Age).ToList().ForEach(a=>Console.WriteLine(a));
       Console.WriteLine();
    
       //SELECT ORNEGI
       var isimler = new List<string> { "ali", "veli", "ayşe" };

       isimler.Select(x => x.ToUpper()).ToList().ForEach(x       => Console.WriteLine(x));
       Console.WriteLine();
       isimler.Select((x, i) => $"{i}: {x}").ToList().ForEach(x => Console.WriteLine(x));

       Console.WriteLine();
       var siniflar = new List<List<string>> {
           new List<string> { "Ali", "Veli" },
           new List<string> { "Ayse" }
       };
       siniflar.SelectMany(x => x).ToList().ForEach(x => Console.WriteLine(x));


    }

}