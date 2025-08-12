using Newtonsoft.Json;
using Microsoft.Playwright;
using PlaywrightTestAutomation.TestSteps;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.VisualBasic;
using System.Data.Common;
using DataAccess.SQLData;

namespace PlaywrightTestAutomation
{
    public class TestData
    {
        // Each test in the test collection has a name and a list of key/value pairs that will replace variables (${...}) in the test steps for that collection
        public string? TestName;
        public Dictionary<string, string> DataElements;
    }

    public class TestCollection
    {
        public string TestCollectionName { get; private set; }
        public string BrowserName { get; private set; }
        public int ConcurrentExecutions { get; private set; }
        public List<TestStep> TestSteps { get; private set; }
        public List<TestData> TestDatas { get; private set; }

        public TestCollection(string testCollectionName, string browserName, int concurrentExecutions, List<TestStep> testSteps, List<TestData> testDatas)
        {
            this.TestCollectionName = testCollectionName;
            this.BrowserName = browserName;
            this.ConcurrentExecutions = concurrentExecutions;
            this.TestSteps = testSteps;
            this.TestDatas = testDatas;
        }

        public async Task ExecuteAllTestsInCollection(bool headless)
        {
            using var playwright = await Playwright.CreateAsync();
            await using var browser = await playwright.Chromium.LaunchAsync(
                new BrowserTypeLaunchOptions()
                {
                    Channel = BrowserName,
                    Headless = headless
                }
            );

            var tests = new List<Task>();

            // Run the tests. For each TestData, we run all TestSteps in sequence using that testData.
            foreach (TestData testData in TestDatas)
            {
                tests.Add(ExecTest(testData, browser));
            }

            Task.WaitAll(tests.ToArray());
        }

        public async Task ExecTest(TestData testData, IBrowser browser)
        {
            TestStatistics testStats = new TestStatistics();
            testStats.TestName = testData.TestName;

            long testBytesReceived = 0;
            long testBytesSent = 0;

            var page = await browser.NewPageAsync();
            page.Request += async (_, request) =>
            {
                try
                {
                    var requestSize = await request.SizesAsync();
                    testBytesReceived += requestSize.RequestHeadersSize + requestSize.RequestBodySize;
                    testBytesSent += requestSize.ResponseHeadersSize + requestSize.ResponseBodySize;
                }
                catch { }
            };

            Console.WriteLine("Browser " + BrowserName + " launch success");

            var testStopwatch = System.Diagnostics.Stopwatch.StartNew();
            testStats.TestStarted = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fffffff");

            //Console.WriteLine("start time: " + testStats.TestStarted);

            IPage currentPage = page;
            int stepNum = 1;

            // Execute each test step in sequence
            foreach (TestStep step in TestSteps)
            {
                var testStepStats = new TestStepStatistics();
                testStats.TestStepStats.Add(testStepStats);

                testStepStats.StepName = step.Description ?? step.Action;
                testStepStats.StepNumber = stepNum;

                var bytesSentAtStart = testBytesSent;
                var bytesReceivedAtStart = testBytesReceived;

                var stepStopwatch = System.Diagnostics.Stopwatch.StartNew();

                try
                {
                    currentPage = await step.ExecuteStep(currentPage, testData);
                }
                catch (Exception e)
                {
                    testStats.Error = e.ToString().Substring(0, Math.Min(e.ToString().Length, 255));
                    testStepStats.Error = e.ToString().Substring(0, Math.Min(e.ToString().Length, 255));
                    testStats.TestFinished = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fffffff");
                    Console.WriteLine(e.ToString());
                    WriteTestResultsToDb(testStats);
                    return;
                }

                stepStopwatch.Stop();

                testStepStats.TimeToComplete = TimeSpan.FromMilliseconds(stepStopwatch.ElapsedMilliseconds);
                testStepStats.BytesSent = testBytesSent - bytesSentAtStart;
                testStepStats.BytesReceived = testBytesReceived - bytesReceivedAtStart;

                stepNum++;

                Console.WriteLine((step.Description ?? step.Action) + ": " + stepStopwatch.ElapsedMilliseconds + "ms, "
                    + testStepStats.BytesSent.ToString() + "/" + testStepStats.BytesReceived.ToString() + "B (sent/received)");
            }

            testStats.TestFinished = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fffffff");
            testStopwatch.Stop();
            var timeToComplete = testStopwatch.ElapsedMilliseconds;

            Console.WriteLine("Test Complete. Total time: " + timeToComplete
                + " ms, total of request sizes: " + (testBytesSent + testBytesReceived));

            WriteTestResultsToDb(testStats);
        }

        public void WriteTestResultsToDb(TestStatistics testStats)
        {
            using (var _conn = SqlServerConnection.ProcAutomationDataConnection())
            {
                int testId;

                var _query = @"
USE " + SqlServerConnection.DbName + @"
INSERT INTO dbo.Tests OUTPUT Inserted.TestId VALUES ('" +
testStats.TestName      + "', '" +
testStats.TestStarted   + "', '" +
testStats.TestFinished  + "', '" +
testStats.Error         + "')";

                var _cmd = _conn.CreateCommand();
                _cmd.CommandText = _query;

                try
                {
                    if (_conn.State != System.Data.ConnectionState.Open)
                    {
                        _conn.Open();
                    }

                    testId = (int)_cmd.ExecuteScalar();
                    Console.WriteLine("inserted test id: " + testId);
                }
                finally
                {

                }

                foreach (TestStepStatistics ss in testStats.TestStepStats)
                {
                    _query = @"
USE PaxRyan
INSERT INTO dbo.TestStatistics VALUES ('" +
testId              + "', '" +
ss.StepName         + "', '" +
ss.StepNumber       + "', '" +
ss.TimeToComplete   + "', '" +
ss.BytesReceived    + "', '" +
ss.BytesSent        + "', '" +
ss.Error            + "')";

                    _cmd = _conn.CreateCommand();
                    _cmd.CommandText = _query;

                    try
                    {
                        var _reader = _cmd.ExecuteReader();
                        _reader.Close();
                    }
                    finally
                    {

                    }
                }
            }
        }
    }
}
