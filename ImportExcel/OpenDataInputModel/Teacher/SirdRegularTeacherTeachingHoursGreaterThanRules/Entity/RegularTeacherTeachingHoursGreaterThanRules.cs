using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.SirdRegularTeacherTeachingHoursGreaterThanRules.Entity
{
    public class RegularTeacherTeachingHoursGreaterThanRules : ReportRow
    {
        public int SerialNumber { get; }
        public Period Period { get; }
        public UniversityInfo University { get; }
        public AcademicDepartment Department { get; }
        public ContractRank Rank { get;}
        private List<Reason> _reasons;
        public IEnumerable<Reason> Reasons => _reasons.AsReadOnly();

        internal RegularTeacherTeachingHoursGreaterThanRules(Period period, UniversityInfo university, AcademicDepartment department, ContractRank rank)
        {
            SerialNumber = 1;
            Period = period;
            University = university;
            Department = department;
            _reasons = new List<Reason>();
            Rank = rank;
        }

        public bool IsCollectionScope()
        {
            var collectionScope = new Dictionary<string, ContractRank>()
            {
                { "教授", ContractRank.CreateProF() },
                { "副教授", ContractRank.CreateAP() },
                { "助理教授", ContractRank.CreateAsstProf() },
                { "講師", ContractRank.CreateInstructor() },
            };
            return collectionScope.ContainsKey(Rank.Value);
        }
            

        public static RegularTeacherTeachingHoursGreaterThanRules CreateNew(Period period, UniversityInfo university, AcademicDepartment department, ContractRank rank)
            => new RegularTeacherTeachingHoursGreaterThanRules(period, university, department, rank);

        public override IEnumerable<object> GetAtomicValues()
        {
            throw new NotImplementedException();
        }

        public void AddReason(string reason, string count)
            =>_reasons.Add(Reason.FromString(reason, count));
      
        public override void Validate()
        {
            throw new NotImplementedException();
        }
    }
}
