


using IP_Web.Domain.Research.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using IP_Web.Domain.Research.ServiceLayer.Interface;
using IP_Web.Domain.Service.Interface;
using IP_Web.Service.Report.Interface;
using IP_Web.Domain.Research.ServiceLayer.StatDefinition;
using IP_Web.Domain.Report.WebExtension.Interface;
using Infrastructure.WebExtension.Form;
using Infrastructure.Helper.Result.Interface;
using Infrastructure.Helper.Result;
using System.Linq;
using System.Web.Mvc;
using IP_Web.Domain.Research.ServiceLayer.PageParameter;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace OpenData.Controllers.Report.Research
{
    public class SirdDerivativesController : ReportBaseController<SirdDerivativesViewModel>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public SirdDerivativesController(
            ISirdDerivativesService sirdIntellectualPropertyUseService
            , IReadOnlyAppService<SirdDerivativesViewModel> readOnlyReportService
            , IStatCardAppService<SirdDerivativesViewModel> statCardAppService
            , IReadOnlyReportModel<SirdDerivativesViewModel> formModel
            , SirdDerivativesDefinitionCollection sirdDerivativesControllerDefinitionCollection
            ) : base(readOnlyReportService, statCardAppService, formModel)
        {
            FormModel.ControllerName = "SirdDerivatives";
            FormModel.DisplayForm = "_PartialSirdDerivativesList";
            FormModel.FilterForm = "_PartialSirdDerivativesFilter";
            FormModel.RptType = "研究類";
            FormModel.DefinitionCollection = sirdDerivativesControllerDefinitionCollection;
        }

        public override string CardForm => "_PartialSirdDerivativesCard";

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

            FormModel.Entity = new SirdDerivativesViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }

        public override IEnumerable<SirdDerivativesViewModel> FilterExecuting(string Parameter)
        {

            var parameterModel = JsonConvert.DeserializeObject<SirdDerivativesParameterRequest>(Parameter);

            parameterModel.Category = "1";

            string jsonData = JsonConvert.SerializeObject(parameterModel);

            return ReadOnlyAppReportService.GetAll(jsonData);
        }
    }
}