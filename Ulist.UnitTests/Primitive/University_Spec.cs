using ImportExcel.UlistInputModel.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Ulist.UnitTests.Primitive
{
    public class University_Spec
    {
        [Fact]
        public void Test_new_university()
        {
            string buildType = "public";
            string universityType = "regular";
            string id = "0001";
            string externalId = "0001";
            string name = "國立政治大學";
            var university = University.FromString(buildType, universityType, id, externalId, name);

            var errors=university.Validate();

            Assert.NotNull(university);
            Assert.Equal(buildType, university.BuildType.Value);
            Assert.Equal(universityType, university.UniversityType.Value);
            Assert.Equal(id, university.StatId.Value);
            Assert.Equal(externalId, university.ExternalId);
            Assert.Equal(name, university.ChtName);
            Assert.True(errors.Count() == 0);
        }

        [Fact]
        public void Test_no_university()
        {
            var null_university = University.NoUniversity();

            Assert.NotNull(null_university);
            Assert.Null(null_university.BuildType);
            Assert.Null(null_university.UniversityType);
            Assert.Null(null_university.StatId);
            Assert.Null(null_university.ExternalId);
            Assert.Null(null_university.ChtName);
        }
    }
}
