using System;
using System.Collections.Generic;
using System.Linq;


interface IIdentifiable
{
	string Id { get; }
}


class Citizen : IIdentifiable
{
	public string Name { get; }
	public int Age { get; }
	public string Id { get; }

	public Citizen(string name, int age, string id)
	{
		Name = name;
		Age = age;
		Id = id;
	}
}
class Robot : IIdentifiable
{
	public string Model { get; }
	public string Id { get; }

	public Robot(string model, string id)
	{
		Model = model;
		Id = id;
	}
}

class Program
{
	static void Main(string[] args)
	{
		var entities = new List<IIdentifiable>();
		string? line;
		while (true)
		{
			line = Console.ReadLine();
			if (line == null)
				break;

			line = line.Trim();
			if (line.Equals("End", StringComparison.OrdinalIgnoreCase))
				break;

			if (line.Length == 0)
				continue;

			var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);

			if (parts.Length == 3)
			{
				string name = parts[0];
				if (!int.TryParse(parts[1], out int age))
					age = 0;
				string id = parts[2];
				entities.Add(new Citizen(name, age, id));
			}
			else if (parts.Length == 2)
			{
				string model = parts[0];
				string id = parts[1];
				entities.Add(new Robot(model, id));
			}
			else
			{
				continue;
			}
		}

		
		string pattern = Console.ReadLine() ?? string.Empty;
		foreach (var e in entities)
		{
			if (e.Id.EndsWith(pattern, StringComparison.Ordinal))
			{
				Console.WriteLine(e.Id);
			}
		}
	}
}
