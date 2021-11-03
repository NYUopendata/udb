using ImportExcel.OpenDataInputModel.Teacher.StatTeacherReportStatistics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace StatTeacherReport.UnitTests.Primitive
{
    public class TeacherType_Spec
    {

        [Theory]
        [InlineData("一般教師", "Normal")]
        [InlineData("專業技術人員", "Technical")]
        [InlineData("專案教學人員", "Project")]
        [InlineData("專業技術教師", "TechnicalTeacher")]
        [InlineData("其他教師", "Other")]
        public void test_new_teacher_type(string value,string id)
        {
            var teacherType = TeacherType.FromValue(value);

            Assert.Equal(id, teacherType.Id);
        }

        [Fact]
        public void test_error_when_teacher_type_is_empty()
        {
            string fakeTeacherType = string.Empty;
            var teacherType = TeacherType.FromValue(fakeTeacherType);

            var errors = teacherType.Validate();

            Assert.True(errors.Count() > 0);
            Assert.Contains(errors, x => x.Message == "教師類別不可為空");
        }

        [Fact]
        public void test_error_when_teacher_type_can_not_transfer_value()
        {
            string fakeTeacherType ="-";
            var teacherType = TeacherType.FromValue(fakeTeacherType);

            var errors = teacherType.Validate();

            Assert.True(errors.Count() > 0);
            Assert.Contains(errors, x => x.Message == "教師類別無法轉換為正確代碼");
        }
    }
}
