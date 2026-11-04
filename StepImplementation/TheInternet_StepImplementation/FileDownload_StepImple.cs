using Gauge.CSharp.Lib.Attribute;
using PlaywrightGaugeFramework.Pages;
using PlaywrightGaugeFramework.Utilities;
using PlaywrightGaugeFramework.Drivers;

namespace PlaywrightGaugeFramework.StepImplementation;

public class FileDownloadStepsTheInternet
{
  private readonly FileDownloadPage _fileDownloadPage = new();
  [Step("When the user clicks on the File Download link")]
    public async Task ClickFileDownloadLink()
    {
        await _fileDownloadPage.ClickFileDownloadLink();
    }

    [Step("When the user Clicks on the file link to download the file")]
    public async Task ClickFileDownloadFile()
    {
        await _fileDownloadPage.ClickFileDownloadFile();
    }

}