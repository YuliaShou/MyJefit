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
            welcomeModalWindow.IsWelcomeLabelDisplayed();
            welcomeModalWindow.ClickContinueButton();
            myCirclePage.ClickExercisesButton();
            Assert.IsTrue(exercisesPage.IsCustomExercisesLabelDisplayed(), "CustomExercisesLabel is not displayed");
            exercisesPage.ClickCreateCustomExerciseButton();
            Thread.Sleep(10000);
            Assert.IsTrue(createCustomExerciseModalWindow.IsCreateCustomExerciseFormLabelDisplayed(), "CreateCustomExerciseFormLabel is not displayed");
            
        }
    }
}
