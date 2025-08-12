using Microsoft.Identity.Client;
using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace PlaywrightTestAutomation.TestSteps
{
    public class WaitForValue : TestStep
    {
        public string? ElementSelector;

        public string Value;

        // Use: Waits up to Timeout ms for a visible element on the page matching ElementSelector to have a value Value.
        // Parameters: ElementSelector (required), Value (required), Timeout (defaults to 30_000ms)
        public override async Task<IPage> ExecuteStep(IPage page, TestData testData)
        {
            if (ElementSelector == null || Value == null)
                throw new ArgumentNullException("Missing ElementSelector or Value parameter in WaitForValue");

            // Get parameters in braces from testData
            var elementSelector = MatchDataElements(ElementSelector, testData);
            var iframeName = MatchDataElements(IFrameName, testData);
            var value = MatchDataElements(Value, testData);
            var timeout = int.Parse(MatchDataElements(Timeout.ToString(), testData));

            ILocator locator = iframeName.Equals("")
                    ? page.Locator("#mainContentIFrame").ContentFrame.Locator(elementSelector)
                    : page.Frame(iframeName).Locator(elementSelector);

            // Get element type (different element types have different assertions for waiting
            var tagName = await locator.EvaluateAsync<string>("element => element.tagName");
            //Console.WriteLine(tagName);

            if (tagName == "SPAN" || tagName == "BUTTON")
            {
                await Assertions.Expect(locator).ToHaveTextAsync(value);
            } 
            else
            {
                await Assertions.Expect(locator).ToHaveValueAsync(value, new() { Timeout = timeout });
            }

            return page;
        }
    }
}