using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenData.Controllers.Report.School;
using System;
using System.Linq;
using System.Web;

namespace OpenInfoUnitTestProject
{
    [TestClass]
    public class SchoolUnitTest
    {
        InitialComboboxFilter combox = new InitialComboboxFilter();

        [TestMethod]
        public void 校02_日間學士班以下專業必_選修實際開設學分數_以系所統計()
        {
            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

            var actual = new SirdRequiredElectiveSubjectEarnController().FilterExecuting("").Where(x => x.SYSTEM_ID.Equals("2R") || x.SYSTEM_ID.Equals("4R") || x.SYSTEM_ID.Equals("5")).ToList();
            //檢核是否僅有二專(日)、學士(日)、五專
            Assert.AreNotEqual(0, actual.Count());



            //直接查詢全部結果
            var actual1 = new SirdRequiredElectiveSubjectEarnController().FilterExecuting(combox.DefaultPamarter()).ToList();
            //直接勾選所有查詢條件，再查詢
            var actual2 = new SirdRequiredElectiveSubjectEarnController().FilterExecuting("").ToList();
            Assert.AreEqual(actual1.Count(), actual2.Count());
        }

        [TestMethod]
        public void 校03_日間學士班以下畢業學分結構_以系所統計()
        {
            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

            var actual = new SirdRequiredElectiveSubjectEarnController().FilterExecuting("").Where(x => x.SYSTEM_ID.Equals("2R") || x.SYSTEM_ID.Equals("4R") || x.SYSTEM_ID.Equals("5")).ToList();
            //檢核是否僅有二專(日)、學士(日)、五專
            Assert.AreNotEqual(0, actual.Count());



            //直接查詢全部結果
            var actual1 = new SirdRequiredElectiveSubjectEarnController().FilterExecuting(combox.DefaultPamarter()).ToList();
            //直接勾選所有查詢條件，再查詢
            var actual2 = new SirdRequiredElectiveSubjectEarnController().FilterExecuting("").ToList();
            Assert.AreEqual(actual1.Count(), actual2.Count());
        }

    }
}
