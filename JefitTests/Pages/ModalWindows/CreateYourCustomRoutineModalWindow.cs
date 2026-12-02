using JefitTests.SeleniumFramework;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JefitTests.Pages.ModalWindows
{
    public class CreateYourCustomRoutineModalWindow
    {
        private By CreateYourCustomRoutineLabelLocator = By.XPath("//h2[text()='Create your custom routine!']");

        LabelElement CreateYourCustomRoutineLabel => new LabelElement(CreateYourCustomRoutineLabelLocator);


    }
}
