namespace PlaywrightTestAutomation
{
    public class TestStepStatistics
    {
        // StepId is auto-incremented in SQL Server

        public string StepName;
        public int StepNumber;
        public TimeSpan TimeToComplete;
        public long BytesReceived;
        public long BytesSent;
        public string Error;
    }
}
