using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Heip_Test;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json;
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
		private HEIPEntities HeipDb = new HEIPEntities();
		private HEIP_TEST_Entities HeipTestDb = new HEIP_TEST_Entities();

		[TestMethod]
		public void 校01_1_日間學制班以下學費雜費收費基準_以系所統計()
		{
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致			
                var Actual = (from opendata in HeipDb.OPENDATA_U_SIRD_SCHOOL_FEES_CHARGES_STANDARDS_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_U_SIRD_SCHOOL_FEES_CHARGES_STANDARDS_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));
                #endregion
            }


            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

			//var actual = new SirdSchoolFeesChargesStandardsController().FilterExecuting("").Where(x => x.SYSTEM_ID.Equals("2R") || x.SYSTEM_ID.Equals("4R") || x.SYSTEM_ID.Equals("5")).ToList();
			////檢核是否僅有二專(日)、學士(日)、五專
			//Assert.AreNotEqual(0, actual.Count());

			var actual = new SirdSchoolFeesChargesStandardsController().FilterExecuting("").Where(x => x.HEIP_SYSTEM_ID.Contains("T")).ToList();
			//檢核是否有進修/夜間學制
			Assert.AreEqual(0, actual.Count());

            if(combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new SirdSchoolFeesChargesStandardsController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new SirdSchoolFeesChargesStandardsController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }

			

			//關閉資料庫連線
			HeipDb.Dispose();HeipTestDb.Dispose();
		}


		[TestMethod]
		public void 校01_2_日間學制班以下學費雜費收費基準_以學院統計()
		{
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致			
                var Actual = (from opendata in HeipDb.OPENDATA_SIRD_U_TUITION_TOLL_COLLEGE_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_SIRD_U_TUITION_TOLL_COLLEGE_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));
                #endregion
            }


            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

			//var actual = new SirdTuitionTollCollegeController().FilterExecuting("").Where(x => x.SYSTEM_ID.Equals("2R") || x.SYSTEM_ID.Equals("4R") || x.SYSTEM_ID.Equals("5")).ToList();
			////檢核是否僅有二專(日)、學士(日)、五專
			//Assert.AreNotEqual(0, actual.Count());

			//var actual = new SirdTuitionTollCollegeController().FilterExecuting("").Where(x => x..HEIP_SYSTEM_ID.Contains("T")).ToList();
			////檢核是否有進修/夜間學制
			//Assert.AreEqual(0, actual.Count());

            if(combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new SirdTuitionTollCollegeController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new SirdTuitionTollCollegeController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }
			

			//關閉資料庫連線
			HeipDb.Dispose();HeipTestDb.Dispose();
		}

		[TestMethod]
		public void 校02_日間學士班以下專業必_選修實際開設學分數_以系所統計()
		{
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致			
                var Actual = (from opendata in HeipDb.OPENDATA_SIRD_U_REQUIRED_ELECTIVE_SUBJECT_EARN_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_SIRD_U_REQUIRED_ELECTIVE_SUBJECT_EARN_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));
                #endregion
            }


            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

			var actual = new SirdRequiredElectiveSubjectEarnController().FilterExecuting("").Where(x => x.SYSTEM_ID.Equals("2R") || x.SYSTEM_ID.Equals("4R") || x.SYSTEM_ID.Equals("5")).ToList();
			//檢核是否僅有二專(日)、學士(日)、五專
			Assert.AreNotEqual(0, actual.Count());

			//var actua3 = new SirdRequiredElectiveSubjectEarnController().FilterExecuting("").Where(x => x.HEIP_SYSTEM_ID.Contains("T")).ToList();
			////檢核是否有進修/夜間學制
			//Assert.AreEqual(0, actual3.Count());

            if(combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new SirdRequiredElectiveSubjectEarnController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new SirdRequiredElectiveSubjectEarnController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }
			

			//關閉資料庫連線
			HeipDb.Dispose();HeipTestDb.Dispose();
		}

		[TestMethod]
        public void 校03_日間學士班以下畢業學分結構_以系所統計()
        {
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致			
                var Actual = (from opendata in HeipDb.OPENDATA_SIRD_U_REQUIRED_ELECTIVE_SUBJECT_EARN_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_SIRD_U_REQUIRED_ELECTIVE_SUBJECT_EARN_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));
                #endregion
            }


            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

            var actual = new SirdRequiredElectiveSubjectEarnController().FilterExecuting("").Where(x => x.SYSTEM_ID.Equals("2R") || x.SYSTEM_ID.Equals("4R") || x.SYSTEM_ID.Equals("5")).ToList();
            //檢核是否僅有二專(日)、學士(日)、五專
            Assert.AreNotEqual(0, actual.Count());

			//var actual = new SirdRequiredElectiveSubjectEarnController().FilterExecuting("").Where(x => x.HEIP_SYSTEM_ID.Contains("T")).ToList();
			////檢核是否有進修/夜間學制
			//Assert.AreEqual(0, actual.Count());

            if(combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new SirdRequiredElectiveSubjectEarnController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new SirdRequiredElectiveSubjectEarnController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }
			

			//關閉資料庫連線
			HeipDb.Dispose();HeipTestDb.Dispose();
		}

		[TestMethod]
		public void 校04_日間學士班以下學校課程授課人數及其比率_以校統計()
		{
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致			
                var Actual = (from opendata in HeipDb.OPENDATA_U_SIRD_COURSES_AND_RATIO_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_U_SIRD_COURSES_AND_RATIO_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));
                #endregion
            }


            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

			//var actual = new SirdCoursesAndRatioController().FilterExecuting("").Where(x => x.SYSTEM_ID.Equals("2R") || x.SYSTEM_ID.Equals("4R") || x.SYSTEM_ID.Equals("5")).ToList();
			////檢核是否僅有二專(日)、學士(日)、五專
			//Assert.AreNotEqual(0, actual.Count());

			var actual = new SirdCoursesAndRatioController().FilterExecuting("").Where(x => x.HEIP_SYSTEM_ID.Contains("T")).ToList();
			//檢核是否有進修/夜間學制
			Assert.AreEqual(0, actual.Count());

            if(combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new SirdCoursesAndRatioController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new SirdCoursesAndRatioController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }
			

			//關閉資料庫連線
			HeipDb.Dispose();HeipTestDb.Dispose();
		}
		[TestMethod]
		public void 校05_圖書館統計_以校統計()
		{
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致			
                var Actual = (from opendata in HeipDb.OPENDATA_STAT_U_LIBARY_STATISTICS_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_STAT_U_LIBARY_STATISTICS_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));
                #endregion
            }


            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

			//var actual = new StatLibaryController().FilterExecuting("").Where(x => x.SYSTEM_ID.Equals("2R") || x.SYSTEM_ID.Equals("4R") || x.SYSTEM_ID.Equals("5")).ToList();
			////檢核是否僅有二專(日)、學士(日)、五專
			//Assert.AreNotEqual(0, actual.Count());
					
            if(combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new StatLibaryController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new StatLibaryController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }
			

			//關閉資料庫連線
			HeipDb.Dispose();HeipTestDb.Dispose();
		}

		[TestMethod]
		public void 校06_近3年學校購買圖書資料費及其每生平均經費_以校統計()
		{
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致			
                var Actual = (from opendata in HeipDb.OPENDATA_STAT_U_LIBARY_BOOK_INFORMATION_FUNDING_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_STAT_U_LIBARY_BOOK_INFORMATION_FUNDING_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));
                #endregion
            }


            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

			//var actual = new StatLibaryBookInforMationFundingController().FilterExecuting("").Where(x => x.SYSTEM_ID.Equals("2R") || x.SYSTEM_ID.Equals("4R") || x.SYSTEM_ID.Equals("5")).ToList();
			////檢核是否僅有二專(日)、學士(日)、五專
			//Assert.AreNotEqual(0, actual.Count());


            if(combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new StatLibaryBookInforMationFundingController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new StatLibaryBookInforMationFundingController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }
			

			//關閉資料庫連線
			HeipDb.Dispose();HeipTestDb.Dispose();
		}

		[TestMethod]
		public void 校07_校舍及校地面積_以校統計()
		{
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致			
                var Actual = (from opendata in HeipDb.OPENDATA_STAT_U_SCHOOL_BUILDINGS_AND_AREA_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_STAT_U_SCHOOL_BUILDINGS_AND_AREA_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));
                #endregion
            }


            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

			//var actual = new StatSchoolBuildingsAndAreaController().FilterExecuting("").Where(x => x.SYSTEM_ID.Equals("2R") || x.SYSTEM_ID.Equals("4R") || x.SYSTEM_ID.Equals("5")).ToList();
			////檢核是否僅有二專(日)、學士(日)、五專
			//Assert.AreNotEqual(0, actual.Count());


            if(combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new StatSchoolBuildingsAndAreaController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new StatSchoolBuildingsAndAreaController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }
			

			//關閉資料庫連線
			HeipDb.Dispose();HeipTestDb.Dispose();
		}

		[TestMethod]
		public void 校08_學生宿舍床位數及其比率_以校統計()
		{
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致			
                var Actual = (from opendata in HeipDb.OPENDATA_STAT_U_STUDENT_DORMITORY_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_STAT_U_STUDENT_DORMITORY_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));
                #endregion
            }


            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

			//var actual = new StatStudentDormitoryController().FilterExecuting("").Where(x => x.SYSTEM_ID.Equals("2R") || x.SYSTEM_ID.Equals("4R") || x.SYSTEM_ID.Equals("5")).ToList();
			////檢核是否僅有二專(日)、學士(日)、五專
			//Assert.AreNotEqual(0, actual.Count());


            if(combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new StatStudentDormitoryController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new StatStudentDormitoryController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }
			

			//關閉資料庫連線
			HeipDb.Dispose();HeipTestDb.Dispose();
		}

		[TestMethod]
		public void 校09_提供一年級學生住宿人數及其比率_以校統計()
		{
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致			
                var Actual = (from opendata in HeipDb.OPENDATA_STAT_ACCOMMODATION_STATUS_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_STAT_ACCOMMODATION_STATUS_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));
                #endregion
            }


            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

			//var actual = new StatAccommodationStatusController().FilterExecuting("").Where(x => x.SYSTEM_ID.Equals("2R") || x.SYSTEM_ID.Equals("4R") || x.SYSTEM_ID.Equals("5")).ToList();
			////檢核是否僅有二專(日)、學士(日)、五專
			//Assert.AreNotEqual(0, actual.Count());


            if(combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new StatAccommodationStatusController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new StatAccommodationStatusController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }
			

			//關閉資料庫連線
			HeipDb.Dispose();HeipTestDb.Dispose();
		}

		[TestMethod]
		public void 校10_獲弱勢學生助學計畫補助之受惠學生人數及其比率_以校統計()
		{
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致			
                var Actual = (from opendata in HeipDb.OPENDATA_SIRD_U_ASSISTANCES_FOR_STUDENT_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_SIRD_U_ASSISTANCES_FOR_STUDENT_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));

                #endregion
            }

            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

			//var actual = new SirdAssistancesForStudentController().FilterExecuting("").Where(x => x.SYSTEM_ID.Equals("2R") || x.SYSTEM_ID.Equals("4R") || x.SYSTEM_ID.Equals("5")).ToList();
			////檢核是否僅有二專(日)、學士(日)、五專
			//Assert.AreNotEqual(0, actual.Count());


            if(combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new SirdAssistancesForStudentController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new SirdAssistancesForStudentController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }
			

			//關閉資料庫連線
			HeipDb.Dispose();HeipTestDb.Dispose();
		}

		[TestMethod]
		public void 校11_學校以自籌經費提供學生之助學金額_以校統計()
		{
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致			
                var Actual = (from opendata in HeipDb.OPENDATA_SIRD_ASSISTANCES_FOR_STUDENT_RESOURCE_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_SIRD_ASSISTANCES_FOR_STUDENT_RESOURCE_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));
                #endregion
            }


            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

			//var actual = new SirdAssistancesForStudentResourceController().FilterExecuting("").Where(x => x.SYSTEM_ID.Equals("2R") || x.SYSTEM_ID.Equals("4R") || x.SYSTEM_ID.Equals("5")).ToList();
			////檢核是否僅有二專(日)、學士(日)、五專
			//Assert.AreNotEqual(0, actual.Count());


            if(combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new SirdAssistancesForStudentResourceController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new SirdAssistancesForStudentResourceController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }
			

			//關閉資料庫連線
			HeipDb.Dispose();HeipTestDb.Dispose();
		}

		[TestMethod]
		public void 校12_學雜費減免人數_以校統計()
		{
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致			
                var Actual = (from opendata in HeipDb.OPENDATA_MOE_U_TUITIONS_FEES_WAVIER_STATISTICS_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_MOE_U_TUITIONS_FEES_WAVIER_STATISTICS_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));
                #endregion
            }


            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

			//var actual = new MoeTuitionsFeesWavierController().FilterExecuting("").Where(x => x.SYSTEM_ID.Equals("2R") || x.SYSTEM_ID.Equals("4R") || x.SYSTEM_ID.Equals("5")).ToList();
			////檢核是否僅有二專(日)、學士(日)、五專
			//Assert.AreNotEqual(0, actual.Count());
            
            if(combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new MoeTuitionsFeesWavierController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new MoeTuitionsFeesWavierController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }
			

			//關閉資料庫連線
			HeipDb.Dispose();HeipTestDb.Dispose();
		}

		[TestMethod]
		public void 校13_私立學校董事監察人名單及其任期資訊_以校統計()
		{
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致			
                var Actual = (from opendata in HeipDb.OPENDATA_U_SIRD_DIRECTOR_AND_SUPERVISOR_LIST_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_U_SIRD_DIRECTOR_AND_SUPERVISOR_LIST_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));

                #endregion
            }

            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

			//var actual = new SirdDirectorAndSupervisorListController().FilterExecuting("").Where(x => x.SYSTEM_ID.Equals("2R") || x.SYSTEM_ID.Equals("4R") || x.SYSTEM_ID.Equals("5")).ToList();
			////檢核是否僅有二專(日)、學士(日)、五專
			//Assert.AreNotEqual(0, actual.Count());


            if(combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new SirdDirectorAndSupervisorListController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new SirdDirectorAndSupervisorListController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }
			

			//關閉資料庫連線
			HeipDb.Dispose();HeipTestDb.Dispose();
		}

		[TestMethod]
		public void 校14_學校課程採購及校務資訊公開網址_以校統計()
		{
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致			
                var Actual = (from opendata in HeipDb.OPENDATA_U_SIRD_IR_WEBSITE_LIST_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_U_SIRD_IR_WEBSITE_LIST_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));
                #endregion
            }


            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

			//var actual = new SirdIRWebsiteListController().FilterExecuting("").Where(x => x.SYSTEM_ID.Equals("2R") || x.SYSTEM_ID.Equals("4R") || x.SYSTEM_ID.Equals("5")).ToList();
			////檢核是否僅有二專(日)、學士(日)、五專
			//Assert.AreNotEqual(0, actual.Count());


            if(combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new SirdIRWebsiteListController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new SirdIRWebsiteListController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }
			

			//關閉資料庫連線
			HeipDb.Dispose();HeipTestDb.Dispose();
		}

	}
}
