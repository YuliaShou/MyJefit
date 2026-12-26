using JefitTests.Pages;
using JefitTests.Pages.ModalWindows;

namespace JefitTests.Tests.cs
{
    public class CreateAndEditCustomExerciseTest : BaseTest
    {
        StartPage startPage = new StartPage();
        LoginPage loginPage = new LoginPage();
        MyCirclePage myCirclePage = new MyCirclePage();
        WelcomeModalWindow welcomeModalWindow = new WelcomeModalWindow();
        ExercisesPage exercisesPage = new ExercisesPage();
        CreateCustomExerciseModalWindow createCustomExerciseModalWindow = new CreateCustomExerciseModalWindow();
        CookieBannerModalWindow cookieBannerModalWindow = new CookieBannerModalWindow();
        EditCustomExerciseModalWindow editCustomExerciseModalWindow = new EditCustomExerciseModalWindow();

        [Test]
        public void CreateAndEditCustomExercise()
        {
            startPage.ClickLoginButton();
            string textFromLoginPageLabel = loginPage.GetTextFromLoginPageLabel();
            string expectedText = "Log In";
            Assert.AreEqual(expectedText, textFromLoginPageLabel, "Text are not Equal");
            loginPage.FillLoginField("yulemona7@gmail.com");
            loginPage.FillPasswordField("Yulia12345678!");
            loginPage.ClickLoginButton();
            Assert.IsTrue(myCirclePage.IsMyCircleLabelDisplayed(), "MyCircleLabel is not displayed");
            if (welcomeModalWindow.IsWelcomeLabelDisplayed())
            {
                welcomeModalWindow.ClickContinueButton();
            }

            if (cookieBannerModalWindow.IsCookieBannerDisplayed())
            {
                cookieBannerModalWindow.CloseCookieBanner();
                Assert.IsTrue(cookieBannerModalWindow.IsCookieBannerNotDisplayed(), "Cookie banner did not close");
            }
            myCirclePage.ClickExercisesButton();
            Assert.IsTrue(exercisesPage.IsCustomExercisesLabelDisplayed(), "CustomExercisesLabel is not displayed");
            exercisesPage.ClickCreateCustomExerciseButton();
            Assert.IsTrue(createCustomExerciseModalWindow.IsCreateCustomExerciseFormLabelDisplayed(), "CreateCustomExerciseFormLabel is not displayed");
            createCustomExerciseModalWindow.FillExerciseTitleField("Test Exercise");
            createCustomExerciseModalWindow.SelectMuscleGroup("Biceps");
            createCustomExerciseModalWindow.SelectRecordingType("Cardio");
            createCustomExerciseModalWindow.SelectEquipment("Tricep Rope");
            createCustomExerciseModalWindow.FillExerciseInstructionField("Test Instruction");
            createCustomExerciseModalWindow.ClickSaveExerciseButton();
            Assert.IsTrue(exercisesPage.IsCustomExercisesLabelDisplayed(), "CustomExercisesLabel is not displayed");
            Assert.IsTrue(exercisesPage.IsTestExerciseLabelDisplayed(), "Test Exercise is not displayed");
            exercisesPage.ClickThreeDotsMenuButton();
            exercisesPage.ClickEditExerciseButton();
            Assert.IsTrue(editCustomExerciseModalWindow.IsEditCustomExerciseLabelDisplayed(), "Edit Custom Exercise is not displayed");
            editCustomExerciseModalWindow.EditTitleExerciseField("Edited Exercise");
            editCustomExerciseModalWindow.ClickSaveExerciseButton();
            exercisesPage.IsEditedExerciseLabelDisplayed();
        }

        [TearDown]
        public void CleanUpExercise()
        {
            if (exercisesPage.IsEditedExerciseLabelDisplayed())
            {
                exercisesPage.DeleteEditedExercise();
            }
        }
    }
}
