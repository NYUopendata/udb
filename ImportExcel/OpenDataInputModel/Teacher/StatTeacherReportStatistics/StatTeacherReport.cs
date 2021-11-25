using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Student.Shared;
using ImportExcel.OpenDataInputModel.Teacher.StatTeacherReportStatistics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.StatTeacherDetailStatistics
{
    public class StatTeacherIntegationReport : ReportRow
    {
        public Period Period { get; private set; }
        public UniversityInfo University { get; private set; }
        public AcademicDepartment Department { get; private set; }
        public Nation Nation { get; private set; }
        public Regular Regular { get; private set; }
        public Organization Organization { get; private set; }
        public AgeGroup Age { get; private set; }
        public Education Education { get; private set; }
        public TeacherType TeacherType { get; private set; }
        public ContractRank Rank { get; private set; }
        public Gender Gender { get; private set; }
        public Number Count { get; private set; }
        public StatTeacherIntegationReport(int index) : base(index)
        {
        }
        public static StatTeacherIntegationReport CreateNew(int rowIndex, Period period, UniversityInfo university, AcademicDepartment department,Regular regular, Nation nation, Organization organ, AgeGroup age, Education education, TeacherType teacherType, ContractRank rank, Gender gender, Number count)
            => new StatTeacherIntegationReport(rowIndex)
            {
                Period=period,
                University=university,
                Department=department,
                Regular=regular,
                Nation=nation,
                Organization=organ,
                Age=age,
                Education=education,
                TeacherType=teacherType,
                Rank=rank,
                Gender=gender,
                Count=count
            };

        public override void Validate()
        {
            AddError(Period.Validate());
            AddError(University.Validate());
            AddError(Department.Validate());
            AddError(Regular.Validate());
            AddError(Nation.Validate());
            AddError(Organization.Validate());
            AddError(Age.Validate());
            AddError(Education.Validate());
            AddError(TeacherType.Validate());
            AddError(Rank.Validate());
            AddError(Gender.Validate());
            AddError(Count.Validate());
        }

        public override IEnumerable<object> GetAtomicValues()
        {
            throw new NotImplementedException();
        }
    }
}
