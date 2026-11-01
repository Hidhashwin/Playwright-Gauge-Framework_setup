using Microsoft.Playwright;
using NUnit.Framework;
using PlaywrightGaugeFramework.Utilities;
using System.Collections.Generic;
using System.Linq;  

namespace PlaywrightGaugeFramework.Pages;

public class DropdownPage : BasePage
{
    public async Task ClickDropdownLink()
    {
        await Page.Locator("//a[text()='Drag and Drop']/ancestor::li/following-sibling::li/a[text()='Dropdown']")
            .ClickAsync();
    }

    public async Task SelectDropdownOption(string option)
    {
    var actualOptions = await Page.Locator("#dropdown option").AllTextContentsAsync();
    var expectedOptions = new List<string>
    {
    "Please select an option",
    "Option 1",
    "Option 2"
    };

    if (!actualOptions.SequenceEqual(expectedOptions))
        throw new Exception("Dropdown options are not matching.");

    //await Page.Locator("#dropdown").SelectOptionAsync(new() { Label = option });
    await Page.Locator("#dropdown").SelectOptionAsync(new[] { option });
    await Assertions.Expect(Page.Locator("#dropdown option:checked")).ToHaveTextAsync(option);
    }
}