using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Interface;
using IP_Web.Domain.Entities.StatStatisticalAnalysis.Interface;
using IP_Web.Domain.Helper.PageParameter;
using IP_Web.Domain.Helper.ToruCard;
using IP_Web.Domain.Service.Interface;
using IP_Web.Service.Report.Interface;
using IP_Web.Service.Report.PageParameter;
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
        private IReadOnlyReportService<TViewModel> _reportService;
        private IReportTourCard<TViewModel> _reportTourCard;
        private OpenDataStatCardType _cardType;
        private OpenDataStatCard _statCard;
        private StatCardParameter _parameter;

        public StatCardAppService(IReadOnlyReportService<TViewModel> ReportService)
        {
            _reportService = ReportService;
            _reportTourCard = _reportService as IReportTourCard<TViewModel>;
        }

        public IEnumerable<OpenDataSampleData> BuildSampleData(IEnumerable<TViewModel> source)
        {
            return _reportTourCard.BuildSampleData(source);
        }

        public CardModel GetTourCard(string Card, string Parameter)
        {
            StatCardParameter parameter = ParameterTranslate.Deserialize<StatCardParameter>(Parameter);
            IEnumerable<TViewModel> originSource = GetSampleList(parameter);
            CardModel card = _reportTourCard.GetTourCard(Card, Parameter);
            if (card.HaveStatData)
            {
                IEnumerable<OpenDataSampleData> source = BuildSampleData(originSource);
                Initial(source, Parameter);
                card.AnalysisList = GetStatCardData(card.UnitOfMeasurement);
            }
            return card;
        }

        private void Initial(IEnumerable<OpenDataSampleData> _source, string parameter)
        {
            _parameter = ParameterTranslate.Deserialize<StatCardParameter>(parameter);
            _statCard = new OpenDataStatCard(_source, _cardType, _parameter.UniversityKey);
        }

        private IEnumerable<IStatDataAnalysis> GetStatCardData(string Unit)
        {
            if (_statCard.HaveTargetData)
            {
                //_statCard.AddSum(Unit);
                _statCard.AddGrowthRate();
                _statCard.AddRanking();
                _statCard.AddPercentileRank();
                _statCard.AddAverage(Unit);
                _statCard.AddFirstQuartile(Unit);
                _statCard.AddMedian(Unit);
                _statCard.AddThirdQuartile(Unit);
                _statCard.AddIQR(Unit);
                _statCard.AddQD(Unit);
            }

            return _statCard.AnalysisList;
        }

        private IEnumerable<TViewModel> GetSampleList(StatCardParameter parameters)
        {
            _cardType = OpenDataStatCardType.University;
            parameters.UniversityKey = string.Empty;
            if (parameters.IscedId.Equals("N"))
            {
                parameters.IscedId = string.Empty;
                if (parameters.EduSystemId.Equals("N"))
                    parameters.EduSystemId = string.Empty;
                else
                    _cardType = OpenDataStatCardType.EduSystem;
            }
            else
                _cardType = OpenDataStatCardType.Department;

            string param = ParameterTranslate.Serialize(parameters);
            return _reportService.FilterExecuting(param, false);
        }
    }
}