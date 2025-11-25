using System;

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

    public Person() { }
    public Person(string name, int age)
    {
        this.name = name;
        this.age = age;
    }
}

class Program
{
    static void Main()
    {
        var pablo = new Person { Name = "Pablo", Age = 66 };
        var pigel = new Person { Name = "Migel", Age = 14 };

        
        var atatat = new Person("ATATATA", 43);

        Console.WriteLine($"{pablo.Name} {pablo.Age}");
        Console.WriteLine($"{pigel.Name} {pigel.Age}");
        Console.WriteLine($"{atatat.Name} {atatat.Age}");
    }
}