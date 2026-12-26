using JefitTests.Pages;
using JefitTests.Pages.ModalWindows;

namespace JefitTests.Tests.cs
{
    public class AddCommentTest : BaseTest
    {
        StartPage startPage = new StartPage();
        LoginPage loginPage = new LoginPage();
        MyCirclePage myCirclePage = new MyCirclePage();
        WelcomeModalWindow welcomeModalWindow = new WelcomeModalWindow();
        CookieBannerModalWindow cookieBannerModalWindow = new CookieBannerModalWindow();

        [Test]
        public void AddComment()
        {
            startPage.ClickLoginButton();
            string textFromLoginPageLabel = loginPage.GetTextFromLoginPageLabel();
            string expectedText = "Log In";
            Assert.AreEqual(expectedText, textFromLoginPageLabel, "Text are not Equal");
            loginPage.FillLoginField("yulemona7@gmail.com");
            loginPage.FillPasswordField("Yulia12345678!");
            loginPage.ClickLoginButton();
            Assert.IsTrue(myCirclePage.IsMyCircleLabelDisplayed(), "MyCircleLabel is not displayed");
            if (cookieBannerModalWindow.IsCookieBannerDisplayed())
            {
                cookieBannerModalWindow.CloseCookieBanner();
            }
            welcomeModalWindow.IsWelcomeLabelDisplayed();
            welcomeModalWindow.ClickContinueButton();
            myCirclePage.ClickCommentButton();
            myCirclePage.FillCommentField("Test Comment");
            myCirclePage.ClickSendButton();
            myCirclePage.ClickCommentButton();
            myCirclePage.IsTestCommentLabelDisplayed();
        }
    }
}