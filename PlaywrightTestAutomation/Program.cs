using Microsoft.Identity.Client;
using Microsoft.Playwright;
using Newtonsoft.Json;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Security;

using PlaywrightTestAutomation;
using PlaywrightTestAutomation.TestSteps;

Console.WriteLine("Starting Automation");

ConsoleMain(args).Wait();

#if DEBUG
Console.WriteLine("App Complete");
Console.ReadLine();
return 0;
#else
        return 0;
#endif

async static Task ConsoleMain(string[] args)
{
    string basePath = "..\\..\\..";

    // To run all tests in the Testfiles directory:
    //string[] testfilePaths = Directory.GetFiles(basePath + "\\Testfiles", "*test.json", SearchOption.TopDirectoryOnly);
    // To run specific tests:
    string[] testfilePaths = [basePath + "\\Testfiles\\example_test.json"];

    var testCollections = new List<Task>();

    foreach (string testfilePath in testfilePaths)
    {
        Console.WriteLine("Attempting test collection " + testfilePath);
        TestCollection t = TestJsonConverter.ConvertTestJson(testfilePath);

        for (int i = 0; i < t.ConcurrentExecutions; i++)
        {
            // As far as I can tell, the following are more or less equivalent in terms of the number of processes/threads created.
            // Either way, it should be ok to not explicitly create a new thread for each test collection with Task.Run because these tests are I/O / network-bound, not CPU-bound.
            // See https://learn.microsoft.com/en-us/dotnet/csharp/asynchronous-programming/task-asynchronous-programming-model#BKMK_Threads

            //testCollections.Add(Task.Run(async () => await t.ExecuteAllTestsInCollection(true)));
            testCollections.Add(t.ExecuteAllTestsInCollection(true));
        }
    }

    Task.WaitAll(testCollections.ToArray());
}