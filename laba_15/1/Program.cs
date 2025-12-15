using System;
using System.IO;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "text.txt";

        if (!File.Exists(inputPath))
        {
            string dummyText = "-I was quick to judge him, but it wasn't his fault.\n" +
                               "-Is this some kind of joke?! Is it?\n" +
                               "-Quick, hide here. It is safer.";
            File.WriteAllText(inputPath, dummyText);
            Console.WriteLine("Створено тестовий файл text.txt");
        }

        using (StreamReader reader = new StreamReader(inputPath))
        {
            int lineNumber = 0;
            string? line;
            
            char[] symbolsToReplace = { '-', ',', '.', '!', '?' };

            while ((line = reader.ReadLine()) != null)
            {
                if (lineNumber % 2 == 0)
                {
                    foreach (var symbol in symbolsToReplace)
                    {
                        line = line.Replace(symbol, '@');
                    }
                    var words = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    
                    Array.Reverse(words);

                    Console.WriteLine(string.Join(" ", words));
                }
                lineNumber++;
            }
        }
    }
}