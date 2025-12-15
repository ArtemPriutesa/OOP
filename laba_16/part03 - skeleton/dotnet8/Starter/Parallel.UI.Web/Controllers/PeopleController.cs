using Microsoft.AspNetCore.Mvc;
using System.Collections.Concurrent;
using TaskAwait.Library;
using TaskAwait.Shared;

namespace ParallelUI.Web.Controllers;

public class PeopleController : Controller
{
    PersonReader reader = new();

    public async Task<IActionResult> WithAwait()
    {
        ViewData["Title"] = "Using async/await (not parallel)";
        ViewData["RequestStart"] = DateTime.Now;
        try
        {
            List<int> ids = await reader.GetIdsAsync();
            List<Person> people = new();

            foreach (int id in ids)
            {
                var person = await reader.GetPersonAsync(id);
                people.Add(person);
            }

            return View("Index", people);
        }
        catch (Exception ex)
        {
            List<Exception> errors = new() { ex };
            return View("Error", errors);
        }
        finally
        {
            ViewData["RequestEnd"] = DateTime.Now;
        }
    }


    public async Task<IActionResult> WithTask()
    {
        ViewData["Title"] = "Using Task (parallel)"; 
        ViewData["RequestStart"] = DateTime.Now;
    try
    {
        List<int> ids = await reader.GetIdsAsync(); 
        
        BlockingCollection<Person> people = new(); 
        List<Task> taskList = new();

        foreach (int id in ids)
        {
            Task<Person> personTask = reader.GetPersonAsync(id); 

            Task continuation = personTask.ContinueWith(task =>
            {
                var person = task.Result;
                people.Add(person); 
            });
            taskList.Add(continuation); 
        }

        await Task.WhenAll(taskList); 
        
        return View("Index", people);
    }
    catch (Exception ex)
    {
        List<Exception> errors = new() { ex };
        return View("Error", errors);
    }
    finally
    {
        ViewData["RequestEnd"] = DateTime.Now;
    }
    }

    public async Task<IActionResult> WithForEach()
    {
        ViewData["Title"] = "Using ForEachAsync (parallel)";
            ViewData["RequestStart"] = DateTime.Now;
            try
            {
                List<int> ids = await reader.GetIdsAsync();
                BlockingCollection<Person> people = new(); 

                await Parallel.ForEachAsync(
                    ids,
                    new ParallelOptions() { MaxDegreeOfParallelism = 10 }, 
                    async (id, _) =>
                    {
                        var person = await reader.GetPersonAsync(id);
                        people.Add(person);
                    });

                return View("Index", people);
            }
            catch (Exception ex)
            {
                List<Exception> errors = new() { ex };
                return View("Error", errors);
            }
            finally
            {
                ViewData["RequestEnd"] = DateTime.Now;
            }
    }
}
