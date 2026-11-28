using TheInternetSelenium.Tests.Base;
using TheInternetSelenium.Tests.Pages;

namespace TheInternetSelenium.Tests.Tests;

public class AddRemoveElementsTests : BaseTest
{
    [Fact]
    public void AddAndRemoveElements_ShouldUpdateElementCount()
    {
        var page = new AddRemoveElementsPage(webDriver);

        page.Open();
        bool isDisplayed = page.IsAddElementButtonDisplayed();

        Assert.True(isDisplayed);

        int actualResult = page.GetDeleteButtonsCount();
        Assert.Equal(0, actualResult);

        page.AddElement();
        page.AddElement();
        actualResult = page.GetDeleteButtonsCount();

        Assert.Equal(2, actualResult);

        page.RemoveFirstElement();
        actualResult = page.GetDeleteButtonsCount();

        Assert.Equal(1, actualResult);

        page.RemoveFirstElement();
        actualResult = page.GetDeleteButtonsCount();

        Assert.Equal(0, actualResult);
    }
}