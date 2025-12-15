using System;
using System.IO;
using System.IO.Compression;

class Program
    {
        static void Main(string[] args)
        {
            string sourceFile = "copyMe.png";
            string zipPath = "archive.zip";
            string extractPath = Path.Combine(Directory.GetCurrentDirectory(), "Extracted");

            if (!File.Exists(sourceFile))
            {
                File.WriteAllBytes(sourceFile, new byte[1024]);
                Console.WriteLine($"Створено файл {sourceFile}");
            }
            
            if (File.Exists(zipPath)) File.Delete(zipPath);
            if (Directory.Exists(extractPath)) Directory.Delete(extractPath, true);
            try
            {
                Console.WriteLine("Створюємо архів...");
                using (var archive = ZipFile.Open(zipPath, ZipArchiveMode.Create))
                {
                    archive.CreateEntryFromFile(sourceFile, sourceFile);
                }

                Console.WriteLine("Розпаковуємо...");
                ZipFile.ExtractToDirectory(zipPath, extractPath);

                Console.WriteLine($"Успішно! Перевірте папку: {extractPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }

            Console.ReadKey();
        }
    }
