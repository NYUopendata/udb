using IP_Web.Domain.Teacher.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using System;
using System.Web.Mvc;
using IP_Web.Domain.Teacher.ServiceLayer.Interface;
using IP_Web.Domain.Service.Interface;
using IP_Web.Service.Report.Interface;
using Infrastructure.WebExtension.Form.FormModel.Report.Interface;
using Infrastructure.WebExtension.Form;
using Infrastructure.Helper.Result.Interface;
using Infrastructure.Helper.Result;

namespace OpenData.Controllers.Report.Teahcer
{
    public class SirdRegularResearchersController : ReportBaseController<SirdRegularResearchersViewModel>
    {
        // GET: SirdRegularResearchers
        public SirdRegularResearchersController(
            ISirdRegularResearchersService sirdRegularResearchersService
            , IReadOnlyAppService<SirdRegularResearchersViewModel> readOnlyReportService
            , IStatCardAppService<SirdRegularResearchersViewModel> statCardAppService
            , IReadOnlyReportModel<SirdRegularResearchersViewModel> formModel
            ) : base(readOnlyReportService, statCardAppService, formModel)
        {
            FormModel.ControllerName = "SirdRegularResearchers";
            FormModel.DisplayForm = "_PartialSirdRegularResearchersList";
            FormModel.FilterForm = "_PartialSirdRegularResearchersFilter";
            FormModel.RptType = "教職類";
            //FormModel.DefinitionCollection = ;
        }

        public override string CardForm => throw new NotImplementedException();

        [ValidateAntiForgeryToken]
        public override IResult Initial(FormDataRequest Parameter)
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

            FormModel.Entity = new SirdRegularResearchersViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}