using TheInternetSelenium.Tests.Base;
using TheInternetSelenium.Tests.Pages;

namespace TheInternetSelenium.Tests.Tests;

public class InputsTests : BaseTest
{
    [Fact]
    public void NumberInput_ShouldAcceptAndUpdateNumericValue()
    {
        var page = new InputsPage(webDriver);

        page.Open();

        bool isDisplayed = page.IsInputDisplayed();
        bool isEnabled = page.IsInputEnabled();

        Assert.True(isDisplayed);
        Assert.True(isEnabled);

        string actualValue = page.GetInputValue();
        Assert.Empty(actualValue);

        string firstInput = "12345";

        page.EnterNumber(firstInput);

        actualValue = page.GetInputValue();
        Assert.Equal(firstInput, actualValue);

        page.ClearInput();

        actualValue = page.GetInputValue();
        Assert.Empty(actualValue);

        string secondInput = "678";
        page.EnterNumber(secondInput);

        actualValue = page.GetInputValue();
        Assert.Equal(secondInput, actualValue);
    }
}