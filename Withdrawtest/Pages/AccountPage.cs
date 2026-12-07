using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace Withdrawtest.Pages
{
    public class AccountPage : BasePage
    {
        private readonly By _accountSelectDropdown = By.Id("accountSelect");
        private readonly By _balanceLabel = By.XPath("//div[@ng-hide='noAccount']/strong[2]");
        private readonly By _withdrawTabBtn = By.XPath("//button[@ng-click='withdrawl()']");
        private readonly By _amountInput = By.XPath("//label[contains(text(),'Amount to be Withdrawn')]/following-sibling::input");
        private readonly By _withdrawSubmitBtn = By.XPath("//form[@ng-submit='withdrawl()']//button[text()='Withdraw']");
        private readonly By _statusMessage = By.XPath("//span[@ng-show='message']");

        public AccountPage(IWebDriver driver) : base(driver) { }

        public void SelectAccount(string accountNumber)
        {
            var dropdown = new SelectElement(WaitAndFind(_accountSelectDropdown));
            dropdown.SelectByText(accountNumber);
        }

        public int GetBalance()
        {
            string balanceText = WaitAndFind(_balanceLabel).Text.Trim();
            return int.Parse(balanceText);
        }

        public void OpenWithdrawTab()
        {
            WaitAndFind(_withdrawTabBtn).Click();
        }

        public void EnterWithdrawAmount(string amount)
        {
            var input = WaitAndFind(_amountInput);
            input.Clear();
            input.SendKeys(amount);
        }

        public void ClickWithdrawSubmit()
        {
            WaitAndFind(_withdrawSubmitBtn).Click();
        }

        public string GetStatusMessage()
        {
            return WaitAndFind(_statusMessage).Text.Trim();
        }
    }
}