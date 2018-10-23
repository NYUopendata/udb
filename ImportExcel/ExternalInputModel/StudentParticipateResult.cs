using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.ExternalInputModel
{
    public class StudentParticipateResult
    {
        public string STUDENT_PARTICIPATE_KEY { get; set; }
        public int STUDENT_PARTICIPATE_SERIAL_KEY { get; set; }
        [Display(Name = "學年度")]
        public string YEAR { get; set; }
        [Display(Name = "學期")]
        public string SEMESTER { get; set; }
        [Display(Name = "期數")]
        public string RPT_MST_KEY { get; set; }
        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY { get; set; }
        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID { get; set; }
        [Display(Name = "學校名稱")]
        public string UNIVERSITY_NAME { get; set; }

        [Display(Name = "新制學系代碼")]
        public string ISCED_ID { get; set; }

        [Display(Name = "舊制學系代碼")]
        public string DEPARTMENT_ID { get; set; }
        [Display(Name = "學系名稱")]
        public string DEPARTMENT_NAME { get; set; }
        [Display(Name = "學制")]
        public string DEP_DET_ID { get; set; }
        [Display(Name = "學生在學情況")]
        public string IN_SCHOOL { get; set; }

        [Display(Name = "臺灣地區參與競賽獲獎人次")]
        public int TAIWAN_COMPETITION_RESULT { get; set; }
        [Display(Name = "大陸、港、澳地區參與競賽獲獎人次")]
        public int CHINA_COMPETITION_RESULT { get; set; }
        [Display(Name = "其他地區參與競賽獲獎人次")]
        public int OTHER_COMPETITION_RESULT { get; set; }

        [Display(Name = "學生論文出版及展演活動篇數")]
        public int THESIS_RESULT_NUMBER_OF_ARTICLES { get; set; }
        [Display(Name = "學生論文出版及展演活動人次")]
        public int THESIS_RESULT_TOTAL_PUBLISHING { get; set; }

        [Display(Name = "臺灣地區在學學生出席國際會議人次")]
        public int TAIWAN_INTERNATIONAL_CONFERENCE_NUMBER { get; set; }
        [Display(Name = "大陸、港、澳地區在學學生出席國際會議人次")]
        public int CHINA_INTERNATIONAL_CONFERENCE_NUMBER { get; set; }
        [Display(Name = "其他地區在學學生出席國際會議人次")]
        public int OTHER_INTERNATIONAL_CONFERENCE_NUMBER { get; set; }
    }
}
