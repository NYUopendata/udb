using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Teacher.ServiceLayer.ViewModel
{
    public class SirdUniversityAdjunctTeacherNotRenewingReasonsViewModel
    {
        [Display(Name = "學年度")]
        public int YEAR { get; set; }
        [Display(Name = "學期")]
        public int SEMESTER { get; set; }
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

        [Display(Name = "兼任教師類別代碼")]
        public string TEACH_TYPE_ID { get; set; }
        [Display(Name = "兼任教師類別")]
        public string TEACH_TYPE { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "僅規劃單一學期開課")]
        public int SINGLE_SEMESTER { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "課程調整無開課需求")]
        public int NO_CLASS { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "兼任教師專業與課程不符")]
        public int CLASS_NOT_MATCH { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "原開設課程改由專任教師授課")]
        public int REGULAR_TEACHER_TEACH { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "原開設課程改由其他兼任教師授課")]
        public int ADJUNCT_TEACHER_TEACH { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "轉任校內專任教師")]
        public int TRANSFER_REGULAR_TEACHER { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "轉任校內其他職務")]
        public int TRANSFER_OTHER_POST { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "無繼續任教意願")]
        public int UNWILLING { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "教學滿意度不佳")]
        public int POOR_SATISFACTION { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "因學生選課人數未達開課標準")]
        public int NOT_ENOUGH { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "轉任其他單位專任職務")]
        public int TRANSFER_OTHER_UNIT { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "兼任教師本職機關未同意授課")]
        public int NOT_AGREE_TEACH { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "未能配合課程安排時間")]
        public int NOT_ARRANGE_TIME { get; set; }


        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "兼任教師個人健康因素")]
        public int HEALTH { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "兼任教師個人生涯規劃")]
        public int CAREER_PLANNING { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "經學校聘任程序審議後，未通過聘任")]
        public int NOT_RENEW { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "死亡")]
        public int DEATH { get; set; }

        [DisplayFormat(DataFormatString = "{0:0,0}")]
        [Display(Name = "其他因素")]
        public int OTHER { get; set; }
    
        [Display(Name = "有效資料")]
        public string ACTIVE { get; set; }



    }
}
