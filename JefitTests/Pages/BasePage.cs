using JefitTests.Utils;
using OpenQA.Selenium;

namespace JefitTests.Pages
{
    public abstract class BasePage
    {
        public IWebDriver driver => BrowserUtils.Driver;
    }
}