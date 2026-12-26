using JefitTests.SeleniumFramework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace JefitTests.Utils
{
    public class WaitUtils
    {
        private const int DefaultTimeoutSeconds = 10;

        /// Ждет, пока элемент появится в DOM и станет видимым.
        public static IWebElement WaitForVisible(BaseElement element, int timeoutSeconds = DefaultTimeoutSeconds)
        {
            var wait = new WebDriverWait(element.Driver, TimeSpan.FromSeconds(timeoutSeconds));
            return wait.Until(ExpectedConditions.ElementIsVisible(element.Locator));
        }

        /// Ждет, пока элемент станет видимым и доступным для клика.
        public static IWebElement WaitForClickable(BaseElement element, int timeoutSeconds = DefaultTimeoutSeconds)
        {
            var wait = new WebDriverWait(element.Driver, TimeSpan.FromSeconds(timeoutSeconds));
            return wait.Until(ExpectedConditions.ElementToBeClickable(element.Locator));
        }

        /// Ждет, пока элемент появится в DOM (даже если он скрыт).
        public static IWebElement WaitForExists(BaseElement element, int timeoutSeconds = DefaultTimeoutSeconds)
        {
            var wait = new WebDriverWait(element.Driver, TimeSpan.FromSeconds(timeoutSeconds));
            return wait.Until(ExpectedConditions.ElementExists(element.Locator));
        }

        /// Ждет, пока элемент исчезнет со страницы или станет невидимым.
        public static bool WaitForInvisible(BaseElement element, int timeoutSeconds = DefaultTimeoutSeconds)
        {
            var wait = new WebDriverWait(element.Driver, TimeSpan.FromSeconds(timeoutSeconds));
            return wait.Until(ExpectedConditions.InvisibilityOfElementLocated(element.Locator));
        }

        /// Ждет появления определенного текста внутри элемента.
        public static bool WaitForText(BaseElement element, string text, int timeoutSeconds = DefaultTimeoutSeconds)
        {
            var wait = new WebDriverWait(element.Driver, TimeSpan.FromSeconds(timeoutSeconds));
            return wait.Until(ExpectedConditions.TextToBePresentInElementLocated(element.Locator, text));
        }
    }
}
