using Gauge.CSharp.Lib.Attribute;
using PlaywrightGaugeFramework.Pages;
using PlaywrightGaugeFramework.Utilities;
using PlaywrightGaugeFramework.Drivers;

namespace PlaywrightGaugeFramework.StepImplementation;

public class AlertsStepsTheInternet
{
    private readonly AlertsPage alertsPage = new();

    
    [Step("When the user clicks on the Alerts link")]
    public async Task ClickAlertsLink()
    {
        await alertsPage.ClickAlertsLink();
    }
    [Step("When the user clicks on the Click for JS Alert button")]
    public async Task ClickForJSAlert()
    {
        await alertsPage.ClickForJSAlert();
    }
    [Step("When the user clicks on the Click for JS Confirm button")]
    public async Task ClickForJSConfirm()
    {
        await alertsPage.ClickForJSConfirm();
    }
    [Step("When the user clicks on the Click for JS Prompt button")]
    public async Task ClickForJSPrompt()
    {
        await alertsPage.ClickForJSPrompt();
    }


}