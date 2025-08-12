using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace PlaywrightTestAutomation.TestSteps
{
    public class KeyboardType : TestStep
    {
        public string TypedText;

        // Use: Type given text using keyboard. Used in some situations where FillElement won't work.
        //      Use "\r\n" in TypedText string to simulate hitting the Enter button (e.g. for completing a search query).
        // Parameters: TypedText (required)
        public override async Task<IPage> ExecuteStep(IPage page, TestData testData)
        {
            if (TypedText == null) throw new ArgumentException("No TypedText parameter specified for KeyboardType step");

            // Get parameters in braces from testData
            var typedText = MatchDataElements(TypedText, testData);

            Console.WriteLine("typing '" + typedText + "'");
            await page.Keyboard.TypeAsync(typedText);

            return page;
        }
    }
}
