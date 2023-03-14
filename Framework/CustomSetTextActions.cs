using System;
using System.IO;
using OpenQA.Selenium;
using System.Threading;
using OpenQA.Selenium.Support.Extensions;
using static TestAD_CSharp_Selenium_Spec_Flow.Configurations.ActionWaitTimes;

namespace TestAD_CSharp_Selenium_Spec_Flow.Framework
{
    /// <summary>
    /// Class that contains Custom Set Text Actions on elements found using different locator strategies.
    /// </summary>
    class CustomSetTextActions
    {
        private readonly CustomWaitForElements customWaitForElements = new CustomWaitForElements();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="automationId"></param>
        /// <param name="valueToSet"></param>
        /// <param name="clearInput"></param>
        /// <returns></returns>
        public string SetTextOnElementUsingAutomationID(IWebDriver driver, string automationId, string valueToSet, bool clearInput = true)
        {
            string? text = null;
            try
            {
                customWaitForElements.WaitForElementToBeDisplayedByAutomationId(driver, automationId);
                Thread.Sleep(int.Parse(WaitIntervalOnSetText));
                var input = driver.FindElement(By.Id(automationId));
                if (clearInput)
                    input.Clear();
                input.SendKeys(valueToSet);
                Thread.Sleep(int.Parse(WaitIntervalOnSetText));
                text = driver.FindElement(By.Id(automationId)).Text;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                driver.TakeScreenshot().SaveAsFile(Path.Combine("..", "..", "TestResults", DateTime.Now.ToString(@"dd.MM.yyyy - HH_mm_ss.png")), ScreenshotImageFormat.Png);
            }
            return text;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="className"></param>
        /// <param name="valueToSet"></param>
        /// <param name="clearInput"></param>
        /// <returns></returns>
        public string SetTextOnElementUsingClassName(IWebDriver driver, string className, string valueToSet, bool clearInput = true)
        {
            string? text = null;
            try
            {
                customWaitForElements.WaitForElementToBeDisplayedByClassName(driver, className);
                Thread.Sleep(int.Parse(WaitIntervalOnSetText));
                var input = driver.FindElement(By.ClassName(className));
                if (clearInput)
                    input.Clear();
                input.SendKeys(valueToSet);
                Thread.Sleep(int.Parse(WaitIntervalOnSetText));
                text = driver.FindElement(By.ClassName(className)).Text;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                driver.TakeScreenshot().SaveAsFile(Path.Combine("..", "..", "TestResults", DateTime.Now.ToString(@"dd.MM.yyyy - HH_mm_ss.png")), ScreenshotImageFormat.Png);
            }
            return text;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="xPath"></param>
        /// <param name="valueToSet"></param>
        /// <param name="clearInput"></param>
        /// <returns></returns>
        public string SetTextOnElementUsingXPath(IWebDriver driver, string xPath, string valueToSet, bool clearInput = true)
        {
            string? text = null;
            try
            {
                customWaitForElements.WaitForElementToBeDisplayedByXPath(driver, xPath);
                Thread.Sleep(int.Parse(WaitIntervalOnSetText));
                var input = driver.FindElement(By.XPath(xPath));
                if (clearInput)
                    input.Clear();
                input.SendKeys(valueToSet);
                Thread.Sleep(int.Parse(WaitIntervalOnSetText));
                text = driver.FindElement(By.XPath(xPath)).Text;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                driver.TakeScreenshot().SaveAsFile(Path.Combine("..", "..", "TestResults", DateTime.Now.ToString(@"dd.MM.yyyy - HH_mm_ss.png")), ScreenshotImageFormat.Png);
            }
            return text;
        }
    }
}
