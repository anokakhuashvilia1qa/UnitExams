using NUnit.Framework;
using Unit3TestCases.Pages;
using UnitExams.Pages;
using Allure.Net.Commons;
using Allure.NUnit.Attributes;

namespace Unit3TestCases.Tests
{
    internal class FileDownloadTest : BaseTest
    {
        [Test]
        [Ignore("Temporary skip")]
        [AllureSeverity(SeverityLevel.blocker)]
        [AllureLink("https://the-internet.herokuapp.com/download")]
        [AllureSuite("Files Tests")]

        public void ShouldDownloadTheFile()
        {
            MainPage mainPage = new MainPage();
            FileDownloadPage fileDownloadPage = mainPage.OpenFileDownload();

            fileDownloadPage.DownloadTestTextFile();
            string downloadedFilePath = Path.Combine(
                @"C:\Users\a.kakhuashvili\Downloads",
                "test.txt");
            Assert.That(
                File.Exists(downloadedFilePath), Is.True, "The sample.txt file was not downloaded");
        }
    }
}
