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

    public Person() : this("nema", 1) { }
    public Person(int age) : this("nema", age) { }
    public Person(string name, int age)
    {
        this.name = name;
        this.age = age;
    }
    public void Print()
    {
        Console.WriteLine($"{Name} {Age}");
    }
}

class Program
{
    static void Main()
    {
        var p1 = new Person();
        var p2 = new Person(25);
        var p3 = new Person("name 1 2 3", 30);

        p1.Print();
        p2.Print();
        p3.Print();
    }
}