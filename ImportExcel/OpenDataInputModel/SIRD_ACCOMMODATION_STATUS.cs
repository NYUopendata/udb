using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel
{
    //學校學生住宿狀況表
    public class SIRD_ACCOMMODATION_STATUS: BaseInputModel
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
        [Display(Name = "宿舍分類")]
        public string DORMITORY_TYPE;
        [Display(Name = "學生類別")]
        public string RESIDENT_IDENTIFICATION;
        [Display(Name = "性別")]
        public string GENDER;
        [Display(Name = "人數")]
        public int COUNT;
        [Display(Name = "申請學校宿舍人數(男)")]
        public int A_MALE_COUNT;
        [Display(Name = "申請學校宿舍人數(女)")]
        public int A_FEMALE_COUNT;
        [Display(Name = "學校自有宿舍住宿人數(男)")]
        public int B_MALE_COUNT;
        [Display(Name = "學校自有宿舍住宿人數(女)")]
        public int B_FEMALE_COUNT;
        [Display(Name = "學校租賃宿舍住宿人數(男)")]
        public int C_MALE_COUNT;
        [Display(Name = "學校租賃宿舍住宿人數(女)")]
        public int C_FEMALE_COUNT;
        [Display(Name = "校外租屋學生數(男)")]
        public int D_MALE_COUNT;
        [Display(Name = "校外租屋學生數(女)")]
        public int D_FEMALE_COUNT;
    }
}
