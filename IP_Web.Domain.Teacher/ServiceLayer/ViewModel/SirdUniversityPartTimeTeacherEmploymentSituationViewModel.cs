using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IP_Web.Service.ReportBase.Specifications;

namespace IP_Web.Domain.Teacher.ServiceLayer.ViewModel
{
    public class SirdUniversityPartTimeTeacherEmploymentSituationViewModel : IHasUniversityId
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

        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID { get; set; }
        [Display(Name = "學校名稱")]
        public string UNIVERSITY_NAME { get; set; }

        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY { get; set; }


        [Display(Name = "小計")]
        public int Fired_Major_Total { get; set; }
        [Display(Name = "具本職")]
        public int Fired_Major_Y { get; set; }
        [Display(Name = "未具本職")]
        public int Fired_Major_N { get; set; }


        [Display(Name = "小計")]
        public int Rehired_Major_Total { get; set; }
        [Display(Name = "具本職")]
        public int Rehired_Major_Y { get; set; }
        [Display(Name = "未具本職")]
        public int Rehired_Major_N { get; set; }


        [Display(Name = "小計")]
        public int New_Major_Total { get; set; }
        [Display(Name = "具本職")]
        public int New_Major_Y { get; set; }
        [Display(Name = "未具本職")]
        public int New_Major_N { get; set; }


        [Display(Name = "總計")]
        public int HireTotal { get; set; }
        [Display(Name = "具本職")]
        public int HireTotal_Y { get; set; }
        [Display(Name = "未具本職")]
        public int HireTotal_N { get; set; }

        [Display(Name = "有效資料")]
        public string ACTIVE { get; set; }
        [Display(Name = "排序")]
        public int seq { get; set; }

    }
}