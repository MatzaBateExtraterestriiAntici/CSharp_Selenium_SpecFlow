using System;
using System.IO;
using OpenQA.Selenium;
using System.Diagnostics;
using OpenQA.Selenium.Support.Extensions;

namespace TestAD_CSharp_Selenium_Spec_Flow.Framework
{
    /// <summary>
    /// Class that contains Custom Waiting periods until elements exist or are visible using different locator strategies.
    /// </summary>
    public class CustomWaitForElements
    {

        /// <summary>
        /// Helper method to ensure the script waits until a certain element can be found using the AutomationID locator value
        /// </summary>
        /// <param name="driver">IWebDriver to use</param>
        /// <param name="automationId">Locator value to search for</param>
        /// <param name="timeSpan">TimeSpan to wait for until the element is found</param>
        /// <returns>The found IWebElement</returns>
        public IWebElement WaitForElementToExistByAutomationId(IWebDriver driver, string automationId, TimeSpan? timeSpan = null, bool softAssert = true)
        {
            if (timeSpan == null) { timeSpan = TimeSpan.FromSeconds(5); }
            IWebElement? found = null;
            Stopwatch watch = new Stopwatch();
            watch.Start();
            do
            {
                try
                {
                    found = driver.FindElement(By.Id(automationId));
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                    driver.TakeScreenshot().SaveAsFile(Path.Combine("..", "..", "TestResults", DateTime.Now.ToString(@"dd.MM.yyyy - HH_mm_ss.png")), ScreenshotImageFormat.Png);
                }
            } while (found == null && watch.ElapsedMilliseconds < timeSpan.Value.TotalMilliseconds);
            if (!softAssert && found == null)
                throw new NotFoundException(string.Format("FAILED --- The element was not found searching using the locator: {0} (automationId)", automationId));
            return found;
        }

        /// <summary>
        /// Helper method to ensure the script waits until a certain element can be found using the AutomationID locator value with interval pooling
        /// </summary>
        /// <param name="driver">IWebDriver to use</param>
        /// <param name="automationId">Locator value to search for</param>
        /// <param name="timeSpan">TimeSpan to wait for until the element is found</param>
        /// <param name="interval">The interval time (miliseconds) to perform the search for the element</param>
        /// <returns>The found IWebElement</returns>
        public IWebElement WaitForElementToExistByAutomationId(IWebDriver driver, string automationId, TimeSpan timeSpan, int? interval = null, bool softAssert = true)
        {
            if (interval == null) { interval = 2500; }
            IWebElement? found = null;
            
            Stopwatch watch = new Stopwatch();
            watch.Start();
            do
            {
                try
                {
                    found = driver.FindElement(By.Id(automationId));
                    System.Threading.Thread.Sleep(interval.Value);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                    driver.TakeScreenshot().SaveAsFile(Path.Combine("..", "..", "TestResults", DateTime.Now.ToString(@"dd.MM.yyyy - HH_mm_ss.png")), ScreenshotImageFormat.Png);
                }
            } while (found == null && watch.ElapsedMilliseconds < timeSpan.TotalMilliseconds);
            if (!softAssert && found == null)
                throw new NotFoundException(string.Format("FAILED --- The element was not found searching using the locator: {0} (automationId)", automationId));
            return found;
        }

        /// <summary>
        /// Helper method to ensure the script waits until a certain element can be found and is displayed using the AutomationID locator value
        /// </summary>
        /// <param name="driver">IWebDriver to use</param>
        /// <param name="automationId">Locator value to search for</param>
        /// <param name="timeSpan">TimeSpan to wait for until the element is found</param>
        /// <returns>The found IWebElement</returns>
        public IWebElement WaitForElementToBeDisplayedByAutomationId(IWebDriver driver, string automationId, TimeSpan? timeSpan = null, bool softAssert = true)
        {
            if (timeSpan == null) { timeSpan = TimeSpan.FromSeconds(5); }
            IWebElement? found = null;
            
            Stopwatch watch = new Stopwatch();
            watch.Start();
            do
            {
                try
                {
                    IWebElement ele = driver.FindElement(By.Id(automationId));
                    if (ele.Displayed)
                        found = ele;
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                    driver.TakeScreenshot().SaveAsFile(Path.Combine("..", "..", "TestResults", DateTime.Now.ToString(@"dd.MM.yyyy - HH_mm_ss.png")), ScreenshotImageFormat.Png);
                }
            } while (found == null && watch.ElapsedMilliseconds < timeSpan.Value.TotalMilliseconds);
            if (!softAssert && found == null)
                throw new NotFoundException(string.Format("FAILED --- The element was not found or is not displayed searching using the locator: {0} (automationId)", automationId));
            return found;
        }

        /// <summary>
        /// Helper method to ensure the script waits until a certain element found using the AutomationID locator value has a text value
        /// </summary>
        /// <param name="driver">IWebDriver to use</param>
        /// <param name="automationId">Locator value to search for</param>
        /// <param name="timeSpan">TimeSpan to wait for until the element is found</param>
        /// <returns>The found text value as a string</returns>
        public string WaitForElementToHaveTextValueByAutomationId(IWebDriver driver, string automationId, TimeSpan? timeSpan = null, bool softAssert = true)
        {
            if (timeSpan == null) { timeSpan = TimeSpan.FromSeconds(5); }
            string? found = null;

            Stopwatch watch = new Stopwatch();
            watch.Start();
            do
            {
                try
                {
                    found = driver.FindElement(By.Id(automationId)).Text;
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                    driver.TakeScreenshot().SaveAsFile(Path.Combine("..", "..", "TestResults", DateTime.Now.ToString(@"dd.MM.yyyy - HH_mm_ss.png")), ScreenshotImageFormat.Png);
                }
            } while (found == null && watch.ElapsedMilliseconds < timeSpan.Value.TotalMilliseconds);
            if (!softAssert && found == null)
                throw new NotFoundException(string.Format("FAILED --- The element was not found or does it not have a text value searching using the locator: {0} (automationId)", automationId));
            return found;
        }

