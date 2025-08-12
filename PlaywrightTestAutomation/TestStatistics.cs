namespace PlaywrightTestAutomation
{
    public class TestStatistics
    {
        // TestId is auto-incremented in SQL Server

        public string TestName;
        public string TestStarted; // will get converted to datetime2 in SQL; will truncate to the second in SQL if we use C# DateTime type
        public string TestFinished;
        public string Error;

        public List<TestStepStatistics> TestStepStats = new List<TestStepStatistics>();
    }
}
