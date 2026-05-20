namespace _15_LINQ.models;


    public class User
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public int Age { get; set; }



        public User(int id, string name, string email, int age)
        {
            Id = id;
            Name = name;
            Email = email;
            Age = age;
        }



        public override string ToString()
        {
            return $"Id: {Id}, Name: {Name}, Email: {Email}, Age: {Age}";
        }
    }