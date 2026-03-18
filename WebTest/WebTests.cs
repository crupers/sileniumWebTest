using Microsoft.VisualStudio.TestPlatform.CommunicationUtilities;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace WebTest
{
    public class WebTests : IDisposable
    {
        public void Dispose()
        {


            _chromeDriver.Quit();
        }
        IWebDriver _chromeDriver = new ChromeDriver();


        [Fact]
        public void registerNotCorrectDataInput_test2()
        {
            _chromeDriver.Url = "https://test.webmx.ru/";
            IWebElement inputLogin = _chromeDriver.FindElement(By.Id("authUsername"));
            IWebElement inputPassword = _chromeDriver.FindElement(By.Id("authPassword"));
            IWebElement btn = _chromeDriver.FindElement(By.Id("authSubmit"));
            IWebElement btnForRegister = _chromeDriver.FindElement(By.Id("registerTab"));
           
           
            btnForRegister.Click();
            inputLogin.SendKeys("qwerty");
            inputPassword.SendKeys("!@#|~!");

            btn.Click();
            Thread.Sleep(2000);
    
            _chromeDriver.Close();
        }
        [Fact]
        public void NotCorrectDataInputForLogin_test3()
        {
            _chromeDriver.Url = "https://test.webmx.ru/";
            var elementXPath = "//*[@id=\"message\"]/span";

            IWebElement inputLogin = _chromeDriver.FindElement(By.Id("authUsername"));
            IWebElement inputPassword = _chromeDriver.FindElement(By.Id("authPassword"));
            IWebElement btn = _chromeDriver.FindElement(By.Id("authSubmit"));
         
            inputLogin.SendKeys("qwerty");
            inputPassword.SendKeys("!@#|~!");
            Thread.Sleep(2000);
            btn.Click();
            Thread.Sleep(2000);
            IWebElement messagesIsNotCOrrect = _chromeDriver.FindElement(By.XPath(elementXPath));
            Thread.Sleep(2000);

            Assert.Equal("Неверный логин или пароль.", messagesIsNotCOrrect.Text);

            _chromeDriver.Close();

        }
        [Fact]
        public void CorrectDataInputForLogin_test4()
        {
            _chromeDriver.Url = "https://test.webmx.ru/";
            IWebElement inputLogin = _chromeDriver.FindElement(By.Id("authUsername"));
            IWebElement inputPassword = _chromeDriver.FindElement(By.Id("authPassword"));
            IWebElement btn = _chromeDriver.FindElement(By.Id("authSubmit"));

            inputLogin.SendKeys("smak@gmail.com");
            inputPassword.SendKeys("smak123456");
            btn.Click();
            
            Thread.Sleep(2000);


            _chromeDriver.Close();

        }
        [Theory]
        [InlineData("authUsername", "authPassword", "authSubmit", /*"logoutBtn",*/ "welcomeText")]
        public void WelcomTextAndGoNextPage_test5(string id1, string id2, string id3, /*string id4,*/string id5)
        {
            
            _chromeDriver.Url = "https://test.webmx.ru/";
            IWebElement inputLogin = _chromeDriver.FindElement(By.Id(id1));
            IWebElement inputPassword = _chromeDriver.FindElement(By.Id(id2));
            IWebElement btn = _chromeDriver.FindElement(By.Id(id3));
/*            IWebElement btn2 = _chromeDriver.FindElement(By.Id(id4));*/

            inputLogin.SendKeys("smak@gmail.com");
            inputPassword.SendKeys("smak123456");
            btn.Click();
            var log = "Здравствуйте, smak@gmail.com!";
            Thread.Sleep(2000);
            IWebElement s = _chromeDriver.FindElement(By.Id(id5));
            /*    btn2.Click();*/
            Assert.Equal(log,s.Text);
            _chromeDriver.Close();
       
        }
        //smak@gmail.com
        //smak123456 logoutBtn
        [Theory]
        [InlineData("authUsername", "authPassword", "authSubmit", "logoutBtn")]
        public void LoginAndLogOut_test6(string id1, string id2, string id3, string id4)
        {
            var elementXPath = "//*[@id=\"message\"]/span";
            _chromeDriver.Url = "https://test.webmx.ru/";
            IWebElement inputLogin = _chromeDriver.FindElement(By.Id(id1));
            IWebElement inputPassword = _chromeDriver.FindElement(By.Id(id2));
            IWebElement btn = _chromeDriver.FindElement(By.Id(id3));
               IWebElement btn2 = _chromeDriver.FindElement(By.Id(id4));
            

            inputLogin.SendKeys("smak@gmail.com");
            inputPassword.SendKeys("smak123456");
            btn.Click();
            Thread.Sleep(2000);
            btn2.Click();
            Thread.Sleep(2000);//без этого не работает
            var log = "Вы вышли из системы.";
            IWebElement iconLogOutSystem = _chromeDriver.FindElement(By.XPath(elementXPath));
            Thread.Sleep(2000);
            Thread.Sleep(2000);
            Assert.Equal(log, iconLogOutSystem.Text);
            _chromeDriver.Close();

        }
        [Theory]
        [InlineData("authUsername", "authPassword", "authSubmit", "noteTitle", "noteContent", "saveBtn", "searchInput")]
        public void AddTaskCheck_test7(string id1, string id2, string id3, string id4,string id5,string id6,string id7)
        {
           
            _chromeDriver.Url = "https://test.webmx.ru/";
            IWebElement inputLogin = _chromeDriver.FindElement(By.Id(id1));
            IWebElement inputPassword = _chromeDriver.FindElement(By.Id(id2));
            IWebElement btn = _chromeDriver.FindElement(By.Id(id3));
            IWebElement inputTask = _chromeDriver.FindElement(By.Id(id4));
            IWebElement inputTaskOpis = _chromeDriver.FindElement(By.Id(id5)); 
            IWebElement btnAddTask = _chromeDriver.FindElement(By.Id(id6));
            IWebElement inputSearchTask = _chromeDriver.FindElement(By.Id(id7));

            inputLogin.SendKeys("smak@gmail.com");
            inputPassword.SendKeys("smak123456");
            btn.Click();
            Thread.Sleep(2000);
            inputTask.SendKeys("123456");
            inputTaskOpis.SendKeys("dasda");
            btnAddTask.Click();
            Thread.Sleep(2000); //без этого не работает
            var elementXPath = "//*[@id=\"notesList\"]/li[1]/strong";
            inputSearchTask.SendKeys("123456");
            Thread.Sleep(2000);

            IWebElement SearchInLiST = _chromeDriver.FindElement(By.XPath(elementXPath));
            Thread.Sleep(2000);
            
            Assert.Equal("123456", SearchInLiST.Text);
            
         
            _chromeDriver.Close();

        }
        [Theory]
        [InlineData("authUsername", "authPassword", "authSubmit", "noteTitle", "noteContent", "saveBtn", "searchInput", "deleteBtn")]
        public void DeletedTaskCheck_test8(string id1, string id2, string id3, string id4, string id5, string id6, string id7,string id8)
        {

            _chromeDriver.Url = "https://test.webmx.ru/";
            IWebElement inputLogin = _chromeDriver.FindElement(By.Id(id1));
            IWebElement inputPassword = _chromeDriver.FindElement(By.Id(id2));
            IWebElement btn = _chromeDriver.FindElement(By.Id(id3));
            IWebElement inputTask = _chromeDriver.FindElement(By.Id(id4));
            IWebElement inputTaskOpis = _chromeDriver.FindElement(By.Id(id5));
            IWebElement btnAddTask = _chromeDriver.FindElement(By.Id(id6));
            IWebElement inputSearchTask = _chromeDriver.FindElement(By.Id(id7));
            IWebElement btnDeleted = _chromeDriver.FindElement(By.Id(id8));

            inputLogin.SendKeys("smak@gmail.com");
            inputPassword.SendKeys("smak123456");
            btn.Click();
            Thread.Sleep(2000);
            inputTask.SendKeys("/");
            inputTaskOpis.SendKeys("dasda");
            btnAddTask.Click();
            Thread.Sleep(2000); //без этого не работает
          
          
            inputSearchTask.SendKeys("/");
         
            Thread.Sleep(2000);

      
            btnDeleted.Click();
            var alertExeption = _chromeDriver.SwitchTo().Alert();
            alertExeption.Accept();
            Thread.Sleep(2000);
            IWebElement SearchInLiST = _chromeDriver.FindElement(By.XPath("//*[@id=\"notesList\"]/li"));


            Assert.Equal("Нет заметок. Создайте первую заметку.", SearchInLiST.Text);


            _chromeDriver.Close();

        }
        [Theory]
        [InlineData("authUsername", "authPassword", "authSubmit", "noteTitle", "noteContent", "saveBtn", "noteTitle" /* "deleteBtn"*/)]
        public void rqdPlace_test9(string id1, string id2, string id3, string id4, string id5, string id6, string id7 /* string id8*/)
        {

            _chromeDriver.Url = "https://test.webmx.ru/";
            IWebElement inputLogin = _chromeDriver.FindElement(By.Id(id1));
            IWebElement inputPassword = _chromeDriver.FindElement(By.Id(id2));
            IWebElement btn = _chromeDriver.FindElement(By.Id(id3));
          //  IWebElement inputTask = _chromeDriver.FindElement(By.Id(id4));
            IWebElement inputTaskOpis = _chromeDriver.FindElement(By.Id(id5));
            IWebElement btnAddTask = _chromeDriver.FindElement(By.Id(id6));
           IWebElement inputSearchTask = _chromeDriver.FindElement(By.Id(id7));
           /* IWebElement btnDeleted = _chromeDriver.FindElement(By.Id(id8));*/
            inputLogin.SendKeys("smak@gmail.com");
            inputPassword.SendKeys("smak123456");
            btn.Click();
            Thread.Sleep(2000);
            //  inputTask.SendKeys("/");
            Assert.Equal("true", inputSearchTask.GetAttribute("required"));

            _chromeDriver.Close();

        }
        [Theory]
        [InlineData("authUsername", "authPassword", "authSubmit", "noteTitle", "noteContent", "shareBtn", "searchInput", "shareUsername")]
        public void sendTaskForUser_test9(string id1, string id2, string id3, string id4, string id5, string id6, string id7, string id8)
        {

            _chromeDriver.Url = "https://test.webmx.ru/";
            IWebElement inputLogin = _chromeDriver.FindElement(By.Id(id1));
            IWebElement inputPassword = _chromeDriver.FindElement(By.Id(id2));
            IWebElement btn = _chromeDriver.FindElement(By.Id(id3));
            IWebElement inputSearchTask = _chromeDriver.FindElement(By.Id(id7));
            IWebElement sendTaskInput = _chromeDriver.FindElement(By.Id(id8));
            IWebElement btnSend = _chromeDriver.FindElement(By.Id(id6));
          
    
           

            inputLogin.SendKeys("smak@gmail.com");
            inputPassword.SendKeys("smak123456");
            btn.Click();
        
            Thread.Sleep(2000); //без этого не работает
            inputSearchTask.SendKeys("1");
            Thread.Sleep(500);
            IWebElement SearchTask = _chromeDriver.FindElement(By.XPath("//*[@id=\"notesList\"]/li[1]/strong"));
            IWebElement btnClickToTask = _chromeDriver.FindElement(By.XPath("//*[@id=\"notesList\"]/li[1]"));
            Thread.Sleep(500);
            btnClickToTask.Click();
            Thread.Sleep(1000);
            sendTaskInput.SendKeys("mad");
            Thread.Sleep(2000);
            btnSend.Click();
            Thread.Sleep(1000);
            IWebElement SearchInLiST = _chromeDriver.FindElement(By.XPath("//*[@id=\"message\"]/span"));
            Thread.Sleep(500);
            Assert.Equal("Доступ успешно выдан.", SearchInLiST.Text);
            _chromeDriver.Close();
        }
        [Fact]
       public void notCorrectUsername_test10()
        {
            _chromeDriver.Url = "https://test.webmx.ru/";
            IWebElement inputLogin = _chromeDriver.FindElement(By.Id("authUsername"));
            IWebElement inputPassword = _chromeDriver.FindElement(By.Id("authPassword"));
            IWebElement btn = _chromeDriver.FindElement(By.Id("authSubmit"));
            inputLogin.SendKeys("smak@gmail.com");
            inputPassword.SendKeys("smak123456");
            btn.Click();
            string title = "1";
            string content = "2";
            string shareUser = "@romarasist";
            string sresults = "Пользователь не найден.";
            string xpath = "//*[@id=\"message\"]/span";
            Thread.Sleep(1000);

            IWebElement titleInput = _chromeDriver.FindElement(By.Id("noteTitle"));
            IWebElement descInput = _chromeDriver.FindElement(By.Id("noteContent"));

            titleInput.SendKeys(title);
            descInput.SendKeys(content);

            _chromeDriver.FindElement(By.Id("saveBtn")).Click();
            Thread.Sleep(1000);

            IWebElement shareInput = _chromeDriver.FindElement(By.Id("shareUsername"));
            shareInput.SendKeys(shareUser);
            Thread.Sleep(1000);

            _chromeDriver.FindElement(By.Id("shareBtn")).Click();
            Thread.Sleep(1000);

            IWebElement result = _chromeDriver.FindElement(By.XPath(xpath));
            Thread.Sleep(1000);

            Assert.Equal(sresults, result.Text);

            _chromeDriver.Close();
        }
        [Fact]
        public void DoubleSendUser_test11()
        {
            _chromeDriver.Url = "https://test.webmx.ru/";
            IWebElement inputLogin = _chromeDriver.FindElement(By.Id("authUsername"));
            IWebElement inputPassword = _chromeDriver.FindElement(By.Id("authPassword"));
            IWebElement btn = _chromeDriver.FindElement(By.Id("authSubmit"));
            inputLogin.SendKeys("smak@gmail.com");
            inputPassword.SendKeys("smak123456");
            btn.Click();
            string shareUser = "mad";
            string xpath = "//*[@id=\"message\"]/span";
            _chromeDriver.FindElement(By.Id("authSubmit")).Click();
            Thread.Sleep(1000);
            IWebElement titleInput = _chromeDriver.FindElement(By.Id("noteTitle"));
            IWebElement descInput = _chromeDriver.FindElement(By.Id("noteContent"));

            titleInput.SendKeys("1");
            descInput.SendKeys("2");

            _chromeDriver.FindElement(By.Id("saveBtn")).Click();
            Thread.Sleep(1000);

            IWebElement shareInput = _chromeDriver.FindElement(By.Id("shareUsername"));
            shareInput.SendKeys(shareUser);
            Thread.Sleep(1000);

            _chromeDriver.FindElement(By.Id("shareBtn")).Click();
            Thread.Sleep(1000);

            shareInput.SendKeys(shareUser);
            Thread.Sleep(1000);

            _chromeDriver.FindElement(By.Id("shareBtn")).Click();
            Thread.Sleep(1000);

            IWebElement result = _chromeDriver.FindElement(By.XPath(xpath));
            Thread.Sleep(1000);

            Assert.Equal("Доступ успешно выдан.", result.Text);

                _chromeDriver.Close();
        }
        [Fact]
        public void changedTaskLeftUser_test12()
        {
            _chromeDriver.Url = "https://test.webmx.ru/";
            IWebElement inputLogin = _chromeDriver.FindElement(By.Id("authUsername"));
            IWebElement inputPassword = _chromeDriver.FindElement(By.Id("authPassword"));
            IWebElement btn = _chromeDriver.FindElement(By.Id("authSubmit"));
            inputLogin.SendKeys("smak@gmail.com");
            inputPassword.SendKeys("smak123456");
            btn.Click();
            string shareUser = "mad";
    
            _chromeDriver.FindElement(By.Id("authSubmit")).Click();
            Thread.Sleep(500);
            IWebElement SearchUser = _chromeDriver.FindElement(By.Id("searchInput"));
            SearchUser.SendKeys(shareUser);
            Thread.Sleep(500);
            string xPath = "//*[@id=\"notesList\"]/li[1]/small";
            IWebElement search = _chromeDriver.FindElement(By.XPath(xPath));
            Thread.Sleep(500);
            search.Click();
            Thread.Sleep(500);
            IWebElement descTask = _chromeDriver.FindElement(By.Id("noteContent"));
            descTask.SendKeys("kdiwefiqejrifweiofjwofkeowkfi0wejfowkfw");

            string xPathDeskTask = "//*[@id=\"message\"]/span";
            Thread.Sleep(500);
        
            string idUpdateTask = "saveBtn";
            IWebElement btnUpdateTask = _chromeDriver.FindElement(By.Id(idUpdateTask));
            
            btnUpdateTask.Click();
            Thread.Sleep(500);
            IWebElement iconUpdateTask = _chromeDriver.FindElement(By.XPath(xPathDeskTask));
            string result = "Заметка обновлена.";

            Assert.Equal(result, iconUpdateTask.Text);

            _chromeDriver.Close();
        }
        [Theory]
        [InlineData("authUsername", "authPassword", "authSubmit", "noteTitle", "noteContent", "saveBtn", "shareUsername" /* "deleteBtn"*/)]
        public void rqdPlaceWhereShare_test13(string id1, string id2, string id3, string id4, string id5, string id6, string id7 /* string id8*/)
        {

            _chromeDriver.Url = "https://test.webmx.ru/";
            IWebElement inputLogin = _chromeDriver.FindElement(By.Id(id1));
            IWebElement inputPassword = _chromeDriver.FindElement(By.Id(id2));
            IWebElement btn = _chromeDriver.FindElement(By.Id(id3));
            //  IWebElement inputTask = _chromeDriver.FindElement(By.Id(id4));
            IWebElement inputTaskOpis = _chromeDriver.FindElement(By.Id(id5));
            IWebElement btnAddTask = _chromeDriver.FindElement(By.Id(id6));
           
            /* IWebElement btnDeleted = _chromeDriver.FindElement(By.Id(id8));*/
            inputLogin.SendKeys("smak@gmail.com");
            inputPassword.SendKeys("smak123456");
            btn.Click();


            Thread.Sleep(2000);
            string idSearch = "searchInput";
            IWebElement SearchTask = _chromeDriver.FindElement(By.Id(idSearch));
            SearchTask.SendKeys("1");
            Thread.Sleep(500);
            string xPath = "//*[@id=\"notesList\"]/li[1]/strong";
            //  inputTask.SendKeys("/");
            IWebElement chooseTask = _chromeDriver.FindElement(By.XPath(xPath));
            chooseTask.Click();
            Thread.Sleep(500);
            IWebElement inputSearchTask = _chromeDriver.FindElement(By.Id(id7));

            Assert.Equal(null, inputSearchTask.GetAttribute("required"));

            _chromeDriver.Close();

        }
        [Theory]
        [InlineData("authUsername", "authPassword", "authSubmit", "noteTitle", "noteContent", "saveBtn", "searchInput", "noteScopeFilter")]
        public void myTaskNotMore_test14(string id1, string id2, string id3, string id4, string id5, string id6, string id7,string id9)
        {

            _chromeDriver.Url = "https://test.webmx.ru/";
            IWebElement inputLogin = _chromeDriver.FindElement(By.Id(id1));
            IWebElement inputPassword = _chromeDriver.FindElement(By.Id(id2));
            IWebElement btn = _chromeDriver.FindElement(By.Id(id3));
            IWebElement inputTask = _chromeDriver.FindElement(By.Id(id4));
            IWebElement inputTaskOpis = _chromeDriver.FindElement(By.Id(id5));
            IWebElement btnAddTask = _chromeDriver.FindElement(By.Id(id6));
            IWebElement inputSearchTask = _chromeDriver.FindElement(By.Id(id7));
           

            inputLogin.SendKeys("smak@gmail.com");
            inputPassword.SendKeys("smak123456");
            btn.Click();
            Thread.Sleep(2000);
            IWebElement Filter = _chromeDriver.FindElement(By.Id(id9));
            Filter.Click();
            Thread.Sleep(2000);
            IWebElement chooseMyTaskOnly = _chromeDriver.FindElement(By.XPath("//*[@id=\"noteScopeFilter\"]/option[2]"));
            chooseMyTaskOnly.Click();
            Thread.Sleep(2000);
            inputSearchTask.SendKeys("mad");
            Thread.Sleep(3000);

            IWebElement SearchInLiST = _chromeDriver.FindElement(By.XPath("//*[@id=\"notesList\"]/li"));


            Assert.Equal("Нет заметок. Создайте первую заметку.", SearchInLiST.Text);


            _chromeDriver.Close();

        }
        [Theory]
        [InlineData("authUsername", "authPassword", "authSubmit", "noteTitle", "noteContent", "saveBtn", "searchInput", "noteScopeFilter")]
        public void TaskNotMy_test15(string id1, string id2, string id3, string id4, string id5, string id6, string id7, string id9)
        {

            _chromeDriver.Url = "https://test.webmx.ru/";
            IWebElement inputLogin = _chromeDriver.FindElement(By.Id(id1));
            IWebElement inputPassword = _chromeDriver.FindElement(By.Id(id2));
            IWebElement btn = _chromeDriver.FindElement(By.Id(id3));
            IWebElement inputTask = _chromeDriver.FindElement(By.Id(id4));
            IWebElement inputTaskOpis = _chromeDriver.FindElement(By.Id(id5));
            IWebElement btnAddTask = _chromeDriver.FindElement(By.Id(id6));
            IWebElement inputSearchTask = _chromeDriver.FindElement(By.Id(id7));


            inputLogin.SendKeys("smak@gmail.com");
            inputPassword.SendKeys("smak123456");
            btn.Click();
            Thread.Sleep(2000);
            IWebElement Filter = _chromeDriver.FindElement(By.Id(id9));
            Filter.Click();
            Thread.Sleep(2000);
            IWebElement chooseMyTaskOnly = _chromeDriver.FindElement(By.XPath("//*[@id=\"noteScopeFilter\"]/option[3]"));
            chooseMyTaskOnly.Click();
            Thread.Sleep(2000);
            inputSearchTask.SendKeys("mad");
            Thread.Sleep(3000);

            IWebElement SearchInLiST = _chromeDriver.FindElement(By.XPath("//*[@id=\"notesList\"]/li[2]/strong"));


            Assert.Equal("YUIOP", SearchInLiST.Text);


            _chromeDriver.Close();

        }

    }
}