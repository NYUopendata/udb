using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Heip_Test;
using IP_Web.Domain.Finance.ServiceLayer;
using IP_Web.Domain.Finance.ServiceLayer.ViewModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json;
using OpenData;
using OpenData.Controllers.Report.Finance;
using OpenInfoUnitTestProject.DataBase;
using System;
using System.Linq;
using System.Web;

namespace OpenInfoUnitTestProject
{
    [TestClass]
    public class FinanceUnitTest
    {
        private InitialComboboxFilter combox = new InitialComboboxFilter();
        private HEIPEntities HeipDb = new HEIPEntities();
		private HEIP_TEST_Entities HeipTestDb = new HEIP_TEST_Entities();

		[TestMethod]
        public void 財01_1國立學校可用資金_本年度現金增減情形_以校統計()
        {
            if(combox.compareDB)
            {
                ////取用CheckDb view 確認HEIP HEIP_TEST 資料是否一致
                //int actual3;
                //using (CheckDBDataContext obj = new CheckDBDataContext())
                //{
                //    actual3 = (from a in obj.OPENDATA_ACCOUNTING_CASH_FLOWS_STATEMENT_REPORT_VIEW
                //                   //where a.BUILD_TYPE_ID.Equals("Public")
                //               select a).AsQueryable().ToList().Count();
                //}
                //Assert.AreEqual(0, actual3);

                #region 比對兩個資料庫之sql_view是否一致

                var Actual = (from opendata in HeipDb.OPENDATA_ACCOUNTING_CASH_FLOWS_STATEMENT_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_ACCOUNTING_CASH_FLOWS_STATEMENT_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));

                #endregion 比對兩個資料庫之sql_view是否一致
            }

            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

            var actual = new AccountingCashFlowsStatementController().FilterExecuting("").Where(x => x.BUILD_TYPE_ID.Equals("Private"));
            //檢核是否有私立學校
            Assert.AreEqual(0, actual.Count());

            if(combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new AccountingCashFlowsStatementController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new AccountingCashFlowsStatementController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }

			//關閉資料庫連線
			HeipDb.Dispose(); HeipTestDb.Dispose();
		}

        [TestMethod]
        public void 財01_2_國立學校學雜費收入占總收入比率_以校統計()
        {
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致

                var Actual = (from opendata in HeipDb.OPENDATA_ACCOUNTING_TUITIONS_FEES_INCOME_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_ACCOUNTING_TUITIONS_FEES_INCOME_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));

