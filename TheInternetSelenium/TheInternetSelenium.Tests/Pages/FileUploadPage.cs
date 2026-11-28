using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace TheInternetSelenium.Tests.Pages;

public class FileUploadPage
{
    private readonly IWebDriver driver;
    private readonly WebDriverWait wait;

    private const string url = "https://the-internet.herokuapp.com/upload";

    private readonly By fileInput = By.Id("file-upload");

    private readonly By uploadButton = By.Id("file-submit");

    private readonly By uploadedFileName = By.Id("uploaded-files");

    private readonly By resultHeader = By.TagName("h3");

    public FileUploadPage(IWebDriver _driver)
    {
        driver = _driver;
        wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
    }

    public void Open()
    {
        driver.Navigate().GoToUrl(url);
    }

    public void SelectFile(string filePath)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException("Test file was not found.", filePath);
        }
        driver.FindElement(fileInput).SendKeys(Path.GetFullPath(filePath));
    }

    public void UploadFile()
    {
        driver.FindElement(uploadButton).Click();

        wait.Until(d =>
        {
            var headers = d.FindElements(resultHeader);
            var files = d.FindElements(uploadedFileName);

            return headers.Count > 0
                && headers[0].Text.Trim() == "File Uploaded!"
                && files.Count > 0
                && !string.IsNullOrWhiteSpace(files[0].Text);
        });
    }

    public string GetResultHeader()
    {
        return driver.FindElement(resultHeader).Text;
    }

    public string GetUploadedFileName()
    {
        return driver.FindElement(uploadedFileName).Text;
    }
}