using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JefitTests.SeleniumFramework
{
    public class FieldElement : BaseElement
    {
        public FieldElement(By locator, int timeOutSeconds = 10) : base(locator, timeOutSeconds) { }

        public void SendKeys(string text)
        {
            Element.SendKeys(text);
        }
    }
}