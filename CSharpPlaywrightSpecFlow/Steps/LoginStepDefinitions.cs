using CSharpPlaywrightReqnroll.Hooks;
using CSharpPlaywrightReqnroll.Pages;
using CSharpPlaywrightReqnroll.Utils;
using FluentAssertions;
using Microsoft.Playwright;
using NUnit.Framework;
using Reqnroll;

namespace CSharpPlaywrightReqnroll.Steps;

[Binding]
public sealed class LoginStepDefinitions
{

    private readonly ScenarioContext _scenarioContext;
    private readonly IPage _page;
    private readonly BasePage _basePage;
    private readonly LoginPage _loginPage;
    private Config? _config;

    public LoginStepDefinitions(ScenarioContext scenarioContext)
    {
        _scenarioContext = scenarioContext;
        _page = Hook.Page!;
        _basePage = new BasePage(_page);
        _loginPage = new LoginPage(_page);
        _config = Hook.Config!;
    }

    #region When Methods

    [When(@"I log in using the following credentials (.*) and (.*)")]
    [Retry(3)]
    public async Task WhenIEnterTheFollowingLoginDetails(string Username, string Password)
    {
        await _loginPage.Login(Username, Password);
    }

    #endregion

    #region ThenSteps

    [Then(@"I get a login error message")]
    [Retry(3)]
    public async Task ThenIGetALoginErrorMessage()
    {
        bool IsErrorDisplayed = await _basePage.ErrorMessageDisplayed("#error");
        IsErrorDisplayed.Should().Be(true);
    }

    [Then("I get an (.*) error message")]
    public async Task ThenIGetAnYourUsernameIsInvalidErrorMessage(string ErrorMessage)
    {
        var errorMessage = await _page.Locator("#error").InnerTextAsync();
        Assert.That(errorMessage.Contains(ErrorMessage));
    }

    #endregion
}