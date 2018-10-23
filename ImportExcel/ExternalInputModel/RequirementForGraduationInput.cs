using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.ExternalInputModel
{
    public class RequirementForGraduationInput
    {
        public string UNIVERSITY_REQUIREMENT_KEY { get; set; }
        public int UNIVERSITY_REQUIREMENT_SERIAL_KEY { get; set; }
        public string YEAR { get; set; }
        public string SEMESTER { get; set; }
        [Display(Name = "期數")]
        public string RPT_MST_KEY { get; set; }
        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY { get; set; }
        public string UNIVERSITY_ID { get; set; }
        public string UNIVERSITY_NAME { get; set; }
        [Display(Name = "設有全校性英語能力畢業門檻")]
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

    public class SBR_REQUIREMENT_FOR_GRADUATION
    {
        [Display(Name = "識別碼")]
        public string UNIVERSITY_REQUIREMENT_KEY { get; set; }
        [Display(Name = "修改次數")]
        public int UNIVERSITY_REQUIREMENT_SERIAL_KEY { get; set; }
        [Display(Name = "期數")]
        public string RPT_MST_KEY { get; set; }
        public string YEAR { get; set; }
        public string SEMESTER { get; set; }
        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY { get; set; }
        public string UNIVERSITY_ID { get; set; }
        public string UNIVERSITY_NAME { get; set; }
        [Display(Name = "設有全校性英語能力畢業門檻")]
        public string REQUIRED { get; set; }
        public string ACTIVE { get; set; }
        public string TRX_DATE { get; set; }
        public string TRX_USER_KEY { get; set; }
        public string TRX_USER_SERIAL_KEY { get; set; }

        public ICollection<SBR_DEPARTMENT_REQUIREMENT_FOR_GRADUATION> Department { get; set; }
        public ICollection<ENGLISH_REQUIREMENT_FOR_GRADUATION> EnglishRequirement { get; set; }
    }

    public class ENGLISH_REQUIREMENT_FOR_GRADUATION
    {
        [Display(Name = "識別碼")]
        public string RPT_KEY { get; set; }
        [Display(Name = "修改次數")]
        public int RPT_SERIAL_KEY { get; set; }
        [Display(Name = "全校性/各系資料識別碼")]
        public string REQUIREMENT_KEY { get; set; }
        [Display(Name = "是否畢業")]
        public string GRADUATION { get; set; }
        [Display(Name = "英語檢測名稱")]
        public string EXAMINATION_NAME { get; set; }
        [Display(Name = "等級/分數/通過標準")]
        public string SCORE { get; set; }
        [Display(Name = "是否達CEFB1等級（含以上）")]
        public string TARGET { get; set; }
        [Display(Name = "性別")]
        public string GENDER { get; set; }
        [Display(Name = "人數")]
        public string COUNT { get; set; }
        [Display(Name = "本表是否有資料")]
        public string HAVE_DATA { get; set; }
        public string ACTIVE { get; set; }
        public string TRX_DATE { get; set; }
        public string TRX_USER_KEY { get; set; }
        public string TRX_USER_SERIAL_KEY { get; set; }
    }

    public class SBR_DEPARTMENT_REQUIREMENT_FOR_GRADUATION
    {
        [Display(Name = "識別碼")]
        public string DEPARTMENT_REQUIREMENT_KEY { get; set; }
        [Display(Name = "修改次數")]
        public int DEPARTMENT_REQUIREMENT_SERIAL_KEY { get; set; }
        [Display(Name = "總表識別碼")]
        public string RPT_MST_KEY { get; set; }
        public string YEAR { get; set; }
        public string SEMESTER { get; set; }
        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY { get; set; }
        public string UNIVERSITY_ID { get; set; }
        public string UNIVERSITY_NAME { get; set; }
        [Display(Name = "統計處代碼")]
        public string DEPARTMENT_ID { get; set; }
        [Display(Name = "學系名稱")]
        public string DEPARTMENT_NAME { get; set; }
        [Display(Name = "設有系(學位學程)英語能力畢業門檻")]
        public string REQUIRED { get; set; }
        [Display(Name = "系所類別")]
        public string IS_ENGLSIH_CLASS { get; set; }
        [Display(Name = "學制代碼")]
        public string DEP_DET_ID { get; set; }
        [Display(Name = "本表是否有資料")]
        public string HAVE_DATA { get; set; }
        public string ACTIVE { get; set; }
        public string TRX_DATE { get; set; }
        public string TRX_USER_KEY { get; set; }
        public string TRX_USER_SERIAL_KEY { get; set; }
        public ICollection<ENGLISH_REQUIREMENT_FOR_GRADUATION> EnglishRequirement { get; set; }
    }
}
