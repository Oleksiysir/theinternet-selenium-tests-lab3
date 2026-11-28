using TheInternetSelenium.Tests.Base;
using TheInternetSelenium.Tests.Pages;

namespace TheInternetSelenium.Tests.Tests;

public class NotificationMessagesTests : BaseTest
{
    private const string SuccessfulMessage = "Action successful";

    private const string UnsuccessfulMessage = "Action unsuccesful, please try again";

    private static readonly string[] ExpectedMessages =
    {
        SuccessfulMessage,
        UnsuccessfulMessage
    };

    [Fact]
    public void NotificationMessages_ShouldDisplayValidMessages()
    {
        var page = new NotificationMessagesPage(webDriver);

        page.Open();

        bool actualNotificationDisplayed = page.IsNotificationDisplayed();

        Assert.True(actualNotificationDisplayed);

        string actualMessage = page.GetNotificationMessage();
        Assert.Contains(actualMessage, ExpectedMessages);

        bool actualReloadLinkDisplayed = page.IsReloadLinkDisplayed();
        Assert.True(actualReloadLinkDisplayed);

        page.LoadNewNotification();

        actualNotificationDisplayed = page.IsNotificationDisplayed();
        Assert.True(actualNotificationDisplayed);

        actualMessage = page.GetNotificationMessage();
        Assert.Contains(actualMessage, ExpectedMessages);
    }
}