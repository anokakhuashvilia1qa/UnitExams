using Allure.Net.Commons;
using Allure.Net.Commons.Attributes;
using NUnit.Framework;
using Unit3TestCases.Pages;
using UnitExams.Pages;

namespace Unit3TestCases.Tests
{
    internal class MultipleeWindowsTest : BaseTest
    {
        [Test]
        [AllureSeverity(SeverityLevel.normal)]
        [AllureLink("https://the-internet.herokuapp.com/windows")]
        [AllureSuite("Browser Tests")]
        public void MultipleeWindows()
        {
            MainPage mainPage = new MainPage();
            MultipleWindowsPage multipleeWindowsPage = mainPage.OpenMultipleWindows();
            Assert.That(multipleeWindowsPage.IsPageOpen(), Is.True, "Multiple Windows page is not opened");

            multipleeWindowsPage.ClickHereLink();
            CurrentBrowser.Driver.SwitchTo();
            Assert.That(multipleeWindowsPage.GetNewWindowText(), Does.Contain("Opening a new window"));
        }
    }
}
