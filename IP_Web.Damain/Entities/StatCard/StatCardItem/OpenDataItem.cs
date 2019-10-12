using IP_Web.Domain.Entities.StatCard.Interface;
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
    public class OpenDataItem : IOpenDataCardItem
    {
        public string Id { get; set; }

        private string _name { get; set; }

        public string Name => _name;

        public string CurrentObjectId => _currentObjectId;

        private string _currentObjectId { get; set; }

        private readonly IEnumerable<IOpenDataSampleData> _originSouce;
        public Dictionary<string, double> CurrentYearSource => _currentYearSource;
        private Dictionary<string, double> _currentYearSource { get; set; }
        public Dictionary<string, double> LastYearSource => _lastYearSource;
        private Dictionary<string, double> _lastYearSource { get; set; }
        public IEnumerable<double> NumberList => _numberList;
        private IEnumerable<double> _numberList { get; set; }

        public bool IsElementIdExist { get; set; }
        public string UnitOfMeasurement { get; set; }

        //public string UnitOfMeasurement => _unitOfMeasurement;
        public ICardInfo SampleInfo => _sampleInfo;

        private ICardInfo _sampleInfo { get; set; }

        public ICardInfo PopulationInfo => _populationInfo;
        private ICardInfo _populationInfo { get; set; }

        private List<IStatDataAnalysis> _analysisList { get; set; }
        public IEnumerable<IStatDataAnalysis> AnalysisList => _analysisList;

        public OpenDataItem(IEnumerable<IOpenDataSampleData> originSouce)
        {
            _originSouce = originSouce;
            _currentObjectId = string.Empty;
            Initial();
        }

        public OpenDataItem(IEnumerable<IOpenDataSampleData> originSouce, string currentObjectId)
        {
            _originSouce = originSouce;
            _currentObjectId = currentObjectId;
            Initial();
        }

        public OpenDataItem(IEnumerable<IOpenDataSampleData> originSouce, string currentObjectId, string targetName)
        {
            _originSouce = originSouce;
            _name = targetName;
            _currentObjectId = currentObjectId;
            Initial();
        }

        private void Initial()
        {
            _sampleInfo = new StatCardInfo();
            _populationInfo = new StatCardInfo();
            _analysisList = new List<IStatDataAnalysis>();
            if (!string.IsNullOrEmpty(_currentObjectId))
                IsElementIdExist = _originSouce.Any(x => x.ObjectId.Equals(_currentObjectId));
        }

        public void CreateCurrentYearSource(int year)
        {
            _currentYearSource = _originSouce
                .Where(x => x.Year.Equals(year))
                .GroupBy(x => new { x.ObjectId })
                .Select(sum => new { sum.Key.ObjectId, Total = sum.Sum(x => x.Total) }).OrderBy(x => x.Total)
                .ToDictionary(x => x.ObjectId, x => x.Total);
        }

        public void CreateLastYearSource(int year)
        {
            _lastYearSource = _originSouce
                .Where(x => x.Year.Equals(year - 1))
                .GroupBy(x => new { x.ObjectId })
                .Select(sum => new { sum.Key.ObjectId, Total = sum.Sum(x => x.Total) }).OrderBy(x => x.Total)
                .ToDictionary(x => x.ObjectId, x => x.Total);
        }

        public void AddAverage()
        {
            IStatDataAnalysis average = new Average(CurrentYearSource)
            {
                UnitOfMeasurement = UnitOfMeasurement
            };
            _analysisList.Add(average);
        }

        public void AddSum()
        {
            TargetSampleSum();
            PopulationSum();
        }

        private void TargetSampleSum()
        {
            Dictionary<string, double> targetSample = CurrentYearSource.Where(x => x.Key.Contains(_currentObjectId)).ToDictionary(x => x.Key, x => x.Value);
            IStatDataAnalysis targetSampleSum = new Sum(targetSample);
            UnitOfMeasurement = UnitOfMeasurement;
            _sampleInfo.Total = targetSampleSum.StatisticalAnalysis;
            _analysisList.Add(targetSampleSum);
        }

        private void PopulationSum()
        {
            Dictionary<string, double> targetPopulation = CurrentYearSource.ToDictionary(x => x.Key, x => x.Value);
            IStatDataAnalysis targetPopulationSum = new Sum(targetPopulation);
            UnitOfMeasurement = UnitOfMeasurement;
            _populationInfo.Total = targetPopulationSum.StatisticalAnalysis;
        }

        public void AddMedian()
        {
            IStatDataAnalysis median = new Median(CurrentYearSource)
            {
                UnitOfMeasurement = UnitOfMeasurement
            };
            _analysisList.Add(median);
        }

        public void AddFirstQuartile()
        {
            IStatDataAnalysis firstQuartile = new FirstQuartile(CurrentYearSource)
            {
                UnitOfMeasurement = UnitOfMeasurement
            };
            _analysisList.Add(firstQuartile);
        }

        public void AddThirdQuartile()
        {
            IStatDataAnalysis thirdQuartile = new ThirdQuartile(CurrentYearSource)
            {
                UnitOfMeasurement = UnitOfMeasurement
            };
            _analysisList.Add(thirdQuartile);
        }

        public void AddIQR()
        {
            IStatDataAnalysis iqr = new IQR(CurrentYearSource)
            {
                UnitOfMeasurement = UnitOfMeasurement
            };
            _analysisList.Add(iqr);
        }

        public void AddQD()
        {
            IStatDataAnalysis qd = new QD(CurrentYearSource)
            {
                UnitOfMeasurement = UnitOfMeasurement
            };
            _analysisList.Add(qd);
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
                _analysisList.Add(growthRate);
            }
        }

        public void AddRanking()
        {
            _analysisList.Add(new Rank(CurrentYearSource, CurrentObjectId));
        }

        public void AddPercentileRank()
        {
            _analysisList.Add(new PercentileRank(CurrentYearSource, CurrentObjectId));
        }

        public void Calculate()
        {
            AddSum();
            ///太過刺激，不公開
            //AddGrowthRate();
            //AddRanking();
            //AddPercentileRank();
            //AddAverage(param);
            //AddFirstQuartile(param);
            //AddMedian(param);
            //AddThirdQuartile(param);
            //AddIQR(param);
            //AddQD(param);
        }
    }
}