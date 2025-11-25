using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;

class Employee
{
    string name;
    double salary;
    string posada;
    string department;
    string email;
    int age;

    public Employee(string name, double salary, string posada, string department, string email = "n/a", int age = -1)
    {
        this.name = name;
        this.salary = salary;
        this.posada = posada;
        this.department = department;
        this.email = email;
        this.age = age;
    }
    public double Salary => salary;
    public string Department => department;
    public void Print()
    {
        Console.WriteLine($"{name} {salary:f2} {email} {age}");
    }
}

class Program
{
    static void Main()
    {
        
        int n = int.Parse(Console.ReadLine()!);
        var employees = new List<Employee>();
        for (int i = 0; i < n; i++)
        {
            var parts = Console.ReadLine()!.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            string name = parts[0];
            double salary = double.Parse(parts[1], CultureInfo.InvariantCulture);
            string posada = parts[2];
            string department = parts[3];
            string email = "n/a";
            int age = -1;
            if (parts.Length == 6)
            {
                email = parts[4];
                age = int.TryParse(parts[5], out int a) ? a : -1;
            }
            else if (parts.Length == 5)
            {
                if (parts[4].Contains("@"))
                    email = parts[4];
                else
                    age = int.TryParse(parts[4], out int a) ? a : -1;
            }

            employees.Add(new Employee(name, salary, posada, department, email, age));
        }
        var bestDept = employees
            .GroupBy(e => e.Department)//по департаменту
            .OrderByDescending(g => g.Average(e => e.Salary))//средна заплата
            .First();

        Console.WriteLine($"Найбільша середня зарплата: {bestDept.Key}");
        foreach (var emp in bestDept.OrderByDescending(e => e.Salary))
        {
            emp.Print();
        }
        Console.ReadLine();
    }
}
