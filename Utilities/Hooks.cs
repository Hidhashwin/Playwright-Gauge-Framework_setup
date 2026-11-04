using Gauge.CSharp.Lib.Attribute;
using PlaywrightGaugeFramework.Drivers;

namespace PlaywrightGaugeFramework.Utilities;

public class Hooks
{
    [BeforeScenario]
    public async Task BeforeScenario()
    {
        Console.WriteLine($"Execution Started: {DateTime.Now}");
        Console.WriteLine($"Process Id: {Environment.ProcessId}");
        await DriverFactory.InitializeBrowser();
      
    }

    [AfterScenario]
    public async Task AfterScenario()
    {
       Console.WriteLine($"Execution Ended: {DateTime.Now}");

        try
        {
        await DriverFactory.Context.Tracing.StopAsync(new()
        {
            Path = $"Reports/Traces/trace_{DateTime.Now:yyyyMMdd_HHmmss}.zip"
        });
        }
        catch
        {
        // Ignore tracing errors
        }
        await DriverFactory.CloseBrowser();
    }
}
