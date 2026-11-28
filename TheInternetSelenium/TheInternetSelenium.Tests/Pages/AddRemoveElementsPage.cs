using OpenQA.Selenium;
using OpenQA.Selenium.Support.Events;
using OpenQA.Selenium.Support.UI;

namespace TheInternetSelenium.Tests.Pages;

public class AddRemoveElementsPage
{
    private readonly IWebDriver driver;
    private readonly WebDriverWait wait;

    private const string  url = "https://the-internet.herokuapp.com/add_remove_elements/";

    private readonly By addElementButton = By.XPath("//button[text()='Add Element']");
    private readonly By deleteButtons = By.CssSelector("button.added-manually");

    public AddRemoveElementsPage(IWebDriver _driver)
    {
        driver = _driver;
        wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
    }

    public void Open()
    {
        driver.Navigate().GoToUrl(url);
    }

    public bool IsAddElementButtonDisplayed()
    {
        return driver.FindElement(addElementButton).Displayed;
    }

    public int GetDeleteButtonsCount()
    {
        return driver.FindElements(deleteButtons).Count;
    }

    public void AddElement()
    {
        int expectedCount = GetDeleteButtonsCount() + 1;

        driver.FindElement(addElementButton).Click();
        wait.Until(driver => driver.FindElements(deleteButtons).Count() == expectedCount);
    }

    public void RemoveFirstElement()
    {
        int expectedCount = GetDeleteButtonsCount() - 1;

        driver.FindElement(deleteButtons).Click();
        wait.Until(driver => driver.FindElements(deleteButtons).Count() == expectedCount);
    }
}