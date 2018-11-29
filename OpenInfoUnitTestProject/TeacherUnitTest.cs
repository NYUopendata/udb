using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Heip_Test;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json;
using OpenData.Controllers.Report.Teahcer;
using System;
using System.Linq;
using System.Web;

namespace OpenInfoUnitTestProject
{
    [TestClass]
    public class TeacherUnitTest
    {
        InitialComboboxFilter combox = new InitialComboboxFilter();
		private HEIPEntities HeipDb = new HEIPEntities();
		private HEIP_TEST_Entities HeipTestDb = new HEIP_TEST_Entities();


		[TestMethod]
        public void 教01_1_專任教師數_以系所統計()
        {
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致			
                var Actual = (from opendata in HeipDb.OPENDATA_STAT_REGULAR_TEACHER_STATISTICS_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_STAT_REGULAR_TEACHER_STATISTICS_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));
                #endregion
            }


            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

            //var actual = new StatRegularTeacherController().FilterExecuting("").Where(x => x..SYSTEM_ID.Equals("2R") || x.SYSTEM_ID.Equals("4R") || x.SYSTEM_ID.Equals("5")).ToList();
            //檢核是否僅有二專(日)、學士(日)、五專
            //Assert.AreNotEqual(0, actual.Count());


            if(combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new StatRegularTeacherController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new StatRegularTeacherController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }
            


