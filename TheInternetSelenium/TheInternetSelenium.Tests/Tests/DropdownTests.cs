using TheInternetSelenium.Tests.Base;
using TheInternetSelenium.Tests.Pages;

namespace TheInternetSelenium.Tests.Tests;

public class DropdownTests : BaseTest
{
    [Fact]
    public void Dropdown_ShouldSelectOptionsCorrectly()
    {
        var page = new DropdownPage(webDriver);

        page.Open();
        bool isDisplayed = page.IsDropdownDisplayed();

        Assert.True(isDisplayed);

        var actualOptions = page.GetOptions();

        string[] options =
        {
            "Please select an option",
            "Option 1",
            "Option 2",
        };

        Assert.Equal(options, actualOptions);

        string actualSelectedOption = page.GetSelectedOptions();

        Assert.Equal(options[0], actualSelectedOption);

        page.SelectOptionByText(options[1]);

        actualSelectedOption = page.GetSelectedOptions();

        Assert.Equal(options[1], actualSelectedOption);

        page.SelectOptionByText(options[2]);

        actualSelectedOption = page.GetSelectedOptions();

        Assert.Equal(options[2], actualSelectedOption);
    }
}