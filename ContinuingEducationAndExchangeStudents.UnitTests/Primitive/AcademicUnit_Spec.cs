using ImportExcel.OpenDataInputModel.Student.SirdContinuingEducationAndExchangeStudents.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace ContinuingEducationAndExchangeStudents.UnitTests.Primitive
{
    public class AcademicUnit_Spec
    {
        public AcademicUnit_Spec()
        {

        }

        [Fact]
        [Trait("unit","new")]
        public void Test_new_unit()
        {
            string college = "測試學院";
            string departmentId = "123456";
            string departmentName = "測試學系";

            var unit = AcademicUnit.FromString(college, departmentId, departmentName);
            var errorCount = unit.Validate().Count();

            Assert.NotNull(unit);
            Assert.Equal(0, errorCount);
            Assert.Equal(college, unit.College);
            Assert.Equal(departmentId, unit.Department.ISCED);
            Assert.Equal(departmentName, unit.Department.Name);
        }

        [Fact]
        [Trait("unit","no_unit")]
        public void Test_no_unit()
        {
            var unit = AcademicUnit.NoUnit();

            Assert.Null(unit.College);
            Assert.Null(unit.Department);
        }

        [Fact]
        [Trait("unit","validate_no_unit")]
        public void Test_validate_when_no_unit()
        {
            var unit = AcademicUnit.NoUnit();
            var error = unit.Validate();
            Assert.True(error.Count() > 0);
            Assert.Contains(error, x => x.Description == "學院名稱為必填欄位");
            Assert.Contains(error, x => x.Description == "學系為必填欄位");
        }

        [Fact]
        [Trait("unit","validate_null_college")]
        public void Test_validate_when_college_was_null()
        {
            var unit = AcademicUnit.FromString("", "123456", "測試學系");
            var error=unit.Validate();
            var message = error.FirstOrDefault().Description;

            Assert.True(error.Count() > 0);
            Assert.Contains("學院名稱為必填欄位", message);
        }

        [Fact]
        [Trait("unit","validate_null_department")]
        public void Test_validate_when_department_was_null()
        {
            var unit = AcademicUnit.FromString("測試學院", "", "");
            var error = unit.Validate();

            Assert.True(error.Count() > 0);
            Assert.Contains(error, x => x.Description == "學系代碼不可空白");
            Assert.Contains(error, x => x.Description == "學系名稱不可空白");
        }
    }
}
