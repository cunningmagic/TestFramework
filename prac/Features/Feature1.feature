Feature: Login

 
@tag1
Scenario Outline: Login to the application successfully
	Given i am on the site login page with <url>
	When I enter given credentials <username> and <password>
	Then I am be redirected to the dashboard

	Examples: 
	| url                           | username      | password     |
	| https://www.saucedemo.com/v1/ | standard_user | secret_sauce |  
	
 
@tag2
Scenario: Add items to the cart and checkout
Given i am on the site login page with https://www.saucedemo.com/v1/
	When I enter given credentials standard_user and secret_sauce
	Then I am be redirected to the dashboard
	When I add items to the cart 
	| ItemName                |
	| Sauce Labs Backpack     |
	| Sauce Labs Bike Light   |
	| Sauce Labs Bolt T-Shirt |  
	Then  i click on checkout
	Then  i verify i am on the checkout page