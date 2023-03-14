using System.Collections.Generic;

namespace TestAD_CSharp_Selenium_Spec_Flow.PageObjects.Repositories
{
    class NotesPageRepository
    {
        /// <summary>
        /// Controls related to the Notes sidebar of the application.
        /// </summary>
        public class NotesSidebar
        {
            public Dictionary<string, string> NotesHeader
            {
                get
                {
                    return new Dictionary<string, string>(){
                        { "AutomationID", "qa-NOTES_HEADER"},
                        { "XPathValue", "//*[@id='qa-NOTES_HEADER']"},
                        { "ClassName", "IjwFi_a2evtjsuiUR5gD nOdvu_gl3Nm49pNzpBSw hANwk8g_6_PVeUc1LRQt E_lbv7gA85FrFeRroPBY" }
                    };
                }
            }

            public Dictionary<string, string> NotesCountDiv
            {
                get
                {
                    return new Dictionary<string, string>(){
                        { "AutomationID", "qa-NOTES_HEADER_NOTE_COUNT"},
                        { "XPathValue", "//*[@id='qa-NOTES_HEADER_NOTE_COUNT']"},
                        { "ClassName", "UwjyZ44Y0cOn7nUaRhFj GGYEQhpc02G2htA8O4pZ hANwk8g_6_PVeUc1LRQt E_lbv7gA85FrFeRroPBY" }
                    };
                }
            }

            public Dictionary<string, string> ExistingNotesDisplayArea
            {
                get
                {
                    return new Dictionary<string, string>(){
                        { "AutomationID", "qa-NOTES_SIDEBAR"},
                        { "XPathValue", "//*[@id='qa-NOTES_SIDEBAR']"},
                        { "ClassName", "L__3V5Zsz7VWY7Yfvaab ObfeS9JJrYsJeFT_xDDZ" }
                    };
                }
            }

            public Dictionary<string, string> ExistingNoteCard
            {
                get
                {
                    return new Dictionary<string, string>(){
                        { "AutomationID", ""},
                        { "XPathValue", "/html/body/div[1]/div/div/div/div/div/div[4]/section/div/div[1]/section/div/div/div[2]/div/div/div/div/div[1]/button"},
                        { "ClassName", "O3fcbG4ewqXPnMK2XTMr" }
                    };
                }
            }

            public Dictionary<string, string> ExistingNoteCardTitle
            {
                get
                {
                    return new Dictionary<string, string>(){
                        { "AutomationID", ""},
                        { "XPathValue", "/html/body/div[1]/div/div/div/div/div/div[4]/section/div/div[1]/section/div/div/div[2]/div/div/div/div/div/button/div/div/div[1]/div[1]/span/div/div[1]"},
                        { "ClassName", "Cw7jArqkC9oIF6kcwB41" }
                    };
                }
            }

            public Dictionary<string, string> ExistingNoteCardText
            {
                get
                {
                    return new Dictionary<string, string>(){
                        { "AutomationID", ""},
                        { "XPathValue", "/html/body/div[1]/div/div/div/div/div/div[4]/section/div/div[1]/section/div/div/div[2]/div/div/div/div/div/button/div/div/div[1]/div[2]/div"},
                        { "ClassName", "PoTRsWj5GBg5qDPN6SdI" }
                    };
                }
            }

            public Dictionary<string, string> CreateTheFirstNoteLink
            {
                get
                {
                    return new Dictionary<string, string>(){
                        { "AutomationID", "qa-ALL_NOTES_EMPTY_LINK"},
                        { "XPathValue", "//*[@id='qa-ALL_NOTES_EMPTY_LINK']"},
                        { "ClassName", "_aG_YRmLZr7wvF7AbwiM" }
                    };
                }
            }

        }

        /// <summary>
        /// Controls related to the Notes details area of the screen.
        /// </summary>
        public class NoteDetails
        {
            public Dictionary<string, string> NotesHeader
            {
                get
                {
                    return new Dictionary<string, string>(){
                        { "AutomationID", "qa-NOTE_DETAIL"},
                        { "XPathValue", "//*[@id='qa-NOTE_DETAIL']"},
                        { "ClassName", "AS_mqyL8EI_UQiXON_ZA jE15roR6xoNHQUG_VfvR" }
                    };
                }
            }

            public Dictionary<string, string> IFrameControl
            {
                get
                {
                    return new Dictionary<string, string>(){
                        { "AutomationID", "qa-COMMON_EDITOR_IFRAME"},
                        { "XPathValue", "//*[@id='qa-COMMON_EDITOR_IFRAME']"},
                        { "ClassName", "q7Jam9GKUd5n48WTB9by" }
                    };
                }
            }

            public Dictionary<string, string> NoteTitle
            {
                get
                {
                    return new Dictionary<string, string>(){
                        { "AutomationID", ""},
                        { "XPathValue", "/html/body/en-noteheader/div/div[2]/textarea"},
                        { "ClassName", "dSbRl" }
                    };
                }
            }

            public Dictionary<string, string> NoteTextInput
            {
                get
                {
                    return new Dictionary<string, string>(){
                        { "AutomationID", "en-note"},
                        { "XPathValue", "/html/body/en-note"},
                        { "ClassName", "ProseMirror peso editable" }
                    };
                }
            }

            public Dictionary<string, string> HamburgerButton
            {
                get
                {
                    return new Dictionary<string, string>(){
                        { "AutomationID", ""},
                        { "XPathValue", "/html/body/div[1]/div/div/div/div/div/div[4]/section/div/main/div[1]/div[2]/div/div[2]/div/div"},
                        { "ClassName", "WgMHzCr34NNz6J10aqEP" }
                    };
                }
            }

            public Dictionary<string, string> MoveToTrashButton
            {
                get
                {
                    return new Dictionary<string, string>(){
                        { "AutomationID", "qa-ACTION_DELETE"},
                        { "XPathValue", "/html/body/div[3]/div/div/div/div/ul/li[17]/a"},
                        { "ClassName", "mHpOPVfqw6mJrte1H3Xp" }
                    };
                }
            }

        }
    }
}
