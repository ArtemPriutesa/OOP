using System;
using System.Collections.Generic;
using System.Linq;

public class Student
{
    public string FacultyNumber { get; set; } = string.Empty;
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
                FacultyNumber = parts[0] 
            };
            
            for (int i = 1; i < parts.Length; i++)
            {
                student.Marks.Add(int.Parse(parts[i]));
            }
            students.Add(student);
        }

        var enrolledStudents = students
            .Where(s => s.FacultyNumber.EndsWith("14") || s.FacultyNumber.EndsWith("15"));//вибірка елементів

        foreach (var s in enrolledStudents)
        {
            Console.WriteLine(string.Join(" ", s.Marks));
        }
    }
}