using System;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.Common.Email;
using IP_Web.Service.Common.Email.Template;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace OpenInfoUnitTestProject.ServiceLayer.Email
{
    [TestClass]
    public class EmailNotificationTest
    {
        public ContactInfo Contact => new ContactInfo
        {
            JobTitle = "工讀生",
            Name = "使用者名稱",
            Subject = "大專校院校務資訊公開帳號通知",
            Account = "使用者帳號",
            PassWord = "使用者密碼",
            Email = "opendata@yuntech.edu.tw"
        };

        public AccountNotify Account => new AccountNotify(Contact) { To = "heipuser@yuntech.edu.tw", };

        [TestMethod]
        public void IEmailNotificationIsNotNull()
        {
            //Arrang
            EmailService email = new EmailService(Account);
            //Act
            Result Error = email.Send();
            //Assert
            Assert.IsFalse(Error.InnerResults.Exists(x => x.Messages.Equals("IEmailNotification物件未實體化")));
        }

        [TestMethod]
        public void EmailFormatIsCorrect()
        {
            //Arrang
            EmailService email = new EmailService(Account);
            //Act
            Result Error = email.Send();
            //Assert
            Assert.IsFalse(Error.InnerResults.Exists(x => x.Messages.Contains("電子信箱格式錯誤") || x.Messages.Contains("電子信箱不可為空")));
        }

        [TestMethod]
        public void EmailSubjectIsNotNull()
        {
            //Arrang
            EmailService email = new EmailService(Account);
            //Act
            Result Error = email.Send();
            //Assert
            Assert.IsFalse(Error.InnerResults.Exists(x => x.Messages.Contains("主旨不可為空白")));
        }

        [TestMethod]
        public void EmailBodyIsNotNull()
        {
            //Arrang
            EmailService email = new EmailService(Account);
            //Act
            Result Error = email.Send();
            //Assert
            Assert.IsFalse(Error.InnerResults.Exists(x => x.Messages.Contains("信件內容為空白")));
        }

        [TestMethod]
        public void SendEmailIsOk()
        {
            //Arrang
            EmailService email = new EmailService(Account);
            //Act
            Result Error = email.Send();
            //Assert
            Assert.IsFalse(Error.InnerResults.Exists(x => x.Success.Equals(false)));
        }
    }
}