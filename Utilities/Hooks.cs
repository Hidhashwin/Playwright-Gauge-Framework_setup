using Gauge.CSharp.Lib.Attribute;
using PlaywrightGaugeFramework.Drivers;

namespace PlaywrightGaugeFramework.Utilities;

public class Hooks
{
    [BeforeScenario]
    public async Task BeforeScenario()
    {
        Console.WriteLine($"Execution Started: {DateTime.Now}");
        await DriverFactory.InitializeBrowser();
    }

    [AfterScenario]
    public async Task AfterScenario()
    {
        Console.WriteLine($"Execution Ended: {DateTime.Now}");
        await DriverFactory.CloseBrowser();
    }
}
