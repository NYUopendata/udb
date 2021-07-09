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
    public class EduSystem_Spec
    {
        private IEduSystemQueryService _eduSystemQuerySerivce;
        public EduSystem_Spec()
        {
            _eduSystemQuerySerivce = new FakeEduSystemQueryService();
        }

        [Fact]
        [Trait("edusystem","new_edusystem_by_id")]
        public void Test_new_edusystem_by_id()
        {
            string eduSystemId = "RB1";

            var edu = EduSystem.FromId(eduSystemId, _eduSystemQuerySerivce);

            Assert.NotNull(edu);
            Assert.NotNull(edu.Key);
            Assert.Equal(eduSystemId, edu.Id);
        }

        [Fact]
        [Trait("edusystem","new_edusystem_by_name")]
        public void Test_new_edusystem_by_name()
        {
            string eduSystemName = "學士班";

            var edu = EduSystem.FromName(eduSystemName, _eduSystemQuerySerivce);

            Assert.NotNull(edu);
            Assert.NotNull(edu.Key);
            Assert.Equal(eduSystemName, edu.Name);
        }

        [Fact]
        [Trait("edusystem","no_edusystem")]
        public void Test_no_edusystem()
        {
            var edu = EduSystem.NoEduSystem();

            Assert.NotNull(edu);
            Assert.Null(edu.Id);
            Assert.Null(edu.Name);
            Assert.Null(edu.Key);
        }

        [Fact]
        [Trait("edusystem","edusystem_not_exists")]
        public void Test_error_when_edusystem_key_was_null()
        {
            string fakeEduSystemId = "RD10";

            var edu = EduSystem.FromId(fakeEduSystemId, _eduSystemQuerySerivce);

            var error = edu.Validate();
            var message = error.FirstOrDefault().Message;

            Assert.True(error.Count()>0);
            Assert.Contains("查無此學制資料", message);
        }
    }
}
