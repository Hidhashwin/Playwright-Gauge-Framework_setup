using Gauge.CSharp.Lib.Attribute;
using PlaywrightGaugeFramework.Pages;
using PlaywrightGaugeFramework.Utilities;
using PlaywrightGaugeFramework.Drivers;

namespace PlaywrightGaugeFramework.StepImplementation;

public class FramesStepsTheInternet
{
    private readonly FramesPage _framesPage = new();

[Step("When the user clicks on the Frames link")]
    public async Task ClickFrameLink()
    {
        await _framesPage.ClickFrameLink();
    }

[Step("When the user clicks on the <iFrame> link")]
    public async Task ClickiFrameLink(string iFrame)
    {
        await _framesPage.ClickiFrameLink();
    }

[Step("When the user asserts the text is present in the iFrame")]
    public async Task AssertiFrameContent()
    {
        await _framesPage.AssertiFrameContent();
        Console.WriteLine("Asserted the text is present in the iFrame");
    }

}