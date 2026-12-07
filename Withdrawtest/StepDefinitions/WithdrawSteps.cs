using OpenQA.Selenium;
using Reqnroll;
using System;
using Withdrawtest.Pages;

namespace Withdrawtest.StepDefinitions
{
    [Binding]
    public class WithdrawSteps
    {
        private readonly LoginPage _loginPage;
        private readonly AccountPage _accountPage;
        private int _initialBalance;

        public WithdrawSteps(IWebDriver driver)
        {
            _loginPage = new LoginPage(driver);
            _accountPage = new AccountPage(driver);
        }

        [Given(@"I open the Banking Project page ""(.*)""")]
        public void GivenIOpenTheBankingProjectPage(string url)
        {
            _loginPage.Open(url);
        }

        [When(@"I login as customer ""(.*)""")]
        public void WhenILoginAsCustomer(string customerName)
        {
            _loginPage.ClickCustomerLogin();
            _loginPage.SelectCustomer(customerName);
            _loginPage.ClickLogin();
        }

        [When(@"I select account ""(.*)""")]
        public void WhenISelectAccount(string accountNumber)
        {
            _accountPage.SelectAccount(accountNumber);
        }

        [When(@"I remember the current account balance")]
        public void WhenIRememberTheCurrentAccountBalance()
        {
            _initialBalance = _accountPage.GetBalance();
        }

        [When(@"I withdraw amount ""(.*)""")]
        public void WhenIWithdrawAmount(string amount)
        {
            _accountPage.OpenWithdrawTab();
            _accountPage.EnterWithdrawAmount(amount);
            _accountPage.ClickWithdrawSubmit();
        }

        [Then(@"I should see the transaction message ""(.*)""")]
        public void ThenIShouldSeeTheTransactionMessage(string expectedMessage)
        {
            string actualMessage = _accountPage.GetStatusMessage();
            if (actualMessage != expectedMessage)
            {
                throw new Exception($"Очікувалось '{expectedMessage}', але отримано '{actualMessage}'");
            }
        }

        [Then(@"the account balance should decrease by (.*)")]
        public void ThenTheAccountBalanceShouldDecreaseBy(int withdrawnAmount)
        {
            int currentBalance = _accountPage.GetBalance();
            int expectedBalance = _initialBalance - withdrawnAmount;
            if (currentBalance != expectedBalance)
            {
                throw new Exception($"Очікувався баланс {expectedBalance}, але отримано {currentBalance}");
            }
        }
    }
}