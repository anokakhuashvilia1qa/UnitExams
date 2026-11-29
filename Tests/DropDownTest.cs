using NUnit.Framework;
using Unit3TestCases.Pages;
using UnitExams.Pages;
using Allure.Net.Commons;
using Allure.Net.Commons.Attributes;

namespace Unit3TestCases.Tests
{
    internal class DropdownTest : BaseTest
    {
        [Test]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureLink("https://the-internet.herokuapp.com/dropdown")]
        [AllureSuite("Browser Tests")]
        public void DropdownField()
        {
            MainPage mainPage = new MainPage();
            DropdownPage dropdownPage = mainPage.OpenDropdown();

            dropdownPage.ChooseFromDropdownField();

            Assert.That(
                dropdownPage.ChooseFromDropdownField(),
                Does.Contain("Option 1"));
        }
    }
}
