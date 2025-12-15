using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;
using TaskAwait.Library;
using TaskAwait.Shared;
using System.Diagnostics;

namespace Parallel.Basic
{
    class Program
    {
        private static readonly PersonReader reader = new("http://localhost:9874");

        static async Task Main(string[] args)
        {
            var start = DateTimeOffset.Now;
            Console.Clear();

            var ids = await reader.GetIdsAsync();

            Console.WriteLine($"[{string.Join(',', ids)}]"); // Використовуємо ToDelimitedString, якщо він доступний, інакше стандартний Join

            // Option 1 = Run Sequentially
            // await RunSequentially(ids);

            // Option 2 = Task w/ Continuation (Оновлено: без lock)
            await RunWithContinuation(ids);

            // Option 3 = Channels
            // await RunWithChannel(ids);

            // Option 4 = ForEachAsync (Оновлено: без lock)
            // await RunWithForEachAsync(ids);

            var elapsed = DateTimeOffset.Now - start;
            Console.WriteLine($"\nTotal time: {elapsed}");

            Console.ReadLine();
        }

        // Option 1
        static async Task RunSequentially(List<int> ids)
        {
            foreach (var id in ids)
            {
                var person = await reader.GetPersonAsync(id);
                DisplayPerson(person);
            }
        }

        // Option 2 (Оновлено: видалено lock)
        static async Task RunWithContinuation(List<int> ids)
        {
            List<Task> allContinuations = new();

            foreach (var id in ids)
            {
                Task<Person> personTask = reader.GetPersonAsync(id);
                Task continuation = personTask.ContinueWith(task =>
                {
                    var person = task.Result;
                    // Блок lock(ids) видалено
                    DisplayPerson(person); 
                });
                allContinuations.Add(continuation);
            }

            await Task.WhenAll(allContinuations);
        }

        // Option 3
        static async Task RunWithChannel(List<int> ids)
        {
            var channel = Channel.CreateBounded<Person>(10);

            Task consumer = ShowData(channel.Reader);
            Task producer = ProduceData(ids, channel.Writer);

            await producer;
            await consumer;
        }

        private static async Task ShowData(ChannelReader<Person> reader)
        {
            await foreach (var person in reader.ReadAllAsync())
            {
                DisplayPerson(person);
            }
        }

        private static async Task ProduceData(List<int> ids, ChannelWriter<Person> writer)
        {
            List<Task> allTasks = new();

            foreach (var id in ids)
            {
                allTasks.Add(FetchRecord(id, writer));
            }

            await Task.WhenAll(allTasks);
            writer.Complete();
        }

        private static async Task FetchRecord(int id, ChannelWriter<Person> writer)
        {
            var person = await reader.GetPersonAsync(id);
            await writer.WriteAsync(person);
        }

        // Option 4: Parallel.ForEachAsync (Оновлено: видалено lock)
        static async Task RunWithForEachAsync(List<int> ids)
        {
            await Parallel.ForEachAsync(
                ids,
                new ParallelOptions { MaxDegreeOfParallelism = 10 },
                async (id, token) =>
                {
                    var person = await reader.GetPersonAsync(id);
                    // Блок lock(ids) видалено
                    DisplayPerson(person); 
                });
        }

        // DisplayPerson - зроблено потокобезпечним за допомогою StringBuilder
        static void DisplayPerson(Person person)
        {
            StringBuilder builder = new();
            
            // Компонуємо весь вивід в один рядок
            builder.AppendLine("");
            builder.AppendLine($"{person.Id}: {person}");
            builder.AppendLine($"{person.StartDate:D}");
            builder.Append($"Rating: {new string('*', person.Rating)}");

            // Виводимо весь скомпільований рядок одним викликом
            Console.WriteLine(builder.ToString());
        }
    }
}