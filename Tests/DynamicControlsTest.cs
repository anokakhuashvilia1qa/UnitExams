using NUnit.Framework;
using Unit3TestCases.Pages;
using UnitExams.Pages;
using Allure.Net.Commons;
using Allure.Net.Commons.Attributes;

namespace Unit3TestCases.Tests
{
    internal class DynamicControlsTest : BaseTest
    {
        [Test]
        [AllureSeverity(SeverityLevel.minor)]
        [AllureLink("https://the-internet.herokuapp.com/dynamic_controls")]
        [AllureSuite("Contols Tests")]
        public void DynamicControls()
        {
            MainPage mainPage = new MainPage();
            DynamicControlsPage dynamicControlsPage = mainPage.OpenDynamicControlsPage();

            dynamicControlsPage.ClickEnableButton();
            dynamicControlsPage.WaitForEnabledMessage();
            Assert.That(
                dynamicControlsPage.GetEnabledText(), Does.Contain("It's enabled!"));

            dynamicControlsPage.TypeInInputField();
            Assert.That(
                dynamicControlsPage.GetInputValue(), Does.Contain("Enabled"));
        }
    }
}
