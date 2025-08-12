using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace PlaywrightTestAutomation.TestSteps
{
    public class ClickElement : TestStep
    {
        // CSS selector used to locate the element to be clicked on.
        // Note: We use CSS selectors (page.Locator(selector)) instead of ARIA roles (page.GetByRole(Aria.Role)) because some elements do not have a role.
        // E.g. Claims has some <a> tags without href attributes, which means those anchors are *not* assigned the AriaRole.Link role
        public string? ElementSelector = "";
        public string? ElementText = "";
        public string Nth = "0"; // zero-indexed

        // If SubElementSelector is provided, use ElementSelector/ElementText/Nth to find the parent, then click its *child* element matching SubElementSelector,
        // e.g. for clicking a button which is missing an id, but whose parent div has an id
        public string? SubElementSelector = "";


        // Use: Click on the first (Nth) element matching ElementSelector and/or ElementText (in that order) which is visible in the IFrame IFrameName. If  
        //      SubElementSelector is provided, use ElementSelector/ElementText/Nth to find the parent, then click its *child* element matching SubElementSelector.
        // Parameters: ElementSelector or ElementText (required), Nth (optional; zero-indexed), SubElementSelector (optional), IFrameName (optional)
        // Note: for a checkbox, prefer to use CheckElement
        public override async Task<IPage> ExecuteStep(IPage page, TestData testData)
        {
            if (ElementSelector == "" && ElementText == "") 
                throw new ArgumentNullException("Missing ElementSelector or ElementText parameter in ClickElement");

            // Get parameters in braces from testData
            var elementSelector = MatchDataElements(ElementSelector, testData);
            var elementText = MatchDataElements(ElementText, testData);
            var nth = MatchDataElements(Nth, testData);
            var subElementSelector = MatchDataElements(SubElementSelector, testData);
            var iframeName = MatchDataElements(IFrameName, testData);
            var timeout = int.Parse(MatchDataElements(Timeout, testData));

            ILocator locator;

            // Look for element in iframe, if provided
            locator = (iframeName == "") ? page.Locator("#mainContentIFrame").ContentFrame.Locator("*") : page.Frame(iframeName).Locator("*");

            // Locate with selector
            if (elementSelector != "") 
            {
                locator = locator.Locator(elementSelector);
                // Also locate with text if given
                if (elementText != "") locator = locator.Filter(new() { HasText = elementText });
            }
            else // Locate with only text
            {
                locator = locator.GetByText(elementText, new() { Exact = true });
            }

            //var all = await locator.AllInnerTextsAsync();
            //foreach (var l in all) Console.WriteLine(l);

            // Get nth matching element
            locator = locator.Nth(int.Parse(nth));

            // Locate sub-element
            if (subElementSelector != "") locator = locator.Locator(subElementSelector);

            await locator.ClickAsync(new LocatorClickOptions { Timeout = timeout });

            return page;
        }
    }
}
