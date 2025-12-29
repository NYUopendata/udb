using ImportExcel.Kernal.Error;
using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.Report;
using System.Collections.Generic;
using System.Linq;

namespace ImportExcel.OpenDataInputModel.Student.StudbStudentStatistics
{
    public sealed class StudbStudentStatisticsRow : AbstractReportRow<StudbStudentStatistic>
    {
        public StudbStudentStatisticsRow(int index, StudbStudentStatistic entity) : base(index, entity)
        {
        }

        protected override IEnumerable<IErrorResult> RowValidate()
        {
            return Enumerable.Empty<IErrorResult>();
        }
    }

    public sealed class StudbStudentStatistic : ImportExcel.Kernal.ValueObject
    {
        public int Year { get; }
        public UniversityInfo University { get; }
        public IReadOnlyCollection<StudentProgramCount> Details => _details;
        private readonly List<StudentProgramCount> _details;

        private StudbStudentStatistic(UniversityInfo university, int year, IEnumerable<StudentProgramCount> details)
        {
            University = university;
            Year = year;
            _details = details?.ToList() ?? new List<StudentProgramCount>();
        }

        public static StudbStudentStatistic Create(UniversityInfo university, int year, IEnumerable<StudentProgramCount> details)
            => new StudbStudentStatistic(university, year, details);

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Year;
            yield return University;
            foreach (var detail in _details)
                yield return detail;
        }
    }

    public sealed class StudentProgramCount : ImportExcel.Kernal.ValueObject
    {
        public string EduSystemId { get; }
        public int Count { get; }

        public StudentProgramCount(string eduSystemId, int count)
        {
            EduSystemId = eduSystemId;
            Count = count;
        }

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return EduSystemId;
            yield return Count;
        }
    }
}
