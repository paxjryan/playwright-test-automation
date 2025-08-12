using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlaywrightTestAutomation.TestSteps
{
    public class ClickElementConditional : ClickElement
    {
        public string SkipText;
        public string NonSkipText;

        // Use: Click on an element, but only if some text SkipText is present on screen. E.g. in the FNOL Creation process,
        //      you may (depending on the details you entered and previous claims) be presented with a Duplicate Claims
        //      screen where you want to click "Continue" to skip it and return to the regular FNOL process. NonSkipText must
        //      be some text that is present on screen *only if* SkipText is not present (e.g. the title of the screen after 
        //      the Duplicate Claims screen). Timeout is how long to wait for either SkipText or NonSkipText to apear 
        //      before timing out.
        // Parameters: ClickElement parameters, plus SkipText (required), NonSkipText (required), and Timeout (optional)
        public override async Task<IPage> ExecuteStep(IPage page, TestData testData)
        {
            // Get parameters in braces from testData
            var skipText = MatchDataElements(SkipText, testData);
            var nonSkipText = MatchDataElements(NonSkipText, testData);
            var timeout = int.Parse(MatchDataElements(Timeout, testData));

            var skipTextElement = page.Locator("#mainContentIFrame").ContentFrame.GetByText(skipText).First;
            var nonSkipTextElement = page.Locator("#mainContentIFrame").ContentFrame.GetByText(nonSkipText).First;

            //Console.WriteLine("skipText: " + skipText + ", nonSkipText: " + nonSkipText);

            await Assertions.Expect(skipTextElement.Or(nonSkipTextElement)).ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions() { Timeout = timeout });

            var skip = await page.Locator("#mainContentIFrame").ContentFrame.GetByText(SkipText).CountAsync();
            //Console.WriteLine("skip? " + (skip > 0 ? "true" : "false"));
            if (skip > 0)
            {
                await base.ExecuteStep(page, testData);
            }

            return page;
        }
    }
}
