using OpenQA.Selenium;
using TechTalk.SpecFlow;
using TestAD_CSharp_Selenium_Spec_Flow.PageObjects;
using static TestAD_CSharp_Selenium_Spec_Flow.Configurations.WebPageConfigurations;

namespace TestAD_CSharp_Selenium_Spec_Flow.Steps
{
    [Binding]
    public sealed class WritingNotesStepDefinitions
    {

        private readonly ScenarioContext _scenarioContext;
        private readonly LoginPage _loginPage;
        private readonly NotesPage _notesPage;
        private readonly LandingHomePage _landingPage;

        public WritingNotesStepDefinitions(ScenarioContext scenarioContext, IWebDriver driver)
        {
            _scenarioContext = scenarioContext;
            _loginPage = new LoginPage(driver);
            _notesPage = new NotesPage(driver);
            _landingPage = new LandingHomePage(driver);
        }

        // 
        // GIVEN
        //

        [Given("the proper user is logged in with")]
        public void GivenTheFirstNumberIs()
        {
            LoginAndReachTheLandingPage();
        }

        // 
        // WHEN
        //

        [When("a new note is created")]
        public void WhenANewNoteIsCreated()
        {
            _notesPage.CreateANewNote();
        }

        [When("the title (.*) is added to the note")]
        public void WhenACertainTitleIsAddedToTheNote(string noteTitle)
        {
            _notesPage.AddACertainTitleToANote(noteTitle);
        }

        [When("the text (.*) is added to the note")]
        public void WhenACertainTextIsAddedToTheNote(string noteValue)
        {
            _notesPage.AddACertainValueToANote(noteValue);
        }

        [When("the Home page is navigated to")]
        public void WhenTheHomePageIsNavigatedTo()
        {
            _landingPage.TheHomePageIsNavigatedTo();
        }

        // 
        // THEN
        //

        [Then("the existing note has the title (.*) and the body (.*)")]
        public void WhenTheExistingNoteIsVerified(string noteTitle, string noteValue)
        {
            _notesPage.VerifyValuesOfACertainNote(noteTitle, noteValue);
        }

        [Then("the note can be deleted successfully")]
        public void ThenNoteCanBeSuccessfullyDeleted()
        {
            _notesPage.DeleteTheExistingNote();
        }

        [Then("the logout feature works properly")]
        public void ThenTheLogoutFeatureWorksProperly()
        {
            _landingPage.LogOutOfTheCurrentUser();
        }

        // Internally used methods

        /// <summary>
        /// Perform a login with a certain user ---to implement user switch later on--- 
        /// and reach the landing page of the application.
        /// </summary>
        private void LoginAndReachTheLandingPage()
        {
            _loginPage.Navigate(_WebAddress);
            _loginPage.AssertTitle(_MainWindowTitle);
            _loginPage.ClickTheExistingUserLink();
            _loginPage.TryToUseAnExistingEmailForLoggingIn();
            _loginPage.UseTheCorrespondingPasswordAndLogin();
            _landingPage.VerifyThatTheLandingPageIsProperlyLoaded();
        }
    }
}
