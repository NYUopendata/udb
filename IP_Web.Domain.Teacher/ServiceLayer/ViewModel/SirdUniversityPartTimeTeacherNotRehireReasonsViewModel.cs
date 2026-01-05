using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IP_Web.Service.ReportBase.Specifications;

namespace IP_Web.Domain.Teacher.ServiceLayer.ViewModel
{
    public class SirdUniversityPartTimeTeacherNotRehireReasonsViewModel : IHasUniversityId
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

   
        [Display(Name = "總計")]
        public int Total { get; set; }

        //不予再聘之各項理由人數
        [Display(Name = "僅規劃單一學期開課")]
        public int Oneplan { get; set; }
        [Display(Name = "課程調整無開課需求")]
        public int Need { get; set; }
        [Display(Name = "兼任教師專業與課程不符")]
        public int Mismatch { get; set; }

        [Display(Name = "原開設課程改由專任教師授課")]
        public int Change_teacher { get; set; }
        [Display(Name = "原開設課程改由其他兼任教師授課")]
        public int Change_other { get; set; }



        [Display(Name = "轉任校內專任教師")]
        public int Comment { get; set; }
        [Display(Name = "轉任校內其他職務")]
        public int Cam_Pos { get; set; }
        [Display(Name = "無繼續任教意願")]
        public int Desire { get; set; }
        [Display(Name = "教學滿意度不佳")]
        public int Satisfy { get; set; }
        [Display(Name = "因學生選課人數未達開課標準")]
        public int Student { get; set; }
        [Display(Name = "轉任其他學校(機關或組織)專任職務")]
        public int Oth_Pos { get; set; }
        [Display(Name = "兼任教師本職機關未同意授課")]
        public int Agree { get; set; }
        [Display(Name = "未能配合課程安排時間")]
        public int Coo_Time { get; set; }
        [Display(Name = "兼任教師個人健康因素")]
        public int Healthy { get; set; }
        [Display(Name = "兼任教師個人生涯規劃")]
        public int Career { get; set; }
        [Display(Name = "經學校聘任程序審議後，未通過聘任")]
        public int Review { get; set; }
        [Display(Name = "死亡")]
        public int Deadly { get; set; }
        [Display(Name = "其他因素")]
        public int Other { get; set; }


        [Display(Name = "有效資料")]
        public string ACTIVE { get; set; }
        [Display(Name = "排序")]
        public int seq { get; set; }
    }
}