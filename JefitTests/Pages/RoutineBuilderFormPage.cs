using JefitTests.SeleniumFramework;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JefitTests.Pages
{
    public class RoutineBuilderFormPage : BasePage
    {
        private By RoutineBuilderLabelLocator = By.XPath("//h1[text()='Routine Builder']");
        private By RoutineNameLocator = By.XPath("//*[normalize-space()='Routine name']/following::input[1]");

        LabelElement RoutineBuilderLabel => new LabelElement(RoutineBuilderLabelLocator);
        FieldElement RoutineNameField => new FieldElement(RoutineNameLocator);

        public bool IsRoutineBuilderLabelDisplayed()
        {
            return RoutineBuilderLabel.IsElementDisplayed();
        }

        public void FillRoutineNameField(string routineName)
        {
            RoutineNameField.ClickElement();
            RoutineNameField.SendKeys(Keys.Control + "a");
            RoutineNameField.SendKeys(Keys.Backspace);
            RoutineNameField.SendKeys(routineName);
        }
    }
}
