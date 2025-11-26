using NUnit.Framework;            
using OpenQA.Selenium;            
using OpenQA.Selenium.Chrome;     
using OpenQA.Selenium.Support.UI; 
using WebDriverManager;           
using WebDriverManager.DriverConfigs.Impl; 

[TestFixture]
public class AutomationTests_FullName
{
    private IWebDriver driver;                        
    private const string BaseUrl = "https://app.cloudqa.io/home/AutomationPracticeForm"; 
    private WebDriverWait wait;                       

    // setup 
    [SetUp]
    public void Setup()
    {
        new DriverManager().SetUpDriver(new ChromeConfig());
        
        ChromeOptions options = new ChromeOptions();
        
        options.AddArgument("--disable-dev-shm-usage"); 
        options.AddArgument("--no-sandbox"); 
        
        driver = new ChromeDriver(options); 
        
        driver.Manage().Window.Maximize();

        driver.Navigate().GoToUrl(BaseUrl);

        Thread.Sleep(1500); //   wait 1.5 seconds

        wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
    }

       [Test]
    public void Test_01_VerifyThreeFieldsAreFilled()
    {
        
        By fullNameLocator = By.XPath("//input[(@placeholder='Full Name' or @name='fname') and @type='text']");
        IWebElement fullNameInput = wait.Until(drv => drv.FindElement(fullNameLocator));

        string testName = "Gaurav Sharma";
        fullNameInput.SendKeys(testName);
        
        Assert.That(fullNameInput.GetAttribute("value"), Is.EqualTo(testName), 
            "ERROR: Full Name input validation failed.");
        
        Thread.Sleep(2000); // wait of 2 secs to see the name input, cause selenium is fast! 
        

        By dateInputLocator = By.Id("dob");
        
        IWebElement dateInput = fullNameInput; 
        
        try 
        {
            dateInput = wait.Until(drv => drv.FindElement(dateInputLocator));
        }
        catch (WebDriverTimeoutException)
        {
            dateInputLocator = By.XPath("//input[@type='date']");
            dateInput = wait.Until(drv => drv.FindElement(dateInputLocator));
        }
        
        string testDate = "2003-07-26";
        dateInput.SendKeys(testDate);
        
        Assert.That(dateInput.GetAttribute("value"), Is.EqualTo(testDate), 
            "ERROR: Date of Birth input failed to set the correct value.");

        Thread.Sleep(2000); 
        

        By maleRadioLocator = By.XPath("//input[@type='radio' and @value='Male']");
        
        IWebElement maleRadio = wait.Until(drv => drv.FindElement(maleRadioLocator));

        maleRadio.Click();
        
        Assert.That(maleRadio.Selected, Is.True, 
            "ERROR: Male radio button was not selected.");

        Thread.Sleep(5000);
    }

    [TearDown]
    public void Teardown()
    {
        if (driver is IDisposable disposableDriver)
        {
            disposableDriver.Dispose();
        }
        else if (driver != null)
        {
            driver.Quit();
        }
    }
}