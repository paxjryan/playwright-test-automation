using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace PlaywrightTestAutomation.TestSteps
{
    public class CheckElement : TestStep
    {
        public string ElementSelector = "";
        public string ElementLabel = "";

        public string Nth = "0"; // zero-indexed

        // Use: Check a checkbox on the page. If the ElementSelector or ElementLabel parameter is passed in, check the element with matching id/label.
        //      (Attempt to locate in that order.) Else attempt to check the nth box on the page (zero-indexed).
        // Parameters: ElementSelector, ElementLabel or Nth (required; Nth is zero-indexed), IFrameName (optional)
        public override async Task<IPage> ExecuteStep(IPage page, TestData testData)
        {
            if (ElementSelector == "" && ElementLabel == "" && Nth == "")
                throw new ArgumentNullException("Missing ElementSelector or ElementLabel or Nth parameter in CheckElement");

            // Get parameters in braces from testData
            var elementSelector = MatchDataElements(ElementSelector, testData);
            var elementLabel = MatchDataElements(ElementLabel, testData);
            var iframeName = MatchDataElements(IFrameName, testData);
            var nth = int.Parse(MatchDataElements(Nth, testData));
            var timeout = int.Parse(MatchDataElements(Timeout, testData));

            ILocator locator;

            // Look for element in iframe, if provided
            locator = (iframeName == "") ? page.Locator("#mainContentIFrame").ContentFrame.Locator("*") : page.Frame(iframeName).Locator("*");

            // We check the special case where Nth is provided but not ElementSelector or ElementLabel
            if (elementSelector == "" && elementLabel == "")
            {
                locator = locator.GetByRole(AriaRole.Checkbox); // using AriaRole here because it should always be present on checkboxes, and text inputs are also <input>s
            }
            else
            {
                // Locate with selector
                if (elementSelector != "") locator = locator.Locator(elementSelector);

                // Locate with label
                if (elementLabel != "") locator = locator.GetByLabel(elementLabel);
            }

            // Get nth
            locator = locator.Nth(nth);

            await locator.CheckAsync(new() { Timeout = timeout });

            return page;
        }
    }
}
