using ImportExcel;
using ImportExcel.UlistInputModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Ulist.UnitTests.Primitive
{
    public class HighEducation_Spec
    {
        [Fact]
        public void test_new_high_education()
        {
            var university = "測試大學";
            var department = "測試學系";
            var level = "測試學位";

            var education = HighestEducation.FromString(university, department, level);

            Assert.NotNull(education);
        }

        [Fact]
        public void test_value_when_new_high_education()
        {
            var university = "測試大學";
            var department = "測試學系";
            var level = "測試學位";

            var education = HighestEducation.FromString(university, department, level);

            Assert.Equal(university,education.Organization);
            Assert.Equal(department, education.Department);
            Assert.Equal(level, education.Level);
        }

        
    }
}
