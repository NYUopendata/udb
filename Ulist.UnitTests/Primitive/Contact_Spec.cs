using ImportExcel.UlistInputModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Ulist.UnitTests.Primitive
{
    public class Contact_Spec
    {
        [Fact]
        public void test_new_contact()
        {
            string areaPhone = "02";
            string phone = "2939-3091";
            string phoneExtension = "67087";
            string areaFax = "02";
            string fax = "2938-7207";
            string faxExtension = "無分機號碼";
            string email = "jeylu@nccu.edu.tw";

            var contact = Contact.FromString(areaPhone, phone, phoneExtension, areaFax, fax, faxExtension, email);

            Assert.NotNull(contact);
        }
    }
}
