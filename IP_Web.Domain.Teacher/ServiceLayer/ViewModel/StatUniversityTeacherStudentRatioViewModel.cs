using IP_Web.Service.ReportBase.Specifications;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Teacher.ServiceLayer.ViewModel
{
    public class StatUniversityTeacherStudentRatioViewModel:IHasUniversityId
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

        [Display(Name = "日間學制學生數")]
        public int STUDENT_COUNT { get; set; }
        [Display(Name = "日間專任教師(含助教)")]
        public int TEACHER_COUNT { get; set; }     
        [Display(Name = "日間生師比")]
        public decimal RATIO { get; set; }
       
        [Display(Name = "有效資料")]
        public string ACTIVE { get; set; }
    }
}
