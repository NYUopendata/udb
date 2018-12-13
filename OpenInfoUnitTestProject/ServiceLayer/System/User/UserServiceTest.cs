using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.Interface;
using IP_Web.Domain.System;
using IP_Web.ReportBase.ExecuteResult;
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

        [DataTestMethod]
        [DataRow("EPKEOrgd", "", "")]
        [DataRow("EPKEOrgd", "213", "121")]
        [DataRow("EPKEOrgd", "12345678", "12345678")]
        [DataRow("EPKEOrg1", "EPKEOrgd", "EPKEOrgd")]
        [DataRow("EPKEOrg1", "EPKEOrg1", "EPKEOrg1")]
        [DataRow("EPKEOrgd", "1234A678", "1234A678")]
        public void CheckIsPassWordFormatCrroect(string OldPassword, string NewPassword, string ConfirmPassword)
        {
            //Arrang
            SHA256 sha256 = new SHA256CryptoServiceProvider();
            ISysUserService UserService = new SysUserService();
            //Act
            Result PassWordFormatResult = UserService.ChangePassword(string.Empty, OldPassword, NewPassword, ConfirmPassword);
            //Assert
            Assert.IsFalse(PassWordFormatResult.Success);
        }

        public interface IRepositoryContext
        {
            IDbSet<SYS_B_USER> Users { get; set; }
        }

        //[DataTestMethod]
        //[DataRow("stone", "eric49290061", "erics49290061", "erics49290061")]
        //public void CheckIsResetPassWordSuccess(string Userid, string OldPassword, string NewPassword, string ConfirmPassword)
        //{
        //    //Arrang
        //    HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("Test");
        //    ISysUserService UserService = new SysUserService();
        //    //Act
        //    Result PassWordFormatResult = UserService.ChangePassword(Userid, OldPassword, NewPassword, ConfirmPassword);
        //    //Assert
        //    Assert.IsTrue(PassWordFormatResult.Success);
        //}
    }
}