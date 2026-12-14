using JefitTests.SeleniumFramework;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JefitTests.Pages.ModalWindows;

namespace JefitTests.Pages
{
    public class RoutineBuilderFormPage : BasePage
    {
        public CreateYourCustomRoutineModalWindow customRoutineModal = new CreateYourCustomRoutineModalWindow();

        private By RoutineBuilderLabelLocator = By.XPath("//h1[text()='Routine Builder']");
        private By RoutineNameLocator = By.XPath("//input[@value='New Routine']");
        private By SaveButtonLocator = By.XPath("//a[text()='Save']");

        LabelElement RoutineBuilderLabel => new LabelElement(RoutineBuilderLabelLocator);
        FieldElement RoutineNameField => new FieldElement(RoutineNameLocator);
        ButtonElement SaveButton => new ButtonElement(SaveButtonLocator);

        public bool IsRoutineBuilderLabelDisplayed()
        {
            return RoutineBuilderLabel.IsElementDisplayed();
        }

        public bool IsCreateYourCustomRoutineModalWindowDisplayed()
        {
            return customRoutineModal.IsCreateYourCustomRoutineModalWindowDisplayed();
        }

        public void CloseCustomRoutineModalIfDisplayed()
        {
            if (IsCreateYourCustomRoutineModalWindowDisplayed())
            {
                customRoutineModal.CloseCreateYourCustomRoutineModalWindow();
            }
        }

        public void FillRoutineNameField(string routineName)
        {
            RoutineNameField.ClickElement();
            RoutineNameField.SendKeys(Keys.Control + "a");
            RoutineNameField.SendKeys(Keys.Backspace);
            RoutineNameField.SendKeys(routineName);
        }

        public void ClickSaveButton()
        {
            SaveButton.ClickElement();
        }
    }
}
