using TheInternetSelenium.Tests.Base;
using TheInternetSelenium.Tests.Pages;

namespace TheInternetSelenium.Tests.Tests;

public class DynamicControlsTests : BaseTest
{
    [Fact]
    public void DynamicControls_ShouldAddRemoveAndEnableDisableElements()
    {
        var page = new DynamicControlsPage(webDriver);

        page.Open();

        int actualCheckboxCount = page.GetCheckboxCount();
        Assert.Equal(1, actualCheckboxCount);

        bool actualCheckboxState = page.IsCheckboxSelected();
        Assert.False(actualCheckboxState);

        page.RemoveCheckbox();

        actualCheckboxCount = page.GetCheckboxCount();
        Assert.Equal(0, actualCheckboxCount);

        string actualButtonText = page.GetCheckboxButtonText();
        Assert.Equal("Add", actualButtonText);

        string actualMessage = page.GetCheckboxMessage();
        Assert.Equal("It's gone!", actualMessage);

        page.AddCheckbox();

        actualCheckboxCount = page.GetCheckboxCount();
        Assert.Equal(1, actualCheckboxCount);

        actualCheckboxState = page.IsCheckboxSelected();
        Assert.False(actualCheckboxState);

        actualButtonText = page.GetCheckboxButtonText();
        Assert.Equal("Remove", actualButtonText);

        actualMessage = page.GetCheckboxMessage();
        Assert.Equal("It's back!", actualMessage);

        bool actualInputEnabled = page.IsInputEnabled();
        Assert.False(actualInputEnabled);

        string actualInputButtonText = page.GetInputButtonText();
        Assert.Equal("Enable", actualInputButtonText);

        page.EnableInput();

        actualInputEnabled = page.IsInputEnabled();
        Assert.True(actualInputEnabled);

        actualInputButtonText = page.GetInputButtonText();
        Assert.Equal("Disable", actualInputButtonText);

        actualMessage = page.GetInputMessage();
        Assert.Equal("It's enabled!", actualMessage);

        string expectedInput = "Selenium";

        page.EnterText(expectedInput);

        string actualInputValue = page.GetInputValue();
        Assert.Equal(expectedInput, actualInputValue);

        page.DisableInput();

        actualInputEnabled = page.IsInputEnabled();
        Assert.False(actualInputEnabled);

        actualInputButtonText = page.GetInputButtonText();
        Assert.Equal("Enable", actualInputButtonText);

        actualMessage = page.GetInputMessage();
        Assert.Equal("It's disabled!", actualMessage);
    }
}