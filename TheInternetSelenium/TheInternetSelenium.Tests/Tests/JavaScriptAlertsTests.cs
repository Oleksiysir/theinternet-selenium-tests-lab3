using TheInternetSelenium.Tests.Base;
using TheInternetSelenium.Tests.Pages;

namespace TheInternetSelenium.Tests.Tests;

public class JavaScriptAlertsTests : BaseTest
{
    private const int expectedButtonsCount = 3;

    private const string expectedAlertMessage = "I am a JS Alert";
    private const string expectedAlertResult = "You successfully clicked an alert";

    private const string expectedConfirmMessage = "I am a JS Confirm";
    private const string expectedConfirmOkResult = "You clicked: Ok";
    private const string expectedConfirmCancelResult = "You clicked: Cancel";

    private const string expectedPromptMessage = "I am a JS prompt";
    private const string expectedPromptResultPrefix = "You entered: ";
    private const string expectedPromptCancelResult = "You entered: null";

    private const string promptInput = "Selenium with xUnit";

    [Fact]
    public void JavaScriptAlerts_ShouldHandleAllAlertTypes()
    {
        var page = new JavaScriptAlertsPage(webDriver);

        page.Open();

        int actualButtonsCount = page.GetButtonsCount();
        Assert.Equal(expectedButtonsCount, actualButtonsCount);

        page.ClickJsAlert();

        string actualAlertText = page.GetAlertText();
        Assert.Equal(expectedAlertMessage, actualAlertText);

        page.AcceptAlert();

        string actualResult = page.GetResultText();
        Assert.Equal(expectedAlertResult, actualResult);


        page.ClickJsConfirm();

        actualAlertText = page.GetAlertText();
        Assert.Equal(expectedConfirmMessage, actualAlertText);

        page.AcceptAlert();

        actualResult = page.GetResultText();
        Assert.Equal(expectedConfirmOkResult, actualResult);


        page.ClickJsConfirm();

        actualAlertText = page.GetAlertText();
        Assert.Equal(expectedConfirmMessage, actualAlertText);

        page.DismissAlert();

        actualResult = page.GetResultText();
        Assert.Equal(expectedConfirmCancelResult, actualResult);

        page.ClickJsPrompt();

        actualAlertText = page.GetAlertText();
        Assert.Equal(expectedPromptMessage, actualAlertText);

        page.EnterTextInAlert(promptInput);
        page.AcceptAlert();

        actualResult = page.GetResultText();

        string expectedPromptResult = expectedPromptResultPrefix + promptInput;
        Assert.Equal(expectedPromptResult, actualResult);

        page.ClickJsPrompt();

        actualAlertText = page.GetAlertText();
        Assert.Equal(expectedPromptMessage, actualAlertText);

        page.DismissAlert();

        actualResult = page.GetResultText();
        Assert.Equal(expectedPromptCancelResult, actualResult);
    }
}