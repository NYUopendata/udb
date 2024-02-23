using IP_Web.Domain.Teacher.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using System.Web.Mvc;
using IP_Web.Domain.Teacher.ServiceLayer.Interface;
using IP_Web.Domain.Service.Interface;
using IP_Web.Service.Report.Interface;
using IP_Web.Domain.Teacher.ServiceLayer.StatDefinition;
using IP_Web.Domain.Report.WebExtension.Interface;
using Infrastructure.WebExtension.Form;
using Infrastructure.Helper.Result.Interface;
using Infrastructure.Helper.Result;
using System.Linq;
using System.Collections.Generic;

namespace OpenData.Controllers.Report.Teahcer
{
    public class SirdUniversityFullTeacherLvUpAndRateController : ReportBaseController<SirdUniversityFullTeacherLvUpAndRateViewModel>
    {
        public SirdUniversityFullTeacherLvUpAndRateController(
            ISirdUniversityFullTeacherLvUpAndRateService sirdUniversityFullTeacherLvUpAndRateService
            , IReadOnlyAppService<SirdUniversityFullTeacherLvUpAndRateViewModel> readOnlyReportService
            , IStatCardAppService<SirdUniversityFullTeacherLvUpAndRateViewModel> statCardAppService
            , IReadOnlyReportModel<SirdUniversityFullTeacherLvUpAndRateViewModel> formModel
            , SirdUniversityFullTeacherLvUpAndRateDefinitionCollection sirdUniversityFullTeacherLvUpAndRateDefinitionCollection
            ) : base(readOnlyReportService, statCardAppService, formModel)
        {
            FormModel.ControllerName = "SirdUniversityFullTeacherLvUpAndRate";
            FormModel.DisplayForm = "_PartialSirdUniversityFullTeacherLvUpAndRateList";
            FormModel.FilterForm = "_PartialSirdUniversityFullTeacherLvUpAndRateFilter";
            FormModel.RptType = "教職類";
            FormModel.DefinitionCollection = sirdUniversityFullTeacherLvUpAndRateDefinitionCollection;
        }

        public override string CardForm => "_PartialSirdUniversityFullTeacherLvUpAndRateCard";

        [ValidateAntiForgeryToken]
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

            //when ac.PROMOTION_TYPE = 'AcademicWork' then '專門著作'

            //when ac.PROMOTION_TYPE = 'Pedagogical' then'教學實務(技術報告)'

            //when ac.PROMOTION_TYPE = 'Thesis' then'學位論文(文憑送審)'

            //when ac.PROMOTION_TYPE = 'AppliedTech' then '應用科技(技術報告)'

            //when ac.PROMOTION_TYPE = 'ArtWork' then '藝術作品(作品及成就)'

            //when ac.PROMOTION_TYPE = 'Sports' then '體育成就(作品及成就)'

            var promotionType = new SelectList(new List<SelectListItem>()
            {
                new SelectListItem {    Text ="專門著作", Value="AcademicWork" },
                new SelectListItem {    Text ="專門著作(學術)", Value="AcademicWork-Academic" },
                new SelectListItem {    Text ="專門著作(教學實踐研究)", Value="AcademicWork-PedagogicalPractice" },
                new SelectListItem {    Text ="教學實踐研究(技術報告)", Value="Pedagogical" },
                new SelectListItem {    Text ="學位論文(文憑送審)", Value="Thesis" },
                new SelectListItem {    Text ="技術研發(技術報告)", Value="AppliedTech" },
                new SelectListItem {    Text ="文藝創作展演(作品及成就)", Value="ArtWork" },
                new SelectListItem {    Text ="體育競賽(作品及成就)", Value="Sports" },
            }, "Value", "Text");
            ViewBag.PromotionType = promotionType;

            FormModel.Entity = new SirdUniversityFullTeacherLvUpAndRateViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}