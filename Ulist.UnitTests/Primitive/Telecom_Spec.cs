using ImportExcel.UlistInputModel.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Ulist.UnitTests.Primitive
{
    public class Telecom_Spec
    {
        [Fact]
        public void Test_new_Telecom()
        {
            string area_number = "05";
            string number = "5342601";
            string extension = "5375";

            var phone = Telecom.FromString(area_number, number, extension);

            var errors=phone.Validate();

            Assert.NotNull(phone);
            Assert.True(errors.Count() == 0);
            Assert.Equal(area_number, phone.AreaNumber);
            Assert.Equal(number, phone.Number);
            Assert.Equal(extension, phone.Extension);
        }

        [Fact]
        public void Test_error_when_null_number()
        {
            string area_number = "";
            string number = "";
            string extension = "";

            var phone = Telecom.FromString(area_number, number, extension);

            var errors = phone.Validate();

            Assert.True(errors.Count() > 0);
        }

        [Theory]
        [InlineData("02", "29393091", "無分機號碼", true)]
        [InlineData("049", "2910960", "無分機號碼", true)]
        [InlineData("05", "2949025", "無分機號碼", true)]
        [InlineData("05", "2717000", "無分機號碼", true)]
        [InlineData("05", "2720411", "無分機號碼", true)]
        [InlineData("05", "2263411", "無分機號碼", true)]
        [InlineData("05", "3622889", "無分機號碼", true)]
        [InlineData("02", "24622192", "無分機號碼", true)]
        [InlineData("03", "9357400", "無分機號碼", true)]
        [InlineData("03", "9871000", "無分機號碼", true)]
        [InlineData("03", "9873088", "無分機號碼", true)]
        [InlineData("03", "9313343", "無分機號碼", true)]
        [InlineData("08", "8825001", "無分機號碼", true)]
        [InlineData("08", "7663800", "無分機號碼", true)]
        [InlineData("08", "8825478", "無分機號碼", true)]
        [InlineData("04", "7232105", "無分機號碼", true)]
        [InlineData("04", "8511888", "無分機號碼", true)]
        [InlineData("04", "8876660", "無分機號碼", true)]
        [InlineData("02", "77498888", "無分機號碼", true)]
        [InlineData("02", "86741111", "無分機號碼", true)]
        [InlineData("02", "29052000", "無分機號碼", true)]
        [InlineData("02", "22829355", "無分機號碼", true)]
        [InlineData("02", "26212121", "無分機號碼", true)]
        [InlineData("02", "24980707", "無分機號碼", true)]
        [InlineData("03", "5715131", "無分機號碼", true)]
        [InlineData("03", "5374281", "無分機號碼", true)]
        [InlineData("03", "6675451", "無分機號碼", true)]
        [InlineData("03", "4227151", "無分機號碼", true)]
        [InlineData("03", "3283201", "無分機號碼", true)]
        [InlineData("03", "2118800", "無分機號碼", true)]
        [InlineData("04", "22873181", "無分機號碼", true)]
        [InlineData("04", "23590121", "無分機號碼", true)]
        [InlineData("04", "24517250", "無分機號碼", true)]
        [InlineData("04", "26328001", "無分機號碼", true)]
        [InlineData("06", "2757575", "無分機號碼", true)]
        [InlineData("06", "2392811", "無分機號碼", true)]
        [InlineData("06", "3032121", "無分機號碼", true)]
        [InlineData("06", "6930100", "無分機號碼", true)]
        [InlineData("06", "5703100", "無分機號碼", true)]
        [InlineData("06", "2873335", "無分機號碼", true)]
        [InlineData("06", "2785123", "無分機號碼", true)]
        [InlineData("06", "2371291", "無分機號碼", true)]
        [InlineData("089", "318855", "無分機號碼", true)]
        [InlineData("03", "8565301", "無分機號碼", true)]
        [InlineData("037", "382000", "無分機號碼", true)]
        [InlineData("0836", "55679", "無分機號碼", true)]
        [InlineData("082", "313300", "無分機號碼", true)]
        [InlineData("05", "6330002", "無分機號碼", true)]
        [InlineData("05", "7833039", "無分機號碼", true)]
        [InlineData("07", "5252000", "無分機號碼", true)]
        [InlineData("07", "8012008", "無分機號碼", true)]
        [InlineData("07", "3121101", "無分機號碼", true)]
        [InlineData("07", "6577711", "無分機號碼", true)]
        public void Test_error_when_wrong_phone_format(string areaNumber,string number,string extension,bool result)
        {
            var phone = Telecom.FromString(areaNumber, number, extension);

            var isCorrect = phone.IsCorrectFormat();

            Assert.Equal(result, isCorrect);
        }
    }
}
