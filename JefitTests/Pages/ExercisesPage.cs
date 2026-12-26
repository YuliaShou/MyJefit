using JefitTests.SeleniumFramework;
using OpenQA.Selenium;

namespace JefitTests.Pages
{
    public class ExercisesPage : BasePage
    {
        private By CustomExercisesLabelLocator = By.XPath("//a[text()='Custom Exercises']");
        private By CreateCustomExerciseLocator = By.XPath("//button[contains(normalize-space(), 'Create custom exercise')]");
        private By TestExerciseLabelLocator = By.XPath("//p[text()='Test Exercise']");
        private By ThreeDotsMenuButtonLocator = By.XPath("//p[text()='Test Exercise']/../..//button");
        private By EditExerciseButtonLocator = By.XPath("//button[@role='menuitem' and normalize-space()='Edit Exercise']");
        private By EditedExerciseLabelLocator = By.XPath("//p[text()='Edited Exercise']");
        private By EditedExerciseThreeDotsButtonLocator = By.XPath("//p[text()='Edited Exercise']/../..//button");
        private By DeleteExerciseButtonLocator = By.XPath("//button[@role='menuitem' and normalize-space()='Delete']");
        private By ConfirmDeleteButtonLocator = By.XPath("//div[@role='dialog']//button[normalize-space()='Delete']");

        LabelElement CustomExercisesLabel => new LabelElement(CustomExercisesLabelLocator);
        ButtonElement CreateCustomExerciseButton => new ButtonElement(CreateCustomExerciseLocator);
        LabelElement TestExerciseLabel => new LabelElement(TestExerciseLabelLocator);
        ButtonElement ThreeDotsMenuButton => new ButtonElement(ThreeDotsMenuButtonLocator);
        ButtonElement EditExerciseButton => new ButtonElement(EditExerciseButtonLocator);
        LabelElement EditedExerciseLabel => new LabelElement(EditedExerciseLabelLocator);
        ButtonElement EditedExerciseThreeDotsButton => new ButtonElement(EditedExerciseThreeDotsButtonLocator);
        ButtonElement DeleteExerciseButton => new ButtonElement(DeleteExerciseButtonLocator);
        ButtonElement ConfirmDeleteButton => new ButtonElement(ConfirmDeleteButtonLocator);

        public bool IsCustomExercisesLabelDisplayed()
        {
            return CustomExercisesLabel.IsElementDisplayed();
        }

        public void ClickCreateCustomExerciseButton()
        {
            CreateCustomExerciseButton.ClickElement();
        }

        public bool IsTestExerciseLabelDisplayed()
        {
            return TestExerciseLabel.IsElementDisplayed();
        }

        public void ClickThreeDotsMenuButton()
        {
            ThreeDotsMenuButton.ClickElement();
        }

        public void ClickEditExerciseButton()
        {
            EditExerciseButton.ClickElement();
        }

        public bool IsEditedExerciseLabelDisplayed()
        {
            return EditedExerciseLabel.IsElementDisplayed();
        }

        public void DeleteEditedExercise()
        {
            EditedExerciseThreeDotsButton.ClickElement();
            DeleteExerciseButton.ClickElement();
            ConfirmDeleteButton.ClickElement();
        }
    }
}
