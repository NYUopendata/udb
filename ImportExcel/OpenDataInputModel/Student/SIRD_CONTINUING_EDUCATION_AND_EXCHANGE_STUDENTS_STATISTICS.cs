using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel
{
    //本國學生出國進修、交流明細表
    public class SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS: BaseInputModel
    {
        [Display(Name = "識別碼")]
        public string YEAR;
        [Display(Name = "識別碼")]
        public string SEMESTER;
        [Display(Name = "識別碼")]
        public string EXCHANGE_STUDENTS_KEY;
        [Display(Name = "修改次數")]
        public int EXCHANGE_STUDENTS_SERIAL_KEY;
        [Display(Name = "總表識別碼")]
        public string RPT_MST_KEY;
        [Display(Name = "資料來源")]
        public string DATA_SOURCE;
        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID;
        
        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY;
        [Display(Name = "學院名稱")]
        public string COLLEGE_NAME;
        [Display(Name = "國際標準學科分類識別碼")]
        public string ISCED_ID;
        [Display(Name = "資料庫學系識別碼")]
        public string EXTERNAL_DEPARTMENT_ID;
        [Display(Name = "學系代碼")]
        public string DEPARTMENT_ID;
        [Display(Name = "學系名稱")]
        public string DEPARTMENT_NAME;
        [Display(Name = "學制代碼")]
        public string SYSTEM_ID;
        [Display(Name = "國別")]
        public string NATION;
        [Display(Name = "對方學校(機構)中文名稱")]
        public string COOPERATION_NAME;
        [Display(Name = "對方學校(機構)英文名稱")]
        public string COOPERATION_E_NAME;
        [Display(Name = "進修、交流期間")]
        public string DATE_TYPE;
        [Display(Name = "就讀華語中心")]
        public string LEARN_CHINESE;
        [Display(Name = "性別")]
        public string GENDER;
        [Display(Name = "人次")]
        public int COUNT;
        [Display(Name = "出國進修、交流人數男")]
        public int MALE_COUNT;
        [Display(Name = "出國進修、交流人數女")]
        public int FEMALE_COUNT;
        [Display(Name = "本表是否有資料")]
        public string HAVE_DATA;
    }
}
