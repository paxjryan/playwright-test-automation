# Test Automation Tool

This is a test automation tool written in .NET 8.0 that uses the Playwright library to automate running a front-end test suite and persisting/reporting the results. Rather than having to develop Playwright C# code by hand, this tool executes test suites which are written in a JSON file in the format specified below (see PlaywrightTestAutomation/Testfiles/example_test.json for an example) - a faster, less error-prone, and more abstracted version of the equivalent Playwright code.  

To speed development even further, a front-end JSON builder tool is included in PlaywrightTestAutomationFrontend, with dropdowns and textboxes to quickly build Testfiles free of syntax errors.  

All test results are stored in a SQL Server database in two tables, Tests (general test information, including start and completion times) and TestStatistics (containing more granular information about individual test steps, including completion time, error messages, and network throughput).  

Rudimentary reporting has also been implemented in the front-end; the Reporting tool aggregates data from the TestStatistics table to display a graph with minimum, maximum and average completion times for each test step in the specified list of tests to display.


### Running the project

You will need to update the database connection string and DbName in PlaywrightTestAutomation/SqlServerConnection.cs.  
The DB tables are referenced in various places in PlaywrightTestAutomation/TestCollection.cs; you will need to create the Test and TestStatistics table in the DB using the provided schemas.  
Bring-your-own-Testfiles.

### Writing Testfiles

Testfiles are JSON files that specify the steps and data used in a test collection.  

#### Testfile parameters

TestCollectionName: (optional, currently unused - tests are instead inserted into DB with their TestName)  
BrowserName: (required) 
- chromium
- chrome (or chrome-beta, chrome-dev, chrome-canary)
- msedge (or msedge-beta, msedge-dev, msedge-canary)  

ConcurrentExecutions: (optional, default 1) Number of identical *copies* of each test in the collection to run concurrently

Steps: (required)
- List of TestSteps to execute in each test
- For info about required/optional parameters for TestStepX, see the ExecuteStep method comments in TestStepX.cs
- Variablize some value by including \${variableName} in the value string. E.g. "url": "https://google.com/search?q=${googleSearchQuery}". Then specify the value of that variable as a DataElement for *each* test (see below)

Data: (required) an array of tests, each of which includes:
- TestName (required)
- DataElements (an array of key-value pairs mapping variableNames to their value for that test [see above])


### Developing backend

Adding a new TestStep class:
- Create a new class in the TestSteps folder that inherits from TestStep
- Add to the switch in TestJsonConverter.js (organized alphabetically)
- Add to the frontend project (option and div elements in BuildJSON.cshtml; [TestStepName]Options and BuildTestStepForm() in BuildJSON.cshtml.js)
