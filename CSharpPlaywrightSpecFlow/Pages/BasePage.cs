using CSharpPlaywrightReqnroll.Utils;
using Microsoft.Playwright;

namespace CSharpPlaywrightReqnroll.Pages;

/**
 * Class representing the header and footer of the application.
 */
public class BasePage : PageObject
{
    public BasePage(IPage page) : base(page) { }

    public async Task<bool> CheckIfItemIsDisplayed(string elementId, string elementText)
    {
        var element = ReturnLocator(elementId).Filter(new LocatorFilterOptions { HasText = elementText });
        var result = await element.IsVisibleAsync();
        return result;
    }

    public async Task<bool> ErrorMessageDisplayed(string errorDiv)
    {
        await WaitForElementBeVisible(errorDiv);
        var isVisible = await IsElementVisible(errorDiv);
        return isVisible;
    }
}