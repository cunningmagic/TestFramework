using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeleniumLayer
{
    public static class LoginSelenium
    {
        public static void GoToPage(this IWebDriver driver,string url)
        {
            driver.Navigate().GoToUrl(url);

        }

        public static void GetElementbyID(this IWebDriver driver,string Elementname,string elementid)
        {
            var usernameField = driver.FindElement(By.Id(elementid));
            usernameField.SendKeys(Elementname);
        }

        public static List<IWebElement> GetAllElementbyxpath(this IWebDriver driver, string ElementXpath)
        {
            var products = driver.FindElements(By.XPath(ElementXpath)).ToList();
            return products;
        }
        public static IWebElement GetElementbyxpath(this IWebElement driver, string ElementXpath)
        {
            var element = driver.FindElement(By.XPath(ElementXpath));
            return element;
        }
        public static IWebElement GetElementbyxpath(this IWebDriver driver, string ElementXpath)
        {
            var element = driver.FindElement(By.XPath(ElementXpath));
            return element;
        }
        public static void GetElementbyxpathAndClick(this IWebDriver driver, string ElementXpath)
        {
            driver.FindElement(By.XPath(ElementXpath)).Click();
            
        }
        public static void GetElementbyxpathAndClick(this IWebElement driver, string ElementXpath)
        {
            driver.FindElement(By.XPath(ElementXpath)).Click();
            
        }

        public static void ClickElementbyID(this IWebDriver driver,string elementid)
        {
            driver.FindElement(By.Id(elementid)).Click();
        }
        
    }
}
