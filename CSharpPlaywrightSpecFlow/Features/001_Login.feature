@featureRequiresANewBrowserForEachScenario
Feature: 001_Login

Background:
	Given I navigate to the LoginPage page

@Retry(2)
Scenario: Test login v1
	When I log in using the following credentials student and Password123
	Then The .post-header element is visible

Scenario: Test login v2
	When I type student into the #username field
	And I type Password123 into the #password field
	And I tap the #submit element
	Then The .post-header element is visible

Scenario: Test login v3
	When I type student into the #username field
	And I type Password123 into the #password field
	And I press Tab
	And I press Enter
	Then an .post-title element with Logged In Successfully text is displayed = true