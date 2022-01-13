using ImportExcel.UlistInputModel.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Ulist.UnitTests.Primitive
{
    public class UniversityType_Spec
    {
        [Theory]
        [InlineData("一般大學","HE")]
        [InlineData("宗教研修學院", "HE")]
        [InlineData("空中大學", "HE")]
        [InlineData("科技大學", "TVE")]
        [InlineData("技術學院", "TVE")]
        [InlineData("專科學校", "TVE")]
        public void test_new_universityType(string value,string expected)
        {
            var type = UniversityType.FromString(value);

            Assert.Equal(expected, type.Id);
        }
    }
}
