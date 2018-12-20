using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Teacher.OpenData.Interface;
using IP_Web.ReportBase.DataRequest;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.Teacher.OpenData;
using IP_Web.Service.Teacher.OpenData.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using System;

//建構Test

namespace OpenData.Controllers.Report.Teahcer
{
    public class MoePrivateUniversityInsideRegularTeacherPayAndRateController : ReportBaseController<MoePrivateUniversityInsideRegularTeacherPayAndRateViewModel, OPENDATA_T_MOE_PRIVATE_UNIVERSITY_INSIDE_REGULAR_TEACHER_PAY_AND_RATE_REPORT_VIEW, IMoePrivateUniversityInsideRegularTeacherPayAndRate>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public MoePrivateUniversityInsideRegularTeacherPayAndRateController()
            : this(new MoePrivateUniversityInsideRegularTeacherPayAndRateService())
        {
        }

        public MoePrivateUniversityInsideRegularTeacherPayAndRateController(MoePrivateUniversityInsideRegularTeacherPayAndRateService service)
            : base(service)
        {
        }

        // GET: StatStudentStatistics
        public override string ControllerName
        {
            get { return "MoePrivateUniversityInsideRegularTeacherPayAndRate"; }
        }

        public override string DisplayForm
        {
            get { return "_PartialMoePrivateUniversityInsideRegularTeacherPayAndRateList"; }
        }

        public override string FilterForm
        {
            get { return "_PartialMoePrivateUniversityInsideRegularTeacherPayAndRateFilter"; }
        }

        public override string RptType
        {
            get { return "教職類"; }
        }

        public override string FormName
        {
            get { return Service.ExportSheetFormName(Convert.ToBoolean(ViewData["IsAuthenticated"])); }
        }

        public override string[] SheetHeader
        {
            get
            {
                return Service.ExportSheetHeader(User.Identity.IsAuthenticated);
            }
        }

        public override string[] SheetColumn
        {
            get
            {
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

            //ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.BuildTypeList = SystemComboBoxList.GetBuildTypeList();
            ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();
            ViewBag.universityList = DropDownList.GetUniversityList();

            FormModel.Entity = new MoePrivateUniversityInsideRegularTeacherPayAndRateViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}