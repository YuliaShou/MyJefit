using JefitTests.SeleniumFramework;
using OpenQA.Selenium;

namespace JefitTests.Pages
{
    public class ProfilePage : BasePage
    {
        private By BirthdayLabelLocator = By.XPath("//div[text()='Birthday']");
        private By PhotoInputLocator = By.Name("attachment");
        private By BirthdayFieldLocator = By.XPath("//input[@placeholder='Select a date']");
        private const string GenderRadioButtonLocator = "//label[text()='{0}']/preceding-sibling::span[@role='radio']";
        private const string UnitSystemButtonLocator = "//label[contains(normalize-space(), '{0}')]";
        private const string WorkoutLevelRadioButtonLocator = "//label[normalize-space()='{0}']";
        private const string TopGoalRadioButtonLocator = "//label[text()='{0}']";

        LabelElement BirthdayLabel => new LabelElement(BirthdayLabelLocator);
        ButtonElement ChangePhotoButton => new ButtonElement(PhotoInputLocator);
        FieldElement BirthdayField => new FieldElement(BirthdayFieldLocator);
        ButtonElement GenderRadioButton(string gender) => new ButtonElement(By.XPath(String.Format(GenderRadioButtonLocator, gender)));
        ButtonElement UnitSystemButton(string unit) => new ButtonElement(By.XPath(String.Format(UnitSystemButtonLocator, unit)));
        ButtonElement WorkoutLevelButton(string level) => new ButtonElement(By.XPath(String.Format(WorkoutLevelRadioButtonLocator, level)));
        ButtonElement TopGoalRadioButton(string goal) => new ButtonElement(By.XPath(String.Format(TopGoalRadioButtonLocator, goal)));

        public bool IsBirthdayLabelDisplayed() 
        { 
            return BirthdayLabel.IsElementDisplayed();
        }

        public void UploadPicture(string filePath)
        {
            ChangePhotoButton.SetUpTextWithoutClear(filePath);
        }

        public void FillBirthdayField(string dateOfBirth)
        {
            BirthdayField.SetupTextWithKeysCombination(dateOfBirth);
        }

        public void SelectGender(string gender)
        {
            By locator = By.XPath(string.Format(GenderRadioButtonLocator, gender));
            IWebElement element = driver.FindElement(locator);
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", element);
        }

        public void SelectUnitSystem(string unit)
        {
            By locator = By.XPath(string.Format(UnitSystemButtonLocator, unit));
            IWebElement element = driver.FindElement(locator);
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", element);
        }

        public void SelectWorkoutLevel(string level)
        {
            By locator = By.XPath(string.Format(WorkoutLevelRadioButtonLocator, level));
            IWebElement element = driver.FindElement(locator);
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", element);
        }

        public void SelectTopGoal(string goal)
        {
            By locator = By.XPath(string.Format(TopGoalRadioButtonLocator, goal));
            IWebElement element = driver.FindElement(locator);
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", element);
        }

        public void ResetProfile(string defaultPhotoPath = null)
        {
            IWebElement birthdayInput = driver.FindElement(BirthdayFieldLocator);
            birthdayInput.SendKeys(Keys.Control + "a");
            birthdayInput.SendKeys(Keys.Backspace);

            SelectGender("Female");
            SelectUnitSystem("Metric");
            SelectWorkoutLevel("Intermediate");
            SelectTopGoal("Bulking");

            if (!string.IsNullOrEmpty(defaultPhotoPath) && File.Exists(defaultPhotoPath))
            {
                UploadPicture(defaultPhotoPath);
            }
        }
    }
}
