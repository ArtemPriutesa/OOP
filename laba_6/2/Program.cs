using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        try
        {
            var studentTokens = Console.ReadLine()?.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var workerTokens = Console.ReadLine()?.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (studentTokens == null || studentTokens.Length < 3 ||
                workerTokens == null || workerTokens.Length < 4)
            {
                Console.WriteLine("Invalid input.");
                return;
            }

            var student = new Student(studentTokens[0], studentTokens[1], studentTokens[2]);

            var workerFirst = workerTokens[0];
            var workerLast = workerTokens[1];

            if (!decimal.TryParse(workerTokens[2], NumberStyles.Number, CultureInfo.InvariantCulture, out var weekSalary))
                throw new ArgumentException("Expected value mismatch! Argument: weekSalary");

            if (!decimal.TryParse(workerTokens[3], NumberStyles.Number, CultureInfo.InvariantCulture, out var workHoursPerDay))
                throw new ArgumentException("Expected value mismatch! Argument: workHoursPerDay");

            var worker = new Worker(workerFirst, workerLast, weekSalary, workHoursPerDay);

            Console.WriteLine(student);
            Console.WriteLine();
            Console.WriteLine(worker);
            Console.ReadLine();
        }

        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
            Console.ReadLine();
        }
    }
}

public abstract class Human
{
    private string firstName;
    private string lastName;

    protected Human(string firstName, string lastName)
    {
        FirstName = firstName;
        LastName = lastName;
    }

    public string FirstName
    {
        get => firstName;
        protected set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Expected upper case letter! Argument: firstName");

            if (!char.IsUpper(value[0]))
                throw new ArgumentException("Expected upper case letter! Argument: firstName");

            if (value.Length < 4)
                throw new ArgumentException("Expected length at least 4 symbols! Argument: firstName");

            firstName = value;
        }
    }

    public string LastName
    {
        get => lastName;
        protected set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Expected upper case letter! Argument: lastName");

            if (!char.IsUpper(value[0]))
                throw new ArgumentException("Expected upper case letter! Argument: lastName");

            if (value.Length < 3)
                throw new ArgumentException("Expected length at least 3 symbols! Argument: lastName");

            lastName = value;
        }
    }

    public override string ToString()
    {
        return $"First Name: {FirstName}\nLast Name: {LastName}";
    }
}

public class Student : Human
{
    private string facultyNumber;

    public Student(string firstName, string lastName, string facultyNumber)
        : base(firstName, lastName)
    {
        FacultyNumber = facultyNumber;
    }

    public string FacultyNumber
    {
        get => facultyNumber;
        private set
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length < 5 || value.Length > 10)
                throw new ArgumentException("Invalid faculty number!");

            facultyNumber = value;
        }
    }

    public override string ToString()
    {
        return base.ToString() + $"\nFaculty number: {FacultyNumber}";
    }
}

public class Worker : Human
{
    private decimal weekSalary;
    private decimal workHoursPerDay;

    public Worker(string firstName, string lastName, decimal weekSalary, decimal workHoursPerDay)
        : base(firstName, lastName)
    {
        WeekSalary = weekSalary;
        WorkHoursPerDay = workHoursPerDay;
    }

    public decimal WeekSalary
    {
        get => weekSalary;
        private set
        {
            if (value <= 10)
                throw new ArgumentException("Expected value mismatch! Argument: weekSalary");

            weekSalary = value;
        }
    }

    public decimal WorkHoursPerDay
    {
        get => workHoursPerDay;
        private set
        {
            if (value < 1 || value > 12)
                throw new ArgumentException("Expected value mismatch! Argument: workHoursPerDay");

            workHoursPerDay = value;
        }
    }

    public decimal SalaryPerHour => WeekSalary / (WorkHoursPerDay * 5M);

    public override string ToString()
    {
        return base.ToString()
            + $"\nWeek Salary: {WeekSalary.ToString("F2", CultureInfo.InvariantCulture)}"
            + $"\nHours per day: {WorkHoursPerDay.ToString("F2", CultureInfo.InvariantCulture)}"
            + $"\nSalary per hour: {SalaryPerHour.ToString("F2", CultureInfo.InvariantCulture)}";
    }
}
