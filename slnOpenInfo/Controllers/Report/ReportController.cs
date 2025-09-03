using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Service.ReportBase;
using IP_Web.Service.ReportBase.Interface;
using OpenData.Models.ViewModel;
using System;
using System.Configuration;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;

namespace OpenData.Controllers.Report
{
    public class ReportController : Controller
    {
        private string ReportDisplayStatus = ConfigurationSettings.AppSettings["ReportDisplayStatus"];
        // GET: Report
        public ActionResult ReportCategories()
        {
            IReportGroupService ReportGroups = new RptGeoupService();

            var openDataGroups = ReportGroups.GetReportGroupList("OpenData");
            var evaluationGroups = ReportGroups.GetReportGroupList("OpendataInstitutionalEvaluation");

            var mergedGroups = openDataGroups.Concat(evaluationGroups).ToList();

            return View(mergedGroups);
        }
       


        [Route("udata/DetailReportList/{RptType}")]
		//[ValidateAntiForgeryToken]
		//[OutputCache(Duration = 3600, VaryByParam = "RptType")]
		public ActionResult DetailReportList(string RptType)
        {
            DetailReportListViewModel detailReport = new DetailReportListViewModel();
            detailReport.RptType = RptType;

            var reportDisplayTable = ContextManager.GetObjectSet(new SBR_REPORT_DISPLAY(), ContextManager.DataAccessIP).Where(x => x.ACTIVE.Equals("Y")).OrderBy(x => x.REPORT_DISPLAY_KEY).AsNoTracking().ToList();
            var reportGroupTable = ContextManager.GetObjectSet(new SBR_REPORT_GROUP(), ContextManager.DataAccessIP).Where(x => x.ACTIVE.Equals("Y")).OrderBy(x => x.REPORT_GROUP_KEY).AsNoTracking().ToList();

            if(ReportDisplayStatus.Equals("Current"))
                reportDisplayTable = ContextManager.GetObjectSet(new SBR_REPORT_DISPLAY(), ContextManager.DataAccessIP).Where(x => x.ACTIVE.Equals("Y")&&x.DISPLAY_ON_OPENDATA.Contains("Current")).OrderBy(x => x.REPORT_DISPLAY_KEY).AsNoTracking().ToList();

            detailReport.ReportList = (from reportdisplay in reportDisplayTable
                                       join reportgroup in reportGroupTable on reportdisplay.REPORT_GROUP_KEY equals reportgroup.REPORT_GROUP_KEY
                                       where (reportgroup.GROUP_TYPE.Contains("OpenData") ||
                                              reportgroup.GROUP_TYPE.Contains("OpendataInstitutionalEvaluation")) && reportgroup.GROUP_NAME.Contains(RptType)
                                       orderby reportdisplay.REPORT_SEQ
                                       select new ReportViewModel
                                       {
                                           REPORT_GROUP_KEY = reportgroup.REPORT_GROUP_KEY,
                                           GROUP_ID = reportgroup.GROUP_ID,
                                           GROUP_NAME = reportgroup.GROUP_NAME,
                                           REPORT_ID = reportdisplay.REPORT_ID,
                                           REPORT_NAME = reportdisplay.REPORT_NAME,
                                           LINE_WRAP = reportdisplay.LINE_WRAP,
                                           DATA_YEAR = reportdisplay.DATA_YEAR,
                                           COLLECTION_TIME = reportdisplay.COLLECTION_TIME,
                                           DEPLAY_ON_OPENDATA = reportdisplay.DISPLAY_ON_OPENDATA
                                       }).ToList();

            switch (RptType)
            {
                case "學生類":
                    detailReport.partialReportListPage = "_PartialStudentReportList";
                    break;

                case "教職類":
                    detailReport.partialReportListPage = "_PartialTeacherReportList";
                    break;

                case "研究類":
                    detailReport.partialReportListPage = "_PartialResearchReportList";
                    break;

                case "校務類":
                    detailReport.partialReportListPage = "_PartialSchoolReportList";
                    break;

                case "財務類":
                    detailReport.partialReportListPage = "_PartialFinanceReportList";
                    break;

                case "校務評鑑":
                    detailReport.partialReportListPage = "_PartialEvaluationReportList";
                    break;
                    
                default:
                    break;
            }

            return View(detailReport);
        }
    }
}