using JefitTests.SeleniumFramework;
using JefitTests.Utils;
using OpenQA.Selenium;

namespace JefitTests.Pages.ModalWindows
{
    public class CreateCustomExerciseModalWindow : BasePage
    {
        private By CreateCustomExerciseFormLocator = By.XPath("//h2[text()='Create Custom Exercise']");
        private By ExerciseTitleFieldLocator = By.XPath("//input[@placeholder='Add an Exercise Title']");
        private By MuscleGroupDropdownLocator = By.Name("muscle1");
        private By RecordingTypeDropdownLocator = By.Name("input_format");
        private By EquipmentDropdownLocator = By.XPath("//label[normalize-space()='Equipment']/following::select[1]");
        private By ExerciseInstructionLocator = By.XPath("//h2[text()='Create Custom Exercise']/following::textarea[@name='description'][1]");
        private By SaveExerciseButtonLocator = By.XPath("//button[text()='Save Exercise']");

        LabelElement CreateCustomExerciseFormLabel => new LabelElement(CreateCustomExerciseFormLocator);
        FieldElement ExerciseTitleField => new FieldElement(ExerciseTitleFieldLocator);
        DropdownElement MuscleGroupDropdown => new DropdownElement(MuscleGroupDropdownLocator);
        DropdownElement RecordingTypeDropdown => new DropdownElement(RecordingTypeDropdownLocator);
        DropdownElement EquipmentDropdown => new DropdownElement(EquipmentDropdownLocator);
        FieldElement ExerciseInstructionField => new FieldElement(ExerciseInstructionLocator);
        ButtonElement SaveExerciseButton => new ButtonElement(SaveExerciseButtonLocator);

        public bool IsCreateCustomExerciseFormLabelDisplayed()
        {
            WaitUtils.WaitForVisible(CreateCustomExerciseFormLabel);
            return CreateCustomExerciseFormLabel.IsElementDisplayed();
        }

        public void FillExerciseTitleField(string title)
        {
            ExerciseTitleField.SetUpTextWithoutClear(title);
        }

        public void SelectMuscleGroup(string muscle)
        {
            MuscleGroupDropdown.SelectByText(muscle);
        }

        public void SelectRecordingType(string recordingType)
        {
            RecordingTypeDropdown.SelectByText(recordingType);
        }

        public void SelectEquipment(string equipment)
        {
            EquipmentDropdown.SelectByText(equipment);
        }

        public void FillExerciseInstructionField(string instruction)
        {
            ExerciseInstructionField.SetUpTextWithoutClear(instruction);
        }

        public void ClickSaveExerciseButton()
        {
            IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
            js.ExecuteScript("arguments[0].click();", SaveExerciseButton.Element);
        }
    }
}
