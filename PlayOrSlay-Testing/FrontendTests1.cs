using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Text;

namespace PlayOrSlay_Testing
{
    [TestCaseOrderer("PlayOrSlay_Testing.PriorityOrderer", "PlayOrSlay-Testing")]
    [assembly: CollectionBehaviour(DisableTestParallelization = true)]
    public class FrontendTests1
    {
        public static string ThisRunGuid { get; set; }
        public string[] DataOfGame1 { get; set; } = { "", "SeleniumDescription", "11111111", Guid.NewGuid().ToString(), "http://google.com" };
        public string[] DataOfGame2 { get; set; } = { "", "NewDescription", "22222222", Guid.NewGuid().ToString(), "http://neti.ee" };

        [Fact] //siin on test
        [Order(1)] //järjekorranumber
        public void Should_NavigateToCreate_AddGame_WithCorrectData()
        {
            //Ülesseade
            IWebDriver driver = new FirefoxDriver();
            driver.Url = "http://localhost:5173";
            Thread.Sleep(200);

            IWebElement navigateToGames = driver.FindElement(By.Id("RL_Games"));
            navigateToGames.Click();
            Thread.Sleep(200);
            IWebElement navigateToCreateGame = driver.FindElement(By.Id("CreateGame"));
            navigateToCreateGame.Click();
            //tegevus
            InputGameData(driver, DataOfGame1);
            ThisRunGuid = DataOfGame1[3];

            IWebElement saveButton = driver.FindElement(By.Id("saveGame"));
            saveButton.Click();

            Thread.Sleep(250);

            //kontroll
            IWebElement thisGameButton = driver.FindElement(By.XPath($"//button[text()='{DataOfGame1[3]}']"));
            thisGameButton.Click();

            string gameNameDetail = driver.FindElement(By.Id("gameNameDetail")).Text;
            string gameDescriptionDetail = driver.FindElement(By.Id("gameDescriptionDetail")).Text;
            string gameCategoryDetail = driver.FindElement(By.Id("gameCategoryDetail")).Text;

            driver.Quit();

            //Assert.Equal(DataOfGame1[0], gameNameDetail);
            Assert.Equal(DataOfGame1[1], gameDescriptionDetail);
            Assert.Equal(DataOfGame1[3], gameCategoryDetail);
        }
        [Fact]
        [Order(2)]
        public void Should_NavigateToDetailsOfGame_WithPreviouslyCorrectData()
        {
            //Ülesseade
            IWebDriver driver = new FirefoxDriver();
            driver.Url = "http://localhost:5173";
            Thread.Sleep(2000);

            string idToFind = ThisRunGuid;

            IWebElement navigateToGames = driver.FindElement(By.Id("RL_Games"));
            navigateToGames.Click();
            Thread.Sleep(200);
            //tegevus
            IWebElement thisGame = driver.FindElement(By.XPath($"//button[text()='{ThisRunGuid}']"));
            thisGame.Click();
            Thread.Sleep(1000);
            //kontroll
            string gameNameDetail = driver.FindElement(By.Id("gameNameDetail")).Text;
            string gameDescriptionDetail = driver.FindElement(By.Id("gameDescriptionDetail")).Text;
            string gameCategoryDetail = driver.FindElement(By.Id("gameCategoryDetail")).Text;

            driver.Quit();

            Assert.Equal(ThisRunGuid, gameNameDetail);
            Assert.Equal(DataOfGame1[1], gameDescriptionDetail);
            Assert.Equal(ThisRunGuid, gameCategoryDetail);
        }
        [Fact]
        [Order(3)]
        public void Should_UpdatePreviouslyCreatedGame_WithNewCorrectData()
        {
            //Ülesseade
            FirefoxOptions privateOptions = new FirefoxOptions();
            privateOptions.AddArgument("--private");
            privateOptions.SetPreference("browser.privatebrowsing.autostart", true);
            
            IWebDriver driver = new FirefoxDriver(privateOptions);

            driver.Url = "http://localhost:5173";
            Thread.Sleep(2000);

            string idToFind = ThisRunGuid;

            IWebElement navigateToGames = driver.FindElement(By.Id("RL_Games"));
            navigateToGames.Click();
            Thread.Sleep(200);
            //tegevus
            IWebElement thisGame = driver.FindElement(By.XPath($"//button[text()='{ThisRunGuid}']"));
            thisGame.Click();
            IWebElement thisEdit = driver.FindElement(By.Id("EditGame"));
            thisEdit.Click();
            ClearGameData(driver);
            Thread.Sleep(100);
            InputGameData(driver, DataOfGame2);
            Thread.Sleep(200);
            IWebElement thisSave = driver.FindElement(By.Id("saveGame"));
            thisSave.Click();
            ThisRunGuid = DataOfGame2[3];
            Thread.Sleep(100);
            //kontroll
            string gameNameDetail = driver.FindElement(By.Id("gameNameDetail")).Text;
            string gameDescriptionDetail = driver.FindElement(By.Id("gameDescriptionDetail")).Text;
            string gameCategoryDetail = driver.FindElement(By.Id("gameCategoryDetail")).Text;

            driver.Quit();

            Assert.Equal(ThisRunGuid, gameNameDetail);
            Assert.Equal(DataOfGame2[1], gameDescriptionDetail);
            Assert.Equal(ThisRunGuid, gameCategoryDetail);

        }
        [Fact]
        [Order(4)]
        public void Should_DeletePreviouslyCreatedGame_WhenGameFound()
        {
            bool canAssert = false;
            //Ülesseade
            IWebDriver driver = new FirefoxDriver();
            driver.Url = "http://localhost:5173";
            Thread.Sleep(2000);

            string idToFind = ThisRunGuid;

            IWebElement navigateToGames = driver.FindElement(By.Id("RL_Games"));
            navigateToGames.Click();
            Thread.Sleep(200);
            //tegevus
            IWebElement thisGame = driver.FindElement(By.XPath($"//button[text()='{ThisRunGuid}']"));
            thisGame.Click();
            Thread.Sleep(1000);
            //kontroll
            string gameNameDetail = driver.FindElement(By.Id("gameNameDetail")).Text;
            string gameDescriptionDetail = driver.FindElement(By.Id("gameDescriptionDetail")).Text;
            string gameCategoryDetail = driver.FindElement(By.Id("gameCategoryDetail")).Text;
            bool isFound = false;
            if (gameNameDetail == ThisRunGuid && gameDescriptionDetail == DataOfGame2[1] && gameCategoryDetail == ThisRunGuid)
            {
                canAssert = true;

                IWebElement DeleteThis = driver.FindElement(By.Id("DeleteGame"));
                DeleteThis.Click();
                //Thread.Sleep(1000);
                WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(1));
                IAlert alert = wait.Until(d => d.SwitchTo().Alert());
                Thread.Sleep(2000);
                alert.Accept();
                Thread.Sleep(1000);
                var elementes = driver.FindElements(By.TagName("button"));
                foreach (IWebElement driveritem in elementes)
                {
                    if(driveritem.Text == ThisRunGuid)
                    {
                        isFound = true;
                        break;
                    }
                }
            }

