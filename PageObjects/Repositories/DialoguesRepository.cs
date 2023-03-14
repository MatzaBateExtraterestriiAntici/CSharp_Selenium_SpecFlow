using System.Collections.Generic;

namespace TestAD_CSharp_Selenium_Spec_Flow.PageObjects.Repositories
{
    class DialoguesRepository
    {
        public class LogoutConfigDialog
        {
            public Dictionary<string, string> Container
            {
                get
                {
                    return new Dictionary<string, string>(){
                        { "AutomationID", "qa-LOGOUT_CONFIRM_DIALOG"},
                        { "XPathValue", "/html/body/div[5]/div/div/div"},
                        { "ClassName", "" }
                    };
                }
            }

            public Dictionary<string, string> ExitWithoutSyncButton
            {
                get
                {
                    return new Dictionary<string, string>(){
                        { "AutomationID", "qa-LOGOUT_CONFIRM_DIALOG_CANCEL"},
                        { "XPathValue", "/html/body/div[5]/div/div/div/div/div[2]/div/button[1]"},
                        { "ClassName", "WhVICJ5_kT1lyNadoZlN pmVpqWLr1HpA5Kgqq8lT Rti_DJABJv1kk82yLKdZ WhVICJ5_kT1lyNadoZlN" }
                    };
                }
            }

            public Dictionary<string, string> ReturnToAppButton
            {
                get
                {
                    return new Dictionary<string, string>(){
                        { "AutomationID", "qa-LOGOUT_CONFIRM_DIALOG_SUBMIT"},
                        { "XPathValue", "/html/body/div[5]/div/div/div/div/div[2]/div/button[2]"},
                        { "ClassName", "WhVICJ5_kT1lyNadoZlN qz4CB3tbcgejTo5BaJ9z fU1ZNsTYRz6VXW8JTnht WhVICJ5_kT1lyNadoZlN" }
                    };
                }
            }
        }
    }
}
