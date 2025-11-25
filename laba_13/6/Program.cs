using System;
using System.Collections.Generic;
using System.Linq;

public class Student
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
}

public class Program
{
    public static void Main(string[] args)
    {
        List<Student> students = new List<Student>();
        string? input;

        while ((input = Console.ReadLine()) != null && input != "END")
        {
            var parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries); 

            if (parts.Length < 3) 
            {
                continue; 
            }

            students.Add(new Student 
            { 
                FirstName = parts[0], 
                LastName = parts[1], 
                Phone = parts[2] 
            });
        }

        
        var sofiaStudents = students
             .Where(s => s.Phone.EndsWith("2"));

         foreach (var s in sofiaStudents)
         {
             Console.WriteLine($"{s.FirstName} {s.LastName}");
         }
    }
}