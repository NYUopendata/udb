using IP_Web.Domain.Entities.StatStatisticalAnalysis.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Entities.StatStatisticalAnalysis
{
    public abstract class StatDataAnalysis : IStatDataAnalysis
    {
        public abstract string Name { get; }
        public abstract string Desc { get; set; }
        public abstract string UnitOfMeasurement { get; set; }

        private double _statisticalAnalysis { get; set; }
        public double StatisticalAnalysis => _statisticalAnalysis;

        public string CurrentObjectId => _currentObjectId;

        private string _currentObjectId { get; set; }
        protected readonly Dictionary<string, double> _originSouce;

        public IEnumerable<double> NumberList => _numberList;

        private IEnumerable<double> _numberList { get; set; }
        protected Dictionary<string, double> _parameterList { get; set; }

        public StatDataAnalysis(Dictionary<string, double> originSouce)
        {
            _originSouce = originSouce;
            Initail();
        }

        public StatDataAnalysis(Dictionary<string, double> originSouce, string currentObjectId)
        {
            _originSouce = originSouce;
            _currentObjectId = currentObjectId;
            Initail();
        }

        public StatDataAnalysis(Dictionary<string, double> originSouce, Dictionary<string, double> parameterList)
        {
            _originSouce = originSouce;
            _parameterList = parameterList;
            Initail();
        }

        public StatDataAnalysis(Dictionary<string, double> originSouce, Dictionary<string, double> parameterList, string currentObjectId)
        {
            _originSouce = originSouce;
            _parameterList = parameterList;
            _currentObjectId = currentObjectId;
            Initail();
        }

        private void Initail()
        {
            if (_originSouce != null && _originSouce.Count() > 0)
            {
                CreateNumberList();
                _statisticalAnalysis = Calculate();
            }
        }

        public abstract double Calculate();

        private void CreateNumberList()
        {
            _numberList = _originSouce.Values.AsEnumerable();
        }

        public void AddParameter(string Name, double Value)
        {
            if (_parameterList == null)
                _parameterList = new Dictionary<string, double>();
            _parameterList.Add(Name, Value);
        }

        public static double CalculateFirstQuartile(IEnumerable<double> numberList)
        {
            double _value = 0;
            double _firstQuartilePosition = (double.Parse(numberList.Count().ToString()) + 3) / 4;
            double _lowerValue = double.Parse(numberList.ElementAt(int.Parse(Math.Floor(_firstQuartilePosition).ToString()) - 1).ToString());
            double _upperValue = double.Parse(numberList.ElementAt(int.Parse(Math.Floor(_firstQuartilePosition).ToString())).ToString());
            double _factor = _firstQuartilePosition - Math.Floor(_firstQuartilePosition);
            _value = _lowerValue + _factor * (_upperValue - _lowerValue);
            return _value;
        }

        public static double CalculateThirdQuartile(IEnumerable<double> numberList)
        {
            double _value = 0;
            double _firstQuartilePosition = (3 * double.Parse(numberList.Count().ToString()) + 1) / 4;
            double _lowerValue = double.Parse(numberList.ElementAt(int.Parse(Math.Floor(_firstQuartilePosition).ToString()) - 1).ToString());
            double _upperValue = double.Parse(numberList.ElementAt(int.Parse(Math.Floor(_firstQuartilePosition).ToString())).ToString());
            double _factor = _firstQuartilePosition - Math.Floor(_firstQuartilePosition);
            _value = _lowerValue + _factor * (_upperValue - _lowerValue);
            return _value;
        }

        public static int CalculateRank(Dictionary<string, double> numberList, string currentObjectId)
        {
            int rank = 0;
            if (string.IsNullOrEmpty(currentObjectId) || numberList.Count().Equals(0))
                throw new Exception();
            if (numberList.Any(x => x.Key.Equals(currentObjectId)))
                rank = numberList.OrderByDescending(x => x.Value).Select((t, i) => new { t.Key, t.Value, rowNumber = i + 1 }).Where(x => x.Key.Equals(currentObjectId)).FirstOrDefault().rowNumber;

            return rank;
        }

        public static double CalculateGrowthRate(Dictionary<string, double> currentNumberList, Dictionary<string, double> lastNumberList, string currentObjectId)
        {
            if (string.IsNullOrEmpty(currentObjectId) || currentNumberList.Count().Equals(0) || lastNumberList.Count().Equals(0))
                throw new Exception();
            double current = currentNumberList.Values.AsEnumerable().Sum();
            double last = lastNumberList.Values.AsEnumerable().Sum();
            return Math.Round((current - last) / last, 4) * 100;
        }
    }
}