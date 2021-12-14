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
        public static  Ulists.V1.AddUniversity GetUniversityRow() => new Ulists.V1.AddUniversity()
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
}
}
