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
        public void 研01_學校承接各單位資助各類計畫經費及其每師平均承接金額_以校統計()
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

        [TestMethod]
        public void 研02_學校承接各單位資助產學合作計畫經費及其每師平均承接金額_以校統計()
        {
            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

            //直接查詢全部結果
            var actual1 = new SirdIndustryCooperativeResearchProjectController().FilterExecuting(combox.DefaultPamarter()).ToList();
            //直接勾選所有查詢條件，再查詢
            var actual2 = new SirdIndustryCooperativeResearchProjectController().FilterExecuting("").ToList();
            //比對結果不一致：多了一間退場校"永達"
            Assert.AreEqual(actual1.Count(), actual2.Count());
        }
    }
}
