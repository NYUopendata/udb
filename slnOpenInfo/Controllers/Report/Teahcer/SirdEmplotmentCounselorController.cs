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
        public override string ControllerName => "SirdEmplotmentCounselor";

        public override string DisplayForm => "_PartialSirdEmplotmentCounselorList";

        public override string FilterForm => "_PartialSirdEmplotmentCounselorFilter";

        public override string RptType => "教職類";

        public override string CardForm => "_PartialSirdEmplotmentCounselorCard";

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