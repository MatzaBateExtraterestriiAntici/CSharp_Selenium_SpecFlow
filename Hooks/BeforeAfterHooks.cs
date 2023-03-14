using BoDi;
using System;
using System.IO;
using OpenQA.Selenium;
using TechTalk.SpecFlow;
using OpenQA.Selenium.Support.Extensions;
using TestAD_CSharp_Selenium_Spec_Flow.Drivers;

namespace TestAD_CSharp_Selenium_Spec_Flow.Hooks
{
    [Binding]
    public class BeforeAfterHooks
    {
        
        private IWebDriver _driver;
        private static WebDriverFactory _webDriverFactory;
        private readonly IObjectContainer _objectContainer;

        public BeforeAfterHooks(IObjectContainer objectContainer)
        {
            _webDriverFactory = new WebDriverFactory();
            _objectContainer = objectContainer;
        }

        [BeforeTestRun]
        public static void BeforeTestRun()
        {
            Directory.CreateDirectory(Path.Combine("..", "..", "TestResults"));
        }

        [BeforeScenario]
        public void BeforeScenario()
        {
            _driver = _webDriverFactory.CreateDriver();
            _driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(30);
            _driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(15);
            _driver.Manage().Window.Maximize();
            _objectContainer.RegisterInstanceAs(_driver);
        }

        [AfterScenario]
        public void AfterScenario(ScenarioContext scenarioContext)
        {
            if (scenarioContext.TestError != null)
            {
                _driver.TakeScreenshot().SaveAsFile(Path.Combine("..", "..", "TestResults", DateTime.Now.ToString(@"dd.MM.yyyy - HH_mm_ss.png")), ScreenshotImageFormat.Png);
            }
            _driver?.Dispose();
        }

        [AfterTestRun]
        public static void AfterTestRun()
        {
            // code that runs after the test run
        }
    }
}
