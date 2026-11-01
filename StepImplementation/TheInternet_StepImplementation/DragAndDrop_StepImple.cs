using Gauge.CSharp.Lib.Attribute;
using PlaywrightGaugeFramework.Pages;
using PlaywrightGaugeFramework.Utilities;
using PlaywrightGaugeFramework.Drivers;

namespace PlaywrightGaugeFramework.StepImplementation;

public class DragAndDropStepsTheInternet
{
  private readonly DragAndDropPage dragAndDropPage = new();
    [Step("When the user clicks on the Drag and Drop link")]
    public async Task ClickDragAndDropLink()
    {
        await dragAndDropPage.ClickDragAndDropLink();
    }
    [Step("Then the user drags the first element to the second element")]
    public async Task DragElements()
    {
        await dragAndDropPage.DragAndDropElements();
    }
    [Step("Then the user verifies the columns were swapped")]
    public async Task VerifyColumnsSwapped()
    {
        await dragAndDropPage.VerifyColumnsSwapped();
        Console.WriteLine("Columns were swapped successfully");
    }

}