        /// <summary>
        /// Helper method to ensure the script waits until a certain element can be found using the ClassName locator value 
        /// </summary>
        /// <param name="driver">IWebDriver to use</param>
        /// <param name="className">Locator value to search for</param>
        /// <param name="timeSpan">TimeSpan to wait for until the element is found</param>
        /// <returns>The found IWebElement</returns>
        public IWebElement WaitForElementToExistByClassName(IWebDriver driver, string className, TimeSpan? timeSpan = null, bool softAssert = true)
        {
            if (timeSpan == null) { timeSpan = TimeSpan.FromSeconds(10); }
            IWebElement? found = null;
            Stopwatch watch = new Stopwatch();
            watch.Start();
            do
            {
                try
                {
                    found = driver.FindElement(By.ClassName(className));
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                    driver.TakeScreenshot().SaveAsFile(Path.Combine("..", "..", "TestResults", DateTime.Now.ToString(@"dd.MM.yyyy - HH_mm_ss.png")), ScreenshotImageFormat.Png);
                }
            } while (found == null && watch.ElapsedMilliseconds < timeSpan.Value.TotalMilliseconds);
            if (!softAssert && found == null)
                throw new NotFoundException(string.Format("FAILED --- The element was not found searching using the locator: {0} (className)", className));
            return found;
        }

        /// <summary>
        /// Helper method to ensure the script waits until a certain element can be found and is displayed using the AutomationID locator value
        /// </summary>
        /// <param name="driver">IWebDriver to use</param>
        /// <param name="automationId">Locator value to search for</param>
        /// <param name="timeSpan">TimeSpan to wait for until the element is found</param>
        /// <returns>The found IWebElement</returns>
        public IWebElement WaitForElementToBeDisplayedByClassName(IWebDriver driver, string className, TimeSpan? timeSpan = null, bool softAssert = true)
        {
            if (timeSpan == null) { timeSpan = TimeSpan.FromSeconds(5); }
            IWebElement? found = null;
            Stopwatch watch = new Stopwatch();
            watch.Start();
            do
            {
                try
                {
                    IWebElement ele = driver.FindElement(By.ClassName(className));
                    if (ele.Displayed)
                        found = ele;
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                    driver.TakeScreenshot().SaveAsFile(Path.Combine("..", "..", "TestResults", DateTime.Now.ToString(@"dd.MM.yyyy - HH_mm_ss.png")), ScreenshotImageFormat.Png);
                }
            } while (found == null && watch.ElapsedMilliseconds < timeSpan.Value.TotalMilliseconds);
            if (!softAssert && found == null)
                throw new NotFoundException(string.Format("FAILED --- The element was not found or is not displayed searching using the locator: {0} (className)", className));
            return found;
        }

        /// <summary>
        /// Helper method to ensure the script waits until a certain element can be found using the XPath locator value 
        /// </summary>
        /// <param name="driver">IWebDriver to use</param>
        /// <param name="className">Locator value to search for</param>
        /// <param name="timeSpan">TimeSpan to wait for until the element is found</param>
        /// <returns>The found IWebElement</returns>
        public IWebElement WaitForElementToExistByXpath(IWebDriver driver, string xPath, TimeSpan? timeSpan = null, bool softAssert = true)
        {
            if (timeSpan == null) { timeSpan = TimeSpan.FromSeconds(10); }
            IWebElement? found = null;
            Stopwatch watch = new Stopwatch();
            watch.Start();
            do
            {
                try
                {
                    found = driver.FindElement(By.XPath(xPath));
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                    driver.TakeScreenshot().SaveAsFile(Path.Combine("..", "..", "TestResults", DateTime.Now.ToString(@"dd.MM.yyyy - HH_mm_ss.png")), ScreenshotImageFormat.Png);
                }
            } while (found == null && watch.ElapsedMilliseconds < timeSpan.Value.TotalMilliseconds);
            if (!softAssert && found == null)
                throw new NotFoundException(string.Format("FAILED --- The element was not found searching using the locator: {0} (XPath)", xPath));
            return found;
        }

        /// <summary>
        /// Helper method to ensure the script waits until a certain element can be found and is displayed using the XPath locator value
        /// </summary>
        /// <param name="driver">IWebDriver to use</param>
        /// <param name="automationId">Locator value to search for</param>
        /// <param name="timeSpan">TimeSpan to wait for until the element is found</param>
        /// <returns>The found IWebElement</returns>
        public IWebElement WaitForElementToBeDisplayedByXPath(IWebDriver driver, string xPath, TimeSpan? timeSpan = null, bool softAssert = true)
        {
            if (timeSpan == null) { timeSpan = TimeSpan.FromSeconds(5); }
            IWebElement? found = null;
            Stopwatch watch = new Stopwatch();
            watch.Start();
            do
            {
                try
                {
                    IWebElement ele = driver.FindElement(By.XPath(xPath));
                    if (ele.Displayed)
                        found = ele;
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                    driver.TakeScreenshot().SaveAsFile(Path.Combine("..", "..", "TestResults", DateTime.Now.ToString(@"dd.MM.yyyy - HH_mm_ss.png")), ScreenshotImageFormat.Png);
                }
            } while (found == null && watch.ElapsedMilliseconds < timeSpan.Value.TotalMilliseconds);
            if (!softAssert && found == null)
                throw new NotFoundException(string.Format("FAILED --- The element was not found or is not displayed searching using the locator: {0} (XPath)", xPath));
            return found;
        }
    }
}
