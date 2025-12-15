using System;
using System.IO;

namespace Lab15_Task4
{
    class Program
    {
        static void Main(string[] args)
        {
            string sourcePath = "image.png"; 
            string destPath = "image_copy.png";

            if (!File.Exists(sourcePath))
            {
                byte[] dummyData = new byte[1024]; 
                new Random().NextBytes(dummyData);
                File.WriteAllBytes(sourcePath, dummyData);
                Console.WriteLine($"Створено тестовий бінарний файл {sourcePath}");
            }

            try
            {
                using (FileStream sourceStream = new FileStream(sourcePath, FileMode.Open, FileAccess.Read))
                using (FileStream destStream = new FileStream(destPath, FileMode.Create, FileAccess.Write))
                {
                    byte[] buffer = new byte[4096];
                    int bytesRead;
                    while ((bytesRead = sourceStream.Read(buffer, 0, buffer.Length)) > 0)
                    {
                        destStream.Write(buffer, 0, bytesRead);
                    }
                }
                Console.WriteLine("Файл успішно скопійовано.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }

            Console.ReadKey();
        }
    }
}