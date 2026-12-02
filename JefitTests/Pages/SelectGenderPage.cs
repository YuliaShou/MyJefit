using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JefitTests.SeleniumFramework;
using OpenQA.Selenium;


namespace JefitTests.Pages
{
    public class SelectGenderPage : BasePage
    {
        private By SelectGenderPageLocator = By.XPath("//div[text()='Select your gender']");
    }
}
