using Gauge.CSharp.Lib.Attribute;
using PlaywrightGaugeFramework.Pages;
using PlaywrightGaugeFramework.Utilities;
using PlaywrightGaugeFramework.Drivers;

namespace PlaywrightGaugeFramework.StepImplementation;

public class EnterTextStepsTheInternet
{
    private readonly EnterTextPage _enterTextPage = new();

    [Step("When the user clicks on the Large Form link")]
    public async Task ClickLargeFormLink()
    {
        await _enterTextPage.ClickLargeFormLink();
    }
    [Step("When the user enters First Name as <firstName> and Last Name as <lastName>")]
    public async Task EnterFirstNameAndLastName(string firstName, string lastName)
    {
        await _enterTextPage.EnterFirstNameAndLastName(firstName, lastName);
    }
    [Step("When the user enters Email as <email> and Password as <password>")]
    public async Task EnterEmailAndPassword(string email, string password)
    {
        await _enterTextPage.EnterEmailAndPassword(email, password);
    }
    [Step("When the user clicks the Submit button")]
    public async Task ClickSubmitButton()
    {
        await _enterTextPage.ClickSubmitButton();
    }

}