using Infrastructure.Helper.Result;
using Infrastructure.Helper.Result.Interface;
using Infrastructure.WebExtension.Form;
using IP_Web.Domain.Report.WebExtension.Interface;
using IP_Web.Domain.Service.Interface;
using IP_Web.Domain.Teacher.ServiceLayer.Interface;
using IP_Web.Domain.Teacher.ServiceLayer.StatDefinition;
using IP_Web.Domain.Teacher.ServiceLayer.ViewModel;
using IP_Web.Service.Report.Interface;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace OpenData.Controllers.Report.Teahcer
{
    public class SirdFullTeacherArrearsController : ReportBaseController<SirdFullTeacherArrearsViewModel>
    {
        public SirdFullTeacherArrearsController(
            ISirdFullTeacherArrearsService sirdFullTeacherArrearsService
            , IReadOnlyAppService<SirdFullTeacherArrearsViewModel> readOnlyReportService
            , IStatCardAppService<SirdFullTeacherArrearsViewModel> statCardAppService
            , IReadOnlyReportModel<SirdFullTeacherArrearsViewModel> formModel
            , SirdFullTeacherArrearsDefinitionCollection sirdFullTeacherArrearsDefinitionCollection
            ) : base(readOnlyReportService, statCardAppService, formModel)
        {
            FormModel.ControllerName = "SirdFullTeacherArrears";
            FormModel.DisplayForm = "_PartialSirdFullTeacherArrearsList";
            FormModel.FilterForm = "_PartialSirdFullTeacherArrearsFilter";
            FormModel.RptType = "教職類";
            FormModel.DefinitionCollection = sirdFullTeacherArrearsDefinitionCollection;
        }

        public override string CardForm => "";

        public override IResult Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();
            ///Check
            ///
            var PeriodList = ReadOnlyAppReportService.GetAll(null).Where(x => x.Active.Equals("Y")).Select(x => x.Year).Distinct().ToList();
            ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "YEAR");
            ViewBag.BuildTypeList = SystemComboBoxList.GetBuildTypeList();
            ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();
            ViewBag.universityList = DropDownList.GetCurrentUniversityList();

            FormModel.Entity = new SirdFullTeacherArrearsViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}