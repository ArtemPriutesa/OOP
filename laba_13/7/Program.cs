using System;
using System.Collections.Generic;
using System.Linq;

public class Student
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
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
            var student = new Student 
            { 
                FirstName = parts[0], 
                LastName = parts[1] 
            };
            
            for (int i = 2; i < parts.Length; i++)
            {
                foreach(char markChar in parts[i])
                {
                    student.Marks.Add(int.Parse(markChar.ToString()));
                }
            }
            students.Add(student);
        }

        var excellentStudents = students
            .Where(s => s.Marks.Any(m => m == 6));

        foreach (var s in excellentStudents)
        {
            Console.WriteLine($"{s.FirstName} {s.LastName}");
        }
    }
}