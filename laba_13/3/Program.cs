using System;
using System.Collections.Generic;
using System.Linq;

public class Student
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public int GroupNumber { get; set; }
    public int Age { get; set; }
}

public class Program
{
    public static void Main(string[] args)
    {
        List<Student> students = new List<Student>
        {
            new Student { FirstName = "Sara", LastName = "Mills", GroupNumber = 1, Age = 24 },
            new Student { FirstName = "Andrew", LastName = "Gibson", GroupNumber = 2, Age = 21 },
            new Student { FirstName = "Craig", LastName = "Ellis", GroupNumber = 1, Age = 19 },
            new Student { FirstName = "Steven", LastName = "Cole", GroupNumber = 2, Age = 35 },
            new Student { FirstName = "Andrew", LastName = "Carter", GroupNumber = 2, Age = 15 }
        };

        var studentsByAge = students
            .Where(s => s.Age >= 18 && s.Age <= 24);
        foreach (var s in studentsByAge)
        {
            Console.WriteLine($"{s.FirstName} {s.LastName} {s.Age}");
        }
    }
}