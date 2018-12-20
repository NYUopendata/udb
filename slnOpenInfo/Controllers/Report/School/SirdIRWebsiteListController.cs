using IP_Web.DataAccess.Heip;
using IP_Web.Domain.School.OpenData.Interface;
using IP_Web.ReportBase.DataRequest;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.School.OpenData;
using IP_Web.Service.School.OpenData.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using System;

namespace OpenData.Controllers.Report.School
{
    public class SirdIRWebsiteListController : ReportBaseController<SirdIRWebsiteListViewModel, OPENDATA_U_SIRD_IR_WEBSITE_LIST_REPORT_VIEW, ISirdIRWebsiteList>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public SirdIRWebsiteListController()
            : this(new SirdIRWebsiteListService())
        {
        }

        public SirdIRWebsiteListController(SirdIRWebsiteListService service)
            : base(service)
        {
        }

        // GET: StatStudentStatistics
        public override string ControllerName
        {
            get { return "SirdIRWebsiteList"; }
        }

        public override string DisplayForm
        {
            get { return "_PartialSirdIRWebsiteListList"; }
        }

        public override string FilterForm
        {
            get { return "_PartialSirdIRWebsiteListFilter"; }
        }

        public override string RptType
        {
            get { return "校務類"; }
        }

        public override string FormName
        {
            //get { return "校14.學校課程、採購及校務資訊公開網址-以「校」統計"; }
            get { return Service.ExportSheetFormName(Convert.ToBoolean(ViewData["IsAuthenticated"])); }
        }

        public override string[] SheetHeader
        {
            get
            {
                //          string[] sheet_header =  {this.FormName,"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱"
                //                  ,"課程資訊公開網址"
                //,"採購案件公告網址"
                //,"學校資訊公開網址"
                //};
                //          return sheet_header;
                return Service.ExportSheetHeader(User.Identity.IsAuthenticated);
            }
        }

        public override string[] SheetColumn
        {
            get
            {
                //          string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME"
                //                  , "D_5_COUNT", "D_6_COUNT", "D_7_COUNT"
                ////, "D_8_COUNT", "D_9_COUNT"
                ////, "D_10_COUNT"

                //          };
                //          return columnList;
                return Service.ExportSheetColumn(User.Identity.IsAuthenticated);
            }
        }

        public override Result Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();
            ///Check
            ///
            //var PeriodList = ContextManager.GetObjectSet(new SYS_RPT_MST(), "RPT_MST")
            //    .Where(x => x.ACTIVE.Equals("Y") && x.YEAR.Equals("106")).Select(c => new { c.YEAR }).Distinct().AsNoTracking().ToList();

            //   var heipEduSystemList = DropDownList.GetHeipEduSystemList()
            //.Select(c => new { c.HEIP_EDU_SYSTEM, c.HEIP_EDU_SYSTEM_NAME }).ToList()
            // .Where(x => !x.HEIP_EDU_SYSTEM.Contains("T") && !x.HEIP_EDU_SYSTEM.Contains("M") && !x.HEIP_EDU_SYSTEM.Contains("D"));

            //ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.BuildTypeList = SystemComboBoxList.GetBuildTypeList();
            ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();
            ViewBag.universityList = DropDownList.GetUniversityList();

            FormModel.Entity = new SirdIRWebsiteListViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}