using System;

public class NameChangeEventArgs : EventArgs
{
    public string Name { get; }

    public NameChangeEventArgs(string name)
    {
        this.Name = name;
    }
}

public delegate void NameChangeEventHandler(object? sender, NameChangeEventArgs e); 

public class Dispatcher
{
    private string name = string.Empty; 

    public event NameChangeEventHandler? NameChange;

    public string Name
    {
        get { return this.name; }
        set
        {
            this.name = value;
            this.OnNameChange(new NameChangeEventArgs(value));
        }
    }

    public virtual void OnNameChange(NameChangeEventArgs args)
    {
        NameChange?.Invoke(this, args);
    }
}

public class Handler
{
    public void OnDispatcherNameChange(object? sender, NameChangeEventArgs args) 
    {
        Console.WriteLine($"Dispatcher's name changed to {args.Name}.");
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        Dispatcher dispatcher = new Dispatcher();
        Handler handler = new Handler();

        dispatcher.NameChange += handler.OnDispatcherNameChange;

        string? input; 

        while ((input = Console.ReadLine()) != "End")
        {
            if (input == null) 
            {
                break;
            }

            dispatcher.Name = input;
        }
    }
}