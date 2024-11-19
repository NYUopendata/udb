using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.Queries;
using ImportExcel.UlistInputModel.Domain;
using ImportExcel.UlistInputModel.Domain.AggregateModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ulist.UnitTests.Builder;
using Xunit;

namespace Ulist.UnitTests.Entities
{
    public class UniversityInfo_Spec
    {
        private IHistoryQueryService historyQuery;
        public UniversityInfo_Spec()
        {
            var _historyList = new List<HistoryViewModel>()
            {
                new HistoryViewModel("108","0001","0001","國立政治大學","測試"),
            };
            historyQuery = new HistoryQueryService(_historyList);
        }

        [Fact]
        public void Test_new_universityinfo()
        {
            string year = "109";
            string buildType = "public";
            string universityType = "regular";
            string id = "0001";
            string externalId = "0001";
            string name = "國立政治大學";
            string url = "https://www.nccu.edu.tw";
            string briefHistory = "測試";

            var universityInfo = new ImportExcel.UlistInputModel.Domain.AggregateModels.UniversityIntro(
                AcademicYear.FromValue(year),
                University.FromString(buildType, universityType, id, externalId, name),
                new Uri(url),
                BriefHistory.FromString(briefHistory));

            universityInfo.CompareHistory(historyQuery);
            universityInfo.AddLocation(LocationBuilder.Create());
            var errors=universityInfo.Validate();

            Assert.NotNull(universityInfo);
            Assert.Equal(year, universityInfo.Year.Value.ToString());
            Assert.False(universityInfo.IsChanged);
            Assert.True(errors.Count() == 0);
        }

        [Fact]
        public void Test_changed_when_history_was_different()
        {
            string year = "109";
            string buildType = "public";
            string universityType = "regular";
            string id = "0001";
            string externalId = "0001";
            string name = "國立政治大學";
            string url = "https://www.nccu.edu.tw";
            string briefHistory = "測試1";

            var universityInfo = new ImportExcel.UlistInputModel.Domain.AggregateModels.UniversityIntro(
                AcademicYear.FromValue(year),
                University.FromString(buildType, universityType, id, externalId, name),
                new Uri(url),
                BriefHistory.FromString(briefHistory));

            universityInfo.CompareHistory(historyQuery);

            Assert.NotNull(universityInfo);
            Assert.True(universityInfo.IsChanged);
        }

        [Fact]
        public void Test_add_new_locations()
        {
            var fakeLocation =LocationBuilder.Create();
            string year = "109";
            string buildType = "public";
            string universityType = "regular";
            string id = "0001";
            string externalId = "0001";
            string name = "國立政治大學";
            string url = "https://www.nccu.edu.tw";
            string briefHistory = "測試1";
            var universityInfo = new ImportExcel.UlistInputModel.Domain.AggregateModels.UniversityIntro(
               AcademicYear.FromValue(year),
               University.FromString(buildType, universityType, id, externalId, name),
               new Uri(url),
               BriefHistory.FromString(briefHistory));
            universityInfo.AddLocation(fakeLocation);
            Assert.True(universityInfo.Locations.Count() > 0);
        }

        [Fact]
        public void Test_error_when_location_is_empty()
        {
            string year = "109";
            string buildType = "public";
            string universityType = "regular";
            string id = "0001";
            string externalId = "0001";
            string name = "國立政治大學";
            string url = "https://www.nccu.edu.tw";
            string briefHistory = "測試1";

            var universityInfo = new ImportExcel.UlistInputModel.Domain.AggregateModels.UniversityIntro(
                AcademicYear.FromValue(year),
                University.FromString(buildType, universityType, id, externalId, name),
                new Uri(url),
                BriefHistory.FromString(briefHistory));
            var errors = universityInfo.Validate()
                .Any(x => x.Description.Contains("每校至少一個校本部"));
            Assert.True(errors);
        }
    }
}
