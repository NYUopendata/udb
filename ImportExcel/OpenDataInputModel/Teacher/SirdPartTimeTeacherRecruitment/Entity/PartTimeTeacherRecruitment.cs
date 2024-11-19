using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.SirdPartTimeTeacherRecruitment.Entity
{


    public class PartTimeTeacherRecruitment : ReportRow
    {
        public int SerialNumber { get; }
        public AcademicYear Year { get; }
        public UniversityInfo University { get; }

        private List<Situation> _situations;

        internal PartTimeTeacherRecruitment(AcademicYear year, UniversityInfo university)
        {
            SerialNumber = 1;
            Year = year;
            University = university;
            _situations = new List<Situation>();
        }

        public static PartTimeTeacherRecruitment FromString(AcademicYear year, UniversityInfo university)
            => new PartTimeTeacherRecruitment(year, university);

        public void AddSituation(string header,string value)
        {
            _situations.Add(Situation.Create(header, value));
        }

        public IEnumerable<Situation> Situations => _situations.AsReadOnly();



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
