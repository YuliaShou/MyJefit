using JefitTests.SeleniumFramework;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JefitTests.Pages.ModalWindows
{
    public class CreateYourCustomRoutineModalWindow : BasePage
    {
        private By CreateYourCustomRoutineLabelLocator = By.XPath("//h2[text()='Create your custom routine!']");
        private By TryItOutNowButtonLocator = By.XPath("//button[text()='Try it out now!']");

        LabelElement CreateYourCustomRoutineLabel => new LabelElement(CreateYourCustomRoutineLabelLocator);
        ButtonElement TryItOutNowButton => new ButtonElement(TryItOutNowButtonLocator);

       
            public bool IsCreateYourCustomRoutineModalWindowDisplayed()
            {
                try
                {
                    return CreateYourCustomRoutineLabel.IsElementDisplayed();
                }
                catch
                {
                    return false;
                }
            }

            public void CloseCreateYourCustomRoutineModalWindow()
            {
               TryItOutNowButton.ClickElement();
            }



        }
}
