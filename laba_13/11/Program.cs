using System;
using System.Collections.Generic;
using System.Linq;


public class StudentSpecialty
{
    public string SpecialtyName { get; set; } = string.Empty;
    
    public string FacultyNumber { get; set; } = string.Empty;
}

public class Student
{
    public string StudentName { get; set; } = string.Empty;
    public string FacultyNumber { get; set; } = string.Empty;
}

public class Program
{
    public static void Main(string[] args)
    {
        List<StudentSpecialty> specialties = new List<StudentSpecialty>();
        List<Student> students = new List<Student>();
        string? input;

        
        while ((input = Console.ReadLine()) != null && input != "Students:")
        {
            var parts = input.Split(' ');

            string facNum = parts.Last();

            string specialty = string.Join(" ", parts.Take(parts.Length - 1));

            specialties.Add(new StudentSpecialty
            {
                SpecialtyName = specialty,
                FacultyNumber = facNum
            });
        }

        while ((input = Console.ReadLine()) != null && input != "END")
        {
            var parts = input.Split(' ');

            string facNum = parts[0];

            string name = string.Join(" ", parts.Skip(1));

            students.Add(new Student
            {
                FacultyNumber = facNum,
                StudentName = name
            });
        }

        
        var joinedData = students.Join(
            specialties,
            student => student.FacultyNumber,//номер з студентів
            spec => spec.FacultyNumber,//номер з предметів
            (student, spec) => new//створення нового обєкту з потрібних полів
            {
                student.StudentName,
                student.FacultyNumber,
                spec.SpecialtyName
            })

            .OrderBy(s => s.StudentName);

        foreach (var item in joinedData)
        {
            Console.WriteLine($"{item.StudentName} {item.FacultyNumber} {item.SpecialtyName}");
        }
    }
}