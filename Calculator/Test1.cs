using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Windows;
using System;

[assembly: DoNotParallelize]

namespace CalculatorAutomation
{
    [TestClass]
    public class CalculatorTests
    {
        private WindowsDriver<WindowsElement> driver;

        private const string WinAppDriverUrl = "http://127.0.0.1:4723/";
        private const string CalculatorAppId = "Microsoft.WindowsCalculator_8wekyb3d8bbwe!App";

        [TestInitialize]
        public void Setup()
        {
            var options = new AppiumOptions();
            options.AddAdditionalCapability("app", CalculatorAppId);
            options.AddAdditionalCapability("deviceName", "WindowsPC");
            options.AddAdditionalCapability("platformName", "Windows");

            driver = new WindowsDriver<WindowsElement>(
                new Uri(WinAppDriverUrl), options);

            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(3);

            ResetCalculator();
        }

        [TestCleanup]
        public void TearDown()
        {
            try
            {
                driver?.Quit();
            }
            catch
            {
                // ignore cleanup errors
            }
        }

        private void ResetCalculator()
        {
            try
            {
                driver.FindElementByAccessibilityId("clearButton").Click();
            }
            catch
            {
                // ignore if already clear
            }
        }

        private void Click(string accessibilityId)
        {
            driver.FindElementByAccessibilityId(accessibilityId).Click();
        }

        private string ReadResult()
        {
            return driver.FindElementByAccessibilityId("CalculatorResults")
                         .Text
                         .Replace("Display is", "")
                         .Trim();
        }

        private string ReadRawResult()
        {
            return driver.FindElementByAccessibilityId("CalculatorResults").Text;
        }

        [TestMethod]
        public void Test_Addition()
        {
            Click("num8Button");
            Click("plusButton");
            Click("num2Button");
            Click("equalButton");

            string result = ReadResult();
            Assert.AreEqual("10", result, $"Expected 10 but got {result}");
        }

        [TestMethod]
        public void Test_Subtraction()
        {
            Click("num9Button");
            Click("minusButton");
            Click("num5Button");
            Click("equalButton");

            string result = ReadResult();
            Assert.AreEqual("4", result, $"Expected 4 but got {result}");
        }

        [TestMethod]
        public void Test_Multiplication()
        {
            Click("num4Button");
            Click("multiplyButton");
            Click("num3Button");
            Click("equalButton");

            string result = ReadResult();
            Assert.AreEqual("12", result, $"Expected 12 but got {result}");
        }

        [TestMethod]
        public void Test_Division()
        {
            Click("num8Button");
            Click("divideButton");
            Click("num2Button");
            Click("equalButton");

            string result = ReadResult();
            Assert.AreEqual("4", result, $"Expected 4 but got {result}");
        }

        [TestMethod]
        public void Test_Negative_Result()
        {
            Click("num2Button");
            Click("minusButton");
            Click("num7Button");
            Click("equalButton");

            string result = ReadResult();
            Assert.AreEqual("-5", result, $"Expected -5 but got {result}");
        }

        [TestMethod]
        public void Test_Divide_By_Zero()
        {
            Click("num9Button");
            Click("divideButton");
            Click("num0Button");
            Click("equalButton");

            string result = ReadRawResult();
            Assert.IsTrue(
                result.Contains("Cannot divide by zero"),
                $"Expected divide by zero message but got {result}");
        }
    }
}