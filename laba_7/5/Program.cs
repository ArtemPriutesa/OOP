using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

public interface ISoldier
{
    string Id { get; }
    string FirstName { get; }
    string LastName { get; }
}

public interface IPrivate : ISoldier
{
    decimal Salary { get; }
}

public interface ILieutenantGeneral : IPrivate
{
    IReadOnlyCollection<IPrivate> Privates { get; }
}

public interface IEngineer : IPrivate
{
    IReadOnlyCollection<IRepair> Repairs { get; }
    string Corps { get; }
}

public interface ICommando : IPrivate
{
    IReadOnlyCollection<IMission> Missions { get; }
    string Corps { get; }
}

public interface ISpy : ISoldier
{
    int CodeNumber { get; }
}

public interface IRepair
{
    string PartName { get; }
    int HoursWorked { get; }
}

public class Repair : IRepair
{
    public string PartName { get; }
    public int HoursWorked { get; }

    public Repair(string partName, int hoursWorked)
    {
        PartName = partName;
        HoursWorked = hoursWorked;
    }

    public override string ToString()
    {
        return $"  Part Name: {PartName} Hours Worked: {HoursWorked}";
    }
}

public interface IMission
{
    string CodeName { get; }
    string State { get; }
    void CompleteMission();
}

public class Mission : IMission
{
    public string CodeName { get; }
    public string State { get; private set; }

    public Mission(string codeName, string state)
    {
        CodeName = codeName;
        State = state;
    }

    public void CompleteMission()
    {
        State = "Finished";
    }

    public override string ToString()
    {
        return $"  Code Name: {CodeName} State: {State}";
    }
}
public abstract class Soldier : ISoldier
{
    public string Id { get; }
    public string FirstName { get; }
    public string LastName { get; }

    protected Soldier(string id, string firstName, string lastName)
    {
        Id = id;
        FirstName = firstName;
        LastName = lastName;
    }

    public override string ToString()
    {
        return $"Name: {FirstName} {LastName} Id: {Id}";
    }
}

public class Private : Soldier, IPrivate
{
    public decimal Salary { get; }

    public Private(string id, string firstName, string lastName, decimal salary)
        : base(id, firstName, lastName)
    {
        Salary = salary;
    }

    public override string ToString()
    {
        return base.ToString() + $" Salary: {Salary:f2}";
    }
}

public class Spy : Soldier, ISpy
{
    public int CodeNumber { get; }

    public Spy(string id, string firstName, string lastName, int codeNumber)
        : base(id, firstName, lastName)
    {
        CodeNumber = codeNumber;
    }

    public override string ToString()
    {
        return base.ToString() + $"\nCode Number: {CodeNumber}";
    }
}

public class LieutenantGeneral : Private, ILieutenantGeneral
{
    private readonly List<IPrivate> _privates;
    public IReadOnlyCollection<IPrivate> Privates => _privates.AsReadOnly();

    public LieutenantGeneral(string id, string firstName, string lastName, decimal salary)
        : base(id, firstName, lastName, salary)
    {
        _privates = new List<IPrivate>();
    }

    public void AddPrivate(IPrivate p)
    {
        _privates.Add(p);
    }

    public override string ToString()
    {
        var sb = new StringBuilder();
        sb.AppendLine(base.ToString());
        sb.AppendLine("Privates:");
        foreach (var p in _privates)
        {
            sb.AppendLine($"  {p.ToString()}");
        }
        return sb.ToString().TrimEnd();
    }
}
public abstract class SpecialisedSoldier : Private
{
    public string Corps { get; }

    protected SpecialisedSoldier(string id, string firstName, string lastName, decimal salary, string corps)
        : base(id, firstName, lastName, salary)
    {
        if (corps != "Airforces" && corps != "Marines")
        {
            throw new ArgumentException("Invalid corps.");
        }
        Corps = corps;
    }
}

public class Engineer : SpecialisedSoldier, IEngineer
{
    private readonly List<IRepair> _repairs;
    public IReadOnlyCollection<IRepair> Repairs => _repairs.AsReadOnly();

