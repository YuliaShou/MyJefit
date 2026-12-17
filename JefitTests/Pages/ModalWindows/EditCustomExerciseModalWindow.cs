using JefitTests.SeleniumFramework;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JefitTests.Pages.ModalWindows
{
    public class EditCustomExerciseModalWindow
    {
        private By EditCustomExerciseLabelLocator = By.XPath("//h2[normalize-space()='Edit Custom Exercise']");

        private By TitleExerciseFieldLocator = By.XPath("//input[@placeholder='Add an Exercise Title']");
        private By SaveExerciseButtonLocator = By.XPath("//button[text()='Save Exercise']");

        LabelElement EditCustomExerciseLabel => new LabelElement(EditCustomExerciseLabelLocator);
        FieldElement TitleExerciseField => new FieldElement(TitleExerciseFieldLocator);
        ButtonElement SaveExerciseButton => new ButtonElement(SaveExerciseButtonLocator);

        public bool IsEditCustomExerciseLabelDisplayed()
        {
            return EditCustomExerciseLabel.IsElementDisplayed();
        }

        public void EditTitleExerciseField(string newTitle)
        {
            TitleExerciseField.SetUpTextWithClear(newTitle);
        }

        public void ClickSaveExerciseButton()
        {
            SaveExerciseButton.ClickElement();
        }
    }
}
