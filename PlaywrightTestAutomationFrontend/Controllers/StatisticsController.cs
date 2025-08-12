using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json;
using System.Text.Encodings.Web;

namespace PlaywrightTestAutomationFrontend.Controllers;

public class StatisticsController : Controller
{
    public class ResultsObj
    {
        public List<string> StepNames = new List<string>();
        public List<double> MaxStepTime = new List<double>();
        public List<double> AvgStepTime = new List<double>();
        public List<double> MinStepTime = new List<double>();
    }

    // GET: /Stats/
    public string GetStats(string testIds, string testCollectionName)
    {
        Console.WriteLine("testIds: " + testIds);
        Console.WriteLine("testCollectionName: " + testCollectionName);

        ResultsObj resultsObj = new ResultsObj();

        using (var _conn = ProcAutomationDataConnection())
        {
            var queryWhere = "";

            var testIdsPresent = testIds != null;
            var testCollectionNamePresent = testCollectionName != null;

            if (testIdsPresent) queryWhere = "WHERE t.TestId IN " + testIds;
            else if (testCollectionNamePresent) queryWhere = "WHERE TestName = '" + testCollectionName + "'";

            if (testIds != null) Console.WriteLine("testIds present");

            var _query = @"USE DB_NAME SELECT StepNumber AS StepNumber, StepName, AVG(DATEDIFF(millisecond, '00:00:00.000000', TimeToComplete)) / CAST(1000 AS FLOAT) AS average, 
MAX(DATEDIFF(millisecond, '00:00:00.000000', TimeToComplete)) / CAST(1000 AS FLOAT) AS maximum, 
MIN(DATEDIFF(millisecond, '00:00:00.000000', TimeToComplete)) / CAST(1000 AS FLOAT) AS minimum
FROM dbo.TestStatistics s
LEFT JOIN Tests t ON t.testId = s.TestId
" + queryWhere + @"
GROUP BY StepNumber, StepName
ORDER BY StepNumber";

            var _cmd = _conn.CreateCommand();
            _cmd.CommandText = _query;

            try
            {
                if (_conn.State != System.Data.ConnectionState.Open)
                {
                    _conn.Open();
                }

                using (SqlDataReader selectReader = _cmd.ExecuteReader())
                {
                    while (selectReader.Read())
                    {
                        var fullStepName = ((int)selectReader["StepNumber"]).ToString() + ". " + (string)selectReader["StepName"];
                        resultsObj.StepNames.Add(fullStepName);

                        //TimeSpan ts = (TimeSpan)selectReader["maximum"];
                        //resultsObj.MaxStepTime.Add(ts.TotalSeconds);
                        //ts = (TimeSpan)selectReader["average"];
                        //resultsObj.AvgStepTime.Add(ts.TotalSeconds);
                        //ts = (TimeSpan)selectReader["minimum"];
                        //resultsObj.MinStepTime.Add(ts.TotalSeconds);
                        resultsObj.MaxStepTime.Add((double)selectReader["maximum"]);
                        resultsObj.AvgStepTime.Add((double)selectReader["average"]);
                        resultsObj.MinStepTime.Add((double)selectReader["minimum"]);

                        //Console.WriteLine("StepName: " + (string)selectReader["StepName"]);
                        //Console.WriteLine("TimeToComplete: " + ts.TotalSeconds);
                    }
                }
            }
            finally
            {

            }

            return JsonConvert.SerializeObject(resultsObj);
        }
    }

    public static SqlConnection ProcAutomationDataConnection()
    {
        string _connString;
#if DEBUG
        _connString = "Server=INSERT_SERVER;Trusted_Connection=True;Database=INSERT_DB;TrustServerCertificate=True";
#else
			_connString = "Server=INSERT_SERVER;Trusted_Connection=True;Database=INSERT_DB";
#endif

        return new Microsoft.Data.SqlClient.SqlConnection(_connString);
    }
}