using JefitTests.Pages;
using JefitTests.Pages.ModalWindows;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JefitTests.Tests.cs
{
    public class CreateRoutineTest : BaseTest
    {
        StartPage startPage = new StartPage();
        LoginPage loginPage = new LoginPage();
        MyCirclePage myCirclePage = new MyCirclePage();
        WorkoutsPage workoutsPage = new WorkoutsPage();
        WelcomeModalWindow welcomeModalWindow = new WelcomeModalWindow();
        RoutineBuilderFormPage routineBuilderFormPage = new RoutineBuilderFormPage();

        [TestCase("yulemona7@gmail.com", "Yulia12345678!")]
        public void LoginAndCreateRoutine(string userName, string password)
        {
            startPage.ClickLoginButton();
            string textFromLoginPageLabel = loginPage.GetTextFromLoginPageLabel();
            string expectedText = "Log In";
            Assert.AreEqual(expectedText, textFromLoginPageLabel, "Text are not Equal");
            loginPage.FillLoginField(userName);
            loginPage.FillPasswordField(password);
            loginPage.ClickLoginButton();
            Assert.IsTrue(myCirclePage.IsMyCircleLabelDisplayed());
            welcomeModalWindow.IsWelcomeLabelDisplayed();
            welcomeModalWindow.ClickContinueButton();
            myCirclePage.ClickWorkoutsButton();
            Assert.IsTrue(workoutsPage.IsMyPlansLabelDisplayed(),"MyPlansLabel is not displayaed");
            workoutsPage.ClickCreatePlanButton();
            Assert.IsTrue(routineBuilderFormPage.IsRoutineBuilderLabelDisplayed());
            routineBuilderFormPage.FillRoutineNameField("Routine for Monday");
        }
    }
}
