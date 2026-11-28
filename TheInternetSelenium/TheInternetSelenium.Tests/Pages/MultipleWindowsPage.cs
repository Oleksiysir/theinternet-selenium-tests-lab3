using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace TheInternetSelenium.Tests.Pages;

public class MultipleWindowsPage
{
    private readonly IWebDriver driver;
    private readonly WebDriverWait wait;

    private const string url = "https://the-internet.herokuapp.com/windows";

    private const string newWindowLinkText = "Click Here";

    private readonly By newWindowLink = By.LinkText(newWindowLinkText);

    private readonly By pageHeading = By.TagName("h3");

    public MultipleWindowsPage(IWebDriver _driver)
    {
        driver = _driver;
        wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
    }

    public void Open()
    {
        driver.Navigate().GoToUrl(url);

        wait.Until(d => d.FindElement(newWindowLink).Displayed);
    }

    public int GetWindowCount()
    {
        return driver.WindowHandles.Count;
    }

    public string GetCurrentWindowHandle()
    {
        return driver.CurrentWindowHandle;
    }

    public void OpenNewWindow()
    {
        driver.FindElement(newWindowLink).Click();
    }

    public void SwitchToNewWindow(string originalWindowHandle)
    {
        wait.Until(d => d.WindowHandles.Any(handle => handle != originalWindowHandle));

        string newWindowHandle = driver.WindowHandles.First(handle => handle != originalWindowHandle);

        driver.SwitchTo().Window(newWindowHandle);

        wait.Until(d => d.FindElement(pageHeading).Displayed);
    }

    public string GetPageHeading()
    {
        return driver.FindElement(pageHeading).Text;
    }

    public string GetCurrentUrl()
    {
        return driver.Url;
    }

    public void CloseCurrentWindow()
    {
        driver.Close();
    }

    public void SwitchToWindow(string windowHandle)
    {
        driver.SwitchTo().Window(windowHandle);
    }

    public void WaitForWindowCount(int expectedCount)
    {
        wait.Until(d => d.WindowHandles.Count == expectedCount);
    }
}