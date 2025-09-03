using CSharpPlaywrightReqnroll.Utils;
using Microsoft.Playwright;

namespace CSharpPlaywrightReqnroll.Pages;

/**
 * CartPage class represents the cart page functionalities and elements for the application.
 */
public class LoginPage : PageObject
{
    public LoginPage(IPage page) : base(page) { }

    // Methods to interact with page elements
    public async Task FillInLoginDetails(string username, string password)
    {
        await WaitForElementBeVisible(LoginSelectors.UsernameField);
        await EnterText(LoginSelectors.UsernameField, username);

        await WaitForElementBeVisible(LoginSelectors.PasswordField);
        await EnterText(LoginSelectors.PasswordField, password);
    }

    public async Task Login(string username, string password)
    {
        await FillInLoginDetails(username, password);
        await WaitForElementBeVisible(LoginSelectors.SubmitButton);
        await ClickElement(LoginSelectors.SubmitButton);
    }
}