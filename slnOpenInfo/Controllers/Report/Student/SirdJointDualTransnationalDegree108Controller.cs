using IP_Web.Domain.Student.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using System.Linq;
using System.Web.Mvc;
using IP_Web.Domain.Student.ServiceLayer.Interface;
using IP_Web.Domain.Service.Interface;
using IP_Web.Service.Report.Interface;
using IP_Web.Domain.Student.ServiceLayer.StatDefinition;
using IP_Web.Domain.Report.WebExtension.Interface;
using Infrastructure.WebExtension.Form;
using Infrastructure.Helper.Result.Interface;
using Infrastructure.Helper.Result;

namespace OpenData.Controllers.Report.Student
{
    public class SirdJointDualTransnationalDegree108Controller : ReportBaseController<SirdJointDualTransnationalDegree108ViewModel>
    {
        public SirdJointDualTransnationalDegree108Controller(
            ISirdJointDualTransnationalDegree108Service sirdJointDualTransnationalDegreeService
            , IReadOnlyAppService<SirdJointDualTransnationalDegree108ViewModel> readOnlyReportService
            , IStatCardAppService<SirdJointDualTransnationalDegree108ViewModel> statCardAppService
            , IReadOnlyReportModel<SirdJointDualTransnationalDegree108ViewModel> formModel
            , SirdJointDualTransnationalDegree108DefinitionCollection sirdJointDualTransnationalDegreeDefinitionCollection

            )
            : base(readOnlyReportService, statCardAppService, formModel)
        {
            FormModel.ControllerName = "SirdJointDualTransnationalDegree108";
            FormModel.DisplayForm = "_PartialSirdJointDualTransnationalDegree108List";
            FormModel.FilterForm = "_PartialSirdJointDualTransnationalDegree108Filter";
            FormModel.RptType = "學生類";
            FormModel.DefinitionCollection = sirdJointDualTransnationalDegreeDefinitionCollection;
        }

        public override string CardForm => "_PartialSirdJointDualTransnationalDegreeCard";

        public override IResult Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();

            //var heipEduSystemList = ContextManager.GetObjectSet(new SYS_HEIP_EDU_SYSTEM(), "SYS_HEIP_EDU_SYSTEM")
            //   .Where(x => x.ACTIVE.Equals("Y") && x.HEIP_EDU_SYSTEM != "Other").OrderBy(x => x.SORTING_CODE).Select(c => new { c.HEIP_EDU_SYSTEM, c.HEIP_EDU_SYSTEM_NAME }).Distinct().AsNoTracking().ToList();

            var PeriodList = ReadOnlyAppReportService.GetAll(null).Where(x => x.ACTIVE.Equals("Y")).Select(x => x.YEAR).Distinct().ToList();
            var heipEduSystemList = DropDownList.GetHeipEduSystemList().Select(c => new { c.HEIP_EDU_SYSTEM, c.HEIP_EDU_SYSTEM_NAME }).ToList();

            //var genderList = ContextManager.GetObjectSet(new SSYS_COMBOBOX_LIST(), "GENDER")
            //    .Where(x => x.ACTIVE.Equals("Y") && x.DATA_TYPE.Equals("GENDER")).OrderBy(x => x.SORTING_CODE).Select(c => new { c.DATA_ID, c.DATA_NAME }).AsNoTracking().ToList();

            ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "YEAR");
            ViewBag.BuildTypeList = SystemComboBoxList.GetBuildTypeList();
            ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();
            ViewBag.universityList = DropDownList.GetCurrentUniversityList();
            ViewBag.heipEduSystemList = new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME");
            //ViewBag.genderList = new SelectList(genderList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.AreaNationList = SystemComboBoxList.GetAreaNationList();
            FormModel.Entity = new SirdJointDualTransnationalDegree108ViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}