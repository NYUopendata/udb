using IP_Web.ReportBase.DataRequest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
            public int YEAR { get; set; }
            public int SEMESTER { get; set; }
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
        }
    }
}
