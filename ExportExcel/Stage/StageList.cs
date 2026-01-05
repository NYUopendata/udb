using Infrastructure.Helper.Log;
using IP_Web.DataAccess.IP;
using IP_Web.Domain.Report;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ExportExcel.Stage
{
    public static class StageList
    {
        public static List<string> FirstStage=> FirstStageReportList();
        public static List<string> FirstStagePublicReport => FirstStagePublicReportList();
        public static List<string> FirstStagePrivateReport => FirstStagePrivateReportList();
        private static WriteLog writeLog = new WriteLog();
        
        public static List<string> All => AllList();

        public static List<string> un_export_report_for_all=new List<string> {
                "StatDropOutStudent",
                "StatUniversityDropOutStudent",
                 "StatSuspendStudent",
                "StatUniversitySuspendStudent",
                "SirdUniversityOutsideTeacherAndRate",
               "SirdTuitionTollCollege",
               "AccountingPrivateFinanceRatioAndMonitoringIndicator",
               "AccountingPrivateFinanceRatio",//已無財2-5

        };

        public static List<string> un_export_report = new List<string> {
                
                //"SirdUniversityOutsideTeacherAndRate_New",
                //"StatDropOutStudent_New",
                //"StatUniversityDropOutStudent_New",
                //"StatUniversitySuspendStudent_New",
                //"StatSuspendStudent_New",

                "StatDropOutStudent",
                "StatUniversityDropOutStudent",
                 "StatSuspendStudent",          
                "StatUniversitySuspendStudent",
                "SirdUniversityOutsideTeacherAndRate",
               "SirdTuitionTollCollege" ,
               "AccountingPrivateFinanceRatioAndMonitoringIndicator",
               "AccountingPrivateFinanceRatio",//已無財2-5

            };


        public static List<string> FirstStageReportList()
       {
            var check = ConfigurationSettings.AppSettings["Check"];
            var exportList = ConfigurationSettings.AppSettings["ExportList"];

            if (check.Equals("Y"))
                return SingleCheck.ReportList();
            else if (exportList.Equals("all"))
                return AllList();
            else
                return FirstStageList();                      
                 
        }

        private static List<string> AllList()
        {
            //var dataHandler = new RetrieveInactiveData("yourReportId", "yourActiveStatus");
            //var inactiveData = dataHandler.RetrieveInactive().ToList();

            IPEntities IPContext = new IPEntities();           
            var allList = IPContext.SBR_REPORT_DISPLAY.Join(IPContext.SBR_REPORT_GROUP, s => s.REPORT_GROUP_KEY, g => g.REPORT_GROUP_KEY,
            (s, g) => new
            {
                s.REPORT_ID,
                s.REPORT_NAME,
                g.GROUP_ID,
                g.GROUP_NAME,
                g.GROUP_TYPE
            }).Where(x => x.GROUP_TYPE.Equals("OpenData") && !un_export_report_for_all.Contains(x.REPORT_ID));

            return allList.Select(x => x.REPORT_ID).ToList();

            //var temp= allList.Select(x => x.REPORT_ID).ToList();

            //foreach (var item in temp)
            //{
            //    new RetrieveInactiveData(item, "n");
            //}
            //return inactiveData.Select(x=>x.ReportId).ToList();
        }

        


        private static List<string> FirstStageList()
        {
            IPEntities IPContext = new IPEntities();
            var path = ConfigurationSettings.AppSettings["ExportPath"];
            var firstStageList = IPContext.QA_OPENDATA_STAT_AUDIT_FORM.Join(IPContext.SBR_REPORT_DISPLAY, q => q.FORM_KEY, s => s.REPORT_DISPLAY_KEY,
           (q, s) => new
           {
               s.REPORT_ID,
               s.REPORT_NAME,
               q.SECTION,
               q.CHECK_STATUS
           }).Where(x => x.SECTION.Equals("First") && x.CHECK_STATUS.Equals("Processing") && !un_export_report.Contains(x.REPORT_ID));

            writeLog.Log("第一階段檢核清單:" + "\n");
            foreach (var report in firstStageList)                  
                writeLog.Log($"{report.REPORT_ID}:{report.REPORT_NAME}", path);         
   
            return firstStageList.Select(x => x.REPORT_ID).ToList();
       
        }
       public static List<string> FirstStagePublicReportList()
        {
            var ReportList = FirstStage;
            ReportList.Remove("MoePrivateUniversityInsideRegularTeacherPayAndRate");
            ReportList.Remove("AccountingPrivateCashFlowsStatement");
            ReportList.Remove("AccountingPrivateTuitionsFeesIncome");
            ReportList.Remove("AccountingPrivateBalanceSheet");
            ReportList.Remove("StatUniversityPartTimeTeacherHourlyFee");
            ReportList.Remove("MoePrivateUniversityInsideRegularTeacherPayAndRate");
            ReportList.Remove("SirdUniversityRetirePrivateSchool");
            ReportList.Remove("SirdUniversityPaymentOfAcademic");
            ReportList.Remove("SirdPrivateUniversityBackPay");
            ReportList.Remove("SirdMemberOfTheBoardRelativesByBlood");
            return ReportList;
        }

        private static List<string> FirstStagePrivateReportList()
        {
            var ReportList = FirstStage;
            ReportList.Remove("AccountingCashFlowsStatement");
            ReportList.Remove("AccountingTuitionsFeesIncome");
            ReportList.Remove("AccountingBalanceSheet");
            return ReportList;
        }
    }
}
