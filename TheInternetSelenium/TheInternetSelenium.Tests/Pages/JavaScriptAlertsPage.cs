using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace TheInternetSelenium.Tests.Pages;

public class JavaScriptAlertsPage
{
    private readonly IWebDriver driver;
    private readonly WebDriverWait wait;

    private const string url = "https://the-internet.herokuapp.com/javascript_alerts";

    private readonly By jsAlertButton = By.XPath("//button[text()='Click for JS Alert']");

    private readonly By jsConfirmButton = By.XPath("//button[text()='Click for JS Confirm']");

    private readonly By jsPromptButton = By.XPath("//button[text()='Click for JS Prompt']");

    private readonly By result = By.Id("result");

    public JavaScriptAlertsPage(IWebDriver _driver)
    {
        driver = _driver;
        wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
    }

    public void Open()
    {
        driver.Navigate().GoToUrl(url);
    }

    public int GetButtonsCount()
    {
        return driver.FindElements(By.TagName("button")).Count;
    }

    public void ClickJsAlert()
    {
        driver.FindElement(jsAlertButton).Click();
    }

    public void ClickJsConfirm()
    {
        driver.FindElement(jsConfirmButton).Click();
    }

    public void ClickJsPrompt()
    {
        driver.FindElement(jsPromptButton).Click();
    }

    public string GetAlertText()
    {
        return WaitForAlert().Text;
    }

    public void AcceptAlert()
    {
        WaitForAlert().Accept();
    }

    public void DismissAlert()
    {
        WaitForAlert().Dismiss();
    }

    public void EnterTextInAlert(string text)
    {
        WaitForAlert().SendKeys(text);
    }

    public string GetResultText()
    {
        return driver.FindElement(result).Text;
    }

    private IAlert WaitForAlert()
    {
        wait.Until(d =>
        {
            try
            {
                d.SwitchTo().Alert();
                return true;
            }
            catch (NoAlertPresentException)
            {
                return false;
            }
        });

        return driver.SwitchTo().Alert();
    }
}