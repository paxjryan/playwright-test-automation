using Newtonsoft.Json;
using PlaywrightTestAutomation.TestSteps;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlaywrightTestAutomation
{
    public class TestJsonConverter
    {
        public static TestCollection ConvertTestJson(string testfilePath)
        {
            string jsonString = File.ReadAllText(testfilePath);
            dynamic items = JsonConvert.DeserializeObject(jsonString) ?? throw new ArgumentException("json file improperly formatted, DeserializeObject failed");

            List<TestStep> steps = new List<TestStep>();

            foreach (dynamic step in items.steps)
            {
                var stepJson = JsonConvert.SerializeObject(step);
                TestStep testStep;

                switch (step.action.ToString())
                {
                    case "CheckElement":
                        testStep = JsonConvert.DeserializeObject<CheckElement>(stepJson);
                        break;
                    case "ClickElement":
                        testStep = JsonConvert.DeserializeObject<ClickElement>(stepJson);
                        break;
                    case "ClickElementConditional":
                        testStep = JsonConvert.DeserializeObject<ClickElementConditional>(stepJson);
                        break;
                    case "ClickElementPopup":
                        testStep = JsonConvert.DeserializeObject<ClickElementPopup>(stepJson);
                        break;
                    case "FillElement":
                        testStep = JsonConvert.DeserializeObject<FillElement>(stepJson);
                        break;
                    case "GotoUrl":
                        testStep = JsonConvert.DeserializeObject<GotoUrl>(stepJson);
                        break;
                    case "KeyboardType":
                        testStep = JsonConvert.DeserializeObject<KeyboardType>(stepJson);
                        break;
                    case "WaitForTimeout":
                        testStep = JsonConvert.DeserializeObject<WaitForTimeout>(stepJson);
                        break;
                    case "WaitForValue":
                        testStep = JsonConvert.DeserializeObject<WaitForValue>(stepJson);
                        break;
                    case "DropdownChoose":
                        testStep = JsonConvert.DeserializeObject<DropdownChoose>(stepJson);
                        break;
                    default:
                        throw new ArgumentException("unrecognized test type: " + step.action.ToString());
                }

                steps.Add(testStep);
            }

            List<TestData> testDatas = new List<TestData>();

            foreach (var d in items.data)
            {
                var dataJson = JsonConvert.SerializeObject(d);
                testDatas.Add(JsonConvert.DeserializeObject<TestData>(dataJson));
            }

            return new TestCollection(
                items.testCollectionName.ToString(), 
                items.browserName.ToString(), 
                items.concurrentExecutions != null ? (int)items.concurrentExecutions : 1, 
                steps, 
                testDatas
            );
        }
    }
}
