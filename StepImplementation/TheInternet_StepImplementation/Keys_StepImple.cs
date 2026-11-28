using Gauge.CSharp.Lib.Attribute;
using PlaywrightGaugeFramework.Pages;
using PlaywrightGaugeFramework.Utilities;
using PlaywrightGaugeFramework.Drivers;

namespace PlaywrightGaugeFramework.StepImplementation;

public class KeysStepsTheInternet
{
    private readonly KeysPage _keysPage = new();

    [Step("When the user clicks on the Key Presses link")]
    public async Task ClickKeysLink()
    {
        await _keysPage.ClickKeysLink();
    }
    [Step("When the user clicks on the text box and enters the text <text>")]
    public async Task EnterHelloWorld(string text)
    {
        await _keysPage.EnterHelloWorld(text);
    }
     [Step("When the user checks the key pressed is displayed correctly")]
    public async Task CheckKeyPressed()
    {
        await _keysPage.keyboardoperations();
    }
}