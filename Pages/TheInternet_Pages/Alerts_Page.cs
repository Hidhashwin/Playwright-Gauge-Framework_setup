using PlaywrightGaugeFramework.Utilities;
using System.Globalization;
using Microsoft.Playwright; 

namespace PlaywrightGaugeFramework.Pages;

public class AlertsPage : BasePage
{
 public async Task ClickAlertsLink()
    {
        await Page.GetByRole(AriaRole.Link, new() { Name = "Digest Authentication" }).ClickAsync();
    }
    public async Task EnterCredentials(string username, string password)
    {
        
    }


}   