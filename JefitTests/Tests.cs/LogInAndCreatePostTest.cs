using JefitTests.Pages;
using JefitTests.Pages.ModalWindows;

namespace JefitTests.Tests.cs
{
    public class LogInAndCreatePostTest:BaseTest
    {
        LoginPage loginPage = new LoginPage();
        StartPage startPage = new StartPage();
        MyCirclePage myCirclePage = new MyCirclePage();
        ModalWindowOnProfilePage modalWindowOnProfilePage = new ModalWindowOnProfilePage();
        WelcomeModalWindow welcomeModalWindow = new WelcomeModalWindow();

        [Test]
        public void FillRightLoginFormAndCreatePost()
        {
            startPage.ClickLoginButton();
            string textFromLoginPageLabel = loginPage.GetTextFromLoginPageLabel();
            string expectedText = "Log In";
            Assert.AreEqual(expectedText, textFromLoginPageLabel, "Text are not Equal");
            loginPage.FillLoginField("yulemona7@gmail.com");
            loginPage.FillPasswordField("Yulia12345678!");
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
            loginPage.FillLoginField("yulemona7@gmail.com");
            loginPage.FillPasswordField("Yulia12345678!");
            loginPage.ClickLoginButton();
            Assert.IsTrue(myCirclePage.IsMyCircleLabelDisplayed());
            myCirclePage.IsProfileNameInPostDisplayed();
            myCirclePage.IsTestTextInPostDisplayed();
        }
    }
}
