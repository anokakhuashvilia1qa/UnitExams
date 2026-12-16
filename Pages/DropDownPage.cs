using Allure.Net.Commons.Attributes;
using Aquality.Selenium.Elements.Interfaces;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Text;
using UnitExams.Pages;

namespace Unit3TestCases.Pages
{
    internal class DropdownPage : BasePage
    {
        public DropdownPage()
            : base(By.TagName("body"), "Dropdown Page")
        {

        }
        private IComboBox dropdownField =>
            ElementFactory.GetComboBox(By.Id("dropdown"), "Dropdown Field");

        [AllureStep("Choose From The Dropdown")]
        public string ChooseFromDropdownField()
        {
            dropdownField.SelectByText("Option 1");
            return dropdownField.SelectedText;
        }
    }
}
