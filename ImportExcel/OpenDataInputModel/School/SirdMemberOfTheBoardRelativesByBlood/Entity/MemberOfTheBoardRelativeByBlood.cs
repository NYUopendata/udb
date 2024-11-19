using ImportExcel.Kernal.Error;
using ImportExcel.OpenDataInputModel.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.School.SirdMemberOfTheBoardRelativesByBlood.Entity
{
    public  struct MemberOfTheBoardRelativeByBlood: IValidator
    {
        public AcademicYear Year { get; }
        public UniversityInfo University { get; }
        public Count Count { get;}
        private List<IErrorResult> _errors;
        public IEnumerable<IErrorResult> Errors => _errors.AsReadOnly();

        internal  MemberOfTheBoardRelativeByBlood(AcademicYear year, UniversityInfo university, Count count)
        {
            Year = year;
            University = university;
            Count = count;
            _errors = new List<IErrorResult>();
        }

        public static MemberOfTheBoardRelativeByBlood CreateNew(AcademicYear year, UniversityInfo university, Count count)
                => new MemberOfTheBoardRelativeByBlood(year, university, count);

        public bool IsValid()
        {
            _errors.AddRange(Year.Validate());
            _errors.AddRange(University.Validate());
            return _errors.Count > 0 ? false : true;
        
        }
    }
}
