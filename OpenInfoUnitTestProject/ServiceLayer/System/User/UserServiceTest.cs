using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using IP_Web.Domain.System;
using IP_Web.Service.System;
using IP_Web.Service.System.Interface;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace OpenInfoUnitTestProject.ServiceLayer.System.User
{
    [TestClass]
    public class UserServiceTest
    {
        [DataTestMethod]
        [DataRow("stone", "wCYcG5Mu")]
        [DataRow("test", "test123")]
        public void CheckUserIsExist(string UserId, string Password)
        {
            //Arrang
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("Test");
            SHA256 sha256 = new SHA256CryptoServiceProvider();
            ISysUserService UserService = new SysUserService(new SysUser(), new SysUserLog());
            bool ExceptUserIsExist; ;
            bool ActualUserIsExist;

            //Act
            string Sha256Password = Convert.ToBase64String(sha256.ComputeHash(Encoding.Default.GetBytes(Password)));
            ExceptUserIsExist = UserService.GetAll().Any(x => x.USER_ID.Equals(UserId) && x.PASSWORD.Equals(Sha256Password));
            ActualUserIsExist = UserService.IsExistUser(UserId, Password);

            //Assert
            Assert.AreEqual(ExceptUserIsExist, ActualUserIsExist);
        }
    }
}