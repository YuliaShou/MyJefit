using JefitTests.SeleniumFramework;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JefitTests.Pages
{
    public class LoginPage:BasePage
    {
        private By LoginPageLocator = By.XPath("//h1[text()='Log In']");
        private By LoginFieldLocator = By.Name("username");
        private By PasswordFieldLocator = By.Name("password");
        private By LoginButtonLocator = By.XPath("//button[text()='Log In']");
        private By ErrorLocator = By.XPath("//p[text()='Wrong username/email or password']");

        LabelElement LoginPageLabel => new LabelElement(LoginPageLocator);
        FieldElement LoginField => new FieldElement(LoginFieldLocator);
        FieldElement PasswordField => new FieldElement(PasswordFieldLocator);
        ButtonElement LoginButton => new ButtonElement(LoginButtonLocator);
        LabelElement ErrorLabel => new LabelElement(ErrorLocator);

        public string GetTextFromLoginPageLabel()
        {
            return LoginPageLabel.GetText();
        }

        public void FillLoginField(string login)
        {
            LoginField.SetUpTextWithoutClear(login);
        }

        public void FillPasswordField(string password)
        {
            PasswordField.SetUpTextWithoutClear(password);
        }

        public void ClickLoginButton()
        {
            LoginButton.ClickElement();
        }

         public string GetTextFromErrorLabel() 
        {
            return ErrorLabel.GetText();
        }
    }
}
