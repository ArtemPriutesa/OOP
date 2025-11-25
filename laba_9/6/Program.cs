using System;
using System.Collections.Generic;
using System.Linq; 

// ----------------------------------------------------
// Клас Box<T>
// ----------------------------------------------------
class Box<T> where T : IComparable<T>
{
    // ВИПРАВЛЕНО: Прибрано T?
    public T Data { get; protected set; } 

    // ВИПРАВЛЕНО: Прибрано T?
    public Box(T data) 
    {
        this.Data = data;
    }
    
    // ПЕРЕВАНТАЖЕННЯ ОПЕРАТОРА <
    public static bool operator <(Box<T> el1, Box<T> el2)
    {
        // Перевірка на null: el1?.Data або el2?.Data
        if (el1 is null || el2 is null || el1.Data is null || el2.Data is null)
        {
            return false;
        }
        return el1.Data.CompareTo(el2.Data) < 0;
    }

    // ПЕРЕВАНТАЖЕННЯ ОПЕРАТОРА >
    public static bool operator >(Box<T> el1, Box<T> el2)
    {
        // Перевірка на null
        if (el1 is null || el2 is null || el1.Data is null || el2.Data is null)
        {
            return false;
        }
        return el1.Data.CompareTo(el2.Data) > 0;
    }

    public override string ToString()
    {
        // Обробка null-значень внутрішніх даних
        if (this.Data == null)
        {
            return $"{typeof(T).FullName}: null";
        }
        
        return $"{this.Data.GetType().FullName}: {this.Data}";
    }
}

// ----------------------------------------------------
// Клас Program
// ----------------------------------------------------
class Program
{
    // Метод CountCompare (використовує CompareTo замість оператора > для generic)
    static int CountCompare<T>(List<Box<T>> list, Box<T> el) where T : IComparable<T>
    {
        int k = 0;
        // Перевірка, щоб уникнути NullReferenceException, якщо el.Data є null
        if (el.Data == null) return 0; 

        foreach (var l in list)
        {
            // Перевірка, щоб уникнути NullReferenceException, якщо l.Data є null
            if (l.Data == null) continue; 
            
            // Використовуємо CompareTo, щоб обійти обмеження C# у generic-методах
            if (l.Data.CompareTo(el.Data) > 0) 
            {
                k++;
            }
        }
        return k;
    }

    static void Main()
    {
        List<Box<string>> Boxes = new List<Box<string>>();
        
        Console.Write("Enter N: ");
        // Додано '!' для придушення попередження про null
        int n = int.Parse(Console.ReadLine()!); 
        
        for (int i = 0; i < n; i++)
        {
            string s = Console.ReadLine()!; 
            Box<string> B = new Box<string>(s);
            Boxes.Add(B);
        }
        
        Console.Write("Enter element: ");
        string el = Console.ReadLine()!;
        
        Box<string> E = new Box<string>(el);
        
        Console.WriteLine(CountCompare(Boxes, E));
    }
}