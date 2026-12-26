using JefitTests.Utils;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace JefitTests.SeleniumFramework
{
    public class BaseElement
    {
        public IWebDriver Driver = BrowserUtils.Driver;
        public By Locator;
        protected WebDriverWait Wait;

        public BaseElement(By locator, int timeOutSeconds = 10)
        {
            Locator = locator;
            Wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(timeOutSeconds));
        }

        public IWebElement Element => Wait.Until(driver => driver.FindElement(Locator));
        public IList<IWebElement> Elements => Wait.Until(driver => driver.FindElements(Locator));
        public bool IsEnabled()
        {
            return Element.Enabled;
        }

        public bool IsElementDisplayed()
        {
            try
            {
                return Wait.Until(driver => driver.FindElement(Locator).Displayed);
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }

        public bool IsElementAbsent()
        {
            /*try
            {
                return Wait.Until(ExpectedConditions.InvisibilityOfElementLocated(Locator));
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }*/
            
        
            return WaitUtils.WaitForInvisible(this);
        
        }

        public bool IsElementNotDisplayed()
        {
            int EC = Elements.Count();
            if (EC == 0) { return true; }
            else return false;
        }

        public void ClickElement()
        {
            Wait.Until(ExpectedConditions.ElementToBeClickable(Locator)).Click();
        }

        public void SetUpTextWithClear(string text)
        {
            Element.Clear();
            Element.SendKeys(text);
        }

        public void SetUpTextWithoutClear(string text)
        {
            Element.SendKeys(text);
        }

        public string GetText()
        {
            return Element.Text;
        }

        public string? GetAttributeValue(string attributeName)
        {
            return Element.GetAttribute(attributeName);
        }

        public int GetElementsCount()
        {
            return Elements.Count;
        }

        public void SetupTextWithKeysCombination(string text)
        {
            Element.Click();
            Element.SendKeys(Keys.Control + "a");
            Element.SendKeys(text);
            Element.SendKeys(Keys.Enter);
        }
    }
}