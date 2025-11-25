using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

public interface IEmployee
{
    string Name { get; }
    int WorkHoursPerWeek { get; }
}

public class StandardEmployee : IEmployee
{
    public string Name { get; }
    public int WorkHoursPerWeek => 40;

    public StandardEmployee(string name)
    {
        this.Name = name;
    }
}

public class PartTimeEmployee : IEmployee
{
    public string Name { get; }
    public int WorkHoursPerWeek => 20;

    public PartTimeEmployee(string name)
    {
        this.Name = name;
    }
}

public interface IJob
{
    event Action<IJob> JobDone;
    string Name { get; }
    int HoursOfWorkRequired { get; }
    void Update();
    string ToString();
}

public class Job : IJob
{
    public event Action<IJob>? JobDone;

    public string Name { get; }
    public int HoursOfWorkRequired { get; private set; }
    private IEmployee employee;

    public Job(string name, int hours, IEmployee employee)
    {
        this.Name = name;
        this.HoursOfWorkRequired = hours;
        this.employee = employee;
    }

    public void Update()
    {
        this.HoursOfWorkRequired -= this.employee.WorkHoursPerWeek;

        if (this.HoursOfWorkRequired <= 0)
        {
            Console.WriteLine($"Job {this.Name} done!");
            this.JobDone?.Invoke(this);
        }
    }

    public override string ToString()
    {
        return $"Job: {this.Name} Hours Remaining: {this.HoursOfWorkRequired}";
    }
}

public class JobCollection : ArrayList
{
    public override int Add(object? value)
    {
        if (value is IJob job)
        {
            job.JobDone += this.OnJobDone;
        }
        return base.Add(value);
    }

    public void OnJobDone(IJob job)
    {
        job.JobDone -= this.OnJobDone;
        this.Remove(job);
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        JobCollection jobs = new JobCollection();
        Dictionary<string, IEmployee> employees = new Dictionary<string, IEmployee>();

        string? input;
        
        while ((input = Console.ReadLine()) != "End")
        {
            if (input == null)
            {
                break;
            }

            string[] parts = input.Split(' ');
            string command = parts[0];

            switch (command)
            {
                case "StandardEmployee":
                    string stdName = parts[1];
                    if (!employees.ContainsKey(stdName))
                    {
                        employees.Add(stdName, new StandardEmployee(stdName));
                    }
                    break;

                case "PartTimeEmployee":
                    string ptName = parts[1];
                    if (!employees.ContainsKey(ptName))
                    {
                        employees.Add(ptName, new PartTimeEmployee(ptName));
                    }
                    break;

                case "Job":
                    string jobName = parts[1];
                    int hours = int.Parse(parts[2]);
                    string empName = parts[3];
                    
                    if (employees.ContainsKey(empName))
                    {
                        IEmployee employee = employees[empName];
                        IJob job = new Job(jobName, hours, employee);
                        jobs.Add(job);
                    }
                    break;

                case "Pass":
                    foreach (IJob currentJob in jobs.OfType<IJob>().ToList())
                    {
                        currentJob.Update();
                    }
                    break;

                case "Status":
                    foreach (IJob currentJob in jobs.OfType<IJob>())
                    {
                        Console.WriteLine(currentJob.ToString());
                    }
                    break;
            }
        }
    }
}