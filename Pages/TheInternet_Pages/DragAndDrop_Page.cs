using PlaywrightGaugeFramework.Utilities;
using System.Globalization;
using Microsoft.Playwright; 

namespace PlaywrightGaugeFramework.Pages;

public class DragAndDropPage : BasePage
{
    public async Task ClickDragAndDropLink ()
    {
        await Page.GetByRole(AriaRole.Link, new() { Name = "Drag and Drop" }).ClickAsync();
    }
    public async Task DragAndDropElements()
    {
        await Page.Locator("#column-a").DragToAsync(Page.Locator("#column-b"));
    }

    public async Task VerifyColumnsSwapped()
    {
        await Assertions.Expect(Page.Locator("#column-a header")).ToHaveTextAsync("B");   
    }

}