                #endregion 比對兩個資料庫之sql_view是否一致
            }

            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

            var actual = new AccountingTuitionsFeesIncomeController().FilterExecuting("").Where(x => x.BUILD_TYPE_ID.Equals("Private"));
            //檢核是否有私立學校
            Assert.AreEqual(0, actual.Count());

            if(combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new AccountingTuitionsFeesIncomeController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new AccountingTuitionsFeesIncomeController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }

            //檢核合併校：若學校為合併前的校，IsCombine應該為False
            var MergeredSchoolList = new AccountingBalanceSheetService().GetTourCard("Parameter", combox.GetMergeredSchoolList());
            Assert.IsFalse(MergeredSchoolList.IsCombine);
            //檢核合併校：若學校為非合併校，IsCombine應該為True
            var NoMergeredSchoolList = new AccountingBalanceSheetService().GetTourCard("Parameter", combox.GetNoMergeredSchoolList());
            Assert.IsTrue(NoMergeredSchoolList.IsCombine);

            //關閉資料庫連線
            HeipDb.Dispose(); HeipTestDb.Dispose();
		}

        [TestMethod]
        public void 財01_3_國立學校負債占總資產比率_以校統計()
        {
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致

                var Actual = (from opendata in HeipDb.OPENDATA_ACCOUNTING_BALANCE_SHEET_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_ACCOUNTING_BALANCE_SHEET_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));

                #endregion 比對兩個資料庫之sql_view是否一致
            }

            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

            var actual = new AccountingBalanceSheetController().FilterExecuting("").Where(x => x.BUILD_TYPE_ID.Equals("Private"));
            //檢核是否有私立學校
            Assert.AreEqual(0, actual.Count());

            if(combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new AccountingBalanceSheetController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new AccountingBalanceSheetController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }

            //檢核合併校：若學校為合併前的校，IsCombine應該為False
            var MergeredSchoolList = new AccountingBalanceSheetService().GetTourCard("Parameter", combox.GetMergeredSchoolList());
            Assert.IsFalse(MergeredSchoolList.IsCombine);
            //檢核合併校：若學校為非合併校，IsCombine應該為True
            var NoMergeredSchoolList = new AccountingBalanceSheetService().GetTourCard("Parameter", combox.GetNoMergeredSchoolList());
            Assert.IsTrue(NoMergeredSchoolList.IsCombine);

            //關閉資料庫連線
            HeipDb.Dispose(); HeipTestDb.Dispose();
		}

        [TestMethod]
        public void 財01_4_國立學校財務報表公告網址()
        {
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致

                var Actual = (from opendata in HeipDb.OPENDATA_ACCOUNTING_FINANCE_URL_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_ACCOUNTING_FINANCE_URL_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));

                #endregion 比對兩個資料庫之sql_view是否一致
            }

            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

            var actual = new AccountingFinanceUrlController().FilterExecuting("").Where(x => x.BUILD_TYPE_ID.Equals("Private"));
            //檢核是否有私立學校
            Assert.AreEqual(0, actual.Count());

            if(combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new AccountingFinanceUrlController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new AccountingFinanceUrlController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }

			//關閉資料庫連線
			HeipDb.Dispose(); HeipTestDb.Dispose();
		}

		[TestMethod]
        public void 財01_5_國立學校財務相關比率_以校統計()
        {
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致

                var Actual = (from opendata in HeipDb.OPENDATA_ACCOUNTING_PUBLIC_FINANCE_RATIO_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_ACCOUNTING_PUBLIC_FINANCE_RATIO_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));

                #endregion 比對兩個資料庫之sql_view是否一致
            }

            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

            var actual = new AccountingPublicFinanceRatioController().FilterExecuting("").Where(x => x.BUILD_TYPE_ID.Equals("Private"));
            //檢核是否有私立學校
            Assert.AreEqual(0, actual.Count());

            if(combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new AccountingPublicFinanceRatioController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new AccountingPublicFinanceRatioController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }

			//關閉資料庫連線
			HeipDb.Dispose(); HeipTestDb.Dispose();
		}

		[TestMethod]
		public void 財01_6_查核國立各校財務狀況結果及追蹤辦理情形_以校統計()
		{
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致

                var Actual = (from opendata in HeipDb.OPENDATA_ACCOUNTING_PUBLIC_FINANCIAL_STATUS_FOLLOW_UP_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_ACCOUNTING_PUBLIC_FINANCIAL_STATUS_FOLLOW_UP_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));

                #endregion 比對兩個資料庫之sql_view是否一致
            }

            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

			var actual = new AccountingPublicFinancialStatusFollowUpController().FilterExecuting("").Where(x => x.BUILD_TYPE_ID.Equals("Private"));
			//檢核是否有私立學校
			Assert.AreEqual(0, actual.Count());

            if(combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new AccountingPublicFinancialStatusFollowUpController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new AccountingPublicFinancialStatusFollowUpController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }

			//關閉資料庫連線
			HeipDb.Dispose(); HeipTestDb.Dispose();
		}

		[TestMethod]
        public void 財02_1私立學校可用資金_本學年現金增減情形_以校統計()
        {
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致

                var Actual = (from opendata in HeipDb.OPENDATA_ACCOUNTING_CASH_FLOWS_STATEMENT_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_ACCOUNTING_CASH_FLOWS_STATEMENT_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));

                #endregion 比對兩個資料庫之sql_view是否一致
            }

            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

            var actual = new AccountingPrivateCashFlowsStatementController().FilterExecuting("").Where(x => x.BUILD_TYPE_ID.Equals("Public"));
            //檢核是否有公立學校
            Assert.AreEqual(0, actual.Count());

            if(combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new AccountingCashFlowsStatementController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new AccountingCashFlowsStatementController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }

            //檢核合併校：若學校為合併前的校，IsCombine應該為False
            var MergeredSchoolList = new AccountingBalanceSheetService().GetTourCard("Parameter", combox.GetMergeredSchoolList());
            Assert.IsFalse(MergeredSchoolList.IsCombine);
            //檢核合併校：若學校為非合併校，IsCombine應該為True
            var NoMergeredSchoolList = new AccountingBalanceSheetService().GetTourCard("Parameter", combox.GetNoMergeredSchoolList());
            Assert.IsTrue(NoMergeredSchoolList.IsCombine);

            //關閉資料庫連線
            HeipDb.Dispose(); HeipTestDb.Dispose();
		}

        [TestMethod]
        public void 財02_2_私立學校學雜費收入占總收入比率_以校統計()
        {
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致

                var Actual = (from opendata in HeipDb.OPENDATA_ACCOUNTING_TUITIONS_FEES_INCOME_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_ACCOUNTING_TUITIONS_FEES_INCOME_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));

                #endregion 比對兩個資料庫之sql_view是否一致
            }

            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

            var actual = new AccountingPrivateTuitionsFeesIncomeController().FilterExecuting("").Where(x => x.BUILD_TYPE_ID.Equals("Public"));
            //檢核是否有私立學校
            Assert.AreEqual(0, actual.Count());

            if(combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new AccountingPrivateTuitionsFeesIncomeController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new AccountingPrivateTuitionsFeesIncomeController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }

            //檢核合併校：若學校為合併前的校，IsCombine應該為False
            var MergeredSchoolList = new AccountingBalanceSheetService().GetTourCard("Parameter", combox.GetMergeredSchoolList());
            Assert.IsFalse(MergeredSchoolList.IsCombine);
            //檢核合併校：若學校為非合併校，IsCombine應該為True
            var NoMergeredSchoolList = new AccountingBalanceSheetService().GetTourCard("Parameter", combox.GetNoMergeredSchoolList());
            Assert.IsTrue(NoMergeredSchoolList.IsCombine);

            //關閉資料庫連線
            HeipDb.Dispose(); HeipTestDb.Dispose();
		}

        [TestMethod]
        public void 財02_3_私立學校負債占總資產比率_以校統計()
        {
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致

                var Actual = (from opendata in HeipDb.OPENDATA_ACCOUNTING_BALANCE_SHEET_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_ACCOUNTING_BALANCE_SHEET_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));

                #endregion 比對兩個資料庫之sql_view是否一致
            }

            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

            var actual = new AccountingPrivateBalanceSheetController().FilterExecuting("").Where(x => x.BUILD_TYPE_ID.Equals("Public"));
            //檢核是否有私立學校
            Assert.AreEqual(0, actual.Count());

            if(combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new AccountingPrivateBalanceSheetController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new AccountingPrivateBalanceSheetController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }

            //檢核合併校：若學校為合併前的校，IsCombine應該為False
            var MergeredSchoolList = new AccountingBalanceSheetService().GetTourCard("Parameter", combox.GetMergeredSchoolList());
            Assert.IsFalse(MergeredSchoolList.IsCombine);
            //檢核合併校：若學校為非合併校，IsCombine應該為True
            var NoMergeredSchoolList = new AccountingBalanceSheetService().GetTourCard("Parameter", combox.GetNoMergeredSchoolList());
            Assert.IsTrue(NoMergeredSchoolList.IsCombine);

            //關閉資料庫連線
            HeipDb.Dispose(); HeipTestDb.Dispose();
		}

        [TestMethod]
        public void 財02_4_私立學校財務報表公告網址()
        {
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致

                var Actual = (from opendata in HeipDb.OPENDATA_ACCOUNTING_FINANCE_URL_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_ACCOUNTING_FINANCE_URL_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));

                #endregion 比對兩個資料庫之sql_view是否一致
            }

            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

            var actual = new AccountingPrivateFinanceUrlController().FilterExecuting("").Where(x => x.BUILD_TYPE_ID.Equals("Public"));
            //檢核是否有公立學校
            Assert.AreEqual(0, actual.Count());

            if(combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new AccountingPrivateFinanceUrlController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new AccountingPrivateFinanceUrlController().FilterExecuting("").ToList();

                Assert.IsTrue(actual2.Any(x=>x.UNIVERSITY_NAME.Contains("永達")));

                AccountingFinanceUrlViewModel Targetobj = actual2.Where(x => x.UNIVERSITY_NAME.Contains("永達")).FirstOrDefault();
                actual2.Remove(Targetobj);

                //比對結果不一致：多了一間退場校"永達"
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }

			//關閉資料庫連線
			HeipDb.Dispose(); HeipTestDb.Dispose();
		}

        [TestMethod]
        public void 財02_5_私立學校財務相關比率_以校統計()
        {
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致

                var Actual = (from opendata in HeipDb.OPENDATA_ACCOUNTING_PRIVATE_FINANCE_RATIO_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_ACCOUNTING_PRIVATE_FINANCE_RATIO_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));

                #endregion 比對兩個資料庫之sql_view是否一致
            }

            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

            var actual = new AccountingPrivateFinanceRatioController().FilterExecuting("").Where(x => x.BUILD_TYPE_ID.Equals("Public"));
            //檢核是否有公立學校
            Assert.AreEqual(0, actual.Count());

            if(combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new AccountingPrivateFinanceRatioController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new AccountingPrivateFinanceRatioController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }

			//關閉資料庫連線
			HeipDb.Dispose(); HeipTestDb.Dispose();
		}

		[TestMethod]
		public void 財02_6_私立學校各項收入情形_以校統計()
		{
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致

                var Actual = (from opendata in HeipDb.OPENDATA_ACCOUNTING_PRIVATE_INCOME_STATISTICS_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_ACCOUNTING_PRIVATE_INCOME_STATISTICS_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));

                #endregion 比對兩個資料庫之sql_view是否一致
            }

            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

			var actual = new AccountingPrivateIncomeController().FilterExecuting("").Where(x => x.BUILD_TYPE_ID.Equals("Public"));
			//檢核是否有私立學校
			Assert.AreEqual(0, actual.Count());

            if(combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new AccountingPrivateIncomeController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new AccountingPrivateIncomeController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }

			//關閉資料庫連線
			HeipDb.Dispose(); HeipTestDb.Dispose();
		}

		[TestMethod]
		public void 財02_7_私立學校各項經常支出情形_以校統計()
		{
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致

                var Actual = (from opendata in HeipDb.OPENDATA_ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));

                #endregion 比對兩個資料庫之sql_view是否一致
            }

            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

			var actual = new AccountingPrivateCurrentExpenditureController().FilterExecuting("").Where(x => x.BUILD_TYPE_ID.Equals("Public"));
			//檢核是否有私立學校
			Assert.AreEqual(0, actual.Count());

            if(combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new AccountingPrivateCurrentExpenditureController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new AccountingPrivateCurrentExpenditureController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }

			//關閉資料庫連線
			HeipDb.Dispose(); HeipTestDb.Dispose();
		}

		[TestMethod]
		public void 財02_8_私立學校各項資本支出情形_以校統計()
		{
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致

                var Actual = (from opendata in HeipDb.OPENDATA_ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURES_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURES_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));

                #endregion 比對兩個資料庫之sql_view是否一致
            }

            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

			var actual = new AccountingPrivateCapitalExpendituresController().FilterExecuting("").Where(x => x.BUILD_TYPE_ID.Equals("Public"));
			//檢核是否有私立學校
			Assert.AreEqual(0, actual.Count());

            if(combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new AccountingPrivateCapitalExpendituresController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new AccountingPrivateCapitalExpendituresController().FilterExecuting("").ToList();
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }

			//關閉資料庫連線
			HeipDb.Dispose(); HeipTestDb.Dispose();
		}

		[TestMethod]
		public void 財02_9_查核私立各校財務狀況結果及追蹤辦理情形_以校統計()
		{
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致

                var Actual = (from opendata in HeipDb.OPENDATA_ACCOUNTING_PRIVATE_FINANCIAL_STATUS_FOLLOW_UP_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_ACCOUNTING_PRIVATE_FINANCIAL_STATUS_FOLLOW_UP_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));

                #endregion 比對兩個資料庫之sql_view是否一致
            }

            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

			var actual = new AccountingPrivateFinancialStatusFollowUpController().FilterExecuting("").Where(x => x.BUILD_TYPE_ID.Equals("Public"));
			//檢核是否有私立學校
			Assert.AreEqual(0, actual.Count());

            if(combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new AccountingPrivateFinancialStatusFollowUpController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new AccountingPrivateFinancialStatusFollowUpController().FilterExecuting("").ToList();

                //判斷是有永達
                Assert.IsTrue(actual2.Any(x => x.UNIVERSITY_NAME.Contains("永達")));
                actual2.RemoveAll(x => x.UNIVERSITY_NAME.Contains("永達"));

                //比對結果不一致：多了一間退場校"永達"
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }

			//關閉資料庫連線
			HeipDb.Dispose(); HeipTestDb.Dispose();
		}

		[TestMethod]
		public void 財02_10_私立學校收支餘絀情形表_以校統計()
		{
            if(combox.compareDB)
            {
                #region 比對兩個資料庫之sql_view是否一致

                var Actual = (from opendata in HeipDb.OPENDATA_ACCOUNTING_PRIVATE_BALANCE_OF_PAYMENTS_REPORT_VIEW
                              select opendata);
                var ActualTest = (from opendata in HeipTestDb.OPENDATA_ACCOUNTING_PRIVATE_BALANCE_OF_PAYMENTS_REPORT_VIEW
                                  select opendata);
                Assert.IsTrue(JsonConvert.SerializeObject(Actual) == JsonConvert.SerializeObject(ActualTest));

                #endregion 比對兩個資料庫之sql_view是否一致
            }

            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

			var actual = new AccountingPrivateBalanceOfPaymentsController().FilterExecuting("").Where(x => x.BUILD_TYPE_ID.Equals("Public"));
			//檢核是否有私立學校
			Assert.AreEqual(0, actual.Count());

            if(combox.compareAllFilter)
            {
                //直接查詢全部結果
                var actual1 = new AccountingPrivateBalanceOfPaymentsController().FilterExecuting(combox.DefaultPamarter()).ToList();
                //直接勾選所有查詢條件，再查詢
                var actual2 = new AccountingPrivateBalanceOfPaymentsController().FilterExecuting("").ToList();
                //比對結果不一致：多了一間退場校"永達"
                Assert.AreEqual(actual1.Count(), actual2.Count());
            }

			//關閉資料庫連線
			HeipDb.Dispose(); HeipTestDb.Dispose();
		}
	}
}