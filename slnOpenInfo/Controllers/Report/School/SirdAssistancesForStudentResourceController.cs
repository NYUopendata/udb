using IP_Web.DataAccess.Heip;
using IP_Web.Domain.School.OpenData.Interface;
using IP_Web.Extension.Pagination;
using IP_Web.ReportBase.DataRequest;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.School.OpenData;
using IP_Web.Service.School.OpenData.ViewModel;
using Newtonsoft.Json;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using OpenData.Models.PageParameter;
using System;
using System.Collections.Generic;
using System.Web.Mvc;
using IP_Web.ReportBase.ToruCard;

namespace OpenData.Controllers.Report.School
{
    public class SirdAssistancesForStudentResourceController : ReportBaseController<SirdAssistancesForStudentResourceViewModel, OPENDATA_SIRD_ASSISTANCES_FOR_STUDENT_RESOURCE_REPORT_VIEW, ISirdAssistancesForStudentResource>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public SirdAssistancesForStudentResourceController()
            : this(new SirdAssistancesForStudentResourceService())
        {
        }

        public SirdAssistancesForStudentResourceController(SirdAssistancesForStudentResourceService service)
            : base(service)
        {
        }

        // GET: StatStudentStatistics
        public override string ControllerName
        {
            get { return "SirdAssistancesForStudentResource"; }
        }

        public override string DisplayForm
        {
            get { return "_PartialSirdAssistancesForStudentResourceList"; }
        }

        public override string FilterForm
        {
            get { return "_PartialSirdAssistancesForStudentResourceFilter"; }
        }

        public override string RptType
        {
            get { return "校務類"; }
        }

        public override string FormName
        {
            //get { return "校11.學校以「自籌經費」提供學生之助學金額-以「校」統計"; }
            get { return Service.ExportSheetFormName(Convert.ToBoolean(ViewData["IsAuthenticated"])); }
        }

        public override string[] SheetHeader
        {
            get
            {
                //string[] sheet_header =  {this.FormName,"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱", "生活助學金", "緊急紓困助學金", "住宿優惠"
                //    , "工讀助學金", "研究生獎助學金" };
                //return sheet_header;
                return Service.ExportSheetHeader(User.Identity.IsAuthenticated);
            }
        }

        public override string[] SheetColumn
        {
            get
            {
                //string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "D_5_COUNT", "D_6_COUNT", "D_7_COUNT", "D_8_COUNT", "D_9_COUNT" };
                //return columnList;
                return Service.ExportSheetColumn(User.Identity.IsAuthenticated);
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
            return PartialView("_PartialSirdAssistancesForStudentResourceCard", card);
        }

        public ActionResult TourFilter(string Parameter)
        {
            TourParameterRequest Param = JsonConvert.DeserializeObject<TourParameterRequest>(Parameter);
            IEnumerable<SirdAssistancesForStudentResourceViewModel> FilterDate = FilterExecuting(Parameter);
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

            //SirdAssistancesForStudentResourceParameterRequest AssistancesForStudentResource = new SirdAssistancesForStudentResourceParameterRequest();
            //List<string> universitylist = new List<string>();
            //universitylist.Add(Param.UniversityKey);
            //AssistancesForStudentResource.UniversityList = universitylist.ToArray();

            //FormModel.FilterParameters = ParameterTranslate.Serialize(AssistancesForStudentResource);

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

            FormModel.Entity = new SirdAssistancesForStudentResourceViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}