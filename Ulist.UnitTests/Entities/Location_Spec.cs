using ImportExcel.UlistInputModel.Domain;
using ImportExcel.UlistInputModel.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Ulist.UnitTests.Entities
{
    public class Location_Spec
    {
        [Fact]
        public void Test_new_location()
        {
            string id = "1";
            string category = "校本部";
            string name = "校本部";
            string city = "臺北市";
            string distinct = "文山區";
            string postCode = "11605";
            string address = "臺北市文山區指南路2段64號";
            string area_phone = "02";
            string phone = "2939-3091";
            string phone_extension = "無分機號碼";
            string area_fax = "02";
            string fax = "2937-9611";
            string fax_extension = "無分機號碼";

            var location = Location.Create(id, name, category, Address.FromString(city, postCode, distinct, address), Telecom.FromString(area_phone, phone, phone_extension), Telecom.FromString(area_fax, fax, fax_extension), "");

            Assert.NotNull(location);
        }

    }
}
