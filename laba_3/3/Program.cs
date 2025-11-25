using System;
using System.Collections.Generic;
using System.Linq;

class Person
{
    private string name;
    private int age;
    public string Name
    {
        get => name;
        set => name = value;
    }
    public int Age
    {
        get => age;
        set => age = value;
    }
    public Person() : this("No name", 1) { }
    public Person(int age) : this("No name", age) { }
    public Person(string name, int age)
    {
        this.name = name;
        this.age = age;
    }
}
class Family
{
    private List<Person> members = new();
    public void AddFamily(Person member)
    {
        members.Add(member);
    }
    public Person GetOldest()
    {
        return members.OrderByDescending(m => m.Age).FirstOrDefault();
    }
}
class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine()!);
        var family = new Family();
        for (int i = 0; i < n; i++)
        {
            var input = Console.ReadLine()!.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            string name = input[0];
            int age = int.Parse(input[1]);
            family.AddFamily(new Person(name, age));
        }
        var oldest = family.GetOldest();
        if (oldest != null)
        {
            Console.WriteLine($"{oldest.Name} {oldest.Age}");
        }
        Console.ReadLine();
    }
}