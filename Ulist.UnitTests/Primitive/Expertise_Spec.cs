using ImportExcel.UlistInputModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Ulist.UnitTests.Primitive
{
    public class Expertise_Spec
    {
        [Fact]
        public void test_new_expertise()
        {
            var expertise = "測試專長";

            var education = Expertise.FromString(expertise);

            Assert.NotNull(education);
            Assert.Equal(expertise, education);
        }

        [Fact]
        public void test_validate_when_expertise_contain_question_mark()
        {

            var expertise = "?";

            var education = Expertise.FromString( expertise);
            var error = education.Validate();

            Assert.True(error);
        }

        [Fact]
        public void test_validate_when_expertise_is_empty()
        {
            var expertise = "";
            var education = Expertise.FromString(expertise);
            var error = education.Validate();

            Assert.True(error);
        }
    }
}
