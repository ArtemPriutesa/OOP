using System;
using System.Collections.Generic;

class Box<T>
{
    public T Data { get; protected set; }

    public Box(T data) 
    {
        Data = data;
    }

    public override string ToString()
    {
        if (Data == null)
        {
            return $"{typeof(T).FullName}: null";
        }
        
        return $"{Data.GetType().FullName}: {Data}" ;
    }
}


class Program
{
    static void Main()
    {
        Console.Write("Enter an int: ");
        string inputInt = Console.ReadLine()!; 
        
        int data = int.Parse(inputInt);
        Box<int> B = new Box<int>(data);
        Console.WriteLine(B.ToString());

        Console.Write("Enter a string: ");
        string inputString = Console.ReadLine()!; 
        Box<string> B2 = new Box<string>(inputString);
        Console.WriteLine(B2.ToString());
    }
}