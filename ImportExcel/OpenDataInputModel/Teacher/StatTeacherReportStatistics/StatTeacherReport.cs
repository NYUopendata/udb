using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Teacher.StatTeacherReportStatistics;
using ImportExcel.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.StatTeacherDetailStatistics
{
    public class StatTeacherIntegation : ReportRow
    {
        public Period Period { get; private set; }
        public UniversityInfo University { get; private set; }
        public AcademicDepartment Department { get; private set; }
        public Nation Nation { get; private set; }
        public EmploymentType Regular { get; private set; }
        public Appointment Appointment { get; private set; }
        public AgeGroup Age { get; private set; }
        public Education Education { get; private set; }
        public TeacherType TeacherType { get; private set; }
        public ContractRank Rank { get; private set; }
        public Gender Gender { get; private set; }
        public Count Count { get; private set; }
        public StatTeacherIntegation(int index) : base(index)
        {
        }
        public static StatTeacherIntegation CreateNew(int rowIndex, Period period, UniversityInfo university, AcademicDepartment department,EmploymentType regular, Nation nation, Appointment appointment, AgeGroup age, Education education, TeacherType teacherType, ContractRank rank, Gender gender, Count count)
            => new StatTeacherIntegation(rowIndex)
            {
                Period=period,
                University=university,
                Department=department,
                Regular=regular,
                Nation=nation,
                Appointment= appointment,
                Age=age,
                Education=education,
                TeacherType=teacherType,
                Rank=rank,
                Gender=gender,
                Count=count
            };

        public override void Validate()
        {
            AddErrors(Period.Validate());
            AddErrors(University.Validate());
            AddErrors(Department.Validate());
            AddErrors(Regular.Validate());
            AddErrors(Nation.Validate());
            AddErrors(Appointment.Validate());
            AddErrors(Age.Validate());
            AddErrors(Education.Validate());
            AddErrors(TeacherType.Validate());
            AddErrors(Rank.Validate());
            AddErrors(Gender.Validate());
            AddErrors(Count.Validate());
        }

        public override IEnumerable<object> GetAtomicValues()
        {
            throw new NotImplementedException();
        }
    }
}
