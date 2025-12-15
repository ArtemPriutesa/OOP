using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using P01_HospitalDatabase.Data;
using P01_HospitalDatabase.Data.Models;

namespace P01_HospitalDatabase
{
    public class Program
    {
        static void Main(string[] args)
        {
            using (var context = new HospitalDbContext())
            {
                context.Database.EnsureCreated();
            }

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== ЛІКАРНЯНИЙ ІНТЕРФЕЙС ===");
                Console.WriteLine("1. Додати пацієнта");
                Console.WriteLine("2. Показати список пацієнтів");
                Console.WriteLine("3. Записати візит");
                Console.WriteLine("---------------------------");
                Console.WriteLine("5. Додати лікаря");           
                Console.WriteLine("6. Показати список лікарів"); 
                Console.WriteLine("---------------------------");
                Console.WriteLine("0. Вихід");
                Console.Write("\nОберіть дію: ");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": AddPatient(); break;
                    case "2": ListPatients(); break;
                    case "3": AddVisitation(); break;
                    case "5": AddDoctor(); break;   
                    case "6": ListDoctors(); break;
                    case "0": return;
                    default:
                        Console.WriteLine("Невірний вибір.");
                        Console.ReadKey();
                        break;
                }
            }
        }


        static void AddDoctor()
        {
            Console.Clear();
            Console.WriteLine("--- ДОДАВАННЯ ЛІКАРЯ ---");

            Console.Write("Ім'я лікаря: ");
            string name = Console.ReadLine();

            Console.Write("Спеціальність: ");
            string specialty = Console.ReadLine();

            using (var db = new HospitalDbContext())
            {
                var doctor = new Doctor
                {
                    Name = name,
                    Specialty = specialty
                };

                db.Doctors.Add(doctor);
                db.SaveChanges();
                Console.WriteLine($"\n Лікаря {name} ({specialty}) успішно додано! ID: {doctor.DoctorId}");
            }
            Pause();
        }

        static void ListDoctors()
        {
            Console.Clear();
            Console.WriteLine("--- СПИСОК ЛІКАРІВ ---");

            using (var db = new HospitalDbContext())
            {
                var doctors = db.Doctors.ToList();

                if (doctors.Count == 0)
                {
                    Console.WriteLine("У базі поки немає лікарів.");
                }
                else
                {
                    Console.WriteLine($"{"ID",-5} | {"Ім'я",-25} | {"Спеціальність",-20}");
                    Console.WriteLine(new string('-', 55));

                    foreach (var d in doctors)
                    {
                        Console.WriteLine($"{d.DoctorId,-5} | {d.Name,-25} | {d.Specialty,-20}");
                    }
                }
            }
            Pause();
        }


        static void AddPatient()
        {
            Console.Clear();
            Console.WriteLine("--- ДОДАВАННЯ ПАЦІЄНТА ---");
            Console.Write("Ім'я: "); string firstName = Console.ReadLine();
            Console.Write("Прізвище: "); string lastName = Console.ReadLine();
            Console.Write("Адреса: "); string address = Console.ReadLine();
            Console.Write("Email: "); string email = Console.ReadLine();

            using (var db = new HospitalDbContext())
            {
                var patient = new Patient
                {
                    FirstName = firstName,
                    LastName = lastName,
                    Address = address,
                    Email = email,
                    HasInsurance = true
                };
                db.Patients.Add(patient);
                db.SaveChanges();
                Console.WriteLine($"\n Пацієнта додано! ID: {patient.PatientId}");
            }
            Pause();
        }

        static void ListPatients()
        {
            Console.Clear();
            Console.WriteLine("--- СПИСОК ПАЦІЄНТІВ ---");
            using (var db = new HospitalDbContext())
            {
                var patients = db.Patients.ToList();
                foreach (var p in patients)
                {
                    Console.WriteLine($"ID: {p.PatientId} | {p.FirstName} {p.LastName} | {p.Email}");
                }
            }
            Pause();
        }

        static void AddVisitation()
        {
            Console.Clear();
            Console.WriteLine("--- ЗАПИС ВІЗИТУ ---");
            
            using (var db = new HospitalDbContext())
            {
                Console.Write("Введіть ID пацієнта: ");
                if (!int.TryParse(Console.ReadLine(), out int patientId)) return;
                var patient = db.Patients.Find(patientId);
                if (patient == null) { Console.WriteLine("Пацієнта не знайдено."); Pause(); return; }

                Console.WriteLine("\nДоступні лікарі:");
                foreach(var d in db.Doctors) Console.WriteLine($"{d.DoctorId}. {d.Name} ({d.Specialty})");
                
                Console.Write("Введіть ID лікаря: ");
                int.TryParse(Console.ReadLine(), out int doctorId);
                
                Console.Write("Коментар: ");
                string comment = Console.ReadLine();

                var visit = new Visitation
                {
                    Date = DateTime.Now,
                    Comments = comment,
                    PatientID = patientId,
                    DoctorId = doctorId 
                };

                db.Visitations.Add(visit);
                db.SaveChanges();
                Console.WriteLine(" Візит записано!");
            }
            Pause();
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть Enter...");
            Console.ReadLine();
        }
    }
}