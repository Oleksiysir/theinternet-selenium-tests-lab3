using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace TheInternetSelenium.Tests.Pages;

public class DynamicControlsPage
{
    private readonly IWebDriver driver;
    private readonly WebDriverWait wait;

    private const string url =
        "https://the-internet.herokuapp.com/dynamic_controls";

    private readonly By checkbox = By.CssSelector("#checkbox-example input[type='checkbox']");

    private readonly By checkboxButton = By.CssSelector("#checkbox-example button");

    private readonly By input = By.CssSelector("#input-example input[type='text']");

    private readonly By inputButton = By.CssSelector("#input-example button");

    private readonly By checkboxMessage = By.CssSelector("#checkbox-example #message");

    private readonly By inputMessage = By.CssSelector("#input-example #message");

    public DynamicControlsPage(IWebDriver _driver)
    {
        driver = _driver;
        wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
    }

    public void Open()
    {
        driver.Navigate().GoToUrl(url);
    }

    public int GetCheckboxCount()
    {
        return driver.FindElements(checkbox).Count;
    }

    public bool IsCheckboxSelected()
    {
        return driver.FindElement(checkbox).Selected;
    }

    public string GetCheckboxButtonText()
    {
        return driver.FindElement(checkboxButton).Text;
    }

    public string GetCheckboxMessage()
    {
        return driver.FindElement(checkboxMessage).Text;
    }

    public void RemoveCheckbox()
    {
        driver.FindElement(checkboxButton).Click();

        wait.Until(d => d.FindElements(checkbox).Count == 0 && d.FindElement(checkboxButton).Text == "Add");
    }

    public void AddCheckbox()
    {
        driver.FindElement(checkboxButton).Click();

        wait.Until(d => d.FindElements(checkbox).Count == 1 && d.FindElement(checkboxButton).Text == "Remove");
    }

    public bool IsInputEnabled()
    {
        return driver.FindElement(input).Enabled;
    }

    public string GetInputValue()
    {
        return driver.FindElement(input).GetDomProperty("value") ?? string.Empty;
    }

    public string GetInputButtonText()
    {
        return driver.FindElement(inputButton).Text;
    }

    public string GetInputMessage()
    {
        return driver.FindElement(inputMessage).Text;
    }

    public void EnableInput()
    {
        driver.FindElement(inputButton).Click();

        wait.Until(d => d.FindElement(input).Enabled && d.FindElement(inputButton).Text == "Disable");
    }

    public void EnterText(string text)
    {
        driver.FindElement(input).SendKeys(text);
    }

    public void DisableInput()
    {
        driver.FindElement(inputButton).Click();

        wait.Until(d => !d.FindElement(input).Enabled && d.FindElement(inputButton).Text == "Enable");
    }
}