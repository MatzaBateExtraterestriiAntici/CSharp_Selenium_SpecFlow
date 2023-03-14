using System;
using NUnit.Framework;

namespace TestAD_CSharp_Selenium_Spec_Flow.Framework
{
    /// <summary>
    /// Class that contains Custom Assertions, mostly used for failing the test case but not stopping the execution of the test.
    /// </summary>
    class CustomAssertions
    {
    
        /// <summary>
        /// Custom assertion method that validates that a certain statement is 'True'
        /// </summary>
        /// <param name="assert"> Statement to be verified. </param>
        /// <param name="msg"> Message to be used in case of failure. </param>
        /// <param name="softAssert"> In case the boolean 'softAssert' is set to true, upon failure 
        /// the application will simply log an error message but will not halt the test execution. </param>
        public static void CustomAssertIsTrue(bool assert, string msg, bool softAssert = true)
        {
            try
            {
                Assert.IsTrue(assert, msg);
                Console.WriteLine("'IsTrue' (statement): Assert the statement: {0} - {1}", assert, msg);
            }
            catch
            {
                if (!softAssert)
                    throw new AssertionException(string.Format("FAILED --- 'IsTrue' (statement): Assertion for the statement: {0} - {1}", assert, msg));
            }
        }
    
        /// <summary>
        /// Custom assertion method that validates that two objects have the exact same value.
        /// </summary>
        /// <param name="expectedObject"> Object that is expected. </param>
        /// <param name="foundObject"> Object that is compared to the expected one. </param>
        /// <param name="softAssert"> In case the boolean 'softAssert' is set to true, upon failure 
        /// the application will simply log an error message but will not halt the test execution. </param>
        public static void CustomAssertTwoElementsAreEqual(object expectedObject, object foundObject, bool softAssert = true)
        {
            try
            {
                Assert.AreEqual(expectedObject, foundObject, "FAILED --- 'AreEqual' (single object): Assertion for (expected:)'{0}' with (found:)'{1}'", expectedObject, foundObject);
                Console.WriteLine("'AreEqual'(single object): Assert that the proper value is used: {0}", expectedObject);
            }
            catch
            {
                if (!softAssert)
                    throw new AssertionException(string.Format("FAILED --- 'AreEqual' (single object): Assertion for (expected:)'{0}' with (found:)'{1}'", expectedObject, foundObject));
            }
        }
    }
}
