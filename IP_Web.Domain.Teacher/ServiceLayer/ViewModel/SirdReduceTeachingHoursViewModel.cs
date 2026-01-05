using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IP_Web.Service.ReportBase.Specifications;

namespace IP_Web.Domain.Teacher.ServiceLayer.ViewModel
{
    public class SirdReduceTeachingHoursViewModel : IHasUniversityId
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
        public string Rank { get; set; }
        [Display(Name = "小計")]
        public decimal total { get; set; }
        [Display(Name = "兼任行政職或執行專案計畫")]
        public decimal Exe_Plan { get; set; }
        [Display(Name = "論文指導教授")]
        public decimal Advisor { get; set; }
        [Display(Name = "教學、研究、服務績效卓著者")]
        public decimal Lecturer { get; set; }
        [Display(Name = "新進或擔任客、講座")]
        public decimal Teaching { get; set; }
        [Display(Name = "課程安排因素")]
        public decimal Class { get; set; }
        [Display(Name = "申請休假、進修或研究等")]
        public decimal Apply { get; set; }
        [Display(Name = "借調或合聘教師")]
        public decimal Seconded { get; set; }
        [Display(Name = "其他")]
        public decimal Other { get; set; }

        [Display(Name = "有效資料")]
        public string ACTIVE { get; set; }
        [Display(Name = "排序")]
        public int seq { get; set; }
    }
}