            //ässört
            Assert.True(canAssert);
            Assert.False(isFound);
            driver.Quit();
        }


        private void ClearGameData(IWebDriver driver)
        {
            IWebElement inputName = driver.FindElement(By.Id("gameName"));
            inputName.Clear();

            IWebElement inputDescription = driver.FindElement(By.Id("gameDescription"));
            inputDescription.Clear();

            IWebElement releaseDate = driver.FindElement(By.Id("releaseDate"));
            releaseDate.Click();
            releaseDate.Clear();

            IWebElement categoryId = driver.FindElement(By.Id("categoryId"));
            categoryId.Clear();

            IWebElement imageUrl = driver.FindElement(By.Id("imageUrl"));
            imageUrl.Clear();
            Thread.Sleep(100);

            inputDescription.SendKeys(Keys.Control + "a");
            inputDescription.SendKeys(Keys.Backspace);
            Thread.Sleep(100);

            imageUrl.SendKeys(Keys.Control + "a");
            imageUrl.SendKeys(Keys.Backspace);
            Thread.Sleep(100);
        }

        private static void InputGameData(IWebDriver driver, string[] dataOfGame)
        {
            IWebElement inputName = driver.FindElement(By.Id("gameName"));
            inputName.Clear();
            inputName.Click();
            inputName.SendKeys(dataOfGame[3]);

            IWebElement inputDescription = driver.FindElement(By.Id("gameDescription"));
            inputDescription.Clear();
            inputDescription.Click();
            inputDescription.SendKeys(dataOfGame[1]);

            IWebElement releaseDate = driver.FindElement(By.Id("releaseDate"));
            releaseDate.Clear();
            releaseDate.Click();
            releaseDate.SendKeys(dataOfGame[2]);

            IWebElement categoryId = driver.FindElement(By.Id("categoryId"));
            categoryId.Clear();
            categoryId.Click();
            categoryId.SendKeys(dataOfGame[3]);

            IWebElement imageUrl = driver.FindElement(By.Id("imageUrl"));
            imageUrl.Clear();
            imageUrl.Click();
            imageUrl.SendKeys(dataOfGame[4]);
        }


    }
}
