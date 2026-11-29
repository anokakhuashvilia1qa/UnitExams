using Aquality.Selenium.Elements.Interfaces;
using OpenQA.Selenium;
using Unit3TestCases.Pages;

namespace UnitExams.Pages
{
    internal sealed class MainPage : BasePage
    {
        internal MainPage() : base(By.TagName("body"), "Main Page")
        {
        }
        private ILink MultipleWindowsLink =>
            ElementFactory.GetLink(By.XPath("//a[@href='/windows']"), "Multiple Windows Link");
        private ILink DropdownLink =>
            ElementFactory.GetLink(By.XPath("//a[@href='/dropdown']"), "Dropdown Link");
        private ILink DynamicControlsLink =>
            ElementFactory.GetLink(By.XPath("//a[@href='/dynamic_controls']"), "Dynamic Controls Link");
        private ILink FileDownloadLink =>
            ElementFactory.GetLink(By.XPath("//a[@href='/download']"), "File Download Link");
        public MultipleWindowsPage OpenMultipleWindows()
        {
            MultipleWindowsLink.Click();
            return new MultipleWindowsPage();
        }
        public DropdownPage OpenDropdown()
        {
            DropdownLink.Click();
            return new DropdownPage();
        }
        public DynamicControlsPage OpenDynamicControlsPage()
        {
            DynamicControlsLink.Click();
            return new DynamicControlsPage();
        }
        public FileDownloadPage OpenFileDownload()
        {
            FileDownloadLink.Click();
            return new FileDownloadPage();
        }
    }
}
