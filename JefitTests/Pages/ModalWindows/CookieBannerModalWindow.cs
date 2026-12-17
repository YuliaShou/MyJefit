using JefitTests.SeleniumFramework;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JefitTests.Pages.ModalWindows
{
    public class CookieBannerModalWindow : BasePage
    {
        private By CookieBannerLocator = By.XPath("//h4[text()='We value your privacy']");
        private By AcceptButtonLocator = By.XPath("//button[text()='Accept']");

        LabelElement CookieBannerLabel => new LabelElement(CookieBannerLocator);
        ButtonElement AcceptButton => new ButtonElement(AcceptButtonLocator);

        public bool IsCookieBannerDisplayed()
        {
            try
            {
                return CookieBannerLabel.IsElementDisplayed();
            }
            catch
            {
                return false;
            }
        }

        public void CloseCookieBanner()
        {
            AcceptButton.ClickElement();
        }
    }
}
