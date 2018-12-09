using System;
using System.Linq;
using System.Web;
using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Heip_Test;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json;
using OpenData.Controllers.Report.Research;

namespace OpenInfoUnitTestProject
{
    [TestClass]
    public class ResearchUnitTest
    {
        InitialComboboxFilter combox = new InitialComboboxFilter();
		private HEIPEntities HeipDb = new HEIPEntities();
		private HEIP_TEST_Entities HeipTestDb = new HEIP_TEST_Entities();

		[TestMethod]
        public void 研01_學校承接各單位資助各類計畫經費及其每師平均承接金額_以校統計()
        {
            if (combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致			
                var Actual = (from opendata in HeipDb.OPENDATA_SIRD_R_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT_RATIO_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_SIRD_R_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT_RATIO_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));
                #endregion
            }

            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");
            
            if(combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new SirdIndustryCooperativeResearchProjectRatioController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new SirdIndustryCooperativeResearchProjectRatioController().FilterExecuting("").ToList();

                Assert.AreEqual(actual1.Count(), actual2.Count());
            }
            

			//關閉資料庫連線
			HeipDb.Dispose(); HeipTestDb.Dispose();
		}

        [TestMethod]
        public void 研02_學校承接各單位資助產學合作計畫經費及其每師平均承接金額_以校統計()
        {
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致			
                var Actual = (from opendata in HeipDb.OPENDATA_SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));
                #endregion
            }

            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

            if(combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new SirdIndustryCooperativeResearchProjectController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new SirdIndustryCooperativeResearchProjectController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }
            

			//關閉資料庫連線
			HeipDb.Dispose(); HeipTestDb.Dispose();
		}

		[TestMethod]
		public void 研03_學校申請專利新品種及授權件數_以校統計()
		{
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致			
                var Actual = (from opendata in HeipDb.OPENDATA_R_SIRD_PATENT_AND_AUTHORIZED_COUNT_RATIO_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_R_SIRD_PATENT_AND_AUTHORIZED_COUNT_RATIO_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));

                #endregion
            }

            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

            if(combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new SirdPatentAndAuthorizedCountRatioController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new SirdPatentAndAuthorizedCountRatioController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }
			

			//關閉資料庫連線
			HeipDb.Dispose(); HeipTestDb.Dispose();
		}

		[TestMethod]
		public void 研04_學校各種智慧財產權衍生運用總金額_以校統計()
		{
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致			
                var Actual = (from opendata in HeipDb.OPENDATA_SIRD_R_INTELLECTUAL_PROPERTY_USE_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_SIRD_R_INTELLECTUAL_PROPERTY_USE_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));

                #endregion
            }

            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

            if(combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new SirdIntellectualPropertyUseController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new SirdIntellectualPropertyUseController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }
			

			//關閉資料庫連線
			HeipDb.Dispose(); HeipTestDb.Dispose();
		}

		[TestMethod]
		public void 研05_專任教師獲資助學術研究計畫經費及其每師平均承接金額_以校統計()
		{
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致			
                var Actual = (from opendata in HeipDb.OPENDATA_SIRD_R_REGULAR_TEACHER_SURVEY_PROJECT_FUNDS_REPORT_VIEW
                              orderby opendata.YEAR, opendata.UNIVERSITY_ID
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_SIRD_R_REGULAR_TEACHER_SURVEY_PROJECT_FUNDS_REPORT_VIEW
                                  orderby opendata.YEAR, opendata.UNIVERSITY_ID
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));

                #endregion
            }

            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

            if(combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new SirdRegularTeacherSurveyProjectFundsController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new SirdRegularTeacherSurveyProjectFundsController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }
			

			//關閉資料庫連線
			HeipDb.Dispose(); HeipTestDb.Dispose();
		}

		//[TestMethod]
		//public void 研06_學校及專任教師學術交流活動情形表_以校統計()
		//{
		//	//製作假的HttpContext
		//	HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

		//	//直接查詢全部結果
		//	var actual1 = new SirdFullTeacherAndForeignExpertAcadExchangeController().FilterExecuting(combox.DefaultPamarter()).ToList();
		//	//直接勾選所有查詢條件，再查詢
		//	var actual2 = new SirdFullTeacherAndForeignExpertAcadExchangeController().FilterExecuting("").ToList();
		//	Assert.AreEqual(actual1.Count(), actual2.Count());
		//}


		//[TestMethod]
		//public void 研07_學校辦理國際及兩岸學術交流活動統計_以校統計()
		//{
		//	//製作假的HttpContext
		//	HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

		//	//直接查詢全部結果
		//	var actual1 = new SirdInternationalAndCorssStraitSeminarController().FilterExecuting(combox.DefaultPamarter()).ToList();
		//	//直接勾選所有查詢條件，再查詢
		//	var actual2 = new SirdInternationalAndCorssStraitSeminarController().FilterExecuting("").ToList();
		//	Assert.AreEqual(actual1.Count(), actual2.Count());
		//}

		//[TestMethod]
		//public void 研08_學校承接產學計畫案件數表_以校統計()
		//{
		//	//製作假的HttpContext
		//	HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

		//	//直接查詢全部結果
		//	var actual1 = new SirdIndustryCooperativeResearchProjectCaseController().FilterExecuting(combox.DefaultPamarter()).ToList();
		//	//直接勾選所有查詢條件，再查詢
		//	var actual2 = new SirdIndustryCooperativeResearchProjectCaseController().FilterExecuting("").ToList();
		//	Assert.AreEqual(actual1.Count(), actual2.Count());
		//}

		//[TestMethod]
		//public void 研09_1_專任教師展演活動_以系所統計()
		//{
		//	//製作假的HttpContext
		//	HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

		//	//直接查詢全部結果
		//	var actual1 = new SirdRegularTeacherActivitiesController().FilterExecuting(combox.DefaultPamarter()).ToList();
		//	//直接勾選所有查詢條件，再查詢
		//	var actual2 = new SirdRegularTeacherActivitiesController().FilterExecuting("").ToList();
		//	Assert.AreEqual(actual1.Count(), actual2.Count());
		//}

		//[TestMethod]
		//public void 研09_2_專任教師展演活動_以校統計()
		//{
		//	//製作假的HttpContext
		//	HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

		//	//直接查詢全部結果
		//	var actual1 = new SirdUniversityRegularTeacherActivitiesController().FilterExecuting(combox.DefaultPamarter()).ToList();
		//	//直接勾選所有查詢條件，再查詢
		//	var actual2 = new SirdUniversityRegularTeacherActivitiesController().FilterExecuting("").ToList();
		//	Assert.AreEqual(actual1.Count(), actual2.Count());
		//}
	}
}
