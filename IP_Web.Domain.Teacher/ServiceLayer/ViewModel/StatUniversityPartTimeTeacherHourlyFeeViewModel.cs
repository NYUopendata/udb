using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IP_Web.Service.ReportBase.Specifications;

namespace IP_Web.Domain.Teacher.ServiceLayer.ViewModel
{
    public class StatUniversityPartTimeTeacherHourlyFeeViewModel : IHasUniversityId
    {
        [Display(Name = "學年度")]
        public int YEAR { get; set; }    
        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID { get; set; }
        /// <summary>
        /// 學校識別碼
        /// </summary>
        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY { get; set; }
        [Display(Name = "公私立代碼")]
        public string BUILD_TYPE_ID { get; set; }
        [Display(Name = "體制代碼")]
        public string UNIVERSITY_TYPE_ID { get; set; }
       
        [Display(Name = "設立別")]
        public string BUILD_TYPE_NAME { get; set; }
        [Display(Name = "學校類別")]
        public string UNIVERSITY_TYPE_NAME { get; set; }
        [Display(Name = "學校名稱")]
        public string UNIVERSITY_NAME { get; set; }

        [Display(Name = "授課時間")]
        public string TEACH_TYPE { get; set; }
        [Display(Name = "現行支給數額規定開始適用之日期")]
        public string DATE { get; set; }

        [Display(Name = "教授")]
        public int PROFESSOR { get; set; }
        [Display(Name = "副教授")]
        public int ASSOCIATE_PROFESSOR { get; set; }
        [Display(Name = "助理教授")]
        public int ASSISTANT_PROFESSOR { get; set; }
        [Display(Name = "講師")]
        public int LECTURER { get; set; }
       
        [Display(Name = "有效資料")]
        public string ACTIVE { get; set; }
    }
}
