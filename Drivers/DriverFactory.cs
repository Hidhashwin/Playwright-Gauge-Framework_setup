using System;
using System.Threading.Tasks;
using Microsoft.Playwright;
using PlaywrightGaugeFramework.Utilities;

namespace PlaywrightGaugeFramework.Drivers;

public static class DriverFactory
{
    public static IPlaywright Playwright { get; private set; } = null!;
    public static IBrowser Browser { get; private set; } = null!;
    public static IBrowserContext Context { get; private set; } = null!;
    public static IPage Page { get; private set; } = null!;

    public static async Task InitializeBrowser()
    {
        Playwright = await Microsoft.Playwright.Playwright.CreateAsync();

        Console.WriteLine($"Browser: {ConfigManager.Browser}");
        Console.WriteLine($"Headless: {ConfigManager.Headless}");
        Console.WriteLine($"Timeout: {ConfigManager.Timeout}");

        switch (ConfigManager.Browser.ToLower())
        {
            case "chrome":
                Browser = await Playwright.Chromium.LaunchAsync(
                    new BrowserTypeLaunchOptions
                    {
                        Headless = ConfigManager.Headless,
                        Channel = "chrome"
                    });
                break;

            case "edge":
                Browser = await Playwright.Chromium.LaunchAsync(
                    new BrowserTypeLaunchOptions
                    {
                        Headless = ConfigManager.Headless,
                        Channel = "msedge"
                    });
                break;

            case "firefox":
                Browser = await Playwright.Firefox.LaunchAsync(
                    new BrowserTypeLaunchOptions
                    {
                        Headless = ConfigManager.Headless
                    });
                break;

            case "webkit":
                Browser = await Playwright.Webkit.LaunchAsync(
                    new BrowserTypeLaunchOptions
                    {
                        Headless = ConfigManager.Headless
                    });
                break;

            default:
                throw new ArgumentException(
                    $"Unsupported browser: {ConfigManager.Browser}");
        }

        Context = await Browser.NewContextAsync();

        await Context.Tracing.StartAsync(new()
        {
            Screenshots = true,
            Snapshots = true,
            Sources = true
        });

        Page = await Context.NewPageAsync();

        Page.SetDefaultTimeout(ConfigManager.Timeout);
        Page.SetDefaultNavigationTimeout(ConfigManager.Timeout);

        Console.WriteLine($"Page Created: {Page != null}");
    }

    public static async Task CloseBrowser()
    {
        if (Context != null)
            await Context.CloseAsync();

        if (Browser != null)
            await Browser.CloseAsync();

        Playwright?.Dispose();
    }
}