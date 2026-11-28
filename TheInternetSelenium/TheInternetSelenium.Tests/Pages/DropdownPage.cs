using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace TheInternetSelenium.Tests.Pages;

public class DropdownPage
{
    private readonly IWebDriver driver;
    private readonly WebDriverWait wait;

    private const string  url = "https://the-internet.herokuapp.com/dropdown";

    private readonly By dropdown = By.Id("dropdown");

    public DropdownPage(IWebDriver _driver)
    {
        driver = _driver;

        wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
    }

    public void Open()
    {
        driver.Navigate().GoToUrl(url);
    }

    public bool IsDropdownDisplayed()
    {
        return driver.FindElement(dropdown).Displayed;
    }

    public List<string> GetOptions()
    {
        var select = new SelectElement(driver.FindElement(dropdown));

        return select.Options.Select(option => option.Text.Trim()).ToList();
    }

    public string GetSelectedOptions()
    {
        var select = new SelectElement(driver.FindElement(dropdown));

        return select.SelectedOption.Text.Trim();
    }

    public void SelectOptionByText(string optionText)
    {
        var select = new SelectElement(driver.FindElement(dropdown));

        select.SelectByText(optionText);
    }
}