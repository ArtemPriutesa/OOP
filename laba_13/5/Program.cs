using System;
using System.Collections.Generic;
using System.Linq;

public class Student
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}

public class Program
{
    public static void Main(string[] args)
    {
        List<Student> students = new List<Student>();
        string? input;

        while ((input = Console.ReadLine()) != null && input != "END")
        {
            var parts = input.Split(' ');
            students.Add(new Student 
            { 
                FirstName = parts[0], 
                LastName = parts[1], 
                Email = parts[2] 
            });
        }

        var gmailStudents = students
            .Where(s => s.Email.EndsWith("@gmail.com"));

        foreach (var s in gmailStudents)
        {
            Console.WriteLine($"{s.FirstName} {s.LastName}");
        }
    }
}