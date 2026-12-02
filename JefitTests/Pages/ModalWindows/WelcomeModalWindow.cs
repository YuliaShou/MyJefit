using JefitTests.SeleniumFramework;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JefitTests.Pages.ModalWindows
{
    internal class WelcomeModalWindow : BasePage
    {
        private By WelcomeLabelModalWindowLocator = By.XPath("//h2[text()='Welcome to the new My Jefit Dashboard!']");
        private By ContinueButtonLocator = By.XPath("//button[text()='Continue']");
        LabelElement WelcomeLabel => new LabelElement(WelcomeLabelModalWindowLocator);
        ButtonElement ContinueButton => new ButtonElement(ContinueButtonLocator);

        public bool IsWelcomeLabelDisplayed() 
        { 
            return WelcomeLabel.IsElementDisplayed();
        }

        public void ClickContinueButton()
        {
            ContinueButton.ClickElement();
        }
    }
}
