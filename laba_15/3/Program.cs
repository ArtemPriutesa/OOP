using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;


class Program
    {
    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        string wordsPath = "words.txt";
        string textPath = "text.txt";
        string resultPath = "actualResult.txt";

            
        if (!File.Exists(wordsPath)) File.WriteAllText(wordsPath, "quick\nis\nfault");
        if (!File.Exists(textPath)) File.WriteAllText(textPath, "-I was quick to judge him, but it wasn't his fault.\n-Is this some kind of joke?! Is it?");

        if (File.Exists(wordsPath) && File.Exists(textPath))
        {
        string[] searchWords = File.ReadAllLines(wordsPath)
            .SelectMany(l => l.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries))
            .Select(w => w.Trim().ToLower())
            .ToArray();

        string textContent = File.ReadAllText(textPath).ToLower();
        string[] textWords = textContent.Split(new[] { ' ', '\r', '\n', '.', ',', '!', '?', '-' }, StringSplitOptions.RemoveEmptyEntries);

        var stats = new Dictionary<string, int>();

                
        foreach (var w in searchWords) if (!stats.ContainsKey(w)) stats[w] = 0;

                
        foreach (var w in textWords)
        {
            if (stats.ContainsKey(w)) stats[w]++;
        }

                
        var sortedLines = stats.OrderByDescending(x => x.Value)
                                .Select(x => $"{x.Key} - {x.Value}");

        File.WriteAllLines(resultPath, sortedLines);
        Console.WriteLine($"Аналіз завершено. Результат: {Path.GetFullPath(resultPath)}");
        }

        Console.ReadKey();
    }
}
