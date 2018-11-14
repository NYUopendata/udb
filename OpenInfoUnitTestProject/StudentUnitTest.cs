using IP_Web.ReportBase.DataRequest;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenData;
using OpenData.Controllers.Report.Student;
using System;
using System.Linq;
using System.Web;

namespace OpenInfoUnitTestProject
{
    [TestClass]
    public class StudentUnitTest
    {
        InitialComboboxFilter combox = new InitialComboboxFilter();

        [TestMethod]
        public void 學01_1正式學籍在學學生人數_以系所統計()
        {   
            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

            var actual = new StatStudentController().FilterExecuting("").Where(x => x.HEIP_SYSTEM_ID.Equals("4TA") || x.HEIP_SYSTEM_ID.Equals("2TA")).ToList();
            //檢核是否有進設學院、附設進專資料
            Assert.AreEqual(0, actual.Count());


                        
            //直接查詢全部結果
            var actual1 = new StatStudentController().FilterExecuting(combox.DefaultPamarter()).ToList();
            //直接勾選所有查詢條件，再查詢
            var actual2 = new StatStudentController().FilterExecuting("").ToList();            
            Assert.AreEqual(actual1.Count(), actual2.Count());
        }

        [TestMethod]
        public void 學04_日間學士班以下申請延長修業年限之延修生數_以系所統計()
        {
            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

            var actual = new SirdProlongedStudyStudentController().FilterExecuting("").Where(x => x.HEIP_SYSTEM_ID.Contains("T")).ToList();
            //檢核是否有進修/夜間學制
            Assert.AreEqual(0, actual.Count());

                        
            //直接查詢全部結果
            var actual1 = new StatStudentController().FilterExecuting(combox.DefaultPamarter()).ToList();
            //直接勾選所有查詢條件，再查詢
            var actual2 = new StatStudentController().FilterExecuting("").ToList();
            Assert.AreEqual(actual1.Count(), actual2.Count());
        }

        [TestMethod]
        public void 學05_日間學制本國學生出國進修交流人數_以系所統計()
        {
            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

            var actual = new SirdContinuingEducationAndExchangeStudentController().FilterExecuting("").Where(x => x.HEIP_SYSTEM_ID.Contains("T")).ToList();
            //檢核是否有進修/夜間學制
            Assert.AreEqual(0, actual.Count());

                        
            //直接查詢全部結果
            var actual1 = new StatStudentController().FilterExecuting(combox.DefaultPamarter()).ToList();
            //直接勾選所有查詢條件，再查詢
            var actual2 = new StatStudentController().FilterExecuting("").ToList();
            Assert.AreEqual(actual1.Count(), actual2.Count());
        }

        [TestMethod]
        public void 學09_學校雙聯合作案件數_以系所統計()
        {
            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

            var actual = new SirdJointDualDegreeCaseController().FilterExecuting("").Where(x => x.HEIP_SYSTEM_ID.Contains("Other")).ToList();
            //檢核是否有「不分學制」
            Assert.AreNotEqual(0, actual.Count());


            ////直接查詢全部結果
            //var actual1 = new StatStudentController().FilterExecuting(combox.DefaultPamarter()).ToList();
            ////直接勾選所有查詢條件，再查詢
            //var actual2 = new StatStudentController().FilterExecuting("").ToList();
            //Assert.AreEqual(actual1.Count(), actual2.Count());
        }

        [TestMethod]
        public void 學10_日間學制修讀雙聯學制學生數_以系所統計()
        {
            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

            var actual = new SirdJointDualDegreeStudentController().FilterExecuting("").Where(x => x.HEIP_SYSTEM_ID.Contains("T")).ToList();
            //檢核是否有進修/夜間學制
            Assert.AreEqual(0, actual.Count());


            
            //直接查詢全部結果
            var actual1 = new StatStudentController().FilterExecuting(combox.DefaultPamarter()).ToList();
            //直接勾選所有查詢條件，再查詢
            var actual2 = new StatStudentController().FilterExecuting("").ToList();
            Assert.AreEqual(actual1.Count(), actual2.Count());
        }

        [TestMethod]
        public void 學12_1新生註冊率_以系所統計()
        {
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");
                        
            var actual = new StatDepartmentRegistrationRateController().FilterExecuting("").Where(x => x.HEIP_SYSTEM_ID.Equals("4TA") || x.HEIP_SYSTEM_ID.Equals("2TA")).ToList();            
            //檢核是否有進設學院、附設進專資料
            Assert.AreNotEqual(0, actual.Count());


            
            //直接查詢全部結果
            var actual1 = new StatStudentController().FilterExecuting(combox.DefaultPamarter()).ToList();
            //直接勾選所有查詢條件，再查詢
            var actual2 = new StatStudentController().FilterExecuting("").ToList();
            Assert.AreEqual(actual1.Count(), actual2.Count());
        }

        [TestMethod]
        public void 學12_2新生註冊率_以校學制統計()
        {
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");
                        
            var actual = new StatSystemRegistrationRateController().FilterExecuting("").Where(x => x.HEIP_SYSTEM_ID.Equals("4TA") || x.HEIP_SYSTEM_ID.Equals("2TA")).ToList();            
            //檢核是否有進設學院、附設進專資料
            Assert.AreNotEqual(0, actual.Count());


            
            //直接查詢全部結果
            var actual1 = new StatStudentController().FilterExecuting(combox.DefaultPamarter()).ToList();
            //直接勾選所有查詢條件，再查詢
            var actual2 = new StatStudentController().FilterExecuting("").ToList();
            Assert.AreEqual(actual1.Count(), actual2.Count());
        }
    }
}
