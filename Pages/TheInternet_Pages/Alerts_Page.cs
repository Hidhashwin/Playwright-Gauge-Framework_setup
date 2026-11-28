using PlaywrightGaugeFramework.Utilities;
using System.Globalization;
using Microsoft.Playwright;

namespace PlaywrightGaugeFramework.Pages;

public class AlertsPage : BasePage
{
    public AlertsPage()
    {
        Page.Dialog += async (_, dialog) =>
        {
            Console.WriteLine($"Dialog Type : {dialog.Type}");
            Console.WriteLine($"Dialog Message : {dialog.Message}");

            if (dialog.Type == "prompt")
            {
                await dialog.AcceptAsync("Gopal");
            }
            else
            {
                await dialog.AcceptAsync();
            }
        };
    }

    public async Task ClickAlertsLink()
    {
        await Page.GetByRole(AriaRole.Link,new() { Name = "JavaScript Alerts" }).ClickAsync();
    }

    public async Task ClickForJSAlert()
    {
        var button = Page.GetByText("Click for JS Alert");
        await button.HighlightAsync();
        await button.ClickAsync();
        var result = await Page.Locator("#result").TextContentAsync();
        Console.WriteLine(result);
    }

    public async Task ClickForJSConfirm()
    {
        var button = Page.GetByText("Click for JS Confirm");
        await button.HighlightAsync();
        await button.ClickAsync();
        var result = await Page.Locator("#result").TextContentAsync();
        Console.WriteLine(result);
    }

    public async Task ClickForJSPrompt()
    {
        var button = Page.GetByText("Click for JS Prompt");
        await button.HighlightAsync();
        await button.ClickAsync();
        var result = await Page.Locator("#result").TextContentAsync();
        Console.WriteLine(result);
    }
}