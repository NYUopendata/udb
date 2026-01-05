using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.SirdRegularTeacherTeachingHours.Entity
{
    public class TeachingHour
    {
        public TeachingHour(ContractRank rank, decimal hour)
        {
            Rank = rank;
            Hour = hour;
        }

        public ContractRank Rank { get;}
        public decimal Hour { get;}
    }
    public class RegularTeacherTeachingHours:ReportRow
    {
        public int SerialNumber { get;}
        public Period Period { get;}
        public UniversityInfo University { get;}

        private List<TeachingHour> _hours;

        public IEnumerable<TeachingHour> Hours => _hours.AsReadOnly();
        internal RegularTeacherTeachingHours(Period period, UniversityInfo university)
        {
            SerialNumber = 1;
            Period = period;
            University = university;
            _hours = new List<TeachingHour>();
        }

        public static RegularTeacherTeachingHours CreateNew(Period period, UniversityInfo university)
            => new RegularTeacherTeachingHours(period, university);

        public void AddHour(string contractRank,string hour)
        {
            _hours.Add(new TeachingHour(ContractRank.FromValue(contractRank), decimal.Parse(hour)));
        }

        public override IEnumerable<object> GetAtomicValues()
        {
            throw new NotImplementedException();
        }

        public override void Validate()
        {
            throw new NotImplementedException();
        }
    }
}
