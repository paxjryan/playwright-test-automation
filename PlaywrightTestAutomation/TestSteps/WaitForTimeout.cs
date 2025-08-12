using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace PlaywrightTestAutomation.TestSteps
{
    public class WaitForTimeout : TestStep
    {
        public string Timeout;

        // Use: Wait Timeout milliseconds.
        // Parameters: Timeout (required)
        public override async Task<IPage> ExecuteStep(IPage page, TestData testData)
        {
            if (Timeout == null) throw new ArgumentException("no timeout specified for WaitForTimeout step");

            // Get parameters in braces from testData
            var timeout = MatchDataElements(Timeout, testData);

            Console.WriteLine("waiting for " + timeout + "ms");
            await page.WaitForTimeoutAsync(float.Parse(timeout));

            return page;
        }
    }
}
