using Allure.Net.Commons;
using Allure.Net.Commons.Attributes;
using Allure.NUnit;
using Aquality.Selenium;
using Aquality.Selenium.Browsers;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;

namespace Unit3TestCases.Tests
{
    [AllureNUnit]
    internal abstract class BaseTest
    {
        // Aquality creates and gives us the browser instance.
        protected Browser CurrentBrowser => AqualityServices.Browser;

        // SetUp runs before every test.
        [SetUp]
        [AllureBefore("Start The Test Browser")]
        public void SetUp()
        {
            CurrentBrowser.GoTo("https://the-internet.herokuapp.com/");
            CurrentBrowser.Maximize();
        }

        // TearDown runs after every test.
        [TearDown]
        [AllureAfter("Close The Test Browser")]
        public void TearDown()
        {
            if (TestContext.CurrentContext.Result.Outcome != ResultState.Success)
            {
                TakeScreenshot();
                SavePageSource();
            }

            CurrentBrowser?.Quit();
        }

        private void TakeScreenshot()
        {
            try
            {
                var screenshot = ((ITakesScreenshot)CurrentBrowser.Driver).GetScreenshot();

                var fileName = $"screenshot_{DateTime.Now:yyyyMMdd_HHmmss}.png";
                var filePath = Path.Combine(Path.GetTempPath(), fileName);

                screenshot.SaveAsFile(filePath);

                AllureApi.AddAttachment(fileName, "image/png", filePath);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to capture screenshot: {ex.Message}");
            }
        }
        private void SavePageSource()
        {
            try
            {
                var pageSource = CurrentBrowser.Driver.PageSource;
                var fileName = $"pagesource_{DateTime.Now:yyyyMMdd_HHmmss}.html";
                var filePath = Path.Combine(Path.GetTempPath(), fileName);

                File.WriteAllText(filePath, pageSource);
                AllureApi.AddAttachment(fileName, "text/html", filePath);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to save page source: {ex.Message}");
            }
        }
    }
}
