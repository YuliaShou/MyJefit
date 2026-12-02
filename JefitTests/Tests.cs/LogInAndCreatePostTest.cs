using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JefitTests.Pages;
using JefitTests.Pages.ModalWindows;
using JefitTests.SeleniumFramework;
using OpenQA.Selenium;

namespace JefitTests.Tests.cs
{
    public class LogInAndCreatePostTest:BaseTest
    {
        LoginPage loginPage = new LoginPage();
        StartPage startPage = new StartPage();
        MyCirclePage myCirclePage = new MyCirclePage();
        ModalWindowOnProfilePage modalWindowOnProfilePage = new ModalWindowOnProfilePage();
        WelcomeModalWindow welcomeModalWindow = new WelcomeModalWindow();

        [TestCase("yulemona7@gmail.com", "Yulia12345678!")]
        public void FillRightLoginFormAndCreatePost(string userName, string password)
        {
            startPage.ClickLoginButton();
            string textFromLoginPageLabel = loginPage.GetTextFromLoginPageLabel();
            string expectedText = "Log In";
            Assert.AreEqual(expectedText, textFromLoginPageLabel, "Text are not Equal");
            loginPage.FillLoginField(userName);
            loginPage.FillPasswordField(password);
            loginPage.ClickLoginButton();
            Assert.IsTrue(myCirclePage.IsMyCircleLabelDisplayed());
            myCirclePage.ClickCreatePostButton();
            bool IsModalWindowmodalWindowOnProfilePageDisplayed = modalWindowOnProfilePage.IsModalWindowOnProfilePageDisplayed();
            modalWindowOnProfilePage.FillPostField("test");
            modalWindowOnProfilePage.ClickPostButton();
            myCirclePage.IsProfileNameInPostDisplayed();
            myCirclePage.IsTestTextInPostDisplayed();
            welcomeModalWindow.IsWelcomeLabelDisplayed();
            welcomeModalWindow.ClickContinueButton();
            myCirclePage.ClickJefitButton();
            startPage.ClickMyJefitDropdown();
            startPage.ClickLogoutButton();
            startPage.ClickLoginButton();
            string textFromLoginPageLabel2 = loginPage.GetTextFromLoginPageLabel();
            string expectedText2 = "Log In";
            Assert.AreEqual(expectedText, textFromLoginPageLabel, "Text are not Equal");
            loginPage.FillLoginField(userName);
            loginPage.FillPasswordField(password);
            loginPage.ClickLoginButton();
            Assert.IsTrue(myCirclePage.IsMyCircleLabelDisplayed());
            myCirclePage.IsProfileNameInPostDisplayed();
            myCirclePage.IsTestTextInPostDisplayed();
            Thread.Sleep(3000);
        }
    }
}
