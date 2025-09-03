using Microsoft.Playwright;

namespace CSharpPlaywrightReqnroll.Drivers;

/*
Class responsible for managing different browser instances using Playwright.
It provides methods to launch Chromium, Firefox, or WebKit browsers based on the specified type.
The class initializes the browser type and headless mode settings upon instantiation.
*/
public class Driver
{
    private readonly bool _isHeadless;
    private readonly int _slowMo;
    private readonly string _browserType;
    private readonly Task<IBrowser> _browser;
    public IBrowser Browser => _browser.Result;

    public Driver(string browserType, bool isHeadless, int slowMo)
    {
        _browserType = browserType;
        _isHeadless = isHeadless;
        _slowMo = slowMo;
        _browser = Task.Run(InitializePlaywright);
    }

    private async Task<IBrowser> InitializePlaywright()
    {
        var playwright = await Playwright.CreateAsync();
        IBrowser? taskIBrowser = null;

        switch (_browserType)
        {
            case "chromium":
                taskIBrowser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
                {
                    Args = ["--disable-gpu", "--disable-extensions", "--no-sandbox", "-incognito", "--start-maximized"],
                    Headless = _isHeadless,
                    SlowMo = _slowMo
                });
                break;
            case "firefox":
                taskIBrowser = await playwright.Firefox.LaunchAsync(new BrowserTypeLaunchOptions
                {
                    Args = ["--kiosk"],
                    Headless = _isHeadless
                });
                break;
            case "webkit":
                taskIBrowser = await playwright.Webkit.LaunchAsync(new BrowserTypeLaunchOptions
                {
                    Headless = _isHeadless
                });
                break;
        }
        return taskIBrowser!;
    }
}