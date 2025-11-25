using System;
using System.Collections.Generic;
using System.Linq;

public class Student
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    // Колекція для зберігання оцінок
    public List<int> Marks { get; set; } = new List<int>(); 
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
            
            if (parts.Length < 2)
            {
                continue; 
            }

            var student = new Student 
            { 
                FirstName = parts[0], 
                LastName = parts[1] 
            };
            
            for (int i = 2; i < parts.Length; i++)
            {
                if (int.TryParse(parts[i], out int mark))
                {
                    student.Marks.Add(mark);
                }
            }
            students.Add(student);
        }


        var weakStudents = students
            .Where(s => s.Marks.Count(m => m <= 3) >= 2);


        foreach (var s in weakStudents)
        {
            Console.WriteLine($"{s.FirstName} {s.LastName}");
        }
    }
}