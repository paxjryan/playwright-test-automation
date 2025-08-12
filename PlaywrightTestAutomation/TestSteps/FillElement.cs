using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace PlaywrightTestAutomation.TestSteps
{
    public class FillElement : TestStep
    {
        public string ElementSelector;

        public string FillText;

        // Use: Fill a visible element with id matching ElementSelector with FillText. Look for the element in an IFrame with name matching IFrameName
        // Parameters: ElementSelector (required), FillText (required), IFrameName (optional)
        public override async Task<IPage> ExecuteStep(IPage page, TestData testData)
        {
            if (ElementSelector == null || FillText == null) throw new ArgumentNullException("Missing ElementSelector or FillText parameter in FillElement");

            // Get parameters in braces from testData
            var elementSelector = MatchDataElements(ElementSelector, testData);
            var iframeName = MatchDataElements(IFrameName, testData);
            var fillText = MatchDataElements(FillText, testData);
            var timeout = int.Parse(MatchDataElements(Timeout, testData));

            ILocator locator = iframeName == ""
                ? page.Locator("#mainContentIFrame").ContentFrame.Locator(elementSelector)
                : page.Frame(iframeName).Locator(elementSelector);

            //for (var i = 0; i < timeout; i += 1000)
            //{
            //    try
            //    {
            //        await Assertions.Expect(locator).ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions() { Timeout = 1000 });
            //        continue;
            //    }
            //    catch 
            //    { 
            //        Console.WriteLine("locator " + locator + " not loaded yet");
            //        await page.WaitForTimeoutAsync(1000);
            //    }
            //}

            await locator.FillAsync(fillText, new() { Timeout = timeout });

            return page;
        }
    }
}