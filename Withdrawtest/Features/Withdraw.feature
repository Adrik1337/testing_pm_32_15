Feature: Customer Withdraw Operation
	As a bank customer
	I want to withdraw money from my account
	So that I can manage my funds

Scenario: Successful money withdrawal from customer account
	Given I open the Banking Project page "https://www.globalsqa.com/angularJs-protractor/BankingProject/#/login"
	When I login as customer "Hermoine Granger"
	And I select account "1001"
	And I remember the current account balance
	And I withdraw amount "500"
	Then I should see the transaction message "Transaction successful"
	And the account balance should decrease by 500

Scenario: Attempt to withdraw more money than available balance
	Given I open the Banking Project page "https://www.globalsqa.com/angularJs-protractor/BankingProject/#/login"
	When I login as customer "Hermoine Granger"
	And I select account "1001"
	And I withdraw amount "999999"
	Then I should see the transaction message "Transaction Failed. You can not withdraw amount more than the balance."