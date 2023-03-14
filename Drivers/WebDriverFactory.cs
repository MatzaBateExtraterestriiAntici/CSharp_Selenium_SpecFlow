using System;
using System.IO;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.IE;

namespace TestAD_CSharp_Selenium_Spec_Flow.Drivers
{
    public class WebDriverFactory
    {
        public IWebDriver CreateDriver()
        {
            string browser = File.ReadAllText(Path.Combine(Environment.CurrentDirectory, "Configurations\\browser.to.be.used")); 

            switch (browser.ToUpperInvariant())
            {
                case "CHROME":
                    return new ChromeDriver();
                case "FIREFOX":
                    return new FirefoxDriver();
                case "EDGE":
                    return new EdgeDriver();
                case "IE":
                    return new InternetExplorerDriver(); // Does not currently work - not really a priority.
                default:
                    throw new ArgumentException($"The browser version '{browser}' cannot be used !!!");
            }
        }
    }
}
