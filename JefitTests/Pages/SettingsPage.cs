using JefitTests.SeleniumFramework;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JefitTests.Pages
{
    public class SettingsPage: BasePage
    {
        private By AccountTypeLocator = By.XPath("//dt[text()='Account Type']");
        private By ProfileButtonLocator = By.XPath("//button[text()='Profile']");

        LabelElement AccountLabel => new LabelElement(AccountTypeLocator);
        ButtonElement ProfileButton => new ButtonElement(ProfileButtonLocator);

        public bool IsAccountLabelDisplayed()
        {
            return AccountLabel.IsElementDisplayed();
        }

        public void ClickProfileButton()
        {
            ProfileButton.ClickElement();
        }
    }
}
