using Gauge.CSharp.Lib.Attribute;
using PlaywrightGaugeFramework.Pages;
using PlaywrightGaugeFramework.Utilities;
using PlaywrightGaugeFramework.Drivers;

namespace PlaywrightGaugeFramework.StepImplementation;

public class CheckBoxStepsTheInternet
{
    private readonly CheckboxesPage checkboxesPage = new();

    [Step("Open The Internet application")]
    public async Task OpenTheInternet()
    {
        await checkboxesPage.NavigateToApplication("TheInternet");
    }

    [Step("When the user clicks on the Checkboxes link")]
    public async Task ClickCheckboxLink()
    {
        await checkboxesPage.ClickCheckboxLink();
    }
    [Step("Then the user checks the first checkbox and unchecks the second checkbox")]
    public async Task CheckAndUncheckCheckboxes()
    {
        await checkboxesPage.CheckAndUncheckCheckboxes();
    }
}