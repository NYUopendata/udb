using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IP_Web.Service.ReportBase.Specifications;

namespace IP_Web.Domain.Teacher.ServiceLayer.ViewModel
{
    public class SirdActualTeachingMoreThanBasicTeachHoursViewModel : IHasUniversityId
    {
        [Display(Name = "學年度")]
        public int YEAR { get; set; }
        [Display(Name = "學期")]
        public int SEMESTER { get; set; }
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

        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY { get; set; }

        [Display(Name = "系所代碼")]
        public string ISCED_ID { get; set; }

        [Display(Name = "系所名稱")]
        public string ISCED_NAME { get; set; }

        [Display(Name = "教師聘書職級")]
        public string Class { get; set; }


        [Display(Name = "因課程修讀學生人數較多")]
        public int Student_Num { get; set; }
        [Display(Name = "因帶領學生校外實習或課程安排")]
        public int Course { get; set; }
        [Display(Name = "因帶領學生畢業專題或論文指導")]
        public int Guide { get; set; }
        [Display(Name = "其他")]
        public int Other { get; set; }
        [Display(Name = "有效資料")]
        public string ACTIVE { get; set; }
        [Display(Name = "排序")]
        public int seq { get; set; }
    }
}