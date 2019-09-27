using IP_Web.Domain.Entities.StatCard.Sample.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Policy
{
    public class CloseMechanism
    {
        private int _currentYear { get; set; }
        public int CurrentYear => _currentYear;
        private string _currentObjectId { get; set; }
        public string CurrentObjectId => _currentObjectId;
        public Dictionary<string, double> CurrentYearSource => _currentYearSource;
        private Dictionary<string, double> _currentYearSource { get; set; }
        public Dictionary<string, double> LastYearSource => _lastYearSource;
        private Dictionary<string, double> _lastYearSource { get; set; }
        private readonly IEnumerable<IOpenDataSampleData> _originSouce;

        public CloseMechanism(IEnumerable<IOpenDataSampleData> originSouce, string currentObjectId)
        {
            _originSouce = originSouce;
            _currentObjectId = currentObjectId;
            _currentYear = _originSouce.Max(x => x.Year);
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

        public string TotalStudentCountLessThan3000()
        {
            if (CurrentYearSource.Where(x => x.Key.Equals(_currentObjectId)).Sum(x => x.Value) < 3000)
                return "未達3000人";
            else
                return string.Empty;
        }

        public string TwoConsecutiveYearsNotReach60Percent()
        {
            if (LastYearSource.Where(x => x.Key.Equals(CurrentObjectId)).FirstOrDefault().Value < 60
    && CurrentYearSource.Where(x => x.Key.Equals(CurrentObjectId)).FirstOrDefault().Value < 60)
                return "連續兩年未達六成";
            else
                return string.Empty;
        }
    }
}