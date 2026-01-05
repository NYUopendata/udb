using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SirdStudentInternshipSituation.Entity
{
    public class StudentInternshipSituation : ReportRow
    {

        public string Id => $"{Year.Value}-S20-{University.Id}-{Department.ISCED}-{Department.Name.GetHashCode()}-{System.Id}";
        public int SerialNumber { get; }
        public AcademicYear Year { get; }
        public UniversityInfo University { get; }
        public AcademicDepartment Department { get; }
        public EduSystem System { get; }

        public static Dictionary<string, string> InternshipPeriods = new Dictionary<string, string>()
        {
            {"寒假實習","winter" },
            {"暑假實習","summer" },
            {"全學期/單一學期","semester" },
            {"學期期間","in_semester" },
            {"全學年","year" }
        };

        private static Func<string, string> ToInternshipPeriod => (string header)=>
        {
            var value =InternshipPeriods.Keys.Where(x => header.Contains(x)).FirstOrDefault();
            return string.IsNullOrEmpty(value)? "-": InternshipPeriods[value];
        };

        private List<TotalHour> _hours;
        public IEnumerable<TotalHour> Hours => _hours.AsReadOnly();

        private List<PeriodStat> _periodStats;

        public IEnumerable<PeriodStat> PeriodStats => _periodStats.AsReadOnly();

        internal StudentInternshipSituation(AcademicYear year, UniversityInfo university, AcademicDepartment department, EduSystem system)
        {
            SerialNumber = 1;
            Year = year;
            University = university;
            Department = department;
            System = system;
            _hours = new List<TotalHour>();
            _periodStats = new List<PeriodStat>();
        }

        public static StudentInternshipSituation CreateNew(AcademicYear year, UniversityInfo university, AcademicDepartment department, EduSystem system)
            => new StudentInternshipSituation(year, university, department, system);

        public void AddTotalHour(string header,string value)
        {
            var id = ToInternshipPeriod(header);
            _hours.Add(TotalHour.FromString(id, value,2));
        }

        public void AddPeriodStat(string header,string value)
        {
            var gender = header.Contains("男") ?Gender.Male() : Gender.Female();
            var id = ToInternshipPeriod(header);
            _periodStats.Add(PeriodStat.FromString(id, gender.Value, value));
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
