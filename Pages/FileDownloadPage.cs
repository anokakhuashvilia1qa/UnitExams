using Allure.Net.Commons.Attributes;
using Aquality.Selenium.Browsers;
using Aquality.Selenium.Elements.Interfaces;
using OpenQA.Selenium;
using UnitExams.Pages;


namespace Unit3TestCases.Pages
{
    internal class FileDownloadPage : BasePage
    {
        public ILink SampleTextLink =>
            ElementFactory.GetLink(By.XPath("//a[@href='download/bu-upload-test.txt']"), "Test text file link");

        public FileDownloadPage()
            : base(By.TagName("body"), "File download page")
        {
        }
        [AllureStep("Click test.txt file")]
        public void DownloadTestTextFile()
        {
            SampleTextLink.Click();
        }

    }
}
