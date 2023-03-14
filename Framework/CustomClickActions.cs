using System;
using System.IO;
using OpenQA.Selenium;
using System.Threading;
using OpenQA.Selenium.Support.Extensions;
using static TestAD_CSharp_Selenium_Spec_Flow.Configurations.ActionWaitTimes;

namespace TestAD_CSharp_Selenium_Spec_Flow.Framework
{
    /// <summary>
    /// Class that contains Custom Click Actions on elements found using different locator strategies.
    /// </summary>
    class CustomClickActions
    {
        private readonly CustomWaitForElements customWaitForElements = new CustomWaitForElements();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="automationId"></param>
        /// <returns></returns>
        public IWebElement ClickElementUsingAutomationID(IWebDriver driver, string automationId)
        {
            IWebElement? found = null;
            try
            {
                customWaitForElements.WaitForElementToBeDisplayedByAutomationId(driver, automationId);
                Thread.Sleep(int.Parse(WaitIntervalOnClick));
                found = driver.FindElement(By.Id(automationId));
                found.Click();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                driver.TakeScreenshot().SaveAsFile(Path.Combine("..", "..", "TestResults", DateTime.Now.ToString(@"dd.MM.yyyy - HH_mm_ss.png")), ScreenshotImageFormat.Png);
            }
            return found;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="className"></param>
        /// <returns></returns>
        public IWebElement ClickElementUsingClassName(IWebDriver driver, string className)
        {
            IWebElement? found = null;
            try
            {
                customWaitForElements.WaitForElementToBeDisplayedByClassName(driver, className);
                Thread.Sleep(int.Parse(WaitIntervalOnClick));
                found = driver.FindElement(By.ClassName(className));
                found.Click();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                driver.TakeScreenshot().SaveAsFile(Path.Combine("..", "..", "TestResults", DateTime.Now.ToString(@"dd.MM.yyyy - HH_mm_ss.png")), ScreenshotImageFormat.Png);
            }
            return found;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="xPath"></param>
        /// <returns></returns>
        public IWebElement ClickElementUsingXPath(IWebDriver driver, string xPath)
        {
            IWebElement? found = null;
            try
            {
                customWaitForElements.WaitForElementToBeDisplayedByXPath(driver, xPath);
                Thread.Sleep(int.Parse(WaitIntervalOnClick));
                found = driver.FindElement(By.XPath(xPath));
                found.Click();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                driver.TakeScreenshot().SaveAsFile(Path.Combine("..", "..", "TestResults", DateTime.Now.ToString(@"dd.MM.yyyy - HH_mm_ss.png")), ScreenshotImageFormat.Png);
            }
            return found;
        }
    }
}
