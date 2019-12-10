using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel
{
    /// <summary>
    /// 大專校院境外學位生數
    /// </summary>
    public class STAT_FOREIGN_STUDENT_STATISTICS : BaseInputModel
    {
        public STAT_FOREIGN_STUDENT_STATISTICS()
        {
            DetialStudentList = new List<StatStudent>();
        }

        [Display(Name = "學年度")]
        public string YEAR;

        [Display(Name = "學期")]
        public string SEMESTER;

        [Display(Name = "識別碼")]
        public string FOREIGN_STUDENT_KEY;

        [Display(Name = "修改次數")]
        public int FOREIGN_STUDENT_SERIAL_KEY;

        [Display(Name = "總表識別碼")]
        public string RPT_MST_KEY;

        [Display(Name = "資料來源")]
        public string DATA_SOURCE;

        [Display(Name = "資料分類")]
        public string DATA_TYPE;

        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID;

        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY;

        [Display(Name = "學系代碼")]
        public string DEPARTMENT_ID;

        [Display(Name = "學系名稱")]
        public string DEPARTMENT_NAME;

        [Display(Name = "等級別")]
        public string LEVEL;

        [Display(Name = "日夜別")]
        public string DNS;

        [Display(Name = "身份類別")]
        public string IDENTITY_STATUS;

        [Display(Name = "國別代碼")]
        public string NATION;

        [Display(Name = "國別/區域名稱")]
        public string AREA_NAME;

        [Display(Name = "就學辦法")]
        public string ADMISSION;

        [Display(Name = "班次")]
        public string CLASS;

        [Display(Name = "日間學制境外學位生比例")]
        public decimal FOREIGN_PERCENT;

        public List<StatStudent> DetialStudentList { get; set; }
    }

    public abstract class OutlandStudentStatistics
    {
        public string Version { get; set; }
    }
}