			//關閉資料庫連線
			HeipDb.Dispose();HeipTestDb.Dispose();
		}

        [TestMethod]
        public void 教01_2_專任教師數_以校統計()
        {
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致			
                var Actual = (from opendata in HeipDb.OPENDATA_STAT_T_UNIVERSITY_REGULAR_TEACHER_STATISTICS_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_STAT_T_UNIVERSITY_REGULAR_TEACHER_STATISTICS_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));
                #endregion
            }


            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

            //var actual = new StatUniversityRegularTeacherController().FilterExecuting("").Where(x => x.SYSTEM_ID.Equals("2R") || x.SYSTEM_ID.Equals("4R") || x.SYSTEM_ID.Equals("5")).ToList();
            //檢核是否僅有二專(日)、學士(日)、五專
            //Assert.AreNotEqual(0, actual.Count());


            if(combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new StatUniversityRegularTeacherController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new StatUniversityRegularTeacherController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }
            


			//關閉資料庫連線
			HeipDb.Dispose();HeipTestDb.Dispose();
		}

		[TestMethod]
		public void 教02_1_兼任教師數_以系統計()
		{
            if (combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致			
                var Actual = (from opendata in HeipDb.OPENDATA_STAT_PART_TIME_TEACHER_STATISTICS_REPORT_VIEW
                              where opendata.ACTIVE.Equals("Y")
                              orderby opendata.YEAR, opendata.UNIVERSITY_ID, opendata.ISCED_ID
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_STAT_PART_TIME_TEACHER_STATISTICS_REPORT_VIEW
                                  where opendata.ACTIVE.Equals("Y")
                                  orderby opendata.YEAR, opendata.UNIVERSITY_ID, opendata.ISCED_ID
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));
                #endregion
            }


            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

			//var actual = new StatPartTimeTeacherController().FilterExecuting("").Where(x => x.SYSTEM_ID.Equals("2R") || x.SYSTEM_ID.Equals("4R") || x.SYSTEM_ID.Equals("5")).ToList();
			//檢核是否僅有二專(日)、學士(日)、五專
			//Assert.AreNotEqual(0, actual.Count());

            if(combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new StatPartTimeTeacherController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new StatPartTimeTeacherController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }
			


			//關閉資料庫連線
			HeipDb.Dispose();HeipTestDb.Dispose();
		}

		[TestMethod]
		public void 教02_2_兼任教師數_以校統計()
		{
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致			
                var Actual = (from opendata in HeipDb.OPENDATA_STAT_T_UNIVERSITY_PART_TIME_TEACHER_STATISTICS_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_STAT_T_UNIVERSITY_PART_TIME_TEACHER_STATISTICS_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));
                #endregion
            }


            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

			//var actual = new StatUniversityRegularTeacherController().FilterExecuting("").Where(x => x.SYSTEM_ID.Equals("2R") || x.SYSTEM_ID.Equals("4R") || x.SYSTEM_ID.Equals("5")).ToList();
			//檢核是否僅有二專(日)、學士(日)、五專
			//Assert.AreNotEqual(0, actual.Count());


            if(combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new StatUniversityPartTimeTeacherController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new StatUniversityPartTimeTeacherController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }
			

			//關閉資料庫連線
			HeipDb.Dispose();HeipTestDb.Dispose();
		}

		[TestMethod]
		public void 教03_1_外籍專任教師數_以系統計()
		{
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致			
                var Actual = (from opendata in HeipDb.OPENDATA_STAT_T_FOREIGN_TEACHER_STATISTICS_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_STAT_T_FOREIGN_TEACHER_STATISTICS_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));
                #endregion
            }


            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

			//var actual = new StatForeignTeacherController().FilterExecuting("").Where(x => x.SYSTEM_ID.Equals("2R") || x.SYSTEM_ID.Equals("4R") || x.SYSTEM_ID.Equals("5")).ToList();
			//檢核是否僅有二專(日)、學士(日)、五專
			//Assert.AreNotEqual(0, actual.Count());


            if(combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new StatForeignTeacherController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new StatForeignTeacherController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }
			

			//關閉資料庫連線
			HeipDb.Dispose();HeipTestDb.Dispose();
		}

		[TestMethod]
		public void 教03_2_外籍專任教師數_以校統計()
		{
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致			
                var Actual = (from opendata in HeipDb.OPENDATA_STAT_T_FOREIGN_TEACHER_UNIVERSITY_STATISTICS_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_STAT_T_FOREIGN_TEACHER_UNIVERSITY_STATISTICS_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));
                #endregion
            }


            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

			//var actual = new StatForeignTeacherUniversityController().FilterExecuting("").Where(x => x.SYSTEM_ID.Equals("2R") || x.SYSTEM_ID.Equals("4R") || x.SYSTEM_ID.Equals("5")).ToList();
			//檢核是否僅有二專(日)、學士(日)、五專
			//Assert.AreNotEqual(0, actual.Count());


            if(combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new StatForeignTeacherUniversityController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new StatForeignTeacherUniversityController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }
			

			//關閉資料庫連線
			HeipDb.Dispose();HeipTestDb.Dispose();
		}

		[TestMethod]
		public void 教04_1_專任教師每週授課時數_以系統計()
		{
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致			
                var Actual = (from opendata in HeipDb.OPENDATA_SIRD_TEACHER_STATISTICS_CLASS_HOUR_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_SIRD_TEACHER_STATISTICS_CLASS_HOUR_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));
                #endregion
            }


            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

			//var actual = new SirdRegularTeacherClassHourController().FilterExecuting("").Where(x => x.SYSTEM_ID.Equals("2R") || x.SYSTEM_ID.Equals("4R") || x.SYSTEM_ID.Equals("5")).ToList();
			//檢核是否僅有二專(日)、學士(日)、五專
			//Assert.AreNotEqual(0, actual.Count());


            if(combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new SirdRegularTeacherClassHourController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new SirdRegularTeacherClassHourController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }
			

			//關閉資料庫連線
			HeipDb.Dispose();HeipTestDb.Dispose();
		}

		[TestMethod]
		public void 教05_日間學制生師比_以校統計()
		{
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致			
                var Actual = (from opendata in HeipDb.OPENDATA_STAT_T_UNIVERSITY_TEACHER_STUDENT_RATIO_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_STAT_T_UNIVERSITY_TEACHER_STUDENT_RATIO_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));
                #endregion
            }


            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

			


            if(combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new StatUniversityTeacherStudentRatioController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new StatUniversityTeacherStudentRatioController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }
			

			//關閉資料庫連線
			HeipDb.Dispose();HeipTestDb.Dispose();
		}

		[TestMethod]
		public void 教06_近3年專任教師數增減比率_以校統計()
		{
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致			
                var Actual = (from opendata in HeipDb.OPENDATA_STAT_T_UNIVERSITY_REGULAR_TEACHER_YEAR_RATIO_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_STAT_T_UNIVERSITY_REGULAR_TEACHER_YEAR_RATIO_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));
                #endregion
            }


            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

			

            if(combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new StatUniversityRegularTeacherYearRatioController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new StatUniversityRegularTeacherYearRatioController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }

			

			//關閉資料庫連線
			HeipDb.Dispose();HeipTestDb.Dispose();
		}

		//[TestMethod]
		//public void 教07_專任教師升等通過人數及其通過比率_以校統計()
		//{
		//	//製作假的HttpContext
		//	HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

		//	//var actual = new StatUniversityTeacherStudentRatioController().FilterExecuting("").Where(x => x.SYSTEM_ID.Equals("2R") || x.SYSTEM_ID.Equals("4R") || x.SYSTEM_ID.Equals("5")).ToList();
		//	//檢核是否僅有二專(日)、學士(日)、五專
		//	//Assert.AreNotEqual(0, actual.Count());



		//	//直接查詢全部結果
		//	var actual1 = new SirdUniversityFullTeacherLvUpAndRateController().FilterExecuting(combox.DefaultPamarter()).ToList();
		//	//直接勾選所有查詢條件，再查詢
		//	var actual2 = new SirdUniversityFullTeacherLvUpAndRateController().FilterExecuting("").ToList();
		//	Assert.AreEqual(actual1.Count(), actual2.Count());
		//}

		[TestMethod]
		public void 教08_專兼任輔導人員數_以校統計()
		{
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致			
                var Actual = (from opendata in HeipDb.OPENDATA_SIRD_EMPLOYMENT_COUNSELOR_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_SIRD_EMPLOYMENT_COUNSELOR_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));
                #endregion
            }


            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

			//var actual = new StatUniversityTeacherStudentRatioController().FilterExecuting("").Where(x => x.SYSTEM_ID.Equals("2R") || x.SYSTEM_ID.Equals("4R") || x.SYSTEM_ID.Equals("5")).ToList();
			//檢核是否僅有二專(日)、學士(日)、五專
			//Assert.AreNotEqual(0, actual.Count());


            if(combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new SirdEmplotmentCounselorController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new SirdEmplotmentCounselorController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }
			

			//關閉資料庫連線
			HeipDb.Dispose();HeipTestDb.Dispose();
		}

        [TestMethod]
        public void 教10_公私立大專校院編制外專任教師平均支給數額與公立學校支給數額比較表_以校統計()
        {
            if (combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致			
                var Actual = (from opendata in HeipDb.OPENDATA_T_SIRD_UNIVERSITY_OUTSIDE_REGULAR_TEACHER_PAY_AND_RATE_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_T_SIRD_UNIVERSITY_OUTSIDE_REGULAR_TEACHER_PAY_AND_RATE_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));
                #endregion
            }

            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

            //var actual = new StatUniversityTeacherStudentRatioController().FilterExecuting("").Where(x => x.SYSTEM_ID.Equals("2R") || x.SYSTEM_ID.Equals("4R") || x.SYSTEM_ID.Equals("5")).ToList();
            //檢核是否僅有二專(日)、學士(日)、五專
            //Assert.AreNotEqual(0, actual.Count());


            if (combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new SirdUniversityOutsideRegularTeacherPayAndRateController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new SirdUniversityOutsideRegularTeacherPayAndRateController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }


            //關閉資料庫連線
            HeipDb.Dispose(); HeipTestDb.Dispose();
        }

        //[TestMethod]
        //public void 教11_編制外專任教師數及其比率_以校統計()
        //{
        //          if(combox.compareDB)
        //          {
        //              #region 比對兩個資料庫之sql_view是否一致			
        //              var Actual = (from opendata in HeipDb.OPENDATA_T_SIRD_UNIVERSITY_OUTSIDE_TEACHER_AND_RATE_REPORT_VIEW
        //                            select opendata);
        //              var ActualTest = (from opendata in HeipTestDb.OPENDATA_T_SIRD_UNIVERSITY_OUTSIDE_TEACHER_AND_RATE_REPORT_VIEW
        //                                select opendata);
        //              Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));
        //              #endregion
        //          }

        //          //製作假的HttpContext
        //          HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

        //	//var actual = new StatUniversityTeacherStudentRatioController().FilterExecuting("").Where(x => x.SYSTEM_ID.Equals("2R") || x.SYSTEM_ID.Equals("4R") || x.SYSTEM_ID.Equals("5")).ToList();
        //	//檢核是否僅有二專(日)、學士(日)、五專
        //	//Assert.AreNotEqual(0, actual.Count());


        //          if(combox.compareAllFilter)
        //          {
        //              //直接查詢全部結果
        //              var actual1 = new SirdUniversityOutsideTeacherAndRateController().FilterExecuting(combox.DefaultPamarter()).ToList();
        //              //直接勾選所有查詢條件，再查詢
        //              var actual2 = new SirdUniversityOutsideTeacherAndRateController().FilterExecuting("").ToList();
        //              Assert.AreEqual(actual1.Count(), actual2.Count());
        //          }


        //	//關閉資料庫連線
        //	HeipDb.Dispose();HeipTestDb.Dispose();
        //}

        //[TestMethod]
        //public void 教16_1_專任研究人員及博士後研究人員表_以系統計()
        //{
        //	//製作假的HttpContext
        //	HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

        //	//var actual = new StatUniversityTeacherStudentRatioController().FilterExecuting("").Where(x => x.SYSTEM_ID.Equals("2R") || x.SYSTEM_ID.Equals("4R") || x.SYSTEM_ID.Equals("5")).ToList();
        //	//檢核是否僅有二專(日)、學士(日)、五專
        //	//Assert.AreNotEqual(0, actual.Count());



        //	//直接查詢全部結果
        //	var actual1 = new SirdRegularResearchersController().FilterExecuting(combox.DefaultPamarter()).ToList();
        //	//直接勾選所有查詢條件，再查詢
        //	var actual2 = new SirdRegularResearchersController().FilterExecuting("").ToList();
        //	Assert.AreEqual(actual1.Count(), actual2.Count());
        //}

        //[TestMethod]
        //public void 教16_2_專任研究人員及博士後研究人員表_以校統計()
        //{
        //	//製作假的HttpContext
        //	HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

        //	//var actual = new StatUniversityTeacherStudentRatioController().FilterExecuting("").Where(x => x.SYSTEM_ID.Equals("2R") || x.SYSTEM_ID.Equals("4R") || x.SYSTEM_ID.Equals("5")).ToList();
        //	//檢核是否僅有二專(日)、學士(日)、五專
        //	//Assert.AreNotEqual(0, actual.Count());



        //	//直接查詢全部結果
        //	var actual1 = new SirdUniversityRegularResearchersController().FilterExecuting(combox.DefaultPamarter()).ToList();
        //	//直接勾選所有查詢條件，再查詢
        //	var actual2 = new SirdUniversityRegularResearchersController().FilterExecuting("").ToList();
        //	Assert.AreEqual(actual1.Count(), actual2.Count());
        //}

    }
}
