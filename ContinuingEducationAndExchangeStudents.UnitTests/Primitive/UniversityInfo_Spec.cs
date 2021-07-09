using ContinuingEducationAndExchangeStudents.UnitTests.Fake;
using ImportExcel.OpenDataInputModel.Student.Shared;
using ImportExcel.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace ContinuingEducationAndExchangeStudents.UnitTests.Primitive
{
    public class UniversityInfo_Spec
    {
        private IUniversityQueryService _universityQueryService;
        public UniversityInfo_Spec()
        {
            _universityQueryService = new FakeUniversityQueryService();
        }

        [Fact]
        [Trait("university","new")]
        public void Test_new_university()
        {
            string universityId = "0001";

            var university = UniversityInfo.FromString(universityId, _universityQueryService);
            university.Validate();

            Assert.NotNull(university);
            Assert.Equal(universityId, university.Id);
            Assert.Equal("國立政治大學", university.Name);
            Assert.Equal("公立", university.BuildType);
            Assert.Equal("一般大學", university.EducationSystem);
            Assert.False(university.Old);
        }

        [Fact]
        [Trait("university","no_university")]
        public void Test_no_university()
        {
            var noUniversity = UniversityInfo.NoUniversity();

            Assert.NotNull(noUniversity);
            Assert.Null(noUniversity.Id);
            Assert.Null(noUniversity.Name);
        }

        [Fact]
        [Trait("university","not_exists")]
        public void Test_error_when_id_does_not_exists()
        {
            var university = UniversityInfo.FromString("0002", _universityQueryService);
            var error=university.Validate();
            var message = error.FirstOrDefault().Message;

            Assert.True(error.Count() > 0);
            Assert.Contains("查無此學校基本資料", message);
        }

        [Fact]
        [Trait("university","old_university")]
        public void Test_error_when_id_was_old()
        {
            var university = UniversityInfo.FromString("0038", _universityQueryService);
            var error = university.Validate();
            var message = error.FirstOrDefault().Message;

            Assert.True(error.Count() > 0);
            Assert.Contains("學校代碼已不在最新名單中", message);
        }
    }
}
