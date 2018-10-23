using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.ExternalInputModel
{
    public class DepRequirementForGraduation
    {
        public string DEPARTMENT_REQUIREMENT_KEY{ get; set; }
        public int DEPARTMENT_REQUIREMENT_SERIAL_KEY { get; set; }
        public string YEAR { get; set; }
        public string SEMESTER { get; set; }
        [Display(Name = "期數")]
        public string RPT_MST_KEY { get; set; }
        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY { get; set; }
        public string UNIVERSITY_ID { get; set; }
        public string UNIVERSITY_NAME { get; set; }
        public string ISCED_ID { get; set; }
        public string DEPARTMENT_ID { get; set; }
        public string DEPARTMENT_NAME { get; set; }
        public string DEP_DET_ID { get; set; }
        [Display(Name = "系所類別")]
        public string IS_ENGLISH_CLASS { get; set; }
        
        [Display(Name = "設有系(學位學程)英語能力畢業門檻")]
        public string REQUIRED { get; set; }
        [Display(Name = "是否畢業")]
        public string GRADUATION { get; set; }
        [Display(Name = "英語檢測中文名稱")]
        public string EXAMINATION_CHT_NAME { get; set; }
        [Display(Name = "英語檢測英文名稱")]
        public string EXAMINATION_ENG_NAME { get; set; }
        [Display(Name = "等級/分數/通過標準")]
        public string SCORE { get; set; }
        [Display(Name = "是否達CEFB1等級（含以上）")]
        public string TARGET { get; set; }
        [Display(Name = "性別")]
        public string GENDER { get; set; }
        public string Y_MALE { get; set; }
        public string Y_FEMALE { get; set; }
        public string N_MALE { get; set; }
        public string N_FEMALE { get; set; }
        [Display(Name = "人數")]
        public string COUNT { get; set; }
        [Display(Name = "本表是否有資料")]
        public string HAVE_DATA { get; set; }
    }
}
