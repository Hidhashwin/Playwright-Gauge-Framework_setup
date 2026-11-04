using PlaywrightGaugeFramework.Utilities;
using System.Globalization;
using Microsoft.Playwright; 

namespace PlaywrightGaugeFramework.Pages;

public class FramesPage : BasePage
{
 public async Task ClickFrameLink()
    {
        await Page.GetByRole(AriaRole.Link, new() { Name = "Frames" ,Exact = true }).ClickAsync();
    }
public async Task ClickiFrameLink()
    {
        await Page.GetByRole(AriaRole.Link, new() { Name = "iFrame" ,Exact = true }).ClickAsync();
    }
public async Task AssertiFrameContent()
    {
        var isVisible = await Page.Locator("#mce_0_ifr").FrameLocator("#tinymce").GetByText("Your content goes here.").IsVisibleAsync();
        Console.WriteLine(isVisible ? "Text is present in the iFrame." : "Text is not present in the iFrame.");
    }

}