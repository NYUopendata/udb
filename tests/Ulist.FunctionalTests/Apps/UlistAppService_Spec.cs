using ImportExcel.Ulist.Contracts;
using ImportExcel.UlistInputModel.AppService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ulist.FunctionalTests.Builder;
using Xunit;

namespace Ulist.FunctionalTests.Apps
{
    public class UlistAppService_Spec
    {
        public UlistAppService_Spec()
        {

        }

        [Fact]
        public void test_initial_when_new_UlistAppService()
        {
            IUlistAppService app = new UlistAppService();

            Assert.NotNull(app.UniversityList);
        }

        [Fact]
        public void  tset_AddUniversity_when_get_data_from_file_shoud_be_added()
        {
            
            var data = FakeUlistFile.GetUniversityRow();

            IUlistAppService app = new UlistAppService();
            app.AddUniversity(data);

            Assert.True(app.UniversityList.Count == 1);
            Assert.Collection(app.UniversityList, x => x.Key.Equals(data.ExternalId));
        }

        [Fact]
        public void test_AddUniversity_when_get_data_from_file_shoud_be_equal()
        {
            var data = FakeUlistFile.GetUniversityRow();

            IUlistAppService app = new UlistAppService();
            app.AddUniversity(data);
            var un = app.UniversityList.FirstOrDefault().Value;

            Assert.Equal(data.Year, un.Year);
            Assert.Equal(data.ExternalId, un.CUSTOMIEZ_UNIVERSITY_ID);
            Assert.Equal(data.StatId, un.Univerty_ID);
            Assert.Equal(data.ChtName, un.Univerty_Name);
            Assert.Equal(data.EngName, un.Eng_Univerty_Name);
            Assert.Equal(data.BuildType, un.BuildType.Value);
            Assert.Equal(data.UniversityType, un.Uuniverty_Type);
            Assert.Equal(data.Url, un.WebAddress);
            Assert.Equal(data.History, un.Comment);
        }
    }
}
