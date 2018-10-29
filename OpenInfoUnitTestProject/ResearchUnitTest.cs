using System;
using System.Linq;
using System.Web;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenData.Controllers.Report.Research;

namespace OpenInfoUnitTestProject
{
    [TestClass]
    public class ResearchUnitTest
    {
        InitialComboboxFilter combox = new InitialComboboxFilter();

        [TestMethod]
        public void TestMethod1()
        {
            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");
                        
            //直接查詢全部結果
            var actual1 = new SirdIndustryCooperativeResearchProjectRatioController().FilterExecuting(combox.DefaultPamarter()).ToList();
            //直接勾選所有查詢條件，再查詢
            var actual2 = new SirdIndustryCooperativeResearchProjectRatioController().FilterExecuting("").ToList();
            //比對結果不一致：多了一間退場校"永達"
            Assert.AreEqual(actual1.Count(), actual2.Count());
        }
    }
}
