using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Student.ServiceLayer.ViewModel
{
    public class SirdGraudatedMasterAndDoctorateThesisViewModel : BaseOpenDataViewModel
    {

        [Display(Name = "學院名稱")]
        public string COLLEGE_NAME { get; set; }
        [Display(Name = "系所代碼")]
        public string DEPARTMENT_ID { get; set; }
        [Display(Name = "系所名稱")]
        public string DEPARTMENT_NAME { get; set; }
        [Display(Name = "學制代碼")]
        public string EDU_SYSTEM_ID { get; set; }
        [Display(Name = "學制班別")]
        public string EDU_SYSTEM_NAME { get; set; }
        [Display(Name = "學籍分組")]
        public string GROUPING { get; set; }
        [Display(Name = "畢業總人數")]
        public int GRAUDATED_COUNT { get; set; }

        /// <summary>
        /// 畢業生修讀學術倫理教育課程人數及比例
        /// </summary>
        [Display(Name = "畢業生修讀學術倫理教育課程人數")]
        public int STUDY_TOTAL_COUNT { get; set; }
        [Display(Name = "課程必修或畢業條件")]
        public int COMPULSORY_COUNT { get; set; }       
        [Display(Name = "自主修讀")]
        public int ELECTIVE_COUNT { get; set; }
        [Display(Name = "無修讀")]
        public int NONE_STUDY_COUNT { get; set; }
        [Display(Name = "修習比率(%)")]
        public double STUDY_RATE { get; set; }

        /// <summary>
        /// 學位論文
        /// </summary>
        [Display(Name = "公開件數")]
        public int OPEN_COUNT { get; set; }
        [Display(Name = "延後公開件數")]
        public int DELAY_COUNT { get; set; }
        [Display(Name = "不公開件數")]
        public int HIDE_COUNT { get; set; }
        [Display(Name = "延後及不公開比率(%)")]
        public double DELAY_AND_HIDE_RATE { get; set; }

        /// <summary>
        /// 學位論文考試委員人次
        /// </summary>
        [Display(Name = "符合各學位考試委員職級之教師或院士")]
        public int MEET_RANK_COUNT { get; set; }
        [Display(Name = "有博士學位且學術有成就")]
        public int DOCTOR_COUNT { get; set; }
        [Display(Name = "屬稀少或特殊性考試委員")]
        public int SPECIAL_COUNT { get; set; }
        [Display(Name = "遴聘稀少或特殊條件之考試委員人次比率(%)")]
        public double SPECIAL_RATE { get; set; }
    }
}
