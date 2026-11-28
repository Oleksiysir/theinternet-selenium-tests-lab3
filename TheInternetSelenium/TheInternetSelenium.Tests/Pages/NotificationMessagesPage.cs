using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace TheInternetSelenium.Tests.Pages;

public class NotificationMessagesPage
{
    private readonly IWebDriver driver;
    private readonly WebDriverWait wait;

    private const string url = "https://the-internet.herokuapp.com/notification_message";

    private const string closeIcon = "×";

    private readonly By notification = By.Id("flash");

    private readonly By reloadMessageLink = By.CssSelector("a[href='/notification_message']");

    public NotificationMessagesPage(IWebDriver _driver)
    {
        driver = _driver;
        wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
    }

    public void Open()
    {
        driver.Navigate().GoToUrl(url);

        WaitForNotification();
    }

    public bool IsNotificationDisplayed()
    {
        var notifications = driver.FindElements(notification);

        return notifications.Count == 1 && notifications[0].Displayed;
    }

    public string GetNotificationMessage()
    {
        return driver.FindElement(notification).Text.Replace(closeIcon, string.Empty).Trim();
    }

    public bool IsReloadLinkDisplayed()
    {
        return driver.FindElement(reloadMessageLink).Displayed;
    }

    public void LoadNewNotification()
    {
        var previousNotification = driver.FindElement(notification);

        driver.FindElement(reloadMessageLink).Click();

        wait.Until(d =>
        {
            try
            {
                return !previousNotification.Displayed;
            }
            catch (StaleElementReferenceException)
            {
                return true;
            }
        });

        WaitForNotification();
    }

    private void WaitForNotification()
    {
        wait.Until(d => d.FindElement(notification).Displayed);
    }
}