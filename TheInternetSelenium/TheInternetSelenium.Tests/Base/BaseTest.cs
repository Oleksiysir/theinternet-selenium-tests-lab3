using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace TheInternetSelenium.Tests.Base;

public abstract class BaseTest : IDisposable
{
    protected IWebDriver webDriver { get; }

    protected BaseTest()
    {
        var options = new ChromeOptions();
        options.AddArgument("--start-maximized");

        webDriver = new ChromeDriver(options);

        
    }

    public void Dispose()
    {
        try
        {
            webDriver.Quit();
        }
        finally
        {
            webDriver.Dispose();
        }
    }
}