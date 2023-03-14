using OpenQA.Selenium;
using TechTalk.SpecFlow;
using TestAD_CSharp_Selenium_Spec_Flow.PageObjects;
using static TestAD_CSharp_Selenium_Spec_Flow.Configurations.WebPageConfigurations;

namespace TestAD_CSharp_Selenium_Spec_Flow.Steps
{
    [Binding]
    public sealed class LoginPageStepDefinitions
    {
        private readonly ScenarioContext _scenarioContext;
        private readonly LoginPage _loginPage;
        private readonly LandingHomePage _landingPage;

        public LoginPageStepDefinitions(ScenarioContext scenarioContext, IWebDriver driver) 
        {
            _scenarioContext = scenarioContext;
            _loginPage = new LoginPage(driver);
            _landingPage = new LandingHomePage(driver);
        }

        // 
        // GIVEN
        //

        [Given("the needed webpage is navigated to")]
        public void GivenTheFirstNumberIs()
        {
            _loginPage.Navigate(_WebAddress);
        }

        // 
        // WHEN
        //

        [When("the home page is displayed")]
        public void WhenTheHomePageIsDisplayedItHasTheProperElements()
        {
            _loginPage.AssertTitle(_MainWindowTitle);
        }

        [When("the existing user link is clicked")]
        public void TheExistingUserLinkIsClicked()
        {
            _loginPage.ClickTheExistingUserLink();
        }

        [When("login is tried with an improper email")]
        public void WhenLoginIsTriedWithAnImproperEmail()
        {
            _loginPage.TryToUseAnImproperEmailForLoggingIn();
        }

        [When("login is tried with an existing email")]
        public void WhenLoginIsTriedWithAnExistingEmail()
        {
            _loginPage.TryToUseAnExistingEmailForLoggingIn();
        }

        [When("the corresponding password is used")]
        public void WhenTheCorrespondingPasswordIsUsed()
        {
            _loginPage.UseTheCorrespondingPasswordAndLogin();
        }

        // 
        // THEN
        //

        [Then("the page should show the proper error message")]
        public void ThenTheResultShouldBe()
        {
            _loginPage.ValidateTheLoginWithImproperUserErrorMessage();
        }

        [Then("the landing page is properly displayed")]
        public void ThenTheLandingPageIsProperlyDisplayed()
        {
            _landingPage.VerifyThatTheLandingPageIsProperlyLoaded();
        }
    }
}
