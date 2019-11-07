using IP_Web.Domain.Research.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using IP_Web.Domain.Research.ServiceLayer.Interface;
using IP_Web.Domain.Service.Interface;
using IP_Web.Service.Report.Interface;
using IP_Web.Domain.Research.ServiceLayer.StatDefinition;
using IP_Web.Domain.Report.WebExtension.Interface;
using Infrastructure.Helper.Result.Interface;
using Infrastructure.WebExtension.Form;
using Infrastructure.Helper.Result;
using Infrastructure.Helper.PageParameter;
using IP_Web.Service.System.Interface;
using IP_Web.Service.System.ViewModel;
using Newtonsoft.Json;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.StatCardItem;
using System;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;

namespace OpenData.Controllers.Report.Research
{
    public class SirdIndustryCooperativeResearchProjectController : ReportBaseController<SirdIndustryCooperativeResearchProjectViewModel>
    {
        private readonly IStatCardAppService<SirdIndustryCooperativeResearchProjectViewModel> _statCardAppService;
        private readonly IUniversityMtlService _universityMtl;

        // GET: StatUniversityRegistrationRateStatistics
        public SirdIndustryCooperativeResearchProjectController(
            ISirdIndustryCooperativeResearchProjectService sirdIndustryCooperativeResearchProjectService
            , IReadOnlyAppService<SirdIndustryCooperativeResearchProjectViewModel> readOnlyReportService
            , IStatCardAppService<SirdIndustryCooperativeResearchProjectViewModel> statCardAppService
            , IReadOnlyReportModel<SirdIndustryCooperativeResearchProjectViewModel> formModel
            , SirdIndustryCooperativeResearchProjectDefinitionCollection sirdIndustryCooperativeResearchProjectDefinitionCollection
                        , IUniversityMtlService universityMtlService
            ) : base(readOnlyReportService, statCardAppService, formModel)
        {
            _universityMtl = universityMtlService;
            _statCardAppService = statCardAppService;
            FormModel.ControllerName = "SirdIndustryCooperativeResearchProject";
            FormModel.DisplayForm = "_PartialSirdIndustryCooperativeResearchProjectList";
            FormModel.FilterForm = "_PartialSirdIndustryCooperativeResearchProjectFilter";
            FormModel.RptType = "研究類";
            FormModel.DefinitionCollection = sirdIndustryCooperativeResearchProjectDefinitionCollection;
            Test();
        }

        public class researchRank
        {
            public int Year;
            public string Name;
            public double Sum;
            public double Rank;
            public double Rate;
        }

        private void Test()
        {
            List<researchRank> rank = new List<researchRank>();
            foreach (UniversityMtlViewModel item in _universityMtl.GetCurrentUniversityList())
            {
                TourParameterRequest tour = new TourParameterRequest();
                tour.Year = new string[] { "107" };
                tour.UniversityId = item.STAT_UNIVERSITY_ID;
                tour.UniversityKey = item.UNIVERSITY_KEY;
                StatCardModel model = _statCardAppService.GetTourCard("", JsonConvert.SerializeObject(tour));
                foreach (OpenDataItem dataItem in model.SampleList)
                {
                    researchRank rankItem = new researchRank();
                    rankItem.Year = model.CurrentPeriod;
                    rankItem.Name = item.UNIVERSITY_CHT_NAME;
                    foreach (var stat in dataItem.AnalysisList)
                    {
                        if (stat.Name.Equals("總計"))
                        {
                            rankItem.Sum = stat.StatisticalAnalysis;
                        }
                        if (stat.Name.Equals("成長率"))
                        {
                            rankItem.Rate = stat.StatisticalAnalysis;
                        }
                        if (stat.Name.Equals("排名"))
                        {
                            rankItem.Rank = stat.StatisticalAnalysis;
                        }
                    }
                    rank.Add(rankItem);
                }
            }
            rank = rank.OrderBy(x => x.Rank).ToList();
            foreach (researchRank displayItem in rank)
            {
                Debug.WriteLine($"年度：{displayItem.Year}；學校名稱；{displayItem.Name}:專任教師每師平均承接「產學合作」計畫經費{displayItem.Sum}元；排名：{displayItem.Rank}；成長率{displayItem.Rate}%");
            }
        }

        public override string CardForm => "_PartialSirdIndustryCooperativeResearchProjectCard";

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

            FormModel.Entity = new SirdIndustryCooperativeResearchProjectViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}