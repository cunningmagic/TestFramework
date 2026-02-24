using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using Reqnroll;
using Reqnroll.BoDi;

namespace prac
{
    [Binding]
    public sealed class Hooks1
    {
        private readonly IObjectContainer _objectContainer;
        private IWebDriver driver;

        public Hooks1(IObjectContainer objectContainer)
        {
            _objectContainer = objectContainer;
            
        }


        [BeforeScenario]
        public void BeforeScenarioWithTag()
        {
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
            _objectContainer.RegisterInstanceAs<IWebDriver>(driver);
        }


        [AfterScenario]
        public void AfterScenario()
        {
            driver.Quit();
        }
    }
}