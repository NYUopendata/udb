using ImportExcel.UlistInputModel.Mapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Ulist.UnitTests.Mapping
{
    public class AddLocationCommandMapping_Spec
    {
        [Fact]
        public void Test_location_command_mapping()
        {
            var values = new string[] { "109", "0001", "國立政治大學", "1", "校本部", "校本部", "臺北市", "11605", "文山區",  "臺北市文山區指南路2段64號", "02", "2939 - 3091", "無分機號碼", "02", "2937 - 9611", "無分機號碼" };
            var headers = new string[] { "學年度", "校庫學校唯一識別碼", "學校名稱", "校庫校區唯一識別碼", "校區分類", "校區名稱", "縣市別代碼" ,"郵遞區號", "鄉、鎮、市、區","地址", "電話區碼", "電話號碼", "電話分機", "傳真區碼", "傳真號碼", "傳真分機" };
            var row = new LocationMapping();
            row.CreateDataFormFile(headers, values);

            var entity = row.DataList.FirstOrDefault();
            Assert.Equal(values[0], entity.Year);
            Assert.Equal(values[1], entity.ExternalId);
            Assert.Equal(values[2], entity.Name);
            Assert.Equal(values[3], entity.AreaId);
            Assert.Equal(values[4], entity.Category);
            Assert.Equal(values[5], entity.AreaName);
            Assert.Equal(values[6], entity.CityId);
            Assert.Equal(values[7], entity.PostCode);
            Assert.Equal(values[8], entity.Distinct);
            Assert.Equal(values[9], entity.Address);
            Assert.Equal(values[10], entity.AreaPhoneNumber);
            Assert.Equal(values[11], entity.PhoneNumber);
            Assert.Equal(values[12], entity.Extension);
            Assert.Equal(values[13], entity.AreaFaxNumber);
            Assert.Equal(values[14], entity.FaxNumber);
            Assert.Equal(values[15], entity.FaxExtension);
        }
    }
}
