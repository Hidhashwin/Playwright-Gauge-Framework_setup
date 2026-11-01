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


}