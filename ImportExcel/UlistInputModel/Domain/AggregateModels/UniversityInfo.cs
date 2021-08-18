using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.UlistInputModel.Domain.AggregateModels
{
    public class UniversityInfo
    {
        public AcademicYear Year { get; private set;  }

        public University University { get; private set; }

        public string Url { get; private set; }

        public BriefHistory BriefHistory { get; private set; }

        public bool IsChanged { get; private set; }

        protected UniversityInfo()
        {

        }

        public UniversityInfo(AcademicYear year,University university,Uri url,BriefHistory history)
        {
            Year = year;
            University = university;
            Url = url.ToString();
            BriefHistory = history;
        }

        public void CompareHistory(IHistoryQueryService historyQuery)
            => IsChanged=historyQuery.IsHistoryChanged(University.Id, BriefHistory.Value);

        public IEnumerable<ValidationResult> Validate()
        {
            var errors = new List<ValidationResult>();
            errors.AddRange(Year?.Validate());
            errors.AddRange(University?.Validate());
            errors.AddRange(BriefHistory.Validate());
            return errors;
        }
        
    }
}
