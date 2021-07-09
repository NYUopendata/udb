using ContinuingEducationAndExchangeStudents.UnitTests.Fake;
using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Student.Shared;
using ImportExcel.OpenDataInputModel.Student.SirdContinuingEducationAndExchangeStudents.Entities;
using ImportExcel.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace ContinuingEducationAndExchangeStudents.UnitTests.AggregateModel
{
    public class ContinuingEducationAndExchangeStudents_Spec
    {
        private IPeriodQueryService _periodQuery;

        private IUniversityQueryService _universityQuery;

        private IEduSystemQueryService _eduSystemQuery;

        private INationQueryService _nationQuery;
        public ContinuingEducationAndExchangeStudents_Spec()
        {
            _periodQuery = new FakePeriodQueryService();
            _universityQuery = new FakeUniversityQueryService();
            _eduSystemQuery = new FakeEduSystemQueryService();
            _nationQuery = new FakeNationQueryService();
        }

        [Fact]
        [Trait("continuing_education_and_exchange_students","new")]
        public void Test_new_continuing_education_and_exchange_students()
        {
            int rowIndex = 1;
            var period = Period.FromString("109", "1", _periodQuery);
            var university = UniversityInfo.FromString("0001", _universityQuery);
            var unit = AcademicUnit.FromString("測試學院", "123456", "測試學系");
            var eduSystem = EduSystem.FromId("RB1",_eduSystemQuery);
            var nation = Nation.FromString("001", "測試");
            var organize = CooperationOrganize.FromString("測試大學", "test university");
            var category = ExchangeCategory.FromString("001");
            var learnChinese = YesOrNo.NoValue();
            var male = Male.Create(1);
            var female = Female.Create(2);

            var entity = ContinuingEducationAndExchangeStudent.CreateNew(rowIndex, period, university,
                unit, eduSystem, nation, organize, category, learnChinese, male, female);

            entity.Validate();

            Assert.NotNull(entity);
            Assert.True(entity.Errors.Count() == 0);
            Assert.Equal(rowIndex, entity.RowIndex);
            Assert.Equal(period , entity.Period);
            Assert.Equal(university, entity.University);
            Assert.Equal(unit, entity.Unit);
            Assert.Equal(eduSystem, entity.EducationSystem);
            Assert.Equal(nation, entity.Nation);
            Assert.Equal(organize, entity.Organize);
            Assert.Equal(category, entity.Category);
            Assert.Equal(learnChinese, entity.LearnChinese);
            Assert.Equal(male, entity.Male);
            Assert.Equal(female, entity.Female);
        }

        [Fact]
        [Trait("continuing_education_and_exchange_students","validate")]
        public void Test_validate_when_properties_was_error()
        {
            var entity = new ContinuingEducationAndExchangeStudent(1);
            entity.Validate();

            Assert.True(entity.Errors.Count() > 0);
        }

        [Fact]
        [Trait("continuing_education_and_exchange_students","add_error")]
        public void Test_add_error()
        {
            var entity = new ContinuingEducationAndExchangeStudent(1);

            entity.AddError(ValidationResult.CreateNew("test", "add error"));

            Assert.True(entity.Errors.Count() > 0);
            Assert.Contains(entity.Errors, x => x.Message == "add error");
        }

        [Fact]
        [Trait("continuing_education_and_exchange_students", "add_errors")]
        public void Test_add_errors()
        {
            var errorList = new List<ValidationResult>(){
                ValidationResult.CreateNew("test1","test content1"),
                ValidationResult.CreateNew("test2","test content2")
            };
            var entity = new ContinuingEducationAndExchangeStudent(1);
            entity.AddError(errorList);

            Assert.True(entity.Errors.Count()==2);
            Assert.Contains(entity.Errors, x => x.Message.Contains("test content"));
        }
    }
}
