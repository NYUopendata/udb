using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Teacher.ServiceLayer.ViewModel
{
    public class StatUniversityRegularTeacherPreparedByDegreeViewModel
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


        [Display(Name = "編制內外代碼")]
        public string OFFICIAL_POST_ID { get; set; }
        [Display(Name = "編制內外")]
        public string OFFICIAL_POST { get; set; }
        [Display(Name = "學位別代碼")]
        public string DEGREE { get; set; }
        [Display(Name = "學位別")]
        public string DEGREE_NAME { get; set; }

        [Display(Name = "總計")]
        public int TOTAL { get; set; }
        [Display(Name = "教授")]
        public int PROFESSOR { get; set; }
        [Display(Name = "副教授")]
        public int ASSOCIATE_PROFESSOR { get; set; }
        [Display(Name = "助理教授")]
        public int ASSISTANT_PROFESSOR { get; set; }
        [Display(Name = "講師")]
        public int LECTURER { get; set; }
        [Display(Name = "教授")]
        public int PROJECT_PROFESSOR { get; set; }
        [Display(Name = "副教授")]
        public int PROJECT_ASSOCIATE_PROFESSOR { get; set; }
        [Display(Name = "助理教授")]
        public int PROJECT_ASSISTANT_PROFESSOR { get; set; }
        [Display(Name = "講師")]
        public int PROJECT_LECTURER { get; set; }
        [Display(Name = "教授")]
        public int TECHNOLOGY_PROFESSOR { get; set; }
        [Display(Name = "副教授")]
        public int TECHNOLOGY_ASSOCIATE_PROFESSOR { get; set; }
        [Display(Name = "助理教授")]
        public int TECHNOLOGY_ASSISTANT_PROFESSOR { get; set; }
        [Display(Name = "講師")]
        public int TECHNOLOGY_LECTURER { get; set; }

        [Display(Name = "其他教師")]
        public int OTHER { get; set; }        

        [Display(Name = "有效資料")]
        public string ACTIVE { get; set; }
    }
}
