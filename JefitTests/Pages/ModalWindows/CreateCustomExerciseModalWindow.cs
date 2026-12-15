using JefitTests.SeleniumFramework;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JefitTests.Pages.ModalWindows
{
    public class CreateCustomExerciseModalWindow : BasePage
    {
        private By CreateCustomExerciseFormLocator = By.XPath("//h2[text()='Create Custom Exercise']");

        LabelElement CreateCustomExerciseFormLabel => new LabelElement(CreateCustomExerciseFormLocator);

        public bool IsCreateCustomExerciseFormLabelDisplayed()
        {
            return CreateCustomExerciseFormLabel.IsElementDisplayed();
        }
    }
}
