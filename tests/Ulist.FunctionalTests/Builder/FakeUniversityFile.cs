using ImportExcel.Ulist.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ulist.FunctionalTests.Builder
{
    public static class FakeUlistFile
    {
        public static  AddUniversityDto GetUniversityRow() => new AddUniversityDto()
            {
                Year = "109"
                ,ExternalId="0001"
                ,StatId="0001"
                ,ChtName="國立政治大學"
                ,EngName= "National Chengchi University"
                ,BuildType="公立"
                ,UniversityType="一般大學"
                ,Url= "http://www.nccu.edu.tw"
                ,History="簡史"
            };

        public static AddDetailDto GetUniversityDetailRow()
            => new AddDetailDto()
            {
                ExternalId="0001"
                ,StatId="0001"
                ,MileStone="創校"
                ,Date="1900/05"
                ,Comment="補充說明"
            };
    }
}
