using IP_Web.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Student.ServiceLayer.ViewModel
{
    public class SirdInternshipRightsProtectionViewModel : AbstractViewModel
    {
        [Display(Name = "學年度")]
        public int YEAR { get; set; }
        [Display(Name = "公私立代碼")]
        public string BUILD_TYPE_ID { get; set; }
        [Display(Name = "體制代碼")]
        public string UNIVERSITY_TYPE_ID { get; set; }
        [Display(Name = "學校類別")]
        public string UNIVERSITY_TYPE_NAME { get; set; }

        [Display(Name = "設立別")]
        public string BUILD_TYPE_NAME { get; set; }
        [Display(Name = "學校統計處代碼")]
        public string UNIVERSITY_ID { get; set; }
        [Display(Name = "學校名稱")]
        public string UNIVERSITY_NAME { get; set; }


        [Display(Name = "系所代碼")]
        public string ISCED_ID { get; set; }
        [Display(Name = "系所名稱")]
        public string ISCED_NAME { get; set; }
        [Display(Name = "學制代碼")]
        public string HEIP_SYSTEM_ID { get; set; }
        [Display(Name = "學制班別")]
        public string HEIP_SYSTEM_NAME { get; set; }
        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY { get; set; }

        [Display(Name = "實習機構行業別")]
        public string type { get; set; }

        [Display(Name = "實習機構數")]
        public int Count { get; set; }
        [Display(Name = "僅勞保")]
        public int Labor { get; set; }
        [Display(Name = "僅校外實習保險")]
        public int Internship { get; set; }
        [Display(Name = "兩者皆有")]
        public int Both { get; set; }
        [Display(Name = "兩者皆無")]
        public int Neither { get; set; }
        [Display(Name = "工資")]
        public int Salary { get; set; }
        [Display(Name = "獎學金")]
        public int Scholarship { get; set; }
        [Display(Name = "津貼")]
        public int Allowance { get; set; }
        [Display(Name = "無")]
        public int Ntreatment { get; set; }




        public string ACTIVE { get; set; }
        [Display(Name = "排序")]
        public int seq { get; set; }


        public override bool UseGenerateValues => true;

        public override IEnumerable<object> ManualFlattenValue()
        {
            throw new NotImplementedException();
        }
    }
}
