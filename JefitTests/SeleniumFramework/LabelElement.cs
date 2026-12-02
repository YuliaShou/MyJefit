using OpenQA.Selenium;

namespace JefitTests.SeleniumFramework
{
    public class LabelElement : BaseElement
    {
        public LabelElement(By locator, int timeOutSeconds = 10) : base(locator, timeOutSeconds) { }
    }
}
