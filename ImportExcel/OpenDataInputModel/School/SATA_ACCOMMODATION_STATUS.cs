using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel
{
    /// <summary>
    /// 統計處大專校院學校提供一年級學生住宿人數及其比例
    /// </summary>
    public class STAT_ACCOMMODATION_STATUS : BaseInputModel
    {
        [Display(Name = "學年度")]
        public string YEAR;

        [Display(Name = "學期")]
        public string SEMESTER;

        [Display(Name = "識別碼")]
        public string ACCOMMODATION_KEY;

        [Display(Name = "修改次數")]
        public int ACCOMMODATION_SERIAL_KEY;

        [Display(Name = "總表識別碼")]
        public string RPT_MST_KEY;

        [Display(Name = "資料來源")]
        public string DATA_SOURCE;

        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID;

        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY;

        [Display(Name = "縣市別代碼")]
        public string COUNTY_ID;

        [Display(Name = "年級")]
        public string GRADE;

        [Display(Name = "一年級學生申請學校宿舍人數")]
        public int NUMBER_OF_APPLICANTS;

        [Display(Name = "自有宿舍住宿人數男")]
        public int OWNERS_RESIDENCE_MALE;

        [Display(Name = "自有宿舍住宿人數女")]
        public int OWNERS_RESIDENCE_FEMALE;

        [Display(Name = "學校租賃宿舍住宿人數男")]
        public int RENT_RESIDENCE_MALE;

        [Display(Name = "學校租賃宿舍住宿人數女")]
        public int RENT_RESIDENCE_FEMALE;

        [Display(Name = "校外住宿人數男")]
        public int OUTSIDE_RESIDENCE_MALE;

        [Display(Name = "校外住宿人數女")]
        public int OUTSIDE_RESIDENCE_FEMALE;

        [Display(Name = "學校提供一年級學生住宿之比例")]
        public decimal RESIDENCE_PERCENT;
    }
}