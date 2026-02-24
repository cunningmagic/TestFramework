using Objectmodel.Implementatiom;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using Reqnroll;
using System;

namespace prac.StepDefinitions
{
    [Binding]
    public class LoginStepDefinitions
    {
        private IWebDriver driver;
        Login login;

        public LoginStepDefinitions(IWebDriver _driver)
        {
            driver = _driver;
            login = new Login(driver);
        }

      

        [Then("I am be redirected to the dashboard")]
        public void ThenIAmBeRedirectedToTheDashboard()
        {
            login.ClickSumbit();
            var data = login.GetTitle();
            Assert.AreEqual(data, "Products");
        }

        [Given("i am on the site login page with (.*)")]
        public void GivenIAmOnTheSiteLoginPageWithHttpsWww_Saucedemo_ComV(string p0)
        {
            login.NavigateToLoginPage(p0);
        }

        [When("I enter given credentials (.*) and (.*)")]
        public void WhenIEnterGivenCredentialsStandard_UserAndSecret_Sauce(string username,string password)
        {

            login.EnterUsername(username);
            login.EnterPassword(password);
        }
        [When("I add items to the cart")]
        public void ThenIAddItemsToTheCart(DataTable dataTable)
        { 

           var productnames = dataTable.Rows.Select(r => r[0]).ToList();
           login.AddToCartByName(productnames);   
        }

        [Then("i click on checkout")]
        public void ThenIClickOnCheckout()
        {
            login.clickCart();
        }

        [Then("i verify i am on the checkout page")]
        public void ThenIVerifyIAmOnTheCheckoutPage()
        {
            var data = login.GetTitle();
            Assert.AreEqual(data, "Your Cart");
        }


    }
}
