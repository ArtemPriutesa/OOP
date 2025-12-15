using System;
using System.Linq;
using P01_StudentSystem.Data;
using P01_StudentSystem.Data.Models;

namespace P01_StudentSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            using (var context = new StudentSystemContext())
            {
                context.Database.EnsureCreated();
                Console.WriteLine("База даних StudentSystem готова!");

                Seed(context);

                Console.WriteLine("\n--- Студенти та їх курси ---");
                var students = context.Students.ToList();
                foreach (var s in students)
                {
                    Console.WriteLine($"Студент: {s.Name}, Телефон: {s.PhoneNumber}");
                }
            }
        }

        public static void Seed(StudentSystemContext context)
        {
            if (context.Students.Any())
            {
                Console.WriteLine("База вже заповнена даними.");
                return;
            }

            Console.WriteLine("Заповнюємо базу даними...");

            var student1 = new Student { Name = "Pavel", RegisteredOn = DateTime.Now, PhoneNumber = "1234567890" };
            var student2 = new Student { Name = "Anna", RegisteredOn = DateTime.Now.AddDays(-5), Birthday = new DateTime(2000, 5, 20) };
            context.Students.AddRange(student1, student2);

            var course1 = new Course { Name = "C# DB", StartDate = DateTime.Now, EndDate = DateTime.Now.AddMonths(1), Price = 100 };
            var course2 = new Course { Name = "Java OOP", StartDate = DateTime.Now, EndDate = DateTime.Now.AddMonths(2), Price = 200, Description = "Advanced C#" };
            context.Courses.AddRange(course1, course2);

            context.SaveChanges();

            context.Resources.Add(new Resource { Name = "Intro Video", Url = "video.mp4", ResourceType = ResourceType.Video, CourseId = course1.CourseId });
            context.Resources.Add(new Resource { Name = "Docs", Url = "doc.pdf", ResourceType = ResourceType.Document, CourseId = course2.CourseId });

            context.Homeworks.Add(new Homework { Content = "Task 1.zip", ContentType = ContentType.Zip, SubmissionTime = DateTime.Now, StudentId = student1.StudentId, CourseId = course1.CourseId });

            context.StudentCourses.Add(new StudentCourse { StudentId = student1.StudentId, CourseId = course1.CourseId });
            context.StudentCourses.Add(new StudentCourse { StudentId = student2.StudentId, CourseId = course2.CourseId });

            context.SaveChanges();
            Console.WriteLine("Дані успішно додано!");
        }
    }
}