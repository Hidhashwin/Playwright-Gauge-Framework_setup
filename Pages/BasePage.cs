using Microsoft.Playwright;
using PlaywrightGaugeFramework.Drivers;
using PlaywrightGaugeFramework.Utilities;

namespace PlaywrightGaugeFramework.Pages;

public class BasePage
{

    //protected IPage Page => DriverFactory.Page;
    protected IPage Page => DriverFactory.Page!;

    public async Task NavigateToApplication(string applicationName)
    {
        Console.WriteLine($"Application Name: {applicationName}");

        var url = ConfigManager.GetBaseUrl(applicationName);

        Console.WriteLine($"URL: {url}");

        Console.WriteLine($"Page Null: {Page == null}");

        //await Page.GotoAsync(url);
        await Page.GotoAsync(url!);
    }
}