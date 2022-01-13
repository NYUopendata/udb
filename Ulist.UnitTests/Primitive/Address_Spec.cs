using ImportExcel.UlistInputModel.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Ulist.UnitTests.Primitive
{
    public class Address_Spec
    {
        [Fact]
        public void Test_new_address()
        {
            string city = "臺北市";
            string distinct = "文山區";
            string postCode = "11605";
            string detail = "臺北市文山區指南路2段64號";

            var address = Address.FromString(city, postCode, distinct, detail);
            var errors=address.Validate();

            Assert.NotNull(address);
            Assert.True(errors.Count()==0);
            Assert.Equal(city, address.City);
            Assert.Equal(distinct, address.Distinct);
            Assert.Equal(postCode, address.PostCode);
            Assert.Equal(detail, address.Detail);
        }

        [Fact]
        public void Test_false_when_detail_not_contain_city()
        {
            string city = "臺南市";
            string distinct = "文山區";
            string postCode = "11605";
            string detail = "臺北市文山區指南路2段64號";

            var address = Address.FromString(city, postCode, distinct, detail);
            var error=address.IsAddressContainCity();

            Assert.False(error);
        }

        [Fact]
        public void Test_false_when_distinct_not_in_city()
        {
            string city = "臺北市";
            string distinct = "斗六市";
            string postCode = "11605";
            string detail = "臺北市文山區指南路2段64號";

            var address = Address.FromString(city, postCode, distinct, detail);
            var error = address.IsDistinctInCity();

            Assert.False(error);
        }
    }
}