    public Engineer(string id, string firstName, string lastName, decimal salary, string corps)
        : base(id, firstName, lastName, salary, corps)
    {
        _repairs = new List<IRepair>();
    }

    public void AddRepair(IRepair repair)
    {
        _repairs.Add(repair);
    }

    public override string ToString()
    {
        var sb = new StringBuilder();
        sb.AppendLine(base.ToString());
        sb.AppendLine($"Corps: {Corps}");
        sb.AppendLine("Repairs:");
        foreach (var r in _repairs)
        {
            sb.AppendLine(r.ToString());
        }
        return sb.ToString().TrimEnd();
    }
}

public class Commando : SpecialisedSoldier, ICommando
{
    private readonly List<IMission> _missions;
    public IReadOnlyCollection<IMission> Missions => _missions.AsReadOnly();

    public Commando(string id, string firstName, string lastName, decimal salary, string corps)
        : base(id, firstName, lastName, salary, corps)
    {
        _missions = new List<IMission>();
    }

    public void AddMission(IMission mission)
    {
        _missions.Add(mission);
    }
    public override string ToString()
    {
        var sb = new StringBuilder();
        sb.AppendLine(base.ToString());
        sb.AppendLine($"Corps: {Corps}");
        sb.AppendLine("Missions:");
        foreach (var m in _missions)
        {
            sb.AppendLine(m.ToString());
        }
        return sb.ToString().TrimEnd();
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        System.Threading.Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
        var soldiers = new Dictionary<string, ISoldier>();

        string? input;
        while ((input = Console.ReadLine()) != "End")
        {
            if (input == null)
                {
                    break; 
                }   
            try
            {
                string[] parts = input.Split(' ');
                string type = parts[0];
                string id = parts[1];
                string firstName = parts[2];
                string lastName = parts[3];

                switch (type)
                {
                    case "Private":
                        {
                            decimal salary = decimal.Parse(parts[4]);
                            soldiers[id] = new Private(id, firstName, lastName, salary);
                            break;
                        }
                    case "Spy":
                        {
                            int codeNumber = int.Parse(parts[4]);
                            soldiers[id] = new Spy(id, firstName, lastName, codeNumber);
                            break;
                        }
                    case "LieutenantGeneral":
                        {
                            decimal salary = decimal.Parse(parts[4]);
                            var general = new LieutenantGeneral(id, firstName, lastName, salary);
                            
                            for (int i = 5; i < parts.Length; i++)
                            {
                                string privateId = parts[i];
                                if (soldiers.ContainsKey(privateId) && soldiers[privateId] is IPrivate)
                                {
                                    general.AddPrivate((IPrivate)soldiers[privateId]);
                                }
                            }
                            soldiers[id] = general;
                            break;
                        }
                    case "Engineer":
                        {
                            decimal salary = decimal.Parse(parts[4]);
                            string corps = parts[5];
                            var engineer = new Engineer(id, firstName, lastName, salary, corps);
                            for (int i = 6; i < parts.Length; i += 2)
                            {
                                string partName = parts[i];
                                int hours = int.Parse(parts[i + 1]);
                                engineer.AddRepair(new Repair(partName, hours));
                            }
                            soldiers[id] = engineer;
                            break;
                        }
                    case "Commando":
                        {
                            decimal salary = decimal.Parse(parts[4]);
                            string corps = parts[5];
                            var commando = new Commando(id, firstName, lastName, salary, corps);
                            for (int i = 6; i < parts.Length; i += 2)
                            {
                                string missionName = parts[i];
                                string missionState = parts[i + 1];
                                if (missionState == "inProgress" || missionState == "Finished")
                                {
                                    commando.AddMission(new Mission(missionName, missionState));
                                }
                            }
                            soldiers[id] = commando;
                            break;
                        }
                }
            }
            catch (Exception)
            {
                continue;
            }
        }
        foreach (var soldier in soldiers.Values)
        {
            Console.WriteLine(soldier.ToString());
        }
        Console.ReadLine();
    }
}