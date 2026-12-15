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
        private By CreateCustomExerciseLocator = By.XPath("//button[text()='Create custom exercise ']");

        LabelElement CustomExercisesLabel => new LabelElement(CustomExercisesLabelLocator);
        ButtonElement CreateCustomExerciseButton => new ButtonElement(CreateCustomExerciseLocator);

        public bool IsCustomExercisesLabelDisplayed()
        {
            return CustomExercisesLabel.IsElementDisplayed();
        }

        public void ClickCreateCustomExerciseButton()
        {
            CreateCustomExerciseButton.ClickElement();
        }
    }
}
