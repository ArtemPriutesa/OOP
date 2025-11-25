using System;
using System.Collections.Generic;
using System.Linq;

public class Student
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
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
                LastName = parts[1] 
            });
        }

        var sortedStudents = students
            .OrderBy(s => s.LastName)
            .ThenByDescending(s => s.FirstName);

        foreach (var s in sortedStudents)
        {
            Console.WriteLine($"{s.FirstName} {s.LastName}");
        }
    }
}