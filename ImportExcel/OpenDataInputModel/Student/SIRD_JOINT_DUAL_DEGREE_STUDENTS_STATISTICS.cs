using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel
{
    /// <summary>
    /// 校際選課、輔系、雙主修、學分學程人次明細表
    /// </summary>
    public class SIRD_JOINT_DUAL_DEGREE_STUDENTS_STATISTICS: BaseInputModel
    {
        [Display(Name = "學年度")]
        public string YEAR;
        [Display(Name = "學期")]
        public string SEMESTER;
        [Display(Name = "識別碼")]
        public string JOINT_DUAL_KEY;
        [Display(Name = "修改次數")]
        public int JOINT_DUAL_SERIAL_KEY;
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
        [Display(Name = "合作學校國別(地區)")]
        public string AREA;
        [Display(Name = "合作學校中文名稱")]
        public string COOPERATION_NAME;
        [Display(Name = "合作學校英文名稱")]
        public string COOPERATION_E_NAME;
        [Display(Name = "授予學位")]
        public string DEGREE;
        [Display(Name = "性別")]
        public string GENDER;

        [Display(Name = "本國修讀學生數")]
        public int NATIVE_COUNT;
        [Display(Name = "對方修讀學生數")]
        public int OPPOSITE_COUNT;
        [Display(Name = "對方修讀學生數")]
        public int T_NATIVE_COUNT;
        [Display(Name = "累計對方修讀學生數")]
        public int T_OPPOSITE_COUNT;

        [Display(Name = "本國修讀學生數男")]
        public int NATIVE_MALE_COUNT;
        [Display(Name = "本國修讀學生數女")]
        public int NATIVE_FEMALE_COUNT;
        [Display(Name = "對方修讀學生數男")]
        public int OPPOSITE_MALE_COUNT;
        [Display(Name = "對方修讀學生數女")]
        public int OPPOSITE_FEMALE_COUNT;
        [Display(Name = "累計本國修讀學生數男")]
        public int T_NATIVE_MALE_COUNT;
        [Display(Name = "累計本國修讀學生數女")]
        public int T_NATIVE_FEMALE_COUNT;
        [Display(Name = "累計對方修讀學生數男")]
        public int T_OPPOSITE_MALE_COUNT;
        [Display(Name = "累計對方修讀學生數女")]
        public int T_OPPOSITE_FEMALE_COUNT;
        [Display(Name = "對方學校國別(地區)")]
        public string HAVE_DATA;
    }

    public class SirdJointDualDegreeStudentsInputModel
    {

    }
}
