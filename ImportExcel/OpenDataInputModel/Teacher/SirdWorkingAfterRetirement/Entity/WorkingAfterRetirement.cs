using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.SirdWorkingAfterRetirement.Entity
{
    public class WorkingAfterRetirement:ReportRow
    {
        public int SerialNumber { get; }
        public AcademicYear Year { get; }
        public UniversityInfo University { get; }

        private  List<Position> _positions;
        public IEnumerable<Position> Positions => _positions.AsReadOnly();

        internal WorkingAfterRetirement(AcademicYear year, UniversityInfo university)
        {
            SerialNumber = 1;
            Year = year;
            University = university;
            _positions = new List<Position>();
        }

        public static WorkingAfterRetirement FromString(AcademicYear year, UniversityInfo university)
            => new WorkingAfterRetirement(year, university);

        public void AddPosition(string header,string value)
        {
            _positions.Add(Position.FromString(header, value));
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
