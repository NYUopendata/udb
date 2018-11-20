using IP_Web.ReportBase.DataRequest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static OpenInfoUnitTestProject.ClassForTesting;

namespace OpenInfoUnitTestProject
{
    class ClassForTesting
    {
        public class ParameterRequestForFiltering : ParameterRequest
        {
            public string[] Year { get; set; }
            public string[] Semester { get; set; }
            public string[] BuildType { get; set; }
            public string[] UniversityType { get; set; }
            public string[] UniversityList { get; set; }
            public string UniversityKey { get; set; }
            /// <summary>
            /// 國際標準學科分類
            /// </summary>
            public string IscedId { get; set; }
            public string EduSystemId { get; set; }
            public string DepartmentName { get; set; }
            public string[] EduSystem { get; set; }
        }

        public class OpenDataViewModelForTesting
        {            
            public string YEAR { get; set; }
            public string SEMESTER { get; set; }
            public string UNIVERSITY_ID { get; set; }            
            public string UNIVERSITY_KEY { get; set; }            

            public string BUILD_TYPE_ID { get; set; }
            public string BUILD_TYPE_NAME { get; set; }

            public string UNIVERSITY_TYPE_ID { get; set; }            
            public string UNIVERSITY_TYPE_NAME { get; set; }            

            public string UNIVERSITY_NAME { get; set; }

            public string ISCED_ID { get; set; }            
            public string ISCED_NAME { get; set; }

            public string HEIP_SYSTEM_ID { get; set; }
            public string HEIP_SYSTEM_NAME { get; set; }

            public string AREA_ID { get; set; }
            public string AREA_NAME { get; set; }
             
            public string D_6_COUNT { get; set; }
            public string D_7_COUNT { get; set; }
            public string D_8_COUNT { get; set; }
            public string D_9_COUNT { get; set; }
            public string D_10_COUNT { get; set; }
            public string D_11_COUNT { get; set; }
            public string D_12_COUNT { get; set; }

            public string ACTIVE { get; set; }
        }
    }

    class DtEqualityComparer : System.Collections.Generic.EqualityComparer<OpenDataViewModelForTesting>
    {
        //自訂物件的比對        
        public override bool Equals(OpenDataViewModelForTesting x, OpenDataViewModelForTesting y)
        {
            return
                x.BUILD_TYPE_ID == y.BUILD_TYPE_ID
                && x.UNIVERSITY_TYPE_ID == y.UNIVERSITY_TYPE_ID
                && x.UNIVERSITY_KEY == y.UNIVERSITY_KEY
                && x.UNIVERSITY_NAME == y.UNIVERSITY_NAME
                && x.ISCED_ID == y.ISCED_ID
                && x.ISCED_NAME == y.ISCED_NAME
                && x.HEIP_SYSTEM_ID == y.HEIP_SYSTEM_ID
                && x.AREA_ID == y.AREA_ID
                && x.AREA_NAME == y.AREA_NAME
                && x.D_6_COUNT == y.D_6_COUNT
                && x.D_7_COUNT == y.D_7_COUNT
                && x.D_8_COUNT == y.D_8_COUNT
                && x.D_9_COUNT == y.D_9_COUNT
                && x.D_10_COUNT == y.D_10_COUNT
                && x.D_11_COUNT == y.D_11_COUNT
                && x.D_12_COUNT == y.D_12_COUNT
                && x.ACTIVE == y.ACTIVE
                ;
        }

        public override int GetHashCode(OpenDataViewModelForTesting obj)
        {
            // 一樣，這邊只focus在 Equals, 沒有要給 Dictionary 拿來當 Key 使用
            return 0;
        }
    }
}
