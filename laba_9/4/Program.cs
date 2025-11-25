using System;
using System.Collections.Generic;
using System.Linq; 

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
    
    static void Swap<T>(List<T> list, int ind1, int ind2)
    {
        T temp = list[ind1];
        list[ind1] = list[ind2];
        list[ind2] = temp;
    }

    static void Main()
    {
        List<Box<string>> Boxes = new List<Box<string>>();
        
        Console.Write("Enter N: ");

        int n = int.Parse(Console.ReadLine()!); 
        
        for (int i = 0; i < n; i++)
        {
        
            string s = Console.ReadLine()!; 
            
            Box<string> B = new Box<string>(s);
            Boxes.Add(B);
        }
        
        Console.Write("Enter 2 indexes: ");
        
        string[] input = Console.ReadLine()!.Split(); 
        
        
        int ind1 = int.Parse(input[0]!); 
        int ind2 = int.Parse(input[1]!);
        
        Swap(Boxes, ind1, ind2); 
        
        foreach (var b in Boxes)
        {
            Console.WriteLine(b.ToString());
        }
    }
}