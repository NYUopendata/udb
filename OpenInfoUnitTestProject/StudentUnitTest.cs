using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Heip_Test;
using IP_Web.ReportBase.DataRequest;
using IP_Web.Domain.Student.ServiceLayer.ViewModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json;
using OpenData;
using OpenData.Controllers.Report.Student;
using OpenInfoUnitTestProject.DataBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using static OpenInfoUnitTestProject.ClassForTesting;


namespace OpenInfoUnitTestProject
{
    [TestClass]
    public class StudentUnitTest
    {
        InitialComboboxFilter combox = new InitialComboboxFilter();
        
                
        private HEIPEntities HeipDb = new HEIPEntities();
        private HEIP_TEST_Entities HeipTestDb = new HEIP_TEST_Entities();

        

        [TestMethod]
        public void 學01_1正式學籍在學學生人數_以系所統計()
        {            
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致
                ////取用CheckDb view 確認HEIP HEIP_TEST 資料是否一致
                //using (CheckDBDataContext obj = new CheckDBDataContext())
                //{
                //    var actual3 = (from a in obj.OPENDATA_STAT_STUDENT_STATISTICS_REPORT_VIEW
                //                   select a).AsQueryable().ToList();
                //    Assert.AreEqual(0, actual3.Count());
                //}
                var Actual = (from opendata in HeipDb.OPENDATA_STAT_STUDENT_STATISTICS_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_STAT_STUDENT_STATISTICS_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));
                #endregion
            }



            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

            //不能出現進設學院、附設進專資料            
            Assert.IsFalse(new StatStudentController().FilterExecuting("").Any(x => x.HEIP_SYSTEM_ID.Equals("4TA") || x.HEIP_SYSTEM_ID.Equals("2TA")));

            if (combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new StatStudentController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new StatStudentController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }
			

            

