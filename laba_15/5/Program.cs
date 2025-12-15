using System;
using System.IO;
using System.Linq;

namespace Program
{
    class Program
    {
        static void Main(string[] args)
        {
            //string searchPath = Directory.GetCurrentDirectory(); 
            string searchPath =Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string reportPath = Path.Combine(desktopPath, "report.txt");

            Console.WriteLine($"Скануємо каталог: {searchPath}");

            DirectoryInfo di = new DirectoryInfo(searchPath);
            
            FileInfo[] files = di.GetFiles();

            var groupedFiles = files.GroupBy(f => f.Extension)
                                    .OrderByDescending(g => g.Count())
                                    .ThenBy(g => g.Key);

            using (StreamWriter writer = new StreamWriter(reportPath))
            {
                foreach (var group in groupedFiles)
                {
                    writer.WriteLine(group.Key);
                    
                    var sortedFiles = group.OrderBy(f => f.Length);
                    foreach (var file in sortedFiles)
                    {
                        double sizeKb = file.Length / 1024.0;
                        writer.WriteLine($"--{file.Name} {sizeKb:F3}kb");
                    }
                }
            }
            Console.WriteLine($"Звіт збережено на робочому столі: {reportPath}");
            Console.ReadKey();
        }
    }
}