using IP_Web.Domain.Entities.StatCard.Sample.Interface;
using IP_Web.Domain.Entities.StatCard.StatCardItem.Interface;
using IP_Web.Domain.Entities.StatStatisticalAnalysis;
using IP_Web.Domain.Entities.StatStatisticalAnalysis.Interface;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Entities.StatCard.StatCardItem
{
    public class OpenDataStatCard : IOpenDataStatCard
    {
        public string StatCardId { get; set; }
        public string StatCardName { get; set; }
        private int _currentYear { get; set; }
        public int CurrentYear => _currentYear;
        private bool _haveTargetData { get; set; }
        public bool HaveTargetData => _haveTargetData;
        public string CurrentObjectId => _currentObjectId;
        private string _currentObjectId { get; set; }

        public string TargetName => _targetName;
        private string _targetName { get; set; }
        public StatCardType CardType => _cardType;
        private StatCardType _cardType { get; set; }
        private readonly IEnumerable<IOpenDataSampleData> _originSouce;
        public Dictionary<string, double> CurrentYearSource => _currentYearSource;
        private Dictionary<string, double> _currentYearSource { get; set; }
        public Dictionary<string, double> LastYearSource => _lastYearSource;
        private Dictionary<string, double> _lastYearSource { get; set; }
        public IEnumerable<double> NumberList => _numberList;
        private IEnumerable<double> _numberList { get; set; }

        public StatCardInfo CardInfo => cardInfo;

        private StatCardInfo cardInfo { get; set; }

        public List<IStatDataAnalysis> AnalysisList;

        public OpenDataStatCard(IEnumerable<IOpenDataSampleData> originSouce, string currentObjectId)
        {
            _originSouce = originSouce;
            //_cardType = cardType;
            _currentObjectId = currentObjectId;
            Initial();
        }

        public OpenDataStatCard(IEnumerable<IOpenDataSampleData> originSouce, string currentObjectId, string targetName)
        {
            _originSouce = originSouce;
            _targetName = targetName;
            _currentObjectId = currentObjectId;
            Initial();
        }

        public OpenDataStatCard(IEnumerable<IOpenDataSampleData> originSouce, StatCardType cardType, string currentObjectId)
        {
            _originSouce = originSouce;
            _cardType = cardType;
            _currentObjectId = currentObjectId;
            Initial();
        }

        public OpenDataStatCard(IEnumerable<IOpenDataSampleData> originSouce, StatCardType cardType, string currentObjectId, string targetName)
        {
            _originSouce = originSouce;
            _targetName = targetName;
            _cardType = cardType;
            _currentObjectId = currentObjectId;
            Initial();
        }

        private void Initial()
        {
            cardInfo = new StatCardInfo();
            AnalysisList = new List<IStatDataAnalysis>();
            _currentYear = _originSouce.Max(x => x.Year);
            _haveTargetData = _originSouce.Any(x => x.ObjectId.Equals(_currentObjectId));
            CreateCurrentYearSource();
            CreateLastYearSource();
        }

        public void CreateCurrentYearSource()
        {
            _currentYearSource = _originSouce
                .Where(x => x.Year.Equals(_currentYear))
                .GroupBy(x => new { x.ObjectId })
                .Select(sum => new { sum.Key.ObjectId, Total = sum.Sum(x => x.Total) }).OrderBy(x => x.Total)
                .ToDictionary(x => x.ObjectId, x => x.Total);
        }

        public void CreateLastYearSource()
        {
            _lastYearSource = _originSouce
                .Where(x => x.Year.Equals(_currentYear - 1))
                .GroupBy(x => new { x.ObjectId })
                .Select(sum => new { sum.Key.ObjectId, Total = sum.Sum(x => x.Total) }).OrderBy(x => x.Total)
                .ToDictionary(x => x.ObjectId, x => x.Total);
        }

        public void AddAverage(string UnitOfMeasurement)
        {
            IStatDataAnalysis average = new Average(CurrentYearSource)
            {
                UnitOfMeasurement = UnitOfMeasurement
            };
            AnalysisList.Add(average);
        }

        public void AddSum(string UnitOfMeasurement)
        {
            Dictionary<string, double> Source = CurrentYearSource.Where(x => x.Key.Contains(_currentObjectId)).ToDictionary(x => x.Key, x => x.Value);
            IStatDataAnalysis sum = new Sum(Source)
            {
                UnitOfMeasurement = UnitOfMeasurement
            };
            cardInfo.Total = sum.StatisticalAnalysis;
            AnalysisList.Add(sum);
        }

        public void AddMedian(string UnitOfMeasurement)
        {
            IStatDataAnalysis median = new Median(CurrentYearSource)
            {
                UnitOfMeasurement = UnitOfMeasurement
            };
            AnalysisList.Add(median);
        }

        public void AddFirstQuartile(string UnitOfMeasurement)
        {
            IStatDataAnalysis firstQuartile = new FirstQuartile(CurrentYearSource)
            {
                UnitOfMeasurement = UnitOfMeasurement
            };
            AnalysisList.Add(firstQuartile);
        }

        public void AddThirdQuartile(string UnitOfMeasurement)
        {
            IStatDataAnalysis thirdQuartile = new ThirdQuartile(CurrentYearSource)
            {
                UnitOfMeasurement = UnitOfMeasurement
            };
            AnalysisList.Add(thirdQuartile);
        }

        public void AddIQR(string UnitOfMeasurement)
        {
            IStatDataAnalysis iqr = new IQR(CurrentYearSource)
            {
                UnitOfMeasurement = UnitOfMeasurement
            };
            AnalysisList.Add(iqr);
        }

        public void AddQD(string UnitOfMeasurement)
        {
            IStatDataAnalysis qd = new QD(CurrentYearSource)
            {
                UnitOfMeasurement = UnitOfMeasurement
            };
            AnalysisList.Add(qd);
        }

        public void AddGrowthRate()
        {
            Dictionary<string, double> currentSource = CurrentYearSource.Where(x => x.Key.Contains(_currentObjectId)).ToDictionary(x => x.Key, x => x.Value);
            Dictionary<string, double> lastYearSource = LastYearSource.Where(x => x.Key.Contains(_currentObjectId)).ToDictionary(x => x.Key, x => x.Value);
            if (lastYearSource.Count() > 0 && currentSource.Count() > 0)
            {
                Dictionary<string, double> lastYearSum = new Dictionary<string, double>
            {
                { "成長率", lastYearSource.Values.Sum() }
            };

                GrowthRate growthRate = new GrowthRate(currentSource, lastYearSum, CurrentObjectId);
                AnalysisList.Add(growthRate);
            }
        }

        public void AddRanking()
        {
            AnalysisList.Add(new Rank(CurrentYearSource, CurrentObjectId));
        }

        public void AddPercentileRank()
        {
            AnalysisList.Add(new PercentileRank(CurrentYearSource, CurrentObjectId));
        }
    }
}