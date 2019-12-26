using IP_Web.Domain.Research.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using IP_Web.Domain.Research.ServiceLayer.Interface;
using IP_Web.Domain.Service.Interface;
using IP_Web.Service.Report.Interface;
using IP_Web.Domain.Report.WebExtension.Interface;
using Infrastructure.WebExtension.Form;
using Infrastructure.Helper.Result.Interface;
using Infrastructure.Helper.Result;
using System.Linq;
using System.Web.Mvc;

namespace OpenData.Controllers.Report.Research
{
    public class SirdUniversityFullTeacherAndForeignExpertAcadExchangeController : ReportBaseController<SirdUniversityFullTeacherAndForeignExpertAcadExchangeViewModel>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public SirdUniversityFullTeacherAndForeignExpertAcadExchangeController(
            ISirdUniversityFullTeacherAndForeignExpertAcadExchangeService sirdUniversityFullTeacherAndForeignExpertAcadExchangeService
            , IReadOnlyAppService<SirdUniversityFullTeacherAndForeignExpertAcadExchangeViewModel> readOnlyReportService
            , IStatCardAppService<SirdUniversityFullTeacherAndForeignExpertAcadExchangeViewModel> statCardAppService
            , IReadOnlyReportModel<SirdUniversityFullTeacherAndForeignExpertAcadExchangeViewModel> formModel
            //, SirdUniversityFullTeacherAndForeignExpertAcadExchangeDefinitionCollection sirdUniversityFullTeacherAndForeignExpertAcadExchangeDefinitionCollection
            ) : base(readOnlyReportService, statCardAppService, formModel)
        {
            FormModel.ControllerName = "SirdUniversityFullTeacherAndForeignExpertAcadExchange";
            FormModel.DisplayForm = "_PartialSirdUniversityFullTeacherAndForeignExpertAcadExchangeList";
            FormModel.FilterForm = "_PartialSirdUniversityFullTeacherAndForeignExpertAcadExchangeFilter";
            FormModel.RptType = "研究類";
            //FormModel.DefinitionCollection = ;
        }

        public override string CardForm => string.Empty;

        public override IResult Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();
            ///Check
            ///
            var PeriodList = ReadOnlyAppReportService.GetAll(null).Where(x => x.ACTIVE.Equals("Y")).Select(x => x.YEAR).Distinct().ToList();
            ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "YEAR");
            ViewBag.BuildTypeList = SystemComboBoxList.GetBuildTypeList();
            ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();
            ViewBag.universityList = DropDownList.GetCurrentUniversityList();

            FormModel.Entity = new SirdUniversityFullTeacherAndForeignExpertAcadExchangeViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}