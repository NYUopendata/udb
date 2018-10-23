using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenData;
using OpenData.Controllers.Report.Finance;
using System;
using System.Linq;
using System.Web;

namespace OpenInfoUnitTestProject
{
    [TestClass]
    public class FinanceUnitTest
    {   
        [TestMethod]
        public void 財01_1國立學校可用資金_本年度現金增減情形_以校統計()
        {
            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");
                        
            var actual = new AccountingCashFlowsStatementController().FilterExecuting("").Where(x => x.BUILD_TYPE_ID.Equals("Private"));            
            //檢核是否有私立學校
            Assert.AreEqual(0, actual.Count());
        }
        [TestMethod]
        public void 財02_1私立學校可用資金_本學年現金增減情形_以校統計()
        {            
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

            var actual = new AccountingPrivateCashFlowsStatementController().FilterExecuting("").Where(x => x.BUILD_TYPE_ID.Equals("Public"));
            //檢核是否有公立學校
            Assert.AreEqual(0, actual.Count());
        }
    }    
}