            //關閉資料庫連線
            HeipDb.Dispose();HeipTestDb.Dispose();
        }


        [TestMethod]
		public void 學01_2正式學籍在學學生人數_以校統計()
		{
            if (combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致
                ////取用CheckDb view 確認HEIP HEIP_TEST 資料是否一致			
                //using (CheckDBDataContext obj = new CheckDBDataContext())
                //{
                //    var actual3 = (from a in obj.OPENDATA_STAT_S_UNIVERSITY_STUDENT_STATISTICS_REPORT_VIEW
                //                   select a).AsQueryable().ToList().Count();
                //    Assert.AreEqual(0, actual3);
                //}
                var Actual = (from opendata in HeipDb.OPENDATA_STAT_S_UNIVERSITY_STUDENT_STATISTICS_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_STAT_S_UNIVERSITY_STUDENT_STATISTICS_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));
                #endregion
            }


            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

            //不能出現進設學院、附設進專資料            
            Assert.IsFalse(new StatUniversityStudentController().FilterExecuting("").Any(x => x.HEIP_SYSTEM_ID.Equals("4TA") || x.HEIP_SYSTEM_ID.Equals("2TA")));

            if (combox.compareAllFilter)
            {
			    //直接查詢全部結果
			    var actual1 = new StatUniversityStudentController().FilterExecuting(combox.DefaultPamarter()).ToList();
			    //直接勾選所有查詢條件，再查詢
			    var actual2 = new StatUniversityStudentController().FilterExecuting("").ToList();
			    Assert.AreEqual(actual1.Count(), actual2.Count());
            }




            //關閉資料庫連線
            HeipDb.Dispose();HeipTestDb.Dispose();

        }

		[TestMethod]
		public void 學02_1畢業生數_以系統計()
		{
            if(combox.compareDB)
            {
				#region 比對兩個資料庫之sql_view是否一致
				////取用CheckDb view 確認HEIP HEIP_TEST 資料是否一致			
				//using (CheckDBDataContext obj = new CheckDBDataContext())
				//{
				//    var actual3 = (from a in obj.OPENDATA_S_STAT_GRADUATE_STUDENT_STATISTICS_REPORT_VIEW 
				//                   select a).AsQueryable().ToList().Count();
				//    Assert.AreEqual(0, actual3);
				//}
				var Actual = (from opendata in HeipDb.OPENDATA_S_STAT_GRADUATE_STUDENT_STATISTICS_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_S_STAT_GRADUATE_STUDENT_STATISTICS_REPORT_VIEW
								  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));
                #endregion
            }

            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");
            			
            //不能出現進設學院、附設進專資料            
            Assert.IsFalse(new StatGraduateStudentController().FilterExecuting("").Any(x => x.HEIP_SYSTEM_ID.Equals("4TA") || x.HEIP_SYSTEM_ID.Equals("2TA")));

            if (combox.compareAllFilter)
            {
			    //直接查詢全部結果
			    var actual1 = new StatGraduateStudentController().FilterExecuting(combox.DefaultPamarter()).ToList();
			    //直接勾選所有查詢條件，再查詢
			    var actual2 = new StatGraduateStudentController().FilterExecuting("").ToList();
			    Assert.AreEqual(actual1.Count(), actual2.Count());
            }




            //關閉資料庫連線
            HeipDb.Dispose();HeipTestDb.Dispose();
        }
        [TestMethod]
		public void 學02_2畢業生數_以校統計()
		{
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致
                ////取用CheckDb view 確認HEIP HEIP_TEST 資料是否一致			
                //using (CheckDBDataContext obj = new CheckDBDataContext())
                //{
                //    var actual3 = (from a in obj.OPENDATA_STAT_S_UNIVERSITY_GRADUATE_STUDENT_STATISTICS_REPORT_VIEW
                //                   select a).AsQueryable().ToList().Count();
                //    Assert.AreEqual(0, actual3);
                //}
                var Actual = (from opendata in HeipDb.OPENDATA_STAT_S_UNIVERSITY_GRADUATE_STUDENT_STATISTICS_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_STAT_S_UNIVERSITY_GRADUATE_STUDENT_STATISTICS_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));
                #endregion
            }

            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");
            			
            //不能出現進設學院、附設進專資料            
            Assert.IsFalse(new StatUniversityGraduateStudentController().FilterExecuting("").Any(x => x.HEIP_SYSTEM_ID.Equals("4TA") || x.HEIP_SYSTEM_ID.Equals("2TA")));

            if (combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new StatUniversityGraduateStudentController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new StatUniversityGraduateStudentController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }
			

            //關閉資料庫連線
            HeipDb.Dispose();HeipTestDb.Dispose();
        }

        [TestMethod]
		public void 學02_3境外學生畢業生數_以系所統計()
		{
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致            
                ////取用CheckDb view 確認HEIP HEIP_TEST 資料是否一致			
                //using (CheckDBDataContext obj = new CheckDBDataContext())
                //{
                //    var actual3 = (from a in obj.OPENDATA_S_STAT_FOREIGN_GRADUATE_STUDENT_STATISTICS_REPORT_VIEW
                //                   select a).AsQueryable().ToList().Count();
                //    Assert.AreEqual(0, actual3);
                //}
                var Actual = (from opendata in HeipDb.OPENDATA_S_STAT_FOREIGN_GRADUATE_STUDENT_STATISTICS_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_S_STAT_FOREIGN_GRADUATE_STUDENT_STATISTICS_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));
                    #endregion
            }

            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");
            			
            //不能出現進設學院、附設進專資料            
            Assert.IsFalse(new StatForeignGraduateStudentController().FilterExecuting("").Any(x => x.HEIP_SYSTEM_ID.Equals("4TA") || x.HEIP_SYSTEM_ID.Equals("2TA")));


            if (combox.compareAllFilter)
            {
			    //直接查詢全部結果
			    var actual1 = new StatForeignGraduateStudentController().FilterExecuting(combox.DefaultPamarter()).ToList();
			    //直接勾選所有查詢條件，再查詢
			    var actual2 = new StatForeignGraduateStudentController().FilterExecuting("").ToList();
			    Assert.AreEqual(actual1.Count(), actual2.Count());
            }




            //關閉資料庫連線
            HeipDb.Dispose();HeipTestDb.Dispose();
        }

		[TestMethod]
		public void 學02_4境外學生畢業生數_以校統計()
		{
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致            
                ////取用CheckDb view 確認HEIP HEIP_TEST 資料是否一致			
                //using (CheckDBDataContext obj = new CheckDBDataContext())
                //{
                //    var actual3 = (from a in obj.OPENDATA_S_STAT_UNIVERSITY_FOREIGN_GRADUATE_STUDENT_STATISTICS_REPORT_VIEW
                //                   select a).AsQueryable().ToList().Count();
                //    Assert.AreEqual(0, actual3);
                //}
                var Actual = (from opendata in HeipDb.OPENDATA_S_STAT_UNIVERSITY_FOREIGN_GRADUATE_STUDENT_STATISTICS_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_S_STAT_UNIVERSITY_FOREIGN_GRADUATE_STUDENT_STATISTICS_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));
                #endregion

            }

            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

			
            //不能出現進設學院、附設進專資料            
            Assert.IsFalse(new StatUniversityForeignGraduateStudentController().FilterExecuting("").Any(x => x.HEIP_SYSTEM_ID.Equals("4TA") || x.HEIP_SYSTEM_ID.Equals("2TA")));

            if (combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new StatUniversityForeignGraduateStudentController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new StatUniversityForeignGraduateStudentController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }
			


            //關閉資料庫連線
            HeipDb.Dispose();HeipTestDb.Dispose();
        }


		[TestMethod]
		public void 學03_1境外學位生數及其在學比率_以系統計()
		{
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致            
                ////取用CheckDb view 確認HEIP HEIP_TEST 資料是否一致			
                //using (CheckDBDataContext obj = new CheckDBDataContext())
                //{
                //    var actual3 = (from a in obj.OPENDATA_STAT_FOREIGN_STUDENT_STATISTICS_REPORT_VIEW
                //                   select a).AsQueryable().ToList().Count();
                //    Assert.AreEqual(0, actual3);
                //}
                var Actual = (from opendata in HeipDb.OPENDATA_STAT_FOREIGN_STUDENT_STATISTICS_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_STAT_FOREIGN_STUDENT_STATISTICS_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));
                #endregion
            }


            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");
            			
            //不能出現進設學院、附設進專資料
            Assert.IsFalse(new StatForeignStudentController().FilterExecuting("").Any(x => x.HEIP_SYSTEM_ID.Equals("4TA") || x.HEIP_SYSTEM_ID.Equals("2TA")));

            if (combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new StatForeignStudentController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new StatForeignStudentController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }
			


            //關閉資料庫連線
            HeipDb.Dispose();HeipTestDb.Dispose();
        }
		[TestMethod]
		public void 學03_2外國學生數及其在學比率_以系統計()
		{
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致            
                ////取用CheckDb view 確認HEIP HEIP_TEST 資料是否一致			
                //using (CheckDBDataContext obj = new CheckDBDataContext())
                //{
                //    var actual3 = (from a in obj.OPENDATA_STAT_S_STUDENT_FOREIGN_STATISTICS_REPORT_VIEW
                //                   select a).AsQueryable().ToList().Count();
                //    Assert.AreEqual(0, actual3);
                //}
                var Actual = (from opendata in HeipDb.OPENDATA_STAT_S_STUDENT_FOREIGN_STATISTICS_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_STAT_S_STUDENT_FOREIGN_STATISTICS_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));
                #endregion
            }


            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

            //不能出現進設學院、附設進專資料
            Assert.IsFalse(new StatStudentForeignController().FilterExecuting("").Any(x => x.HEIP_SYSTEM_ID.Equals("4TA") || x.HEIP_SYSTEM_ID.Equals("2TA")));

            if (combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new StatStudentForeignController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new StatStudentForeignController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }
			


            //關閉資料庫連線
            HeipDb.Dispose();HeipTestDb.Dispose();
        }
		[TestMethod]
		public void 學03_3僑生港澳生數及其在學比率_以系統計()
		{
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致            
                ////取用CheckDb view 確認HEIP HEIP_TEST 資料是否一致			
                //using (CheckDBDataContext obj = new CheckDBDataContext())
                //{
                //    var actual3 = (from a in obj.OPENDATA_STAT_S_STUDENT_OVERSEAS_HK_STATISTICS_REPORT_VIEW
                //                   select a).AsQueryable().ToList().Count();
                //    Assert.AreEqual(0, actual3);
                //}
                var Actual = (from opendata in HeipDb.OPENDATA_STAT_S_STUDENT_OVERSEAS_HK_STATISTICS_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_STAT_S_STUDENT_OVERSEAS_HK_STATISTICS_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));
                #endregion
            }


            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");
            			
            //不能出現進設學院、附設進專資料
            Assert.IsFalse(new StatStudentOverseasHKController().FilterExecuting("").Any(x => x.HEIP_SYSTEM_ID.Equals("4TA") || x.HEIP_SYSTEM_ID.Equals("2TA")));

            if (combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new StatStudentOverseasHKController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new StatStudentOverseasHKController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }
			


            //關閉資料庫連線
            HeipDb.Dispose();HeipTestDb.Dispose();
        }
		[TestMethod]
		public void 學03_4大陸學位生數及其在學比率_以系統計()
		{
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致            
                ////取用CheckDb view 確認HEIP HEIP_TEST 資料是否一致			
                //using (CheckDBDataContext obj = new CheckDBDataContext())
                //{
                //    var actual3 = (from a in obj.OPENDATA_STAT_S_STUDENT_CHINA_STATISTICS_REPORT_VIEW
                //                   select a).AsQueryable().ToList().Count();
                //    Assert.AreEqual(0, actual3);
                //}
                var Actual = (from opendata in HeipDb.OPENDATA_STAT_S_STUDENT_CHINA_STATISTICS_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_STAT_S_STUDENT_CHINA_STATISTICS_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));
                #endregion
            }


            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

            //不能出現進設學院、附設進專資料
            Assert.IsFalse(new StatStudentChinaController().FilterExecuting("").Any(x => x.HEIP_SYSTEM_ID.Equals("4TA") || x.HEIP_SYSTEM_ID.Equals("2TA")));

            if (combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new StatStudentChinaController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new StatStudentChinaController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }
			


            //關閉資料庫連線
            HeipDb.Dispose();HeipTestDb.Dispose();
        }


		[TestMethod]
        public void 學04_日間學士班以下申請延長修業年限之延修生數_以系所統計()
        {
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致            
                ////取用CheckDb view 確認HEIP HEIP_TEST 資料是否一致			
                //using (CheckDBDataContext obj = new CheckDBDataContext())
                //{
                //    var actual3 = (from a in obj.OPENDATA_SIRD_S_PROLONGED_STUDY_STUDENTS_STATISTICS_REPORT_VIEW
                //                   select a).AsQueryable().ToList().Count();
                //    Assert.AreEqual(0, actual3);
                //}
                var Actual = (from opendata in HeipDb.OPENDATA_SIRD_S_PROLONGED_STUDY_STUDENTS_STATISTICS_REPORT_VIEW
                              select opendata).OrderBy(x => x.Year).ThenBy(x => x.University_ID).ThenBy(x => x.SORTING_CODE).ThenBy(x => x.Gender_ID);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_SIRD_S_PROLONGED_STUDY_STUDENTS_STATISTICS_REPORT_VIEW
                                  select opendata).OrderBy(x => x.Year).ThenBy(x => x.University_ID).ThenBy(x => x.SORTING_CODE).ThenBy(x => x.Gender_ID);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));
                #endregion
            }


            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

            //不該出現進修/夜間學制
            Assert.IsFalse(new SirdProlongedStudyStudentController().FilterExecuting("").Any(x => x.HEIP_SYSTEM_ID.Contains("T")));

            if (combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new SirdProlongedStudyStudentController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new SirdProlongedStudyStudentController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }
            


            //關閉資料庫連線
            HeipDb.Dispose();HeipTestDb.Dispose();
        }

        [TestMethod]
        public void 學05_日間學制本國學生出國進修交流人數_以系所統計()
        {
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致
                ////取用CheckDb view 確認HEIP HEIP_TEST 資料是否一致
                //int actual3;
                //using (CheckDBDataContext obj = new CheckDBDataContext())
                //{
                //	actual3 = (from a in obj.OPENDATA_SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS_REPORT_VIEW
                //			   select a).AsQueryable().ToList().Count();
                //}
                //Assert.AreEqual(0, actual3);
                var Actual = (from opendata in HeipDb.OPENDATA_SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));
                #endregion
            }


            var ActualForFilter = (from opendata in HeipDb.OPENDATA_SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS_REPORT_VIEW
                              //select opendata);
                                  select new OpenDataViewModelForTesting
                                  {
                                      YEAR = opendata.YEAR.ToString(),
                                      BUILD_TYPE_ID = opendata.BUILD_TYPE_ID,
                                      UNIVERSITY_TYPE_ID = opendata.UNIVERSITY_TYPE_ID,
                                      UNIVERSITY_KEY = opendata.UNIVERSITY_KEY,
                                      UNIVERSITY_NAME = opendata.UNIVERSITY_NAME,
                                      ISCED_ID = opendata.ISCED_ID,
                                      ISCED_NAME = opendata.ISCED_NAME,
                                      HEIP_SYSTEM_ID = opendata.HEIP_SYSTEM_ID,
                                      AREA_ID = opendata.AREA_ID,
                                      AREA_NAME = opendata.AREA_NAME,
                                      D_7_COUNT = opendata.D_7_COUNT.ToString(),
                                      D_8_COUNT = opendata.D_8_COUNT.ToString(),
                                      D_9_COUNT = opendata.D_9_COUNT.ToString(),
                                      D_10_COUNT = opendata.D_10_COUNT.ToString(),
                                      D_11_COUNT = opendata.D_11_COUNT.ToString(),
                                      D_12_COUNT = opendata.D_12_COUNT.ToString(),
                                      ACTIVE = opendata.ACTIVE
                                  }
                          );

            
            //不該出現進修/夜間學制
            Assert.IsFalse(ActualForFilter.Any(X => X.HEIP_SYSTEM_ID.Equals("T")));
            
            if (combox.compareAllFilter)
            {
                //直接勾選所有查詢條件，再查詢            
                var FilterData = combox.FilterExecuting(ActualForFilter.ToList(), combox.DefaultPamarter());
                Assert.AreEqual(ActualForFilter.Count(), FilterData.Count());
            }

            ////製作假的HttpContext
            //HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

            //var actual = new SirdContinuingEducationAndExchangeStudentController().FilterExecuting("").Where(x => x.HEIP_SYSTEM_ID.Contains("T")).ToList();
            ////檢核是否有進修/夜間學制
            //Assert.AreEqual(0, actual.Count());


            ////直接查詢全部結果
            //var actual1 = new SirdContinuingEducationAndExchangeStudentController().FilterExecuting(combox.DefaultPamarter()).ToList();
            ////直接勾選所有查詢條件，再查詢
            //var actual2 = new SirdContinuingEducationAndExchangeStudentController().FilterExecuting("").ToList();
            //Assert.AreEqual(actual1.Count(), actual2.Count());

            

            //關閉資料庫連線
            HeipDb.Dispose();HeipTestDb.Dispose();
        }

        [TestMethod]
		public void 學06_修讀校際選課人次_以系所統計()
		{
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致            
                ////取用CheckDb view 確認HEIP HEIP_TEST 資料是否一致			
                //using (CheckDBDataContext obj = new CheckDBDataContext())
                //{
                //    var actual3 = (from a in obj.OPENDATA_SIRD_S_STUDY_SITUATION_INTERSCHOLASTIC_STATISTICS_REPORT_VIEW
                //                   select a).AsQueryable().ToList().Count();
                //    Assert.AreEqual(0, actual3);
                //}
                var Actual = (from opendata in HeipDb.OPENDATA_SIRD_S_STUDY_SITUATION_INTERSCHOLASTIC_STATISTICS_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_SIRD_S_STUDY_SITUATION_INTERSCHOLASTIC_STATISTICS_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));
                #endregion
            }


            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");
            
            if(combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new SirdStudySituationInterscholasticController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new SirdStudySituationInterscholasticController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }
			



            //關閉資料庫連線
            HeipDb.Dispose();HeipTestDb.Dispose();
        }

		[TestMethod]
		public void 學07_修讀輔系人次_以系所統計()
		{
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致            
                ////取用CheckDb view 確認HEIP HEIP_TEST 資料是否一致			
                //using (CheckDBDataContext obj = new CheckDBDataContext())
                //{
                //    var actual3 = (from a in obj.OPENDATA_SIRD_STUDY_SITUATION_MINOR_STATISTICS_REPORT_VIEW
                //                   select a).AsQueryable().ToList().Count();
                //    Assert.AreEqual(0, actual3);
                //}
                var Actual = (from opendata in HeipDb.OPENDATA_SIRD_STUDY_SITUATION_MINOR_STATISTICS_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_SIRD_STUDY_SITUATION_MINOR_STATISTICS_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));
                #endregion
            }


            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");
            
            if(combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new SirdStudySituationMinorController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new SirdStudySituationMinorController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }
			


            //關閉資料庫連線
            HeipDb.Dispose();HeipTestDb.Dispose();
        }


		[TestMethod]
		public void 學08_修讀雙主修人次_以系所統計()
		{
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致            
                ////取用CheckDb view 確認HEIP HEIP_TEST 資料是否一致			
                //using (CheckDBDataContext obj = new CheckDBDataContext())
                //{
                //    var actual3 = (from a in obj.OPENDATA_SIRD_STUDY_SITUATION_DOUBLE_MAJOR_STATISTICS_REPORT_VIEW
                //                   select a).AsQueryable().ToList().Count();
                //    Assert.AreEqual(0, actual3);
                //}
                var Actual = (from opendata in HeipDb.OPENDATA_SIRD_STUDY_SITUATION_DOUBLE_MAJOR_STATISTICS_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_SIRD_STUDY_SITUATION_DOUBLE_MAJOR_STATISTICS_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));
                #endregion
            }


            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");
            
            if(combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new SirdStudySituationDoubleMajorController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new SirdStudySituationDoubleMajorController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }
			



            //關閉資料庫連線
            HeipDb.Dispose();HeipTestDb.Dispose();
        }


		[TestMethod]
        public void 學09_學校雙聯合作案件數_以系所統計()
        {
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致            
                ////取用CheckDb view 確認HEIP HEIP_TEST 資料是否一致			
                //using (CheckDBDataContext obj = new CheckDBDataContext())
                //{
                //    var actual3 = (from a in obj.OPENDATA_SIRD_S_JOINT_DUAL_DEGREE_CASE_REPORT_VIEW
                //                   select a).AsQueryable().ToList().Count();
                //    Assert.AreEqual(0, actual3);
                //}
                var Actual = (from opendata in HeipDb.OPENDATA_SIRD_S_JOINT_DUAL_DEGREE_CASE_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_SIRD_S_JOINT_DUAL_DEGREE_CASE_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));
                #endregion
            }


            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

            //應該要出現「不分學制」
            Assert.IsTrue(new SirdJointDualDegreeCaseController().FilterExecuting("").Any(x => x.HEIP_SYSTEM_ID.Contains("Other")));
            

            if(combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new StatStudentController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new StatStudentController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }
            



            //關閉資料庫連線
            HeipDb.Dispose();HeipTestDb.Dispose();
        }

        [TestMethod]
        public void 學10_日間學制修讀雙聯學制學生數_以系所統計()
        {
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致            
                ////取用CheckDb view 確認HEIP HEIP_TEST 資料是否一致			
                //using (CheckDBDataContext obj = new CheckDBDataContext())
                //{
                //    var actual3 = (from a in obj.OPENDATA_SIRD_S_JOINT_DUAL_DEGREE_STUDENT_STATISTICS_REPORT_VIEW
                //                   select a).AsQueryable().ToList().Count();
                //    Assert.AreEqual(0, actual3);
                //}
                var Actual = (from opendata in HeipDb.OPENDATA_SIRD_S_JOINT_DUAL_DEGREE_STUDENT_STATISTICS_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_SIRD_S_JOINT_DUAL_DEGREE_STUDENT_STATISTICS_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));
                #endregion
            }


            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

            //不該出現進修/夜間學制
            Assert.IsFalse(new SirdJointDualDegreeStudentController().FilterExecuting("").Any(x => x.HEIP_SYSTEM_ID.Contains("T")));
            
            if(combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new SirdJointDualDegreeStudentController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new SirdJointDualDegreeStudentController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }
            



            //關閉資料庫連線
            HeipDb.Dispose();HeipTestDb.Dispose();
        }

		[TestMethod]
		public void 學11_學校建立跨國學位合作雙聯學制之校數_以系所統計()
		{
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致            
                ////取用CheckDb view 確認HEIP HEIP_TEST 資料是否一致			
                //using (CheckDBDataContext obj = new CheckDBDataContext())
                //{
                //    var actual3 = (from a in obj.OPENDATA_SIRD_S_JOINT_DUAL_TRANSNATIONAL_DEGREE_REPORT_VIEW
                //                   select a).AsQueryable().ToList().Count();
                //    Assert.AreEqual(0, actual3);
                //}
                var Actual = (from opendata in HeipDb.OPENDATA_SIRD_S_JOINT_DUAL_TRANSNATIONAL_DEGREE_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_SIRD_S_JOINT_DUAL_TRANSNATIONAL_DEGREE_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));
                #endregion
            }


            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");
            

            if(combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new SirdJointDualTransnationalDegreeController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new SirdJointDualTransnationalDegreeController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }
			


            //關閉資料庫連線
            HeipDb.Dispose();HeipTestDb.Dispose();
        }


		[TestMethod]
        public void 學12_1新生註冊率_以系所統計()
        {
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致            
                ////取用CheckDb view 確認HEIP HEIP_TEST 資料是否一致			
                //using (CheckDBDataContext obj = new CheckDBDataContext())
                //{
                //    var actual3 = (from a in obj.OPENDATA_STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS_REPORT_VIEW
                //                   select a).AsQueryable().ToList().Count();
                //    Assert.AreEqual(0, actual3);
                //}
                var Actual = (from opendata in HeipDb.OPENDATA_STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));
                #endregion
            }


            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");
                        
            
            //應該要出現進設學院、附設進專資料            
            Assert.IsTrue(new StatDepartmentRegistrationRateController().FilterExecuting("").Any(x => x.HEIP_SYSTEM_ID.Equals("4TA") || x.HEIP_SYSTEM_ID.Equals("2TA")));



            if (combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new StatDepartmentRegistrationRateController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new StatDepartmentRegistrationRateController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }
            


            //關閉資料庫連線
            HeipDb.Dispose();HeipTestDb.Dispose();
        }

        [TestMethod]
        public void 學12_2新生註冊率_以校學制統計()
        {
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致            
                ////取用CheckDb view 確認HEIP HEIP_TEST 資料是否一致			
                //using (CheckDBDataContext obj = new CheckDBDataContext())
                //{
                //    var actual3 = (from a in obj.OPENDATA_STAT_SYSTEM_REGISTRATION_RATE_STATISTICS_REPORT_VIEW
                //                   select a).AsQueryable().ToList().Count();
                //    Assert.AreEqual(0, actual3);
                //}
                var Actual = (from opendata in HeipDb.OPENDATA_STAT_SYSTEM_REGISTRATION_RATE_STATISTICS_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_STAT_SYSTEM_REGISTRATION_RATE_STATISTICS_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));
                #endregion
            }


            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");
            
            //應該要出現進設學院、附設進專資料            
            Assert.IsTrue(new StatSystemRegistrationRateController().FilterExecuting("").Any(x => x.HEIP_SYSTEM_ID.Equals("4TA") || x.HEIP_SYSTEM_ID.Equals("2TA")));


            if (combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new StatSystemRegistrationRateController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new StatSystemRegistrationRateController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }
            


            //關閉資料庫連線
            HeipDb.Dispose();HeipTestDb.Dispose();
        }

		[TestMethod]
		public void 學12_3新生註冊率_以校統計()
		{
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致            
                ////取用CheckDb view 確認HEIP HEIP_TEST 資料是否一致			
                //using (CheckDBDataContext obj = new CheckDBDataContext())
                //{
                //    var actual3 = (from a in obj.OPENDATA_STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS_REPORT_VIEW
                //                   select a).AsQueryable().ToList().Count();
                //    Assert.AreEqual(0, actual3);
                //}
                var Actual = (from opendata in HeipDb.OPENDATA_STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));
                #endregion
            }


            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");
            			
            if(combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new StatUniversityRegistrationRateController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new StatUniversityRegistrationRateController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }
			



            //關閉資料庫連線
            HeipDb.Dispose();HeipTestDb.Dispose();
        }


		[TestMethod]
		public void 學13_1休學人數_以系統計()
		{
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致            
                ////取用CheckDb view 確認HEIP HEIP_TEST 資料是否一致			
                //using (CheckDBDataContext obj = new CheckDBDataContext())
                //{
                //    var actual3 = (from a in obj.OPENDATA_STAT_SUSPEND_STUDENT_STATISTICS_REPORT_VIEW
                //                   select a).AsQueryable().ToList().Count();
                //    Assert.AreEqual(0, actual3);
                //}
                var Actual = (from opendata in HeipDb.OPENDATA_STAT_SUSPEND_STUDENT_STATISTICS_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_STAT_SUSPEND_STUDENT_STATISTICS_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));
                #endregion
            }


            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");
            			
            //不能出現進設學院、附設進專資料
            Assert.IsFalse(new StatSuspendStudentController().FilterExecuting("").Any(x => x.HEIP_SYSTEM_ID.Equals("4TA") || x.HEIP_SYSTEM_ID.Equals("2TA")));


            if (combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new StatSuspendStudentController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new StatSuspendStudentController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }
			



            //關閉資料庫連線
            HeipDb.Dispose();HeipTestDb.Dispose();
        }

		[TestMethod]
		public void 學13_2休學人數_以校統計()
		{
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致            
                ////取用CheckDb view 確認HEIP HEIP_TEST 資料是否一致			
                //using (CheckDBDataContext obj = new CheckDBDataContext())
                //{
                //    var actual3 = (from a in obj.OPENDATA_STAT_UNIVERSITY_SUSPEND_STUDENT_STATISTICS_REPORT_VIEW
                //                   select a).AsQueryable().ToList().Count();
                //    Assert.AreEqual(0, actual3);
                //}
                var Actual = (from opendata in HeipDb.OPENDATA_STAT_UNIVERSITY_SUSPEND_STUDENT_STATISTICS_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_STAT_UNIVERSITY_SUSPEND_STUDENT_STATISTICS_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));
                #endregion
            }


            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

            //不能出現進設學院、附設進專資料
            Assert.IsFalse(new StatUniversitySuspendStudentController().FilterExecuting("").Any(x => x.HEIP_SYSTEM_ID.Equals("4TA") || x.HEIP_SYSTEM_ID.Equals("2TA")));


            if (combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new StatUniversitySuspendStudentController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new StatUniversitySuspendStudentController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }
			



            //關閉資料庫連線
            HeipDb.Dispose();HeipTestDb.Dispose();
        }

		[TestMethod]
		public void 學13_1退學人數_以系統計()
		{
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致            
                ////取用CheckDb view 確認HEIP HEIP_TEST 資料是否一致			
                //using (CheckDBDataContext obj = new CheckDBDataContext())
                //{
                //    var actual3 = (from a in obj.OPENDATA_STAT_DROP_OUT_STUDENT_STATISTICS_REPORT_VIEW
                //                   select a).AsQueryable().ToList().Count();
                //    Assert.AreEqual(0, actual3);
                //}
                var Actual = (from opendata in HeipDb.OPENDATA_STAT_DROP_OUT_STUDENT_STATISTICS_REPORT_VIEW
                              select opendata).OrderBy(x => x.UNIVERSITY_ID).ThenBy(x => x.ISCED_NAME).ThenBy(x => x.SORTING_CODE);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_STAT_DROP_OUT_STUDENT_STATISTICS_REPORT_VIEW
                                  select opendata).OrderBy(x => x.UNIVERSITY_ID).ThenBy(x => x.ISCED_NAME).ThenBy(x => x.SORTING_CODE);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));
                #endregion
            }


            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");
            			
            //不能出現進設學院、附設進專資料
            Assert.IsFalse(new StatDropOutStudentController().FilterExecuting("").Any(x => x.HEIP_SYSTEM_ID.Equals("4TA") || x.HEIP_SYSTEM_ID.Equals("2TA")));


            if (combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new StatDropOutStudentController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new StatDropOutStudentController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }
			


            //關閉資料庫連線
            HeipDb.Dispose();HeipTestDb.Dispose();
        }

		[TestMethod]
		public void 學13_2退學人數_以校統計()
		{
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致            
                ////取用CheckDb view 確認HEIP HEIP_TEST 資料是否一致			
                //using (CheckDBDataContext obj = new CheckDBDataContext())
                //{
                //    var actual3 = (from a in obj.OPENDATA_STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS_REPORT_VIEW
                //                   select a).AsQueryable().ToList().Count();
                //    Assert.AreEqual(0, actual3);
                //}
                var Actual = (from opendata in HeipDb.OPENDATA_STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));
                #endregion
            }


            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");
            			
            //不能出現進設學院、附設進專資料
            Assert.IsFalse(new StatUniversityDropOutStudentController().FilterExecuting("").Any(x => x.HEIP_SYSTEM_ID.Equals("4TA") || x.HEIP_SYSTEM_ID.Equals("2TA")));
            
            if (combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new StatUniversityDropOutStudentController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new StatUniversityDropOutStudentController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }
			


            //關閉資料庫連線
            HeipDb.Dispose();HeipTestDb.Dispose();
        }

		[TestMethod]
		public void 學15_在學學生參與競賽論文出版等成效_以校學制統計()
		{
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致            
                ////取用CheckDb view 確認HEIP HEIP_TEST 資料是否一致			
                //using (CheckDBDataContext obj = new CheckDBDataContext())
                //{
                //    var actual3 = (from a in obj.OPENDATA_S_SIRD_UNIVERSITY_PARTICIPATION_REPORT_VIEW
                //                   select a).AsQueryable().ToList().Count();
                //    Assert.AreEqual(0, actual3);
                //}
                var Actual = (from opendata in HeipDb.OPENDATA_S_SIRD_UNIVERSITY_PARTICIPATION_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_S_SIRD_UNIVERSITY_PARTICIPATION_REPORT_VIEW
                                  select opendata);


                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));
                #endregion
            }


            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");
            			
            //不能出現進設學院、附設進專資料
            Assert.IsFalse(new SirdUniversityParticipationController().FilterExecuting("").Any(x => x.HEIP_SYSTEM_ID.Equals("4TA") || x.HEIP_SYSTEM_ID.Equals("2TA")));

            //應該要出現「不分學制」
            Assert.IsTrue(new SirdUniversityParticipationController().FilterExecuting("").Any(x => x.HEIP_SYSTEM_ID.Equals("Other")));


            if (combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new SirdUniversityParticipationController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new SirdUniversityParticipationController().FilterExecuting("").ToList();

                //判斷是否有不分學制
                Assert.IsTrue(actual2.Any(x => x.HEIP_SYSTEM_ID.Equals("Other")));
                actual2.RemoveAll(x=>x.HEIP_SYSTEM_ID.Equals("Other"));


                //比對結果不一致：有不分學制"
                Assert.AreEqual(actual1.Count(), actual2.Count());                
            }
			



            //關閉資料庫連線
            HeipDb.Dispose();HeipTestDb.Dispose();
        }

		[TestMethod]
		public void 學16_學士班以下就學穩定率_以校學制統計()
		{
			if (combox.compareDB)
			{
				#region 比對兩個資料庫之sql_view是否一致            
				////取用CheckDb view 確認HEIP HEIP_TEST 資料是否一致			
				//using (CheckDBDataContext obj = new CheckDBDataContext())
				//{
				//    var actual3 = (from a in obj.OPENDATA_S_SIRD_UNIVERSITY_PARTICIPATION_REPORT_VIEW
				//                   select a).AsQueryable().ToList().Count();
				//    Assert.AreEqual(0, actual3);
				//}
				var Actual = (from opendata in HeipDb.OPENDATA_S_STUDB_UNIVERSITY_STUDENT_SCHOOL_ATTENDANCE_RATE_REPORT_VIEW
							  select opendata);
				//var ActualTest = (from opendata in HeipTestDb.OPENDATA_S_STUDB_UNIVERSITY_STUDENT_SCHOOL_ATTENDANCE_RATE_REPORT_VIEW
				//				  select opendata);


				//Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));
				#endregion
			}


			HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

			//不能出現進設學院、附設進專資料
			Assert.IsFalse(new StudbUniversityStudentSchoolAttendanceRateController().FilterExecuting("").Any(x => x.HEIP_SYSTEM_ID.Equals("4TA") || x.HEIP_SYSTEM_ID.Equals("2TA")));

			//應該要出現「不分學制」
			Assert.IsTrue(new StudbUniversityStudentSchoolAttendanceRateController().FilterExecuting("").Any(x => x.HEIP_SYSTEM_ID.Equals("Other")));


			if (combox.compareAllFilter)
			{
				//直接查詢全部結果
				var actual1 = new StudbUniversityStudentSchoolAttendanceRateController().FilterExecuting(combox.DefaultPamarter()).ToList();
				//直接勾選所有查詢條件，再查詢
				var actual2 = new StudbUniversityStudentSchoolAttendanceRateController().FilterExecuting("").ToList();

				//判斷是否有不分學制
				Assert.IsTrue(actual2.Any(x => x.HEIP_SYSTEM_ID.Equals("Other")));
				actual2.RemoveAll(x => x.HEIP_SYSTEM_ID.Equals("Other"));


				//比對結果不一致：有不分學制"
				Assert.AreEqual(actual1.Count(), actual2.Count());
			}




			//關閉資料庫連線
			HeipDb.Dispose(); HeipTestDb.Dispose();
		}
	}
}
