using OpenQA.Selenium;
using TestAD_CSharp_Selenium_Spec_Flow.Framework;
using static TestAD_CSharp_Selenium_Spec_Flow.PageObjects.Repositories.NotesPageRepository;
using static TestAD_CSharp_Selenium_Spec_Flow.PageObjects.Repositories.LandingHomePageRepository;

namespace TestAD_CSharp_Selenium_Spec_Flow.PageObjects
{
    class NotesPage : PageObject
    {
        private readonly IWebDriver _driver;

        private readonly NavigationBar navBar = new NavigationBar();
        private readonly NotesSidebar notesSidebar = new NotesSidebar();
        private readonly NoteDetails noteDetails = new NoteDetails();
        private readonly CustomWaitForElements customWaits = new CustomWaitForElements();
        private readonly CustomClickActions customClicks = new CustomClickActions();
        private readonly CustomSetTextActions customSetText = new CustomSetTextActions();

        private IWebDriver iFrame;

        public NotesPage(IWebDriver driver) : base(driver)
        {
            _driver = driver;
        }

        public void CreateANewNote()
        {
            GoToTheNotesSection();
            // Click the "Create first note" link
            customClicks.ClickElementUsingAutomationID(_driver, notesSidebar.CreateTheFirstNoteLink["AutomationID"]);
            customWaits.WaitForElementToBeDisplayedByAutomationId(_driver, noteDetails.NotesHeader["AutomationID"]);
        }

        public void AddACertainValueToANote(string noteValue)
        {
            // Switch the context to the iFrame
            iFrame = _driver.SwitchTo().Frame(noteDetails.IFrameControl["AutomationID"]);
            // Set a custom note value
            customSetText.SetTextOnElementUsingAutomationID(iFrame, noteDetails.NoteTextInput["AutomationID"], noteValue, false);
            // Set the focus on the title input
            customClicks.ClickElementUsingXPath(iFrame, noteDetails.NoteTitle["XPathValue"]);
            // Return the focus on the main window
            _driver.SwitchTo().ParentFrame();
            // Click on the Note card in the sideview navigation
            customClicks.ClickElementUsingClassName(_driver, notesSidebar.ExistingNoteCard["ClassName"]);
        }

        public void AddACertainTitleToANote(string noteTitle)
        {
            // Switch the context to the iFrame
            iFrame = _driver.SwitchTo().Frame(noteDetails.IFrameControl["AutomationID"]);
            // Set a custom title value
            customSetText.SetTextOnElementUsingXPath(iFrame, noteDetails.NoteTitle["XPathValue"], noteTitle);
            // Set the focu on the note description input
            customClicks.ClickElementUsingAutomationID(iFrame, noteDetails.NoteTextInput["AutomationID"]);
            // Return the focus on the main window
            _driver.SwitchTo().ParentFrame();
            // Click on the Note card in the sideview navigation
            customClicks.ClickElementUsingClassName(_driver, notesSidebar.ExistingNoteCard["ClassName"]);
        }

        public void VerifyValuesOfACertainNote(string noteTitle, string noteValue)
        {
            GoToTheNotesSection(false);
            // Ensure that the note card Title and Text body elements properly exist and are displayed
            customWaits.WaitForElementToBeDisplayedByClassName(_driver, notesSidebar.ExistingNoteCardTitle["ClassName"]);
            customWaits.WaitForElementToBeDisplayedByClassName(_driver, notesSidebar.ExistingNoteCardText["ClassName"]);
            // Click on the Note card in the sideview navigation
            customClicks.ClickElementUsingClassName(_driver, notesSidebar.ExistingNoteCard["ClassName"]);
            // Validate that both the Title and Text body elements have the expected text values
            CustomAssertions.CustomAssertTwoElementsAreEqual(_driver.FindElement(By.ClassName(notesSidebar.ExistingNoteCardTitle["ClassName"])).Text, noteTitle, false);
            CustomAssertions.CustomAssertTwoElementsAreEqual(_driver.FindElement(By.ClassName(notesSidebar.ExistingNoteCardText["ClassName"])).Text, noteValue, false);
        }

        public void DeleteTheExistingNote()
        {
            GoToTheNotesSection(false);
            // Click on the Note card in the sideview navigation
            customClicks.ClickElementUsingClassName(_driver, notesSidebar.ExistingNoteCard["ClassName"]);
            // Ensure that the "Hamburger" button is properly displayed
            customWaits.WaitForElementToBeDisplayedByClassName(_driver, noteDetails.HamburgerButton["ClassName"]);
            // Click on the "Hamburger" button
            customClicks.ClickElementUsingXPath(_driver, noteDetails.HamburgerButton["XPathValue"]);
            // Wait for the "Move to trash" button to be properly displayed
            customWaits.WaitForElementToBeDisplayedByAutomationId(_driver, noteDetails.MoveToTrashButton["AutomationID"]);
            // Click on the "Move to trash" button
            customClicks.ClickElementUsingAutomationID(_driver, noteDetails.MoveToTrashButton["AutomationID"]);
            // Wait until the note is properly removed from the UI
            customWaits.WaitForElementToBeDisplayedByAutomationId(_driver, notesSidebar.NotesHeader["AutomationID"]);
            customWaits.WaitForElementToBeDisplayedByAutomationId(_driver, notesSidebar.CreateTheFirstNoteLink["AutomationID"]);
        }

        private void GoToTheNotesSection(bool notesListEmpty = true)
        {
            // Click the "New Notes" button on the navigation bar
            customClicks.ClickElementUsingAutomationID(_driver, navBar.NotesSectionButton["AutomationID"]);
            // Ensure that the "New Notes" section is displayed properly
            customWaits.WaitForElementToBeDisplayedByAutomationId(_driver, notesSidebar.NotesHeader["AutomationID"]);
            // In case the notes list is empty, the 'Create First Note' link is displayed
            if (notesListEmpty)
                customWaits.WaitForElementToBeDisplayedByAutomationId(_driver, notesSidebar.CreateTheFirstNoteLink["AutomationID"]);
        }
    }
}
