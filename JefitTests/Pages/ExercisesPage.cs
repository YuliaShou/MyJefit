using JefitTests.SeleniumFramework;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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

        LabelElement CustomExercisesLabel => new LabelElement(CustomExercisesLabelLocator);
        ButtonElement CreateCustomExerciseButton => new ButtonElement(CreateCustomExerciseLocator);
        LabelElement TestExerciseLabel => new LabelElement(TestExerciseLabelLocator);
        ButtonElement ThreeDotsMenuButton => new ButtonElement(ThreeDotsMenuButtonLocator);
        ButtonElement EditExerciseButton => new ButtonElement(EditExerciseButtonLocator);
        LabelElement EditedExerciseLabel => new LabelElement(EditedExerciseLabelLocator);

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
    }
}
