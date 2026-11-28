using TheInternetSelenium.Tests.Base;
using TheInternetSelenium.Tests.Pages;

namespace TheInternetSelenium.Tests.Tests;

public class FileUploadTests : BaseTest
{
    [Fact]
    public void FileUpload_UploadFileSuccessfully()
    {
        var page = new FileUploadPage(webDriver);

        page.Open();

        string filePath = Path.Combine(AppContext.BaseDirectory, "TestData", "test-upload.txt");

        page.SelectFile(filePath);
        page.UploadFile();

        string actualHeader = page.GetResultHeader();

        Assert.Equal("File Uploaded!", actualHeader);

        string actualFileName = page.GetUploadedFileName();
        Assert.Equal("test-upload.txt", actualFileName);
    }
}