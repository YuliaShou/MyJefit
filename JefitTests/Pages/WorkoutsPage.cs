using JefitTests.SeleniumFramework;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JefitTests.Pages
{
    public class WorkoutsPage : BasePage
    {
        private By MyPlansLabelLocator = By.XPath("//a[text()='My Plans']");
        private By CreatePlanButtonLocator = By.XPath("//button[text()='Create Plan']");

        LabelElement MyPlansLabel => new LabelElement(MyPlansLabelLocator);
        ButtonElement CreatePlanButton => new ButtonElement(CreatePlanButtonLocator);

        public bool IsMyPlansLabelDisplayed()
        {
            return MyPlansLabel.IsElementDisplayed();
        }

        public void ClickCreatePlanButton()
        {
            CreatePlanButton.ClickElement();
        }
        
    }
}
