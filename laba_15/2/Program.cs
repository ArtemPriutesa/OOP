using System;
using System.IO;
using System.Linq;
using System.Text;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        string inputPath = "text.txt";
        string outputPath = "output.txt";

        if (!File.Exists(inputPath))
        {
            File.WriteAllText(inputPath, 
                "-I was quick to judge him, but it wasn't his fault.\n" +
                "-Is this some kind of joke?! Is it?\n" +
                "-Quick, hide here. It is safer.");
         }
        if (File.Exists(inputPath))
            {
                string[] lines = File.ReadAllLines(inputPath);
                string[] outputLines = new string[lines.Length];

                for (int i = 0; i < lines.Length; i++)
                {
                    string line = lines[i];
                    int letters = line.Count(char.IsLetter);
                    int punctuation = line.Count(char.IsPunctuation);

                    outputLines[i] = $"Line {i + 1}: {line} ({letters})({punctuation})";
                }

                File.WriteAllLines(outputPath, outputLines);
                Console.WriteLine($"Результат записано у файл: {Path.GetFullPath(outputPath)}");
            }
            else
            {
                Console.WriteLine("Файл text.txt не знайдено.");
            }

            Console.ReadKey();
        }
}
