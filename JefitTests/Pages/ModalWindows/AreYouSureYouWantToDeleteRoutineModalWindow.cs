using JefitTests.SeleniumFramework;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JefitTests.Pages.ModalWindows
{
    public class AreYouSureYouWantToDeleteRoutineModalWindow : BasePage
    {
        private By AreYouSureYouWantToDeleteRoutineForMondayLocator = By.XPath("//span[text()='Are you sure you want to delete ']");
        private By DeleteButtonLocator = By.XPath("//button[text()='Delete']");

        LabelElement AreYouSureYouWantToDeleteRoutineForMondayLabel => new LabelElement(AreYouSureYouWantToDeleteRoutineForMondayLocator);
        ButtonElement DeleteButton => new ButtonElement(DeleteButtonLocator);

        public bool IsAreYouSureYouWantToDeleteRoutineForMondayLabelDisplayed()
        {
            return AreYouSureYouWantToDeleteRoutineForMondayLabel.IsElementDisplayed();
        }

        public void ClickDeleteButton()
        {
            DeleteButton.ClickElement();
        }
    }
}
