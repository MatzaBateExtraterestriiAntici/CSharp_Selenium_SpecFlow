using System.Collections.Generic;

namespace TestAD_CSharp_Selenium_Spec_Flow.PageObjects.Repositories
{
    class LoginPageRepository
    {
        /// <summary>
        /// Controls related to the Home page of the application (user not logged in)
        /// </summary>
        public class HomePage
        {
            public Dictionary<string, string> AlreadyHaveAnAccountLink
            {
                get
                {
                    return new Dictionary<string, string>(){
                        { "AutomationID", ""},
                        { "Name", ""},
                        { "Value", ""},
                        { "XPathValue", "//*[@class='login-cta']/a"},
                        { "ClassName", "" }
                    };
                }
            }
        }

        /// <summary>
        /// Controls related to the login area of the application
        /// </summary>
        public class UserLogin
        {
            public Dictionary<string, string> UserInputBox
            {
                get
                {
                    return new Dictionary<string, string>(){
                        { "AutomationID", "username"},
                        { "Name", "username"},
                        { "Value", "Email address or username"},
                        { "XPathValue", "//*[@id='username']"},
                        { "ClassName", "TextInput TextInput_large" }
                    };
                }
            }

            public Dictionary<string, string> ContinueButton
            {
                get
                {
                    return new Dictionary<string, string>(){
                        { "AutomationID", "loginButton"},
                        { "Name", "evaluateUsername"},
                        { "Value", "Continue"},
                        { "XPathValue", "//*[@id='username']"},
                        { "ClassName", "Btn Btn_emph Btn_super" }
                    };
                }
            }

            public Dictionary<string, string> ImproperUserErrorMessage
            {
                get
                {
                    return new Dictionary<string, string>(){
                        { "AutomationID", "responseMessage"},
                        { "Name", ""},
                        { "Value", "There is no account for the username or email you entered."},
                        { "XPathValue", "//*[@id='responseMessage']"},
                        { "ClassName", "PullableText error-status" }
                    };
                }
            }

            public Dictionary<string, string> PasswordInputBox
            {
                get
                {
                    return new Dictionary<string, string>(){
                        { "AutomationID", "password"},
                        { "Name", "password"},
                        { "Value", "Password"},
                        { "XPathValue", "//*[@id='responseMessage']"},
                        { "ClassName", "TextInput TextInput_large" }
                    };
                }
            }

            public Dictionary<string, string> SignInButton
            {
                get
                {
                    return new Dictionary<string, string>(){
                        { "AutomationID", "loginButton"},
                        { "Name", "login"},
                        { "Value", "Sign in"},
                        { "XPathValue", "//*[@id='loginButton']"},
                        { "ClassName", "Btn Btn_emph Btn_super" }
                    };
                }
            }
        }
    }
}
