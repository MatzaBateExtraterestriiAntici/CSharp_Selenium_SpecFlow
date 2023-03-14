using System;
using OpenQA.Selenium;
using TestAD_CSharp_Selenium_Spec_Flow.Framework;
using static TestAD_CSharp_Selenium_Spec_Flow.PageObjects.Repositories.DialoguesRepository;
using static TestAD_CSharp_Selenium_Spec_Flow.PageObjects.Repositories.LandingHomePageRepository;

namespace TestAD_CSharp_Selenium_Spec_Flow.PageObjects
{
    public class LandingHomePage : PageObject
    {
        private readonly IWebDriver _driver;

        private readonly NavigationBar navBar = new NavigationBar();
        private readonly HomePageContent homePage = new HomePageContent();
        private readonly LogoutConfigDialog dialogues = new LogoutConfigDialog();
        private readonly CustomWaitForElements customWaits = new CustomWaitForElements();
        private readonly CustomClickActions customClicks = new CustomClickActions();

        public LandingHomePage(IWebDriver driver) : base(driver)
        {
            _driver = driver;
        }

        public void VerifyThatTheLandingPageIsProperlyLoaded()
        {
            // Wait for the landing page elements to be properly displayed
            // Max time for loading 60 seconds - to ensure network issues don't cause a problem on running the tests
            customWaits.WaitForElementToExistByAutomationId(_driver, navBar.MainTaskBar["AutomationID"], TimeSpan.FromSeconds(60), 5000);
            customWaits.WaitForElementToBeDisplayedByAutomationId(_driver, navBar.HomeButton["AutomationID"]);
        }

        public void TheHomePageIsNavigatedTo()
        {
            // Click on the "Home" button on the navigation bar  
            customClicks.ClickElementUsingXPath(_driver, navBar.HomeButton["XPathValue"]);
            // Wait until the title of the Home page is properly displayed
            customWaits.WaitForElementToBeDisplayedByAutomationId(_driver, homePage.HomePageTitle["AutomationID"]);
        }

        public void LogOutOfTheCurrentUser()
        {
            // Click on the "User Account" dropdown control
            customClicks.ClickElementUsingClassName(_driver, navBar.AccountDropdown["ClassName"]);
            // Wait until the "Logout" button is displayed on the "User Account" dropdown
            customWaits.WaitForElementToBeDisplayedByAutomationId(_driver, navBar.AccountLogoutButton["AutomationID"]);
            // Click on the "Logout" button
            customClicks.ClickElementUsingAutomationID(_driver, navBar.AccountLogoutButton["AutomationID"]);
            // Wait until the user is properly logged out - verifying if the logout message is displayed
            var found = customWaits.WaitForElementToBeDisplayedByClassName(_driver, "logout-content");
            // In case the network was slow and the changes performed in this test were not synchronized with the server
            if (found == null)
            {
                // Wait for the confirmation dialog to be displayed
                customWaits.WaitForElementToBeDisplayedByAutomationId(_driver, dialogues.Container["AutomationID"]);
                // Click on the "Exit without sycn" button to exit the application
                customClicks.ClickElementUsingAutomationID(_driver, dialogues.ExitWithoutSyncButton["AutomationID"]);
                // Wait until the user is properly logged out - verifying if the logout message is displayed
                customWaits.WaitForElementToBeDisplayedByClassName(_driver, "logout-content");
            }
        }
    }
}
