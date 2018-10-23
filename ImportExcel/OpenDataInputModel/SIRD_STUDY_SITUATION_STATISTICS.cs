using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel
{
    /// <summary>
    /// 校際選課、輔系、雙主修、學分學程人次明細表(3、10月)
    /// </summary>
    public class SIRD_STUDY_SITUATION_STATISTICS: BaseInputModel
    {
        [Display(Name = "學年度")]
        public string YEAR;
        [Display(Name = "學期")]
        public string SEMESTER;
        [Display(Name = "識別碼")]
        public string STUDY_SITUATION_KEY;
        [Display(Name = "修改次數")]
        public int STUDY_SITUATION_SERIAL_KEY;
        [Display(Name = "總表識別碼")]
        public string RPT_MST_KEY;
        [Display(Name = "資料來源")]
        public string DATA_SOURCE;
        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID;
        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY;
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
        [Display(Name = "修習類別")]
        public string STUDEY_KIND;
        [Display(Name = "性別")]
        public string GENDER;
        [Display(Name = "人次")]
        public int COUNT;
        
        [Display(Name = "校際選課人次")]
        public int INTERSCHOLASTIC_COUNT;
        [Display(Name = "輔系人次")]
        public int MINOR_COUNT;
        [Display(Name = "雙主修人次")]
        public int DOUBLE_MAJOR_COUNT;
        [Display(Name = "學分學程人次")]
        public int COURES_COUNT;
        [Display(Name = "本表是否有資料")]
        public string HAVE_DATA;
    }
}
