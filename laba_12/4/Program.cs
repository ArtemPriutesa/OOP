using System;
using System.Collections.Generic;
using System.Linq;

public interface IKillable
{
    string Name { get; }
    event Action<IKillable> SubjectDied;
    void HandleKingAttack();
    void TakeHit();
}

public class RoyalGuard : IKillable
{
    private int health = 3;
    public string Name { get; }
    public event Action<IKillable>? SubjectDied;

    public RoyalGuard(string name)
    {
        this.Name = name;
    }

    public void HandleKingAttack()
    {
        Console.WriteLine($"Royal Guard {this.Name} is defending!");
    }

    public void TakeHit()
    {
        this.health--;
        if (this.health <= 0)
        {
            Console.WriteLine($"Royal Guard {this.Name} is dead!");
            this.SubjectDied?.Invoke(this);
        }
    }
}

public class Footman : IKillable
{
    private int health = 2;
    public string Name { get; }
    public event Action<IKillable>? SubjectDied;

    public Footman(string name)
    {
        this.Name = name;
    }

    public void HandleKingAttack()
    {
        Console.WriteLine($"Footman {this.Name} is panicking!");
    }

    public void TakeHit()
    {
        this.health--;
        if (this.health <= 0)
        {
            Console.WriteLine($"Footman {this.Name} is dead!");
            this.SubjectDied?.Invoke(this);
        }
    }
}

public class King
{
    public event Action? KingAttacked;
    public string Name { get; }

    public King(string name)
    {
        this.Name = name;
    }

    public void OnKingAttack()
    {
        Console.WriteLine($"King {this.Name} is under attack!");
        this.KingAttacked?.Invoke();
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        var subjects = new Dictionary<string, IKillable>();
        
        string? kingName = Console.ReadLine();
        if (kingName == null) return;
        King king = new King(kingName);

        string? guardInput = Console.ReadLine();
        string[] guardNames = guardInput?.Split(' ') ?? Array.Empty<string>();
        foreach (var name in guardNames)
        {
            IKillable guard = new RoyalGuard(name);
            subjects.Add(guard.Name, guard);
            king.KingAttacked += guard.HandleKingAttack;
            guard.SubjectDied += (subject) => 
            {
                king.KingAttacked -= subject.HandleKingAttack;
                subjects.Remove(subject.Name);
            };
        }

        string? footmanInput = Console.ReadLine();
        string[] footmanNames = footmanInput?.Split(' ') ?? Array.Empty<string>();
        foreach (var name in footmanNames)
        {
            IKillable footman = new Footman(name);
            subjects.Add(footman.Name, footman);
            king.KingAttacked += footman.HandleKingAttack;
            footman.SubjectDied += (subject) =>
            {
                king.KingAttacked -= subject.HandleKingAttack;
                subjects.Remove(subject.Name);
            };
        }

        string? command;
        while ((command = Console.ReadLine()) != "End")
        {
            if (command == null) break;
            
            string[] parts = command.Split(' ');
            string action = parts[0];

            if (action == "Attack" && parts.Length > 1 && parts[1] == "King")
            {
                king.OnKingAttack();
            }
            else if (action == "Kill" && parts.Length > 1)
            {
                string nameToKill = parts[1];
                if (subjects.ContainsKey(nameToKill))
                {
                    subjects[nameToKill].TakeHit();
                }
            }
        }
    }
}