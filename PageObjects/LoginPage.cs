using OpenQA.Selenium;
using TestAD_CSharp_Selenium_Spec_Flow.Utilities;
using static TestAD_CSharp_Selenium_Spec_Flow.PageObjects.Repositories.LoginPageRepository;
using static TestAD_CSharp_Selenium_Spec_Flow.PageObjects.Repositories.LandingHomePageRepository;
using TestAD_CSharp_Selenium_Spec_Flow.Framework;
using System.IO;
using System;

namespace TestAD_CSharp_Selenium_Spec_Flow.PageObjects
{
    public class LoginPage : PageObject
    {
        private readonly IWebDriver _driver;
        // Calculations Page repository
        private readonly HomePage homePage = new HomePage();
        private readonly UserLogin loginPage = new UserLogin();
        private readonly NavigationBar navBar = new NavigationBar();
        private readonly CustomWaitForElements customWaits = new CustomWaitForElements();
        private readonly CustomClickActions customClickActions = new CustomClickActions();
        private readonly CustomSetTextActions customSetText = new CustomSetTextActions();
        private readonly DecryptPassword decrypt = new DecryptPassword();

        public LoginPage(IWebDriver driver) : base(driver)
        {
            _driver = driver;
        }

        public void ClickTheExistingUserLink()
        {
            // Click on the 'Already existing user' link
            customClickActions.ClickElementUsingXPath(_driver, homePage.AlreadyHaveAnAccountLink["XPathValue"]);
        }

        public void TryToUseAnExistingEmailForLoggingIn()
        {
            string userName = File.ReadAllText(Path.Combine(Environment.CurrentDirectory, "Configurations\\user.name"));
            // Set a valid user name value
            customSetText.SetTextOnElementUsingAutomationID(_driver, loginPage.UserInputBox["AutomationID"], userName);
            // Click on the "Continue" button
            customClickActions.ClickElementUsingAutomationID(_driver, loginPage.ContinueButton["AutomationID"]);
            // Wait until the "SignIn" button is displayed
            customWaits.WaitForElementToBeDisplayedByAutomationId(_driver, loginPage.SignInButton["AutomationID"]);
        }

        public void TryToUseAnImproperEmailForLoggingIn()
        {
            // Set a non-valid user name value
            customSetText.SetTextOnElementUsingAutomationID(_driver, loginPage.UserInputBox["AutomationID"], "improper@user.wrong");
            // Click on the "Continue" button
            customClickActions.ClickElementUsingAutomationID(_driver, loginPage.ContinueButton["AutomationID"]);
            // Wait until the "Password" input box is displayed
            customWaits.WaitForElementToBeDisplayedByAutomationId(_driver, loginPage.PasswordInputBox["AutomationID"]);
            // Wait until the incorrect error message is displayed
            customWaits.WaitForElementToHaveTextValueByAutomationId(_driver, loginPage.ImproperUserErrorMessage["AutomationID"]);
        }

        public void UseTheCorrespondingPasswordAndLogin()
        {
            // Get the value of the password to be used 
            string password = decrypt.DecryptThePassword();
            // Set a valid password
            customSetText.SetTextOnElementUsingAutomationID(_driver, loginPage.PasswordInputBox["AutomationID"], password);
            // Click on the "SignIn" button
            customClickActions.ClickElementUsingAutomationID(_driver, loginPage.SignInButton["AutomationID"]);
        }

        public void ValidateTheLoginWithImproperUserErrorMessage()
        {
            // Validate that the proper error message is displayed
            CustomAssertions.CustomAssertTwoElementsAreEqual(
                _driver.FindElement(By.Id(loginPage.ImproperUserErrorMessage["AutomationID"])).Text,
                loginPage.ImproperUserErrorMessage["Value"],
                false);
        }
    }
}