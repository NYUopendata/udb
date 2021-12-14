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
        private IUlistAppService _app = new UlistAppService();
        public UlistAppService_Spec()
        {

        }

        [Fact]
        public void test_initial_when_new_UlistAppService()
        {
            

            Assert.NotNull(_app.UniversityList);
        }

        [Fact]
        public void  tset_AddUniversity_when_get_data_from_file_should_be_added()
        {
            
            var data = FakeUlistFile.GetUniversityRow();

            _app.AddUniversity(data);

            Assert.True(_app.UniversityList.Count == 1);
            Assert.Collection(_app.UniversityList, x => x.Key.Equals(data.ExternalId));
        }

        [Fact]
        public void test_AddUniversity_when_get_data_from_file_should_be_equal()
        {
            var data = FakeUlistFile.GetUniversityRow();

            _app.AddUniversity(data);
            var un = _app.UniversityList.FirstOrDefault().Value;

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

        [Fact]
        public void test_AddDetail_when_get_data_from_should_be_added()
        {
            _app.AddUniversity(FakeUlistFile.GetUniversityRow());
            var detail = FakeUlistFile.GetUniversityDetailRow();
            var un = _app.UniversityList.Where(x => x.Key == detail.ExternalId).FirstOrDefault().Value;

            _app.AddDetail(detail);

            Assert.True(un.Details.Count > 0);
        }

        [Fact]
        public void test_AddDetail_when_get_data_from_should_be_equql()
        {
            _app.AddUniversity(FakeUlistFile.GetUniversityRow());
            var detail = FakeUlistFile.GetUniversityDetailRow();
            var un = _app.UniversityList.Where(x => x.Key == detail.ExternalId).FirstOrDefault().Value;

            _app.AddDetail(detail);
            var det = un.Details.FirstOrDefault();

            Assert.Equal(detail.StatId, det.UNIVERSITY_ID);
            Assert.Equal(detail.MileStone, det.MODFIY_TYPE.Value);
            Assert.Equal(detail.Date, det.DATE);
            Assert.Equal(detail.Comment, det.COMMENT);
        }
    }
}
