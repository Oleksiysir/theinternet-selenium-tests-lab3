using TheInternetSelenium.Tests.Base;
using TheInternetSelenium.Tests.Pages;

namespace TheInternetSelenium.Tests.Tests;

public class MultipleWindowsTests : BaseTest
{
    private const int InitialWindowCount = 1;
    private const int ExpectedWindowCountAfterOpening = 2;

    private const string ExpectedNewWindowHeading = "New Window";
    private const string ExpectedNewWindowUrl = "/windows/new";

    private const string ExpectedMainWindowHeading = "Opening a new window";

    [Fact]
    public void MultipleWindows_ShouldOpenSwitchAndCloseNewWindow()
    {
        var page = new MultipleWindowsPage(webDriver);
        page.Open();

        int actualWindowCount = page.GetWindowCount();
        Assert.Equal(InitialWindowCount, actualWindowCount);

        string originalWindowHandle = page.GetCurrentWindowHandle();

        page.OpenNewWindow();
        page.SwitchToNewWindow(originalWindowHandle);

        actualWindowCount = page.GetWindowCount();
        Assert.Equal(ExpectedWindowCountAfterOpening, actualWindowCount);

        string actualHeading = page.GetPageHeading();
        Assert.Equal(ExpectedNewWindowHeading, actualHeading);

        string actualUrl = page.GetCurrentUrl();
        Assert.EndsWith(ExpectedNewWindowUrl, actualUrl);

        page.CloseCurrentWindow();

        page.SwitchToWindow(originalWindowHandle);
        page.WaitForWindowCount(InitialWindowCount);

        actualWindowCount = page.GetWindowCount();

        Assert.Equal(InitialWindowCount, actualWindowCount);

        string actualWindowHandle = page.GetCurrentWindowHandle();
        Assert.Equal(originalWindowHandle, actualWindowHandle);

        actualHeading = page.GetPageHeading();
        Assert.Equal(ExpectedMainWindowHeading, actualHeading);
    }
}