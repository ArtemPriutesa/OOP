using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq; 

static class Sorter 
{
    public static void Sort<T>(CustomList<T> customList) where T : IComparable<T>
    {
        customList.InternalList.Sort(); 
    }
}

class CustomList<T> : IEnumerable<T> where T : IComparable<T>
{
    private readonly List<T> list = new List<T>(); 
    
    public List<T> InternalList => list; 

    public bool IsEmpty => list.Count == 0;


    public void Add(T el)
    {
        list.Add(el);
    }
    
    public T Remove(int index)
    {
        if (index < 0 || index >= list.Count)
        {
            throw new ArgumentOutOfRangeException(
                nameof(index), "Index was out of range. List is empty or index is invalid.");
        }
        
        T element = list[index];
        list.RemoveAt(index);
        return element;
    }
    
    public bool Contains(T element)
    {
        return list.Contains(element);
    }
    
    public void Swap(int i1, int i2)
    {
        if (i1 < 0 || i1 >= list.Count || i2 < 0 || i2 >= list.Count)
        {
             throw new ArgumentOutOfRangeException("One or both indices are out of range.");
        }

        T temp = list[i1];
        list[i1] = list[i2];
        list[i2] = temp;
    }
    

    public int CountGreater(T element)
    {
        return list.Count(x => x.CompareTo(element) > 0);
    }
    
    public T Max()
    {
        if (list.Count == 0) 
        {
            throw new InvalidOperationException("List is empty."); 
        }
        return list.Max()!;
    }
    
    public T Min()
    {
        if (list.Count == 0) 
        {
            throw new InvalidOperationException("List is empty.");
        }
        return list.Min()!;
    }
    
    public void Print()
    {
        foreach (var l in this) Console.WriteLine(l);
    }

    public IEnumerator<T> GetEnumerator()
    {
        return list.GetEnumerator();
    }
    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}

class Program
{
    static void Main()
    {
        CustomList<string> C = new CustomList<string>();
        
        while (true)
        {
            string[] input = Console.ReadLine()!.Split();
            
            try
            {
                string command = input[0].ToLower();
                
                if (command == "end") break;
                
                else if (command == "add")
                {
                    C.Add(input[1]!);
                }
                else if (command == "max")
                {
                    Console.WriteLine(C.Max());
                }
                else if (command == "min")
                {
                    Console.WriteLine(C.Min());
                }
                else if (command == "greater")
                {
                    Console.WriteLine(C.CountGreater(input[1]!));
                }
                else if (command == "swap")
                {
                    C.Swap(int.Parse(input[1]!), int.Parse(input[2]!));
                }
                else if (command == "contains")
                {
                    Console.WriteLine(C.Contains(input[1]!));
                }
                else if (command == "remove")
                {
                    C.Remove(int.Parse(input[1]!)); 
                }
                else if (command == "sort")
                {
                    Sorter.Sort(C);
                }
                else if (command == "print")
                {
                    C.Print();
                }
                else
                {
                    throw new Exception("Wrong command!");
                }
            }
            catch (IndexOutOfRangeException)
            {
                Console.WriteLine("Missing arguments for the command.");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}