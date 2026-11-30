using System.Linq;
using Microsoft.Playwright;
using PlaywrightGaugeFramework.Utilities;

namespace PlaywrightGaugeFramework.Pages;

public class MultipleWindowsPage : BasePage
{
    private IPage? ChildPage;

    public async Task ClickMultipleWindowsLink()
    {
        await Page.GetByRole(AriaRole.Link,
            new() { Name = "Multiple Windows" }).ClickAsync();
    }

    public async Task ClickClickHereLink()
    {
        ChildPage = await Page.RunAndWaitForPopupAsync(async () =>
        {
            await Page.GetByRole(AriaRole.Link,
                new() { Name = "Click Here" }).ClickAsync();
        });

        await ChildPage.WaitForLoadStateAsync();

        Console.WriteLine($"Child URL : {ChildPage.Url}");
    }

    public async Task VerifyNewWindowText()
    {
        await Assertions.Expect(
            ChildPage!.GetByRole(
                AriaRole.Heading,
                new() { Name = "New Window" }))
            .ToBeVisibleAsync();
    }

    public async Task AssertNewWindowText(string expectedText)
    {
        Console.WriteLine($"Child URL : {ChildPage!.Url}");

        await Assertions.Expect(
            ChildPage.GetByRole(AriaRole.Heading))
            .ToHaveTextAsync(expectedText);
    }
}