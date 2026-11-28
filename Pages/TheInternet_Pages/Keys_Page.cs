using PlaywrightGaugeFramework.Utilities;
using System.Globalization;
using Microsoft.Playwright; 

namespace PlaywrightGaugeFramework.Pages;

public class KeysPage : BasePage
{
 public async Task ClickKeysLink()
    {
        await Page.GetByRole(AriaRole.Link, new() { Name = "Key Presses" }).ClickAsync();
    }

    public async Task EnterHelloWorld(string text)
    {
        var textbox = Page.GetByRole(AriaRole.Textbox);
        await textbox.FillAsync(text);
        await textbox.ClearAsync();
    }
     public async Task keyboardoperations()
    {
        var textbox = Page.GetByRole(AriaRole.Textbox);
        await textbox.ClickAsync();
        await Page.Keyboard.PressAsync("Tab");
        Console.WriteLine("Tab key pressed");
        await Task.Delay(1000); 
        await Page.Keyboard.PressAsync("Alt");
        Console.WriteLine("Alt key pressed");
        await Task.Delay(1000); 
        await textbox.ClickAsync();
        await Page.Keyboard.PressAsync("Control+A");
        Console.WriteLine("Control+A key pressed");
        await Task.Delay(1000); 
        await Page.Keyboard.PressAsync("Enter");
        Console.WriteLine("Enter key pressed");
        await Task.Delay(1000); 
        await Page.Keyboard.PressAsync("Shift");
        Console.WriteLine("Shift key pressed");
        await Task.Delay(1000); 
        
    }
}