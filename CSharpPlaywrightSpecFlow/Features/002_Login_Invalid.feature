@featureRequiresBrowser @featureRequiresTracing
Feature: 002_Login_Invalid

Background:
	Given I navigate to the LoginPage page

Scenario Outline: Test login with invalid login details
	When I log in using the following credentials <Username> and <Password>
	Then I get a login error message

	Examples:
	| Username      | Password          |
	| incorrectUser | Password123       |
	| student       | incorrectPassword |

Scenario Outline: Test login with invalid login details and check error messages
	When I log in using the following credentials <Username> and <Password>
	Then I get an <ErrorText> error message

	Examples:
	| Username      | Password          | ErrorText                 |
	| incorrectUser | Password123       | Your username is invalid! |
	| student       | incorrectPassword | Your password is invalid! |

Scenario: Test login with valid credentials (should fail)
	When I log in using the following credentials student and Password123
	Then I get a login error message