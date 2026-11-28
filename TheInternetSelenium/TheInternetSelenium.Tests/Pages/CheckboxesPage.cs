using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace TheInternetSelenium.Tests.Pages;

public class CheckboxesPage
{
    private readonly IWebDriver driver;
    private readonly WebDriverWait wait;

    private const string  url = "https://the-internet.herokuapp.com/checkboxes";

    private readonly By checkboxes = By.CssSelector("input[type='checkbox']");

    public CheckboxesPage(IWebDriver _driver)
    {
        driver = _driver;
        wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
    }

    public void Open()
    {
        driver.Navigate().GoToUrl(url);
    }

    public bool IsCheckboxesDisplayed()
    {
        return driver.FindElement(checkboxes).Displayed;
    }

    public int GetCheckboxesCount()
    {
        return driver.FindElements(checkboxes).Count;
    }

    public bool IsCheckboxesSelected(int checkboxNumber)
    {
        return GetCheckbox(checkboxNumber).Selected;
    }

    public void ClickCheckbox(int checkboxNumber)
    {
        GetCheckbox(checkboxNumber).Click();
    }

    private IWebElement GetCheckbox(int checkboxNumber)
    {
        var foundCheckboxes = driver.FindElements(checkboxes);

        if (checkboxNumber < 1 || checkboxNumber > foundCheckboxes.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(checkboxNumber));
        }

        return foundCheckboxes[checkboxNumber - 1];
    }
}