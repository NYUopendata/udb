using ImportExcel.UlistInputModel.Domain.AggregateModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Ulist.UnitTests.Entities
{
    public class UniversityList_Spec
    {
        [Fact]
        public void test_new_ulist()
        {
            string year = "110";
            string state = "initial";

            var ulist = UniversityList.Create(year);

            Assert.Equal(year, ulist.Year);
            Assert.Equal(state, ulist.State);
        }
        [Fact]

        public void tset_add_new_university()
        {
            var year = "109";
            var externalId = "0001";
            var statId = "0001";
            var chtName = "國立政治大學";
            var engName = "National Chengchi University";
            var buildType = "公立";
            var universityType = "一般大學";
            var url = "http://www.nccu.edu.tw";
            var comment = "簡史";
            var ulist = UniversityList.Create(year);

            ulist.AddUniversity(externalId, statId, chtName, engName, url, comment);
            var university = ulist.FindUniversity(externalId);

            Assert.Equal(externalId, university.CUSTOMIEZ_UNIVERSITY_ID);
            Assert.Equal(statId, university.Univerty_ID);
            Assert.Equal(chtName, university.Univerty_Name);
            Assert.Equal(engName, university.Eng_Univerty_Name);
            Assert.Equal(url, university.WebAddress);
            Assert.Equal(comment, university.Comment);
        }
    }
}
