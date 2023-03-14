using System.Collections.Generic;

namespace TestAD_CSharp_Selenium_Spec_Flow.PageObjects.Repositories
{
    class LandingHomePageRepository
    {
        /// <summary>
        /// Controls related to the Navigation bar on the left side of the application.
        /// </summary>
        public class NavigationBar
        {

            public Dictionary<string, string> MainTaskBar
            {
                get
                {
                    return new Dictionary<string, string>(){
                        { "AutomationID", "qa-NAV"},
                        { "XPathValue", "//*[@class='fGoTtTvY1jaGTSfDpUQY']"},
                        { "ClassName", "fGoTtTvY1jaGTSfDpUQY" }
                    };
                }
            }

            public Dictionary<string, string> AccountDropdown
            {
                get
                {
                    return new Dictionary<string, string>(){
                        { "AutomationID", ""},
                        { "XPathValue", "/html/body/div[1]/div/div/div/div/div/div[3]/div[2]/nav/div/ul/li[1]/div[1]/div/div/span/div/div[1]/div"},
                        { "ClassName", "mjp8WyYQODySClV2byHt" }
                    };
                }
            }

            public Dictionary<string, string> AccountActionsModal
            {
                get
                {
                    return new Dictionary<string, string>(){
                        { "AutomationID", "qa-ACTIONS_MODAL"},
                        { "XPathValue", "/html/body/div[3]/div/div/div"},
                        { "ClassName", "" }
                    };
                }
            }

            public Dictionary<string, string> AccountLogoutButton
            {
                get
                {
                    return new Dictionary<string, string>(){
                        { "AutomationID", "qa-ACCOUNT_DROPDOWN_LOGOUT"},
                        { "XPathValue", "/html/body/div[3]/div/div/div/div/ul/ul/li[6]/a"},
                        { "ClassName", "" }
                    };
                }
            }
            
            public Dictionary<string, string> HomeButton
            {
                get
                {
                    return new Dictionary<string, string>(){
                        { "AutomationID", "qa-NAV_HOME"},
                        { "XPathValue", "/html/body/div[1]/div/div/div/div/div/div[3]/div[2]/nav/div/ul/ul/li/a"},
                        { "ClassName", "_832s3r8kdOE_SjKO2aq hANwk8g_6_PVeUc1LRQt E_lbv7gA85FrFeRroPBY xeTO7OmEU9YrQ6eC6cEa" }
                    };
                }
            }

            public Dictionary<string, string> NewNoteButton
            {
                get
                {
                    return new Dictionary<string, string>(){
                        { "AutomationID", "qa-CREATE_NOTE"},
                        { "XPathValue", "//*[@id='qa-CREATE_NOTE']"},
                        { "ClassName", "t1xBIaGnPV83ohiwoIvp xmWJAUbhZt7j1oU2xokJ" }
                    };
                }
            }

            public Dictionary<string, string> NotesSectionButton
            {
                get
                {
                    return new Dictionary<string, string>(){
                        { "AutomationID", "qa-NAV_ALL_NOTES"},
                        { "XPathValue", "//*[@id='qa-NAV_ALL_NOTES']"},
                        { "ClassName", "_832s3r8kdOE_SjKO2aq hANwk8g_6_PVeUc1LRQt E_lbv7gA85FrFeRroPBY JJi_F5uFEPOlBqf_XagH epNx6nHXkrOz34MJGnzC" }
                    };
                }
            }
        }

        /// <summary>
        /// Controls related to the Home page and it's content
        /// </summary>
        public class HomePageContent
        {
            /// <summary>
            /// Return values related to the 'INPUT BOX - Degees Celsius' element on the Calculations Page.
            /// Available return values:  AutomationID, Name, Value, XPathValue, LocalizedControlType
            /// </summary>
            public Dictionary<string, string> HomePageTitle
            {
                get
                {
                    return new Dictionary<string, string>(){
                        { "AutomationID", "qa-HOME_TITLE"},
                        { "XPathValue", "//*[@id='qa-HOME_TITLE']"},
                        { "ClassName", "_FRSIMHaG6cm9ipUqQi7 WDqFdI26eOXFqUW3U_uU" }
                    };
                }
            }
        }
    }
}
