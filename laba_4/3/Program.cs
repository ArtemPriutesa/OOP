using System;
using System.Collections.Generic;
using System.Linq;

public class HospitalSimple
{
    private const int WardsPerDepartment = 20;
    private const int BedsPerWard = 3;

    //структури даних як абстракція лікарні
    public static Dictionary<string, Dictionary<int, List<string>>> Hospital =
        new Dictionary<string, Dictionary<int, List<string>>>();

    public static Dictionary<string, List<string>> Doctors =
        new Dictionary<string, List<string>>();

    public static void Main(string[] args)
    {
        string input;

        //прийом інформації про пацієнтів
        while ((input = Console.ReadLine()) != "Output")
        {
            if (string.IsNullOrWhiteSpace(input)) continue; 

            string[] tokens = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (tokens.Length < 4) continue; 

            string department = tokens[0]; 
            string doctorFullName = $"{tokens[1]} {tokens[2]}";
            string patient = tokens[3];

            // пошук ліжка
            if (!Hospital.ContainsKey(department))
            {
                Hospital[department] = new Dictionary<int, List<string>>(); 
            }

            bool isAdmitted = false;
            for (int ward = 1; ward <= WardsPerDepartment; ward++)
            {
                if (!Hospital[department].ContainsKey(ward))
                {
                    Hospital[department][ward] = new List<string>();
                }
                // Перевірка наявності вільного ліжка у палаті.
                if (Hospital[department][ward].Count < BedsPerWard) 
                {
                    Hospital[department][ward].Add(patient); // Додавання пацієнта до палати.
                    isAdmitted = true;
                    break; 
                }
            }

            //призначення лікаря пацієнту
            if (isAdmitted)
            {
                if (!Doctors.ContainsKey(doctorFullName))
                {
                    Doctors[doctorFullName] = new List<string>(); 
                }
                Doctors[doctorFullName].Add(patient); // додававння пацієнта до списку лікаря
            }
        }

       
        //вивід інформації
        while ((input = Console.ReadLine()) != "End")
        {
            if (string.IsNullOrWhiteSpace(input)) continue;

            string[] tokens = input.Split(' ', StringSplitOptions.RemoveEmptyEntries); 
            if (tokens.Length == 0) continue; 

            string target1 = tokens[0]; // Перший елемент вхідного рядка.

            // вивід списку пацієнтів у палаті відділення.
            if (tokens.Length == 2 && Hospital.ContainsKey(target1) && int.TryParse(tokens[1], out int wardNumber))
            {
                string department = target1; 

                if (Hospital[department].ContainsKey(wardNumber))
                {
                    var patients = Hospital[department][wardNumber]; 
                    foreach (var p in patients.OrderBy(p => p)) 
                    {
                        Console.WriteLine(p);
                    }
                }
            }
            // вивід списку всіх пацієнтів у відділенні.
            else if (tokens.Length == 1 && Hospital.ContainsKey(target1))
            {
                string department = target1;

                var patients = Hospital[department]
                    .OrderBy(pair => pair.Key) //сортування
                    .SelectMany(pair => pair.Value);//об'єднання списків пацієнтів

                foreach (var p in patients) // вивід списку пацієнтів.
                {
                    Console.WriteLine(p);
                }
            }
            //вивід списку пацієнтів лікаря.
            else if (tokens.Length >= 2)
            {
                string doctorFullName = string.Join(" ", tokens);

                if (Doctors.ContainsKey(doctorFullName))
                {
                    var patients = Doctors[doctorFullName]; 
                    foreach (var p in patients.OrderBy(p => p))
                    {
                        Console.WriteLine(p);
                    }
                }
            }
        }
    }
}