using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.SirdPartTimeTeacherNotRehireReason.Entity
{
    public class PartTimeTeacherNotRehireReason : ReportRow
    {
        public int SerialNumber { get; }
        public AcademicYear Year { get; }
        public UniversityInfo University { get; }

        private List<NotRehireReason> _notRehireReasons;
        public IEnumerable<NotRehireReason> NotRehireReasons => _notRehireReasons.AsReadOnly();

        internal PartTimeTeacherNotRehireReason(AcademicYear year, UniversityInfo university)
        {
            SerialNumber = 1;
            Year = year;
            University = university;
            _notRehireReasons = new List<NotRehireReason>();
        }

        public static PartTimeTeacherNotRehireReason CreateNew(AcademicYear year, UniversityInfo university)
            => new PartTimeTeacherNotRehireReason(year, university);

        public void AddReason(string reason,string count)
        {
            _notRehireReasons.Add(NotRehireReason.FromString(reason, count));
        }
        public override void Validate()
        {
            throw new NotImplementedException();
        }

        public override IEnumerable<object> GetAtomicValues()
        {
            throw new NotImplementedException();
        }
    }
}
