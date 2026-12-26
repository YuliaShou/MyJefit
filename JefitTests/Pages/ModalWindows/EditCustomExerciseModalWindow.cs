using JefitTests.SeleniumFramework;
using OpenQA.Selenium;

namespace JefitTests.Pages.ModalWindows
{
    public class EditCustomExerciseModalWindow:BasePage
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
            IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
            js.ExecuteScript("arguments[0].click();", SaveExerciseButton.Element);
        }
    }
}
