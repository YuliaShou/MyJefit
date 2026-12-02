using JefitTests.Pages;
using JefitTests.Utils;

namespace JefitTests.Tests
{
    public class BaseTest
    {
        StartPage startPage = new StartPage();

        [SetUp]
        public void Setup()
        {
            startPage.OpenStartPage();
        }

        [TearDown]
        public void TearDown()
        {
            BrowserUtils.Quit();
        }
    }
}

