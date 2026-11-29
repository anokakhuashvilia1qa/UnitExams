using Aquality.Selenium.Browsers;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace Unit3TestCases.Utils
{
    internal static class WaitUtils
    {
        public static void WaitForText(By locator, string expectedText)
        {
            WebDriverWait wait = new WebDriverWait(
                AqualityServices.Browser.Driver,
                TimeSpan.FromSeconds(10));

            wait.Until(driver =>
                driver.FindElement(locator).Text.Contains(expectedText));
        }
    }
}