using Microsoft.Playwright;

namespace CSharpPlaywrightReqnroll.Utils;

/*
Class acting as a wrapper for Playwright actions.
It encapsulates common actions performed on a Page object.
Each method represents a specific action such as clicking elements, waiting for elements,
verifying text, handling alerts, and interacting with elements on a web page.
*/
public class PageObject
{
    private readonly IPage _page;

    public PageObject(IPage page)
    {
        _page = page;
    }

    public async Task ClickElement(string elementLocator)
    {
        await WaitForElementBeAttached(elementLocator);
        await WaitForElementBeVisible(elementLocator);

        var element = _page.Locator(elementLocator).First;

        await element.ScrollIntoViewIfNeededAsync();

        await element.ClickAsync(new LocatorClickOptions { Force = true });
    }

    public async Task ClickElement(string elementLocator, int nth)
    {
        await WaitForElementBeVisible(elementLocator);
        await _page.Locator(elementLocator).Nth(nth).ClickAsync();
    }

    public ILocator ReturnLocator(string elementLocator)
    {
        return _page.Locator(elementLocator);
    }

    public async Task PressAsync(string textToInput)
    {
        await _page.Keyboard.PressAsync(textToInput);
    }

    public async Task WaitForElementBeVisible(string elementLocator)
    {
        await _page.Locator(elementLocator).First.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible
        });
    }

    public async Task WaitForElementBeAttached(string elementLocator)
    {
        await _page.Locator(elementLocator).First.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Attached
        });
    }

    public async Task TypeTextIntoElement(string text, string elementLocator)
    {
        await _page.Locator(elementLocator).First.FillAsync(text);
        await _page.Locator(elementLocator).First.ClickAsync();
        await _page.Keyboard.PressAsync("Control+A");
    }

    public async Task<bool> IsElementVisible(string elementLocator)
    {
        await _page.Locator(elementLocator).WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible
        });
        var result = await _page.Locator(elementLocator).IsVisibleAsync();
        return result;
    }

    public async Task EnterText(string elementLocator, string text)
    {
        await _page.Locator(elementLocator).FillAsync(text);
    }

}
