using CSharpPlaywrightReqnroll.Hooks;
using CSharpPlaywrightReqnroll.Pages;
using CSharpPlaywrightReqnroll.Utils;
using Microsoft.Playwright;
using NUnit.Framework;
using Reqnroll;

namespace CSharpPlaywrightReqnroll.Steps;

[Binding]
public sealed class SharedStepDefinitions
{

    private readonly ScenarioContext _scenarioContext;
    private readonly IPage _page;
    private readonly BasePage _basePage;
    private readonly LoginPage _loginPage;
    private Config? _config;

    public SharedStepDefinitions(ScenarioContext scenarioContext)
    {
        _scenarioContext = scenarioContext;
        _page = Hook.Page!;
        _basePage = new BasePage(_page);
        _loginPage = new LoginPage(_page);
        _config = Hook.Config!;
    }

    #region GenericSteps

    [StepDefinition(@"I navigate to the (.*) page")]
    [Retry(3)]
    public async Task NavigateToAPage(string PageName)
    {
        var endURL = UrlConstants._pageURLs[PageName];
        await _page.GotoAsync(endURL);
        // Amended from DOMContentLoaded to Load as per https://playwright.dev/dotnet/docs/api/class-page
        await _page.WaitForLoadStateAsync();
    }
    #endregion

    #region When Methods

    [When(@"I tap the (.*) element")]
    [Retry(10)]
    public async Task WhenITapACustomElement(string elementLocator)
    {
        await _basePage.ClickElement(elementLocator);
    }

    [When(@"I press (.*)")]
    public async Task WhenIPressEnter(string KeyToBePressed)
    {
        await _basePage.PressAsync(KeyToBePressed);
    }


    [When(@"I tap the (.*) element number (.*)")]
    [Retry(3)]
    public async Task WhenITapACustomElement(string elementLocator, int nth)
    {
        await _basePage.ClickElement(elementLocator, nth - 1);
    }

    [When(@"I type (.*) into the (.*) field")]
    public async Task WhenITypeIntoACustomField(string InputValue, string FieldIdentifier)
    {
        await _basePage.TypeTextIntoElement(InputValue, FieldIdentifier);
    }

    #endregion

    #region ThenSteps

    [Then(@"The (.*) element is visible")]
    public async Task ThenASpecificElementIsVisible(string elementLocator)
    {
        bool IsButtonDisplayed = await _page.IsVisibleAsync(elementLocator);
        Assert.That(IsButtonDisplayed, Is.True);
    }

    [Then(@"an (.*) element with (.*) text is displayed = (.*)")]
    public async Task ThenAnElementWithATextIsDisplayed(string elementId, string elementText, bool check)
    {
        bool result = await _basePage.CheckIfItemIsDisplayed(elementId, elementText);
        Assert.That(result.Equals(check));
    }

    #endregion
}