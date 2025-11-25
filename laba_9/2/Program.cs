using System;
using System.Collections.Generic;

class Box<T>
{
    public T Data { get; protected set; }

    public Box(T data) 
    {
        this.Data = data;
    }

    public override string ToString()
    {
        if (this.Data == null)
        {
            return $"{typeof(T).FullName}: null";
        }
        
        return $"{this.Data.GetType().FullName}: {this.Data}";
    }
}


class Program
{
    static void Main()
    {
        Console.Write("Enter N: ");
        int n = int.Parse(Console.ReadLine()!); 
        
        for (int i = 0; i < n; i++)
        {
            string s = Console.ReadLine()!; 
            
            Box<string> B = new Box<string>(s);
            Console.WriteLine(B.ToString());
        }
    }
}