using Allure.Net.Commons.Attributes;
using Aquality.Selenium.Elements.Interfaces;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Text;
using UnitExams.Pages;
namespace Unit3TestCases.Pages
{
    internal class MultipleWindowsPage : BasePage
    {
        public MultipleWindowsPage()
            : base(By.Id("content"), "Multiple Windows Page")
        {
        }
        private ILink ClickHere =>
            ElementFactory.GetLink(By.XPath("//a[@href='/windows/new']"), "Click Here link");
        private ILabel NewWindowText =>
            ElementFactory.GetLabel(By.TagName("h3"), "New Window Page");

        [AllureStep("Click Here Link")]
        public void ClickHereLink()
        {
            ClickHere.Click();
        }
        [AllureStep("Get Window Text")]
        public string GetNewWindowText()
        {
            return NewWindowText.GetText();

        }

    }
}
