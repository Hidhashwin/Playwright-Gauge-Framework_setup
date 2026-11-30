using Microsoft.Playwright;
using PlaywrightGaugeFramework.Utilities;

namespace PlaywrightGaugeFramework.Pages;

public class FileDownloadPage : BasePage
{
    public async Task ClickFileDownloadLink()
    {
        await Page.GetByRole(AriaRole.Link,new(){Name = "File Download",Exact = true}).ClickAsync();
    }

    public async Task<bool> ClickFileDownloadFile()
{
    string downloadFolder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
        "Downloads");

    Directory.CreateDirectory(downloadFolder);

    var download = await Page.RunAndWaitForDownloadAsync(async () =>
    {
        await Page.GetByText("1Mb.dat").ClickAsync();
    });

    string filePath = Path.Combine(
        downloadFolder,
        download.SuggestedFilename);

    await download.SaveAsAsync(filePath);

    Console.WriteLine($"Downloaded File: {filePath}");

    return File.Exists(filePath)
           && new FileInfo(filePath).Length > 0;
}
}