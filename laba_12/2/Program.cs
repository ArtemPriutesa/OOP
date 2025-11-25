using System;
using System.Collections.Generic;
using System.Linq;

public interface ISubject
{
    string Name { get; }
    // Метод, який буде викликаний у відповідь на подію KingAttacked
    void HandleKingAttack(); 
}

public class Footman : ISubject
{
    public string Name { get; private set; }

    public Footman(string name)
    {
        this.Name = name;
    }

    public void HandleKingAttack()
    {
        Console.WriteLine($"Footman {this.Name} in a panic!");
    }
}

public class RoyalGuard : ISubject
{
    public string Name { get; private set; }

    public RoyalGuard(string name)
    {
        this.Name = name;
    }

    // реакція охоронця на атаку короля
    public void HandleKingAttack()
    {
        Console.WriteLine($"Royal guard {this.Name} is protected!");
    }
}

public class King
{
    public event Action? KingAttacked; 

    public string Name { get; private set; }

    public King(string name)
    {
        this.Name = name;
    }

    // Метод для запуску події
    public void OnKingAttack()
    {
        Console.WriteLine($"King {this.Name} is under attack!");

        KingAttacked?.Invoke();
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        var subjects = new Dictionary<string, ISubject>();

        string? kingName = Console.ReadLine();

        if (kingName == null) return;
        
        King king = new King(kingName);

        string? guardInput = Console.ReadLine();
        // Розбиваємо рядок на окремі імена
        string[] guardNames = guardInput?.Split(' ') ?? Array.Empty<string>(); 
        
        foreach (var name in guardNames)
        {
            var guard = new RoyalGuard(name);
            subjects.Add(guard.Name, guard);
            
            
            king.KingAttacked += guard.HandleKingAttack;
        }

        string? footmanInput = Console.ReadLine();
        string[] footmanNames = footmanInput?.Split(' ') ?? Array.Empty<string>(); 

        foreach (var name in footmanNames)
        {
            var footman = new Footman(name);
            subjects.Add(footman.Name, footman);
            
            king.KingAttacked += footman.HandleKingAttack;
        }

        string? command; 
        
        while ((command = Console.ReadLine()) != "End")
        {
            if (command == null) 
            {
                break;
            }
            
            string[] parts = command.Split(' ');
            string action = parts[0];

            if (action == "Attack" && parts[1] == "King")
            {
               
                king.OnKingAttack();
            }
            
            else if (action == "Kill")
            {
                string nameToKill = parts[1];
                
                if (subjects.ContainsKey(nameToKill))
                {
                    ISubject subjectToKill = subjects[nameToKill];
                    
                    
                    king.KingAttacked -= subjectToKill.HandleKingAttack;
                    
                    subjects.Remove(nameToKill);
                }
            }
        }
    }
}