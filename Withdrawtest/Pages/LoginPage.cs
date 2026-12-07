using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace Withdrawtest.Pages
{
    public class LoginPage : BasePage
    {
        private readonly By _customerLoginBtn = By.XPath("//button[contains(text(),'Customer Login')]");
        private readonly By _userSelectDropdown = By.Id("userSelect");
        private readonly By _loginBtn = By.XPath("//button[text()='Login']");

        public LoginPage(IWebDriver driver) : base(driver) { }

        public void Open(string url)
        {
            Driver.Navigate().GoToUrl(url);
        }

        public void ClickCustomerLogin()
        {
            WaitAndFind(_customerLoginBtn).Click();
        }

        public void SelectCustomer(string customerName)
        {
            var dropdown = new SelectElement(WaitAndFind(_userSelectDropdown));
            dropdown.SelectByText(customerName);
        }

        public void ClickLogin()
        {
            WaitAndFind(_loginBtn).Click();
        }
    }
}