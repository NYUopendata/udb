using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Student.Shared;
using ImportExcel.OpenDataInputModel.Teacher.StatTeacherDetailStatistics;
using ImportExcel.OpenDataInputModel.Teacher.StatTeacherReportStatistics;
using ImportExcel.Queries;
using StatTeacherReport.UnitTests.Fake;
using Xunit;

namespace StatTeacherReport.UnitTests.Aggregate
{
    public class StatTeacherReport_Spec
    {
        private IPeriodQueryService _periodQuery;

        private IUniversityQueryService _universityQuery;

        private IEduSystemQueryService _eduSystemQuery;

        private INationQueryService _nationQuery;

        public StatTeacherReport_Spec()
        {
            _periodQuery = new FakePeriodQueryService();
            _universityQuery = new FakeUniversityQueryService();
            _eduSystemQuery = new FakeEduSystemQueryService();
            _nationQuery = new FakeNationQueryService();
        }
        [Fact]
        public void test_new_stat_teacher_report()
        {
            int rowIndex = 1;
            var period = Period.FromString("109", "1", _periodQuery);
            var university = UniversityInfo.FromString("0001", _universityQuery);
            var department = AcademicDepartment.FromString("000001", "測試學系");
            var regular = EmploymentType.FromString("專任");
            var nation = Nation.FromString("1", "測試國");
            var organ = Organization.FromValue("編制內");
            var age = AgeGroup.FromValue("未滿25歲");
            var education = Education.FromValue("博士");
            var teacherType = TeacherType.FromValue("一般教師");
            var rank = ContractRank.FromValue("教授");
            var gender = Gender.FromValue("男");
            var count = Number.Create(Count.Parse("10"));

            var entity = StatTeacherIntegation.CreateNew(rowIndex
                , period, university, department,regular,
                nation, organ, age, education, teacherType, rank,
                gender, count);

            entity.Validate();

            Assert.NotNull(entity);
            Assert.True(entity.Errors.Count() == 0);
            Assert.Equal(rowIndex, entity.RowIndex);
            Assert.Equal(period, entity.Period);
            Assert.Equal(university, entity.University);
            Assert.Equal(department, entity.Department);
            Assert.Equal(regular, entity.Regular);
            Assert.Equal(nation, entity.Nation);
            Assert.Equal(organ, entity.Organization);
            Assert.Equal(age, entity.Age);
            Assert.Equal(education, entity.Education);
            Assert.Equal(teacherType, entity.TeacherType);
            Assert.Equal(rank, entity.Rank);
            Assert.Equal(gender, entity.Gender);
            Assert.Equal(count, entity.Count);
        }
    }
}
