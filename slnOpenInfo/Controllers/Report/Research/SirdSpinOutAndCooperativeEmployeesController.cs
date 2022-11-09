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
using System.Collections.Generic;
using Newtonsoft.Json;
using IP_Web.Domain.Research.ServiceLayer.PageParameter;

namespace OpenData.Controllers.Report.Research
{
    public class SirdSpinOutAndCooperativeEmployeesController : ReportBaseController<SirdSpinOutAndCooperativeEmployeesViewModel>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public SirdSpinOutAndCooperativeEmployeesController(
            ISirdSpinOutAndCooperativeEmployeesService sirdIntellectualPropertyUseService
            , IReadOnlyAppService<SirdSpinOutAndCooperativeEmployeesViewModel> readOnlyReportService
            , IStatCardAppService<SirdSpinOutAndCooperativeEmployeesViewModel> statCardAppService
            , IReadOnlyReportModel<SirdSpinOutAndCooperativeEmployeesViewModel> formModel
            , SirdSpinOutAndCooperativeEmployeesDefinitionCollection sirdSpinOutAndCooperativeEmployeesDefinitionCollection
            ) : base(readOnlyReportService, statCardAppService, formModel)
        {
            FormModel.ControllerName = "SirdSpinOutAndCooperativeEmployees";
            FormModel.DisplayForm = "_PartialSirdSpinOutAndCooperativeEmployeesList";
            FormModel.FilterForm = "_PartialSirdSpinOutAndCooperativeEmployeesFilter";
            FormModel.RptType = "研究類";
            FormModel.DefinitionCollection = sirdSpinOutAndCooperativeEmployeesDefinitionCollection;
        }

        public override string CardForm => "_PartialSirdSpinOutAndCooperativeEmployeesCard";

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

            FormModel.Entity = new SirdSpinOutAndCooperativeEmployeesViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }

        public override IEnumerable<SirdSpinOutAndCooperativeEmployeesViewModel> FilterExecuting(string Parameter)
        {
         
            var parameterModel = JsonConvert.DeserializeObject<SirdSpinOutAndCooperativeEmployeesParameterRequest>(Parameter);

            parameterModel.Category = "2";

            string jsonData = JsonConvert.SerializeObject(parameterModel);

            return ReadOnlyAppReportService.GetAll(jsonData);
        }
    }
}