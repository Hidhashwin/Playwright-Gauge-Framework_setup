using Gauge.CSharp.Lib.Attribute;
using PlaywrightGaugeFramework.Pages;
using PlaywrightGaugeFramework.Utilities;
using PlaywrightGaugeFramework.Drivers;

namespace PlaywrightGaugeFramework.StepImplementation;

public class DropdownStepsTheInternet
{
private readonly DropdownPage _dropdownPage = new();

    [Step("When the user clicks on the Dropdown link")]
    public async Task ClickDropdownLink()
    {
        await _dropdownPage.ClickDropdownLink();
    }
    [Step("Then the user selects the option <option> from the dropdown")]
    public async Task SelectDropdownOption(string option)
    {
        await _dropdownPage.SelectDropdownOption(option);
        //await DriverFactory.Page.Keyboard.PressAsync("Tab");
    }

}