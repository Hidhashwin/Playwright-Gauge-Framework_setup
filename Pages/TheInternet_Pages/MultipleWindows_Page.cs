
using System.Linq;
using PlaywrightGaugeFramework.Utilities;
using System.Globalization;
using Microsoft.Playwright; 

namespace PlaywrightGaugeFramework.Pages;

public class MultipleWindowsPage : BasePage
{
 public async Task ClickMultipleWindowsLink()
    {
        await Page.GetByRole(AriaRole.Link, new() { Name = "Multiple Windows" }).ClickAsync();
    }

 public async Task ClickClickHereLink()
    {
        await Page.GetByRole(AriaRole.Link, new() { Name = "Click Here" }).ClickAsync();
    }
 public async Task VerifyNewWindowText()
    {
    var pages = Page.Context.Pages;

    var childPage = pages.Last();

    await Assertions.Expect(
        childPage.GetByRole(AriaRole.Heading, new() { Name = "New Window" })
    ).ToBeVisibleAsync();
    }
 public async Task AssertNewWindowText(string newWindowTitle)
    {
    var childPage = Page.Context.Pages.Last();

    await Assertions.Expect(childPage.GetByRole(AriaRole.Heading)).ToHaveTextAsync(newWindowTitle);
    }
}