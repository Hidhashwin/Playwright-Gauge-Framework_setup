using PlaywrightGaugeFramework.Utilities;
using System.Globalization;
using Microsoft.Playwright; 

namespace PlaywrightGaugeFramework.Pages;

public class EnterTextPage : BasePage
{
 public async Task ClickLargeFormLink()
    {
        await Page.GetByRole(AriaRole.Link, new() { Name = "Large Form" }).ClickAsync();
    }
 public async Task EnterFirstNameAndLastName(string firstName, string lastName)
    { 
        await Page.GetByLabel("First name").IsVisibleAsync();
        await Page.GetByLabel("First name").FillAsync(firstName);
        await Page.GetByLabel("Last name").IsVisibleAsync();
        await Page.GetByLabel("Last name").FillAsync(lastName);
    }
 public async Task EnterEmailAndPassword(string email, string password)
    {  
        await Page.Locator("input[name='email']").IsVisibleAsync();
        await Page.Locator("input[name='email']").FillAsync(email);
        await Page.Locator("input[name='password']").IsVisibleAsync();
        await Page.Locator("input[name='password']").FillAsync(password);
    }
 public async Task ClickSubmitButton()
    {
        await Page.GetByRole(AriaRole.Button, new() { Name = "Submit" }).ClickAsync();
    }

}