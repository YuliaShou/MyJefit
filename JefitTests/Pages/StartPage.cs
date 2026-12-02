using JefitTests.Utils;
using Microsoft.VisualStudio.TestPlatform.ObjectModel;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using JefitTests.Resources;
using JefitTests.SeleniumFramework;

namespace JefitTests.Pages
{
    public class StartPage:BasePage
    {
        private By TrackPlanWorkoutsPageLabelLocator = By.XPath("//h1[@data-slot='text']");
        private By GetStartedButtonLocator = By.XPath("//*[text()='Get Started']");
        private By LoginButtonLocator = By.XPath("//a[text()='Log In']");
        private By LogOutButtonLocator = By.XPath("//a[text()='Log Out']");
        private By MyJefitDropdownLocator = By.XPath("//button[normalize-space()='My Jefit']");

        LabelElement TrackPlanWorkoutsLabel => new LabelElement(TrackPlanWorkoutsPageLabelLocator);
        ButtonElement GetStartedButton => new ButtonElement(GetStartedButtonLocator);
        ButtonElement LoginButton => new ButtonElement(LoginButtonLocator);
        ButtonElement LogoutButton => new ButtonElement(LogOutButtonLocator);
        DropdownElement MyJefitDropdown => new DropdownElement(MyJefitDropdownLocator);

        public void OpenStartPage()
        {
            BrowserUtils.OpenPage(UrlConstants.StartPageUrl);
        }

        public string GetTextFromLabel1()
        {
            return TrackPlanWorkoutsLabel.GetText();
        }

        public void ClickLoginButton()
        {
            LoginButton.ClickElement();
        }

        public void ClickLogoutButton()
        {
            LogoutButton.ClickElement();
        }

        public void ClickMyJefitDropdown()
        { 
            MyJefitDropdown.ClickElement(); 
        }
    }
}
