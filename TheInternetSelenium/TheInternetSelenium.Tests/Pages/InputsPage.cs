using System.Globalization;
using System.Security.Cryptography.X509Certificates;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace TheInternetSelenium.Tests.Pages;

public class InputsPage
{
    private readonly IWebDriver driver;
    private readonly WebDriverWait wait;

    private const string url = "https://the-internet.herokuapp.com/inputs";

    private By numberInput = By.CssSelector("input[type='number']");

    public InputsPage(IWebDriver _driver)
    {
        driver = _driver;
        wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
    }

    public void Open()
    {
        driver.Navigate().GoToUrl(url);
    }

    public bool IsInputDisplayed()
    {
        return driver.FindElement(numberInput).Displayed;
    }

    public bool IsInputEnabled()
    {
        return driver.FindElement(numberInput).Enabled;
    }

    public string GetInputValue()
    {
        return driver.FindElement(numberInput).GetDomProperty("value") ?? string.Empty;
    }

    public void EnterNumber(string number)
    {
        driver.FindElement(numberInput).SendKeys(number);
    }

    public void ClearInput()
    {
        driver.FindElement(numberInput).Clear();
    }
}