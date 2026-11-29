using Allure.Net.Commons.Attributes;
using Aquality.Selenium.Elements.Interfaces;
using OpenQA.Selenium;
using Unit3TestCases.Utils;
using UnitExams.Pages;


namespace Unit3TestCases.Pages
{
    internal class DynamicControlsPage : BasePage
    {
        public DynamicControlsPage()
            : base(By.TagName("body"), "Dynamic Controls page")
        {
        }

        private IButton EnableButton =>
            ElementFactory.GetButton(By.XPath("//button[@onclick='swapInput()']"), "Enable Button");
        public void ClickEnableButton()
        {
            EnableButton.Click();
        }
        private ILabel EnabledText =>
            ElementFactory.GetLabel(By.Id("message"), "It's enabled message");
        private ITextBox EnabledInput =>
            ElementFactory.GetTextBox(By.XPath("//input[@type='text']"), "Enabled Input");
        [AllureStep("Wait for enabled message")]
        public void WaitForEnabledMessage()
        {
            WaitUtils.WaitForText(
                By.Id("message"),
                "It's enabled!");
        }
        [AllureStep("Get enabled text message")]
        public string GetEnabledText()
        {
            return EnabledText.GetText();
        }
        [AllureStep("Type in input field")]
        public void TypeInInputField()
        {
            EnabledInput.SendKeys("Enabled");
        }
        [AllureStep("Get input value")]
        public string GetInputValue()
        {
            return EnabledInput.Value;
        }


    }
}
