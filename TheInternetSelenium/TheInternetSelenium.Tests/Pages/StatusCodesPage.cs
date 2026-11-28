using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace TheInternetSelenium.Tests.Pages;

public class StatusCodesPage
{
    private readonly IWebDriver driver;
    private readonly WebDriverWait wait;

    private const string url = "https://the-internet.herokuapp.com/status_codes";
    private readonly By statusCodeLinks = By.CssSelector("a[href*='status_codes/']");

    public StatusCodesPage(IWebDriver _driver)
    {
        driver = _driver;
        wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
    }

    public void Open()
    {
        driver.Navigate().GoToUrl(url);
    }

    public int GetStatusCodeLinksCount()
    {
        return driver.FindElements(statusCodeLinks).Count;
    }

    public List<string> GetAvailableStatusCodes()
    {
        return driver.FindElements(statusCodeLinks).Select(link => link.Text.Trim()).ToList();
    }

    public void ClickStatusCode(string statusCode)
    {
        driver.FindElement(By.LinkText(statusCode)).Click();

        string expectedMessage = $"This page returned a {statusCode} status code.";

        wait.Until(d => d.FindElement(By.TagName("body")).Text.Contains(expectedMessage));
    }

    public string GetPageText()
    {
        return driver.FindElement(By.TagName("body")).Text;
    }

    public int GetHttpStatusCode()
    {
        var responseStatus = ((IJavaScriptExecutor)driver).ExecuteScript("return performance.getEntriesByType('navigation')[0].responseStatus;");

        if (responseStatus == null)
        {
            throw new InvalidOperationException("HTTP response status could not be retrieved.");
        }

        return Convert.ToInt32(responseStatus);
    }
}