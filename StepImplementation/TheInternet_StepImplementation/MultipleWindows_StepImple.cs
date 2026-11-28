using Gauge.CSharp.Lib.Attribute;
using PlaywrightGaugeFramework.Pages;
using PlaywrightGaugeFramework.Utilities;
using PlaywrightGaugeFramework.Drivers;

namespace PlaywrightGaugeFramework.StepImplementation;

public class MultipleWindowsStepsTheInternet
{
    private readonly MultipleWindowsPage _multipleWindowsPage = new();

[Step("When the user clicks on the Multiple Windows link")]
    public async Task ClickMultipleWindowsLink()
    {
        await _multipleWindowsPage.ClickMultipleWindowsLink();
    }
[Step("When the user clicks on the Click Here link")]
    public async Task ClickClickHereLink()
    {
        await _multipleWindowsPage.ClickClickHereLink();
    }
[Step("Then the user verify the New Window text is displayed")]
    public async Task VerifyNewWindowText()
    {
        await _multipleWindowsPage.VerifyNewWindowText();
    }
[Step("Then the user asserts the title of the new window is <New Window>")]
    public async Task AssertNewWindowText(string newWindowTitle)
    {
        await _multipleWindowsPage.AssertNewWindowText(newWindowTitle);
    }
}