using TheInternetSelenium.Tests.Base;
using TheInternetSelenium.Tests.Pages;

namespace TheInternetSelenium.Tests.Tests;

public class StatusCodesTests : BaseTest
{
    [Fact]
    public void StatusCodes_ShouldReturnCorrectStatusCodes()
    {
        var page = new StatusCodesPage(webDriver);

        string[] statusCodes =
        {
            "200",
            "301",
            "404",
            "500"
        };

        page.Open();

        int actualLinksCount = page.GetStatusCodeLinksCount();

        Assert.Equal(4, actualLinksCount);

        var actualStatusCodes = page.GetAvailableStatusCodes();

        Assert.Equal(statusCodes, actualStatusCodes);

        
        page.Open();
        page.ClickStatusCode(statusCodes[0]);

        string actualPageText = page.GetPageText();
        Assert.Contains("This page returned a 200 status code.", actualPageText);

        int actualHttpStatus = page.GetHttpStatusCode();
        Assert.Equal(200, actualHttpStatus);


        page.Open();
        page.ClickStatusCode(statusCodes[1]);

        actualPageText = page.GetPageText();
        Assert.Contains("This page returned a 301 status code.", actualPageText);

        actualHttpStatus = page.GetHttpStatusCode();
        Assert.Equal(301, actualHttpStatus);


        page.Open();
        page.ClickStatusCode(statusCodes[2]);

        actualPageText = page.GetPageText();
        Assert.Contains("This page returned a 404 status code.", actualPageText);

        actualHttpStatus = page.GetHttpStatusCode();
        Assert.Equal(404, actualHttpStatus);


        page.Open();
        page.ClickStatusCode(statusCodes[3]);

        actualPageText = page.GetPageText();
        Assert.Contains("This page returned a 500 status code.", actualPageText);

        actualHttpStatus = page.GetHttpStatusCode();
        Assert.Equal(500, actualHttpStatus);
    }
}