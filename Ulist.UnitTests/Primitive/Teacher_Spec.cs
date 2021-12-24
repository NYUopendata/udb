using ImportExcel;
using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.UlistInputModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Ulist.UnitTests.Primitive
{
    public class Teacher_Spec
    {
        [Fact]
        public void test_new_teacher()
        {
            string teracherId = "1";
            string name = "測試";
            string gender = "男";
            string jobTitle = "教師";
            string contractRank = "教授";

            var teacher =Teacher.CreateNew(teracherId, name,gender,jobTitle,contractRank);

            Assert.NotNull(teacher);
        }

        [Fact]
        public void test_update_type()
        {
            string type = "Manager";

            var teacher = new Teacher();
            teacher.UpdateType(type);

            Assert.Equal(type,teacher.Type);
        }

        [Fact]
        public void test_update_education()
        {
            string university = "123";
            string department = "456";
            string level = "789";

            var teacher = new Teacher();
            teacher.UpdateEducation(university, department, level);

            Assert.NotNull(teacher.HighestEducation);
        }

        [Fact]
        public void test_update_agent()
        {
            string isAgency = "N";
            string name = "123";

            var teacher = new Teacher();
            teacher.UpdateAgent(isAgency, name);

            Assert.NotNull(teacher.Agent);
        }

        [Fact]
        public void test_update_contact()
        {
            string areaPhone = "02";
            string phone = "2939-3091";
            string phoneExtension = "67087";
            string areaFax = "02";
            string fax = "2938-7207";
            string faxExtension = "無分機號碼";
            string email = "jeylu@nccu.edu.tw";

            var teacher = new Teacher();
            teacher.UpdateContact(areaPhone, phone, phoneExtension, areaFax, fax, faxExtension, email);

            Assert.Equal(areaPhone, teacher.Contact.Phone.AreaNumber);
            Assert.Equal(phone, teacher.Contact.Phone.Number);
            Assert.Equal(phoneExtension, teacher.Contact.Phone.Extension);
            Assert.Equal(areaFax, teacher.Contact.Fax.AreaNumber);
            Assert.Equal(fax, teacher.Contact.Fax.Number);
            Assert.Equal(email, teacher.Contact.Email);
        }

        [Fact]
        public void test_update_university()
        {
            string externalId = "0001";

            var teacher = new Teacher();
            teacher.UpdateUniversityId(externalId);

            Assert.Equal(externalId, teacher.ExternalId);
        }

        [Fact]
        public void test_update_unit()
        {
            string id = "1";
            string name = "測試";

            var teacher = new Teacher();
            teacher.UpdateUnit(id, name);

            Assert.Equal(id, teacher.UnitId);
            Assert.Equal(name, teacher.UnitName);
        }

        [Fact]
        public void test_update_college()
        {
            string id = "1";
            string name = "測試";

            var teacher = new Teacher();
            teacher.UpdateCollege(id, name);

            Assert.Equal(id, teacher.CollegeId);
            Assert.Equal(name, teacher.CollegeName);
        }

        [Fact]
        public void test_update_department()
        {
            string id = "1";
            string name = "測試";

            var teacher = new Teacher();
            teacher.UpdateDepartment(id, name);

            Assert.Equal(id, teacher.ExternalDepartmentId);
            Assert.Equal(name, teacher.DepartmentName);
        }

    }
}
