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
        private By RoutineForMondayLocator = By.XPath("//p[text()='Routine for Monday']");
        private By ThreeDotsButtonLocator = By.XPath("//button[text()='...']");
        private By DeleteButtonLocator = By.XPath("//div[text()='Delete']");

        LabelElement MyPlansLabel => new LabelElement(MyPlansLabelLocator);
        ButtonElement CreatePlanButton => new ButtonElement(CreatePlanButtonLocator);
        LabelElement RoutineForMondayLabel => new LabelElement(RoutineForMondayLocator);
        ButtonElement ThreeDotsButton => new ButtonElement(ThreeDotsButtonLocator);
        ButtonElement DeleteButton => new ButtonElement(DeleteButtonLocator);

        public bool IsMyPlansLabelDisplayed()
        {
            return MyPlansLabel.IsElementDisplayed();
        }

        public void ClickCreatePlanButton()
        {
            CreatePlanButton.ClickElement();
        }

        public bool IsRoutineForMondayDisplayed()
        {
            return RoutineForMondayLabel.IsElementDisplayed();
        }

        public void ClickThreeDotsButton()
        {
            ThreeDotsButton.ClickElement();
        }

        public void ClickDeleteButton()
        {
            DeleteButton.ClickElement();
        }

        public bool IsRoutineForMondayNotDisplayed()
        {
            return RoutineForMondayLabel.IsElementNotDisplayed();
        }
    }
}
