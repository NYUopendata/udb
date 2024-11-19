using ImportExcel.Kernal.Error;
using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.Queries;
using ImportExcel.UlistInputModel.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.UlistInputModel.Domain.AggregateModels
{
    public class UniversityIntro
    {
        public AcademicYear Year { get; private set;  }

        public University University { get; private set; }

        public string Url { get; private set; }

        public BriefHistory BriefHistory { get; private set; }

        public bool IsChanged { get; private set; }

        public IEnumerable<Location> Locations => _locations.AsReadOnly();

        private readonly List<Location> _locations;

        protected UniversityIntro()
        {
            _locations = new List<Location>();
        }

        public UniversityIntro(AcademicYear year,University university,Uri url,BriefHistory history):this()
        {
            Year = year;
            University = university;
            Url = url.ToString();
            BriefHistory = history;
        }

        public void CompareHistory(IHistoryQueryService historyQuery)
            => IsChanged=historyQuery.IsHistoryChanged(University.StatId, BriefHistory.Value);



        public IEnumerable<IErrorResult> Validate()
        {
            var errors = new List<IErrorResult>();
            errors.AddRange(Year?.Validate());
            errors.AddRange(University?.Validate());
            errors.AddRange(BriefHistory.Validate());
            if (! _locations.Any(x=>x.Category.Id== 0))
                errors.Add(ErrorResult.Validation(nameof(Location), "每校至少一個校本部"));
            foreach(var location in Locations)
            {
                errors.AddRange(location.Validate());
            }
            return errors;
        }

        public void AddLocation(Location location)
        {
            if (!_locations.Any(x => x.ExternalId == location.ExternalId))
                _locations.Add(location);
        }
    }
}
