using IP_Web.ReportBase.DataRequest;
using IP_Web.Domain.Helper.Result;
using IP_Web.Domain.Teacher.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using System.Web.Mvc;
using IP_Web.Domain.Teacher.ServiceLayer.Interface;
using IP_Web.Domain.Service.Interface;
using IP_Web.Service.Report.Interface;

namespace OpenData.Controllers.Report.Teahcer
{
    public class SirdUniversityFullTeacherLvUpAndRateController : ReportBaseController<SirdUniversityFullTeacherLvUpAndRateViewModel>
    {
        public SirdUniversityFullTeacherLvUpAndRateController(
            ISirdUniversityFullTeacherLvUpAndRateService sirdUniversityFullTeacherLvUpAndRateService
            , IReadOnlyAppService<SirdUniversityFullTeacherLvUpAndRateViewModel> readOnlyReportService
            , IStatCardAppService<SirdUniversityFullTeacherLvUpAndRateViewModel> statCardAppService)
            : base(readOnlyReportService, statCardAppService)
        {
        }

        // GET: StatStudentStatistics
        public override string ControllerName => "SirdUniversityFullTeacherLvUpAndRate";

        public override string DisplayForm => "_PartialSirdUniversityFullTeacherLvUpAndRateList";

        public override string FilterForm => "_PartialSirdUniversityFullTeacherLvUpAndRateFilter";

        public override string RptType => "教職類";

        public override string CardForm => "_PartialSirdUniversityFullTeacherLvUpAndRateCard";

        [ValidateAntiForgeryToken]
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
            ViewBag.universityList = DropDownList.GetCurrentUniversityList();

            FormModel.Entity = new SirdUniversityFullTeacherLvUpAndRateViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}