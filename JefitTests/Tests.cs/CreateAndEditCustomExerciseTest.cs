using JefitTests.Pages;
using JefitTests.Pages.ModalWindows;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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

        [TestCase("yulemona7@gmail.com", "Yulia12345678!")]
        public void CreateAndEditCustomExercise(string userName, string password)
        {
            startPage.ClickLoginButton();
            string textFromLoginPageLabel = loginPage.GetTextFromLoginPageLabel();
            string expectedText = "Log In";
            Assert.AreEqual(expectedText, textFromLoginPageLabel, "Text are not Equal");
            loginPage.FillLoginField(userName);
            loginPage.FillPasswordField(password);
            loginPage.ClickLoginButton();
            Assert.IsTrue(myCirclePage.IsMyCircleLabelDisplayed(), "MyCircleLabel is not displayed");
            if (cookieBannerModalWindow.IsCookieBannerDisplayed())
            {
                cookieBannerModalWindow.CloseCookieBanner();
            }
            welcomeModalWindow.IsWelcomeLabelDisplayed();
            welcomeModalWindow.ClickContinueButton();
            myCirclePage.ClickExercisesButton();
            Assert.IsTrue(exercisesPage.IsCustomExercisesLabelDisplayed(), "CustomExercisesLabel is not displayed");
            exercisesPage.ClickCreateCustomExerciseButton();
            Thread.Sleep(5000);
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
            Thread.Sleep(10000);
            
        }
    }
}
