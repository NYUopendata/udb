using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Teacher.OpenData.Interface;
using IP_Web.Extension.Pagination;
using IP_Web.ReportBase.DataRequest;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.Teacher.OpenData;
using IP_Web.Service.Teacher.OpenData.ViewModel;
using Newtonsoft.Json;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using OpenData.Models.PageParameter;
using System;
using System.Collections.Generic;
using System.Web.Mvc;
using IP_Web.ReportBase.ToruCard;

namespace OpenData.Controllers.Report.Teahcer
{
    public class SirdEmplotmentCounselorController : ReportBaseController<SirdEmplotmentCounselorViewModel, OPENDATA_SIRD_EMPLOYMENT_COUNSELOR_REPORT_VIEW, ISirdEmplotmentCounselor>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public SirdEmplotmentCounselorController()
            : this(new SirdEmplotmentCounselorService())
        {
        }

        public SirdEmplotmentCounselorController(SirdEmplotmentCounselorService service)
            : base(service)
        {
        }

        // GET: StatStudentStatistics
        public override string ControllerName
        {
            get { return "SirdEmplotmentCounselor"; }
        }

        public override string DisplayForm
        {
            get { return "_PartialSirdEmplotmentCounselorList"; }
        }

        public override string FilterForm
        {
            get { return "_PartialSirdEmplotmentCounselorFilter"; }
        }

        public override string RptType
        {
            get { return "教職類"; }
        }

        public override string FormName
        {
            //get { return "教8.專、兼任輔導人員數-以「校」統計"; }
            get { return Service.ExportSheetFormName(Convert.ToBoolean(ViewData["IsAuthenticated"])); }
        }

        public override string[] SheetHeader
        {
            get
            {
                string[] sheet_header = { this.FormName, "學年度", "學期", "設立別", "學校類別", "學校統計處代碼", "學校名稱", "專任輔導人員數", "兼任輔導人員數", "專任就業輔導人員數", "兼任就業輔導人員數" };

                return sheet_header;
            }
        }

        public override string[] SheetColumn
        {
            get
            {
                string[] columnList = { "YEAR", "SEMESTER", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "D_5_COUNT", "D_6_COUNT", "D_7_COUNT", "D_8_COUNT" };
                return columnList;
            }
        }

        //[ChildActionOnly]
        public ActionResult TourCard(string Card, string Parameter)
        {
            TourParameterRequest Param = JsonConvert.DeserializeObject<TourParameterRequest>(Parameter);
            if (Param.PageNumber.Equals(0))
                Param.PageNumber = 1;
            if (Param.PageSize.Equals(0))
                Param.PageSize = 10;
            string jsonParameter = JsonConvert.SerializeObject(Param);
            CardModel card = Service.GetTourCard(Card, Parameter);
            if (card != null)
            {
                card.ControllerName = this.ControllerName;
                card.ActionName = "TourFilter";
                card.ParameterRequest = jsonParameter;
            }
            return PartialView("_PartialSirdEmplotmentCounselorCard", card);
        }

        public ActionResult TourFilter(string Parameter)
        {
            TourParameterRequest Param = JsonConvert.DeserializeObject<TourParameterRequest>(Parameter);
            IEnumerable<SirdEmplotmentCounselorViewModel> FilterDate = FilterExecuting(Parameter);
            FormModel.DataList = FilterDate.AsPagination(Param.PageNumber, Param.PageSize);
            FormModel.PageNumber = Param.PageNumber;
            FormModel.PageSize = Param.PageSize;
            ViewData["AREA_ID"] = Param.AreaId ?? "N";
            ViewData["AREA_NAME"] = Param.AreaName ?? "N";
            ViewData["UNIVERSITY_KEY"] = Param.UniversityKey;
            ViewData["UNIVERSITY_ID"] = Param.UniversityId;
            ViewData["UNIVERSITY_NAME"] = Param.UniversityName;
            ViewData["ISCED_ID"] = Param.IscedId ?? "N";
            ViewData["ISCED_NAME"] = Param.IscedName ?? "N";
            ViewData["EDU_SYSTEM_ID"] = Param.EduSystemId ?? "N";
            ViewData["EDU_SYSTEM_NAME"] = Param.EduSystemName ?? "N";

            //SirdEmplotmentCounselorParameterRequest EmplotmentCounselor = new SirdEmplotmentCounselorParameterRequest();
            //List<string> universitylist = new List<string>();
            //universitylist.Add(Param.UniversityKey);
            //EmplotmentCounselor.UniversityList = universitylist.ToArray();

            //FormModel.FilterParameters = ParameterTranslate.Serialize(EmplotmentCounselor);

            return View("TourReportBasePage", FormModel);
        }

        public override Result Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();
            ///Check
            ///
            //var PeriodList = ContextManager.GetObjectSet(new SYS_RPT_MST(), "RPT_MST")
            //    .Where(x => x.ACTIVE.Equals("Y") && x.YEAR.Equals("106")).Select(c => new { c.YEAR }).Distinct().AsNoTracking().ToList();

            //ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.BuildTypeList = SystemComboBoxList.GetBuildTypeList();
            ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();
            ViewBag.universityList = DropDownList.GetUniversityList();

            FormModel.Entity = new SirdEmplotmentCounselorViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}