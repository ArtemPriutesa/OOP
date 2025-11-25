using System;
using System.Collections.Generic;
using System.Linq; 
using System.Globalization; 

class Box<T> where T : IComparable<T>
{
    public T Data { get; protected set; } 

    public Box(T data) 
    {
        this.Data = data;
    }
    
    
    public static bool operator <(Box<T> el1, Box<T> el2)
    {
        if (el1 is null || el2 is null || el1.Data is null || el2.Data is null)
        {
            return false;
        }
        return el1.Data.CompareTo(el2.Data) < 0;
    }

    public static bool operator >(Box<T> el1, Box<T> el2)
    {
        if (el1 is null || el2 is null || el1.Data is null || el2.Data is null)
        {
            return false;
        }
        return el1.Data.CompareTo(el2.Data) > 0;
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
    static int CountCompare<T>(List<Box<T>> list, Box<T> el) where T : IComparable<T>
    {
        int k = 0;
        if (el.Data == null) return 0; 

        foreach (var l in list)
        {
            if (l.Data == null) continue; 
            
            
            if (l.Data.CompareTo(el.Data) > 0) 
            {
                k++;
            }
        }
        return k;
    }

    static void Main()
    {
        List<Box<double>> Boxes = new List<Box<double>>();
        
        Console.Write("Enter N: ");
        int n = int.Parse(Console.ReadLine()!); 
        
        for (int i = 0; i < n; i++)
        {
            double d = double.Parse(Console.ReadLine()!, CultureInfo.InvariantCulture); 
            
         
            Box<double> B = new Box<double>(d);
            Boxes.Add(B);
        }
        
        Console.Write("Enter element: ");
        
        string elInput = Console.ReadLine()!;
        double el = double.Parse(elInput, CultureInfo.InvariantCulture);
        
        Box<double> E = new Box<double>(el);
        
        Console.WriteLine(CountCompare(Boxes, E));
    }
}