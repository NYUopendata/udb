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
        InitialComboboxFilter combox = new InitialComboboxFilter();

        [TestMethod]
        public void 財01_1國立學校可用資金_本年度現金增減情形_以校統計()
        {
            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");
                        
            var actual = new AccountingCashFlowsStatementController().FilterExecuting("").Where(x => x.BUILD_TYPE_ID.Equals("Private"));            
            //檢核是否有私立學校
            Assert.AreEqual(0, actual.Count());


            
            //直接查詢全部結果
            var actual1 = new AccountingCashFlowsStatementController().FilterExecuting(combox.DefaultPamarter()).ToList();
            //直接勾選所有查詢條件，再查詢
            var actual2 = new AccountingCashFlowsStatementController().FilterExecuting("").ToList();
            Assert.AreEqual(actual1.Count(), actual2.Count());
        }

        [TestMethod]
        public void 財01_2_國立學校學雜費收入占總收入比率_以校統計()
        {
            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

            var actual = new AccountingTuitionsFeesIncomeController().FilterExecuting("").Where(x => x.BUILD_TYPE_ID.Equals("Private"));
            //檢核是否有私立學校
            Assert.AreEqual(0, actual.Count());



            //直接查詢全部結果
            var actual1 = new AccountingTuitionsFeesIncomeController().FilterExecuting(combox.DefaultPamarter()).ToList();
            //直接勾選所有查詢條件，再查詢
            var actual2 = new AccountingTuitionsFeesIncomeController().FilterExecuting("").ToList();
            Assert.AreEqual(actual1.Count(), actual2.Count());
        }

        [TestMethod]
        public void 財02_1私立學校可用資金_本學年現金增減情形_以校統計()
        {            
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

            var actual = new AccountingPrivateCashFlowsStatementController().FilterExecuting("").Where(x => x.BUILD_TYPE_ID.Equals("Public"));
            //檢核是否有公立學校
            Assert.AreEqual(0, actual.Count());



            //直接查詢全部結果
            var actual1 = new AccountingCashFlowsStatementController().FilterExecuting(combox.DefaultPamarter()).ToList();
            //直接勾選所有查詢條件，再查詢
            var actual2 = new AccountingCashFlowsStatementController().FilterExecuting("").ToList();
            Assert.AreEqual(actual1.Count(), actual2.Count());
        }

        [TestMethod]
        public void 財02_2_私立學校學雜費收入占總收入比率_以校統計()
        {
            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

            var actual = new AccountingPrivateTuitionsFeesIncomeController().FilterExecuting("").Where(x => x.BUILD_TYPE_ID.Equals("Public"));
            //檢核是否有私立學校
            Assert.AreEqual(0, actual.Count());



            //直接查詢全部結果
            var actual1 = new AccountingPrivateTuitionsFeesIncomeController().FilterExecuting(combox.DefaultPamarter()).ToList();
            //直接勾選所有查詢條件，再查詢
            var actual2 = new AccountingPrivateTuitionsFeesIncomeController().FilterExecuting("").ToList();
            Assert.AreEqual(actual1.Count(), actual2.Count());
        }
    }    
}
