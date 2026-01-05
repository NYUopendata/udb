using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.SirdRegularTeacherReducingTeachingHours.Entity
{
    public class RegularTeacherReducingTeachingHours: ReportRow
    {
        public int SerialNumber { get; }
        public Period Period { get; }
        public UniversityInfo University { get;}
        public AcademicDepartment Department { get;}
        public ContractRank Rank { get; set; }

        private List<Reason> _reasons;
        public IEnumerable<Reason> Reasons => _reasons.AsReadOnly();

        internal RegularTeacherReducingTeachingHours()
        {

        }

        internal RegularTeacherReducingTeachingHours(Period period, UniversityInfo university, AcademicDepartment department, ContractRank rank)
        {
            SerialNumber = 1;
            Period = period;
            University = university;
            Department = department;
            Rank = rank;
            _reasons = new List<Reason>();
        }

        public static RegularTeacherReducingTeachingHours CreateNew(Period period,UniversityInfo university, AcademicDepartment department,ContractRank rank)
            => new RegularTeacherReducingTeachingHours(period, university, department, rank);

        public override IEnumerable<object> GetAtomicValues()
        {
            throw new NotImplementedException();
        }

        public void AddReason(string reason ,string count)
        {
            _reasons.Add(Reason.FromString(reason, count));
        }

        public override void Validate()
        {
            throw new NotImplementedException();
        }
    }
}
