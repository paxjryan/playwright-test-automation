using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace PlaywrightTestAutomation.TestSteps
{
    public abstract class TestStep
    {
        public string? Description;
        public string Action;
        public string Timeout = "60000";
        public string IFrameName = "";
        public abstract Task<IPage> ExecuteStep(IPage page, TestData testData);

        public static string MatchDataElements(string param, TestData testData)
        {
            Regex r = new Regex(@"\${(.*)}");

            Match match = r.Match(param ?? "");

            if (match.Success)
            {
                string matchedParam = testData.DataElements[match.Groups[1].ToString()];
                if (matchedParam == null) throw new Exception("no such dataElement " + param + " in data");
                return param.Replace("${" + match.Groups[1].ToString() + "}", matchedParam);
            }
            return param;
        }
    }
}
