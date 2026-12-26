using JefitTests.SeleniumFramework;
using OpenQA.Selenium;

namespace JefitTests.Pages
{
    public class MyCirclePage : BasePage
    {
        private By MyCircleLocator = By.XPath("//a[text()='My Circle']");
        private By CreatePostButtonLocator = By.XPath("//*[contains(text(), 'Create Post')]");
        private By ProfileNameLocator = By.XPath("//p[text()='nkXC024D054ieUr6']");
        private By TestTextInPostLocator = By.XPath("//p[text()='test']");
        private By JefitLogoButtonLocator = By.XPath("//a[normalize-space()='Jefit']");
        private By WorkoutsButtonLocator = By.XPath("//p[text()='Workouts']");
        private By ExercisesButtonLocator = By.XPath("//p[text()='Exercises']");
        private By SettingsButtonLocator = By.XPath("//p[text()='Settings']");
        private By CommentButtonLocator = By.XPath("//button[text()='Comment']");
        private By CommentFieldLocator = By.XPath("//textarea[@placeholder='Write a comment']");
        private By SendButtonLocator = By.XPath("//button[text()='Send']");
        private By TestCommentLocator = By.XPath("//p[text()='Test Comment']");
        
        LabelElement MyCircleLabel => new LabelElement(MyCircleLocator);
        ButtonElement CreatePostButton => new ButtonElement(CreatePostButtonLocator);
        LabelElement ProfileNameLabel => new LabelElement(ProfileNameLocator);
        LabelElement TestTextInPostLabel => new LabelElement(TestTextInPostLocator);
        ButtonElement JefitButton => new ButtonElement(JefitLogoButtonLocator);
        ButtonElement WorkoutsButton => new ButtonElement(WorkoutsButtonLocator);
        ButtonElement ExercisesButton => new ButtonElement(ExercisesButtonLocator);
        ButtonElement SettingsButton => new ButtonElement(SettingsButtonLocator);
        ButtonElement CommentButton => new ButtonElement(CommentButtonLocator);
        FieldElement CommentField => new FieldElement(CommentFieldLocator);
        ButtonElement SendButton => new ButtonElement(SendButtonLocator);
        LabelElement TestCommentLabel => new LabelElement(TestCommentLocator);

        public bool IsMyCircleLabelDisplayed()
        {
            return MyCircleLabel.IsElementDisplayed();
        }

        public void ClickCreatePostButton()
        {
            IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
            js.ExecuteScript("arguments[0].click();", CreatePostButton.Element);
        }

        public bool IsProfileNameInPostDisplayed()
        {
            return ProfileNameLabel.IsElementDisplayed();
        }

        public bool IsTestTextInPostDisplayed()
        {
            return TestTextInPostLabel.IsElementDisplayed();
        }

        public void ClickJefitButton()
        {
            JefitButton.ClickElement();
        }

        public void ClickWorkoutsButton()
        {
            WorkoutsButton.ClickElement();
        }

        public void ClickExercisesButton()
        {
            ExercisesButton.ClickElement();
        }

        public void ClickSettingsButton()
        {
            SettingsButton.ClickElement();
        }

        public void ClickCommentButton()
        {
            CommentButton.ClickElement();
        }

        public void FillCommentField(string comment)
        {
            CommentField.SetUpTextWithoutClear(comment); 
        }

        public void ClickSendButton()
        { 
            SendButton.ClickElement();
        }

        public bool IsTestCommentLabelDisplayed() 
        { 
            return TestCommentLabel.IsElementDisplayed();
        }
    }
}
