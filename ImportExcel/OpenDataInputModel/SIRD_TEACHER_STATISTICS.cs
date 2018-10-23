using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel
{
    /// <summary>
    /// 專兼任教師
    /// </summary>
    public class SIRD_TEACHER_STATISTICS: BaseInputModel
    {
        [Display(Name = "學年度")]
        public string YEAR;
        [Display(Name = "學期")]
        public string SEMESTER;
        [Display(Name = "識別碼")]
        public string TEACHER_KEY;
        [Display(Name = "修改次數")]
        public int TEACHER_SERIAL_KEY;
        [Display(Name = "總表識別碼")]
        public string RPT_MST_KEY;
        [Display(Name = "資料來源")]
        public string DATA_SOURCE;
        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID;
        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY;
        [Display(Name = "來源資料庫教師流水號")]
        public string EXTERNAL_TEACHER_ID;
        /// <summary>
        /// 姓名
        /// </summary>
        [Display(Name = "姓名")]
        public string NAME;
        [Display(Name = "性別")]
        public string GENDER;
        [Display(Name = "出生年月日")]
        public string BIRTH_DATE;
        [Display(Name = "國籍/地區")]
        public string NATION;
        [Display(Name = "專兼任")]
        public string POSITION;
        [Display(Name = "國際標準學科分類識別碼")]
        public string ISCED_ID;
        [Display(Name = "資料庫學系識別碼")]
        public string EXTERNAL_DEPARTMENT_ID;
        [Display(Name = "主聘系所代碼")]
        public string HOST_HIRES_ID;
        [Display(Name = "主聘系所名稱")]
        public string HOST_HIRES;
        [Display(Name = "合聘系所代碼")]
        public string GATHERS_HIRES_ID;
        [Display(Name = "合聘單位")]
        public string GATHERS_HIRES;
        [Display(Name = "教師分類")]
        public string TEACHER_KIND;
        [Display(Name = "教學屬性")]
        public string SUBJECT_CLASSIFICATION;
        [Display(Name = "聘書職級")]
        public string CONTRACT_RANK;
        [Display(Name = "聘書字號")]
        public string CONTRACT_ID;
        [Display(Name = "編制外/編制內")]
        public string IN_OUT;
        [Display(Name = "借調")]
        public string TEMPORARILY;
        [Display(Name = "最高學歷學校")]
        public string HIGHEST_BACKGROUND;
        [Display(Name = "最高學歷學系")]
        public string HIGHEST_DEPARTMENT;
        [Display(Name = "最高學位")]
        public string HIGHEST_DEGREE;

        [Display(Name = "每周授課時數")]
        public string CLASS_HOUR;
        [Display(Name = "是否支領彈性薪資")]
        public string ELASTICITY_PAY;
        [Display(Name = "任職狀態")]
        public string STATUS;
        [Display(Name = "兼任教師聘任情形")]
        public string ADJUNT_TEACHER_APPOINTMENT_STATUS;
        [Display(Name = "主要授課語言別")]
        public string LANGUAGE_OF_TEACHING;

        [Display(Name = "教師資格")]
        public string QUALIFY;
        [Display(Name = "是否列於薪資帳冊")]
        public string IS_BOOK;
        [Display(Name = "專任教師是否擔任產學合作計畫或委訓計畫主持人")]
        public string IS_MANAGER;
        [Display(Name = "證書職級")]
        public string EDU_RANK;
       [Display(Name = "專任教師是否僅授課(任教)於進修學制系所")]
        public string ONLY_TEACHING_DCE;
        [Display(Name = "是否第1次擔任專任助理教授者")]
        public string FIRST_FULL_A;
        [Display(Name = "是否具本職")]
        public string HAVE_PERMANENT_JOB;
        [Display(Name = "專任教師是否為原住民籍")]
        public string IS_NATIVE;
        [Display(Name = "本表是否有資料")]
        public string HAVE_DATA;
    }
}
