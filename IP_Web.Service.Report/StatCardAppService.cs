using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Interface;
using IP_Web.Domain.Entities.StatCard.StatCardItem.Interface;
using IP_Web.Domain.Entities.StatStatisticalAnalysis.Interface;
using IP_Web.Domain.Helper.PageParameter;
using IP_Web.Domain.Service.Interface;
using IP_Web.Service.Report.Interface;
using IP_Web.Service.Report.PageParameter;
using IP_Web.Service.System.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.Report
{
    public class StatCardAppService<TViewModel> : IStatCardAppService<TViewModel>
    {
        private bool _haveTargetData { get; set; }
        public bool HaveTargetData => _haveTargetData;
        public string CurrentObjectId => _currentObjectId;
        private string _currentObjectId { get; set; }
        private IReadOnlyReportService<TViewModel> _reportService;
        private IReportTourCard<TViewModel> _reportTourCard;
        private StatCardType _cardType;
        private readonly IAreaSchoolService _area;

        //private OpenDataStatCard _statCard;
        private StatCardParameter _parameter;

        public StatCardAppService(
            IReadOnlyReportService<TViewModel> ReportService
            , IAreaSchoolService area)
        {
            _reportService = ReportService;
            _area = area;
            _reportTourCard = _reportService as IReportTourCard<TViewModel>;
        }

        public StatCardModel BuildSampleData(IEnumerable<TViewModel> source, string objectId)
        {
            return _reportTourCard.BuildSampleData(source, objectId);
        }

        public StatCardModel GetTourCard(string Card, string Parameter)
        {
            _parameter = ParameterTranslate.Deserialize<StatCardParameter>(Parameter);
            IEnumerable<TViewModel> originSource = GetSampleList(_parameter);
            StatCardModel card = BuildSampleData(originSource, _currentObjectId);
            if (card.HaveTargetData)
            {
                foreach (var item in card.StatCardList)
                {
                    item.AddSum(card.UnitOfMeasurement);
                    item.AddGrowthRate();
                    item.AddRanking();
                    item.AddPercentileRank();
                    item.AddAverage(card.UnitOfMeasurement);
                    item.AddFirstQuartile(card.UnitOfMeasurement);
                    item.AddMedian(card.UnitOfMeasurement);
                    item.AddThirdQuartile(card.UnitOfMeasurement);
                    item.AddIQR(card.UnitOfMeasurement);
                    item.AddQD(card.UnitOfMeasurement);
                }
            }
            return card;
        }

        private IEnumerable<TViewModel> GetSampleList(StatCardParameter parameters)
        {
            TourParameterRequest filterParam = new TourParameterRequest();
            _cardType = StatCardType.University;
            _currentObjectId = parameters.UniversityKey;
            filterParam.IscedId = parameters.IscedId;
            filterParam.EduSystemId = parameters.EduSystemId;
            filterParam.AreaId = parameters.AreaId;
            if (!filterParam.IscedId.Equals("N"))
                _cardType = StatCardType.Department;
            if (!filterParam.EduSystemId.Equals("N"))
                _cardType = StatCardType.EduSystem;
            if (!filterParam.AreaId.Equals("N"))
                filterParam.UniversityList = _area.GetUniversityListByCityId(filterParam.AreaId).Select(x => x.UNIVERSITY_KEY).ToArray();
            string param = ParameterTranslate.Serialize(filterParam);
            return _reportService.FilterExecuting(param, false);
        }
    }
}