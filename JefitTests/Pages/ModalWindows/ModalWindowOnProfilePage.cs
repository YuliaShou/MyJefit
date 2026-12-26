using JefitTests.SeleniumFramework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace JefitTests.Pages.ModalWindows
{
    public class ModalWindowOnProfilePage : BasePage
    {
        private By ModalWindowOnProfilePageLocator = By.XPath("//h2[text()='Create a post']");
        private By PostButtonLocator = By.XPath("//button[text()='Post']");
        private By PostFieldLocator = By.Name("content");

        LabelElement CreatePostInModalWindowOnProfilePageLabel => new LabelElement(ModalWindowOnProfilePageLocator);
        ButtonElement PostButton => new ButtonElement(PostButtonLocator);
        FieldElement PostField => new FieldElement(PostFieldLocator); 

        public bool IsModalWindowOnProfilePageDisplayed()
        {
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            wait.Until(ExpectedConditions.VisibilityOfAllElementsLocatedBy(PostButtonLocator));
            return CreatePostInModalWindowOnProfilePageLabel.IsElementDisplayed();
        }

        public void FillPostField(string text)
        {
            PostField.SetUpTextWithoutClear(text);
        }

        public void ClickPostButton()
        {
            PostButton.ClickElement();
        }
    }
}
