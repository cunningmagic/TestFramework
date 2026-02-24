using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objectmodel.Implementatiom
{
    public class Login
    {

        readonly IWebDriver driver;
        public Login(IWebDriver _driver)
        {
            driver = _driver;
        }
        private readonly string UsernameId = "user-name";
        private readonly string passwordId = "password";

        private readonly string Sumbitid = "login-button";
        private readonly string Productlist = "//div[@class='inventory_item']";
        private readonly string ProductName = ".//div[@class='inventory_item_name ']";
        private readonly string AddToCartButton = "//button[@class='btn btn_primary btn_small btn_inventory ']";
        private readonly string GoToCart = "//a[@class ='shopping_cart_link' ]";
        private readonly string PAgeTitle = "//span[@class= 'title']";

        public void NavigateToLoginPage(string url)
        {
            driver.GoToPage(url);
        }

        public void EnterUsername(string username)
        {
            driver.GetElementbyID(username, UsernameId);
        }

        public void EnterPassword(string password)
        {
            driver.GetElementbyID(password, passwordId);
        }

        public void ClickSumbit()
        {
            driver.ClickElementbyID(Sumbitid);
         
        }
        public string GetTitle()
        {
            return driver.GetElementbyxpath(PAgeTitle).Text;
        }

        public void AddToCartByName(List<string> itemname)
        {
            var products = driver.GetAllElementbyxpath(Productlist);

            foreach (var product in products)
            {
                var name = product.GetElementbyxpath(ProductName).Text;
                foreach(var i in itemname)
                {
                    if (i == name)
                    {
                        product.GetElementbyxpathAndClick(AddToCartButton);
                    }
                }
              
            }

        }

        public void clickCart()
        {
           driver.GetElementbyxpathAndClick(GoToCart); 
        }
        
       
    }
}
