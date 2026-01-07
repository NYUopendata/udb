using ImportExcel.OpenDataInputModel.Teacher.SirdFullTimeTeacherArrears;
using Xunit;

namespace ImportExcel.FunctionalTests.TeacherTests
{
    public class FullTimeTeacherArrearsHandlerTests
    {
        [Theory]
        [Trait("AcceptanceCriteria", "AC-F02")]
        [InlineData(null, "-")]
        [InlineData("", "-")]
        [InlineData("111年03月", "111年03月")]
        [InlineData("財務困難", "財務困難")]
        [InlineData(" ", "-")]
        public void NullableFieldHandling(string input, string expected)
        {
            var result = FullTimeTeacherArrears.NormalizeNullableField(input);

            Assert.Equal(expected, result);
        }
    }
}
