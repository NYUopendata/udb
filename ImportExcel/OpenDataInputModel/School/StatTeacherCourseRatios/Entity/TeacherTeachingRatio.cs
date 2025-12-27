using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.School.StatTeacherCourseRatios.Entity
{
    public enum CourseType
    {
        UnKnown = 0,
        Required = 1,
        Elective = 2
    }

    public class CourseTeachingAllocation
    {
        public EmploymentType EmploymentType { get; }
        public CourseType CourseType { get; }
        public Count Allocation { get; }

        internal CourseTeachingAllocation(
            EmploymentType employmentType,
            CourseType courseType,
            Count allocation)
        {
            EmploymentType = employmentType;
            CourseType = courseType;
            Allocation = allocation;
        }

        public static CourseTeachingAllocation CreateNew(
            EmploymentType employmentType,
            CourseType courseType,
            Count allocation)
            => new CourseTeachingAllocation(employmentType, courseType, allocation);
    }

    public class TeacherTeachingRatio : ReportRow
    {
        public string Id => $"{Period.Year.Value}-S20-{University.Id}-{Period.Semester}";
        public int SerialNumber { get; }
        public Period Period { get; }
        public UniversityInfo University { get; }
        public Percent FullTimeTeacherTeachingRatio { get; private set; }
        public Percent PartTimeTeacherTeachingRatio { get; private set; }
        private readonly List<CourseTeachingAllocation> _courseTeachingAllocations;
        public IEnumerable<CourseTeachingAllocation> CourseTeachingAllocations => _courseTeachingAllocations.AsReadOnly();

        internal TeacherTeachingRatio(
            Period period,
            UniversityInfo university)
        {
            SerialNumber = 1;
            Period = period;
            University = university;
            _courseTeachingAllocations = new List<CourseTeachingAllocation>();
        }

        public static TeacherTeachingRatio CreateNew(
                       Period period,
                                  UniversityInfo university)
            => new TeacherTeachingRatio(period, university);

        public void AddCourseTeachingAllocation(
            EmploymentType employmentType,
            CourseType courseType,
            string allocations)
        {
            var allocation = CourseTeachingAllocation.CreateNew(employmentType, courseType, Count.FromString(allocations));
            _courseTeachingAllocations.Add(allocation);
        }

        public void SetFullTimeTeacherTeachingRatio(string value)
        {
            FullTimeTeacherTeachingRatio = Percent.Parse(value);
        }

        public void SetPartTimeTeacherTeachingRatio(string value)
        {
            PartTimeTeacherTeachingRatio = Percent.Parse(value);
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