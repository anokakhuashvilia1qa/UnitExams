using Allure.Net.Commons;
using Allure.Net.Commons.Attributes;
using Aquality.Selenium.Forms;
using OpenQA.Selenium;

namespace UnitExams.Pages
{
    // All page classes inherit from this class.
    // Form is an Aquality class that helps us find elements on a page.
    internal abstract class BasePage : Form
    {
        // Every page needs a locator and a name.
        // The locator tells Aquality which part of the page represents the page.
        protected BasePage(By locator, string name)
            : base(locator, name)
        {
        }
        [AllureStep("Page is Opened")]
        public bool IsPageOpen()
        {
            return State.IsDisplayed;
        }
    }
}
