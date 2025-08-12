using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace PlaywrightTestAutomation.TestSteps
{
    public class GotoUrl : TestStep
    {
        public string Url;
        public int Retries = 5;

        // Use: Navigate browser to a given URL.
        // Parameters: Url (required), Retries (optional)
        public override async Task<IPage> ExecuteStep(IPage page, TestData testData)
        {
            if (Url == null) throw new ArgumentNullException("Missing Url parameter in GotoUrl");

            // Get parameters in braces from testData
            var url = MatchDataElements(Url, testData);

            // Go to ACC SIT home page
            int count = 1;
            while (count <= Retries)
            {
                try
                {
                    //Console.WriteLine("extension=" + testData.DataElements["extension"]);
                    await page.GotoAsync(url);

                    count = Retries + 1;
                }
                catch (Exception)
                {
                    if (count < Retries)
                    {
                        string _message = "Failed to navigate to url";
                        Console.WriteLine(_message);
                    }
                    else
                    {
                        throw new ApplicationException("Failed to Navigate to Requested URL");
                    }
                }
                finally
                {
                    count++;
                }
            }

            Console.WriteLine("Navigation to url " + url + " success");

            return page;
        }
    }
}
