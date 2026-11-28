using TheInternetSelenium.Tests.Base;
using TheInternetSelenium.Tests.Pages;

namespace TheInternetSelenium.Tests.Tests;

public class CheckboxesTests : BaseTest
{
    [Fact]
    public void Checkboxes_ShouldChangeTheirStateWhenClicked()
    {
        var page = new CheckboxesPage(webDriver);

        page.Open();
        bool isDisplayed = page.IsCheckboxesDisplayed();

        Assert.True(isDisplayed);

        int actualResult = page.GetCheckboxesCount();
        Assert.Equal(2, actualResult);

        bool actualFirstCheckboxState = page.IsCheckboxesSelected(1);
        bool actualSecondCheckboxState = page.IsCheckboxesSelected(2);

        Assert.False(actualFirstCheckboxState);
        Assert.True(actualSecondCheckboxState);

        page.ClickCheckbox(1);

        actualFirstCheckboxState = page.IsCheckboxesSelected(1);
        Assert.True(actualFirstCheckboxState);

        page.ClickCheckbox(2);

        actualSecondCheckboxState = page.IsCheckboxesSelected(2);
        Assert.False(actualSecondCheckboxState);
    }
}