using System;

namespace TestAD_CSharp_Selenium_Spec_Flow.Utilities
{
    class OtherUtils
    {
        /// <summary>
        /// Return a random number between two user selected values.
        /// </summary>
        /// <param name="min">The minimum value to be used.</param>
        /// <param name="max">The maximum value to be used.</param>
        /// <returns> Return a random number between the minimum and maximum values. </returns>
        public static int IckeyShuffle(int min, int max)
        {
            return new Random().Next(min, max);
        }
    }
}
