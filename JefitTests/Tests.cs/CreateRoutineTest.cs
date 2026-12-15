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
        CreateYourCustomRoutineModalWindow createYourCustomRoutineModalWindow = new CreateYourCustomRoutineModalWindow();
        AreYouSureYouWantToDeleteRoutineModalWindow areYouSureYouWantToDeleteRoutineModalWindow = new AreYouSureYouWantToDeleteRoutineModalWindow();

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
            Thread.Sleep(10000);
            if (createYourCustomRoutineModalWindow.IsCreateYourCustomRoutineModalWindowDisplayed())
            {
                createYourCustomRoutineModalWindow.CloseCreateYourCustomRoutineModalWindow();
            }
            Assert.IsTrue(routineBuilderFormPage.IsRoutineBuilderLabelDisplayed());
            routineBuilderFormPage.FillRoutineNameField("Routine for Monday");
            Assert.IsTrue(routineBuilderFormPage.IsRoutineBuilderLabelDisplayed());
            routineBuilderFormPage.FillRoutineNameField("Routine for Monday");
            routineBuilderFormPage.ClickSaveButton();
            Assert.IsTrue(workoutsPage.IsMyPlansLabelDisplayed(), "MyPlansLabel is not displayaed");
            Assert.IsTrue(workoutsPage.IsRoutineForMondayDisplayed(), "RoutineForMondayLabel is not Displayed");
            workoutsPage.ClickThreeDotsButton();
            workoutsPage.ClickDeleteButton();
            areYouSureYouWantToDeleteRoutineModalWindow.IsAreYouSureYouWantToDeleteRoutineForMondayLabelDisplayed();
            areYouSureYouWantToDeleteRoutineModalWindow.ClickDeleteButton();
            Thread.Sleep(10000);
            Assert.IsTrue(workoutsPage.IsRoutineForMondayNotDisplayed(), "Routine for Monday still displayed");
            Thread.Sleep(10000);
        }
    }
}
