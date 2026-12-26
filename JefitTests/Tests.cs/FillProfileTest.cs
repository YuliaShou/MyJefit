using JefitTests.Pages;
using JefitTests.Pages.ModalWindows;

namespace JefitTests.Tests.cs
{
    public class FillProfileTest : BaseTest
    {
        StartPage startPage = new StartPage();
        LoginPage loginPage = new LoginPage();
        MyCirclePage myCirclePage = new MyCirclePage();
        WelcomeModalWindow welcomeModalWindow = new WelcomeModalWindow();
        CookieBannerModalWindow cookieBannerModalWindow = new CookieBannerModalWindow();
        SettingsPage settingsPage = new SettingsPage();
        ProfilePage profilePage = new ProfilePage();

        [Test]
        public void FillProfile() 
        {
            startPage.ClickLoginButton();
            string textFromLoginPageLabel = loginPage.GetTextFromLoginPageLabel();
            string expectedText = "Log In";
            Assert.AreEqual(expectedText, textFromLoginPageLabel, "Text are not Equal");
            loginPage.FillLoginField("yulemona7@gmail.com");
            loginPage.FillPasswordField("Yulia12345678!");
            loginPage.ClickLoginButton();
            Assert.IsTrue(myCirclePage.IsMyCircleLabelDisplayed(), "MyCircleLabel is not displayed");
            welcomeModalWindow.IsWelcomeLabelDisplayed();
            welcomeModalWindow.ClickContinueButton();
            if (cookieBannerModalWindow.IsCookieBannerDisplayed())
            {
                cookieBannerModalWindow.CloseCookieBanner();
            }
            myCirclePage.ClickSettingsButton();
            Assert.IsTrue(settingsPage.IsAccountLabelDisplayed(), "Account Label is not displayed");
            settingsPage.ClickProfileButton();
            Assert.IsTrue(profilePage.IsBirthdayLabelDisplayed(), "Birthday Label is not displayed");
            string resourcesDir = Path.Combine(AppContext.BaseDirectory, "Resources");
            Directory.CreateDirectory(resourcesDir);
            string fullPath = Path.Combine(resourcesDir, "Cat.jpg");

            if (!File.Exists(fullPath))
            {
                byte[] validJpeg = Convert.FromBase64String(
                    "/9j/4AAQSkZJRgABAQEASABIAAD/2wBDAP//////////////////////////////////////////////////////////////////////////////////////wgALCAABAAEBAREA/8QAFBABAAAAAAAAAAAAAAAAAAAAAP/aAAgBAQABPxA=");
                File.WriteAllBytes(fullPath, validJpeg);
            }
            profilePage.UploadPicture(fullPath);
            profilePage.FillBirthdayField("01301981");
            profilePage.SelectGender("Male");
            profilePage.SelectUnitSystem("Imperial");
            profilePage.SelectWorkoutLevel("Beginner");
            profilePage.SelectTopGoal("Maintaining");
        }

        [TearDown]
        public void CleanUpProfile()
        {
            string defaultAvatarPath = Path.Combine(AppContext.BaseDirectory, "Resources", "DefaultAvatar.jpg");
            profilePage.ResetProfile(defaultAvatarPath);
        }
    }
}
