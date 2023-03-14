Feature: LoginPage
	Test that exercise the 'Login' area of the application

Contents: 
- test that will validate a successfull login
- test that will validate the proper error received when using a non-valid email address

@SuccessfullLogin
Scenario: Login with a valid email
	Given the needed webpage is navigated to
	When the home page is displayed
		And the existing user link is clicked
		And login is tried with an existing email
		And the corresponding password is used
	Then the landing page is properly displayed

@UnsuccessfullLogin
Scenario: Login with a nonvalid email
	Given the needed webpage is navigated to
	When the home page is displayed
		And the existing user link is clicked
		And login is tried with an improper email
	Then the page should show the proper error message