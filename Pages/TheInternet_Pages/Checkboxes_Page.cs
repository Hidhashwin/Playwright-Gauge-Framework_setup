using PlaywrightGaugeFramework.Utilities;
using System.Globalization;
using Microsoft.Playwright; 

namespace PlaywrightGaugeFramework.Pages;

public class CheckboxesPage : BasePage
{
    public async Task ClickCheckboxLink()
    {
        await Page.GetByRole(AriaRole.Link, new() { Name = "Checkboxes" }).ClickAsync();
    }
    public async Task CheckAndUncheckCheckboxes()
    {
    var checkboxes = Page.GetByRole(AriaRole.Checkbox);
    int count = await checkboxes.CountAsync();

    for (int i = 0; i < count; i++)
    {
        await checkboxes.Nth(i).UncheckAsync();
        await Task.Delay(1000); // Optional: Add a delay to observe the unchecking action
        await checkboxes.Nth(i).CheckAsync();
    }
    }
    //javascript code for reference
    // async checkAndUncheckCheckboxes() {
    // const checkboxes = this.page.getByRole('checkbox');
    // const count = await checkboxes.count();

    // for (let i = 0; i < count; i++) {
    //     await checkboxes.nth(i).uncheck();
    // }
    // }
}