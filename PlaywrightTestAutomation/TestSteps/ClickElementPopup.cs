using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlaywrightTestAutomation.TestSteps
{
    public class ClickElementPopup : ClickElement
    {
        // Use: Call ClickElement, wait and return a popup window resulting from the click.
        // Parameters: same as ClickElement
        public override async Task<IPage> ExecuteStep(IPage page, TestData testData)
        {
            var popup = await page.RunAndWaitForPopupAsync(async () => {
                await base.ExecuteStep(page, testData);
            });
            await popup.WaitForLoadStateAsync();

            return popup;
        }
    }
}
