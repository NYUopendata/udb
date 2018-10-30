using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel
{
    public class SIRD_TEACHER_RESEARCH_SPONSOR
    {
        public SIRD_TEACHER_RESEARCH_SPONSOR()
        {
            SponsorList = new List<Sponsor>();
        }


        [Display(Name = "學年度")]
        public string YEAR;
        [Display(Name = "學期")]
        public string SEMESTER;
        [Display(Name = "識別碼")]
        public string RESEARCH_SPONSOR_KEY;
        [Display(Name = "修改次數")]
        public int RESEARCH_SPONSOR_SERIAL_KEY;
        [Display(Name = "資料來源")]
        public string DATA_SOURCE;
        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID;
        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY;
        [Display(Name = "舊制學系代碼")]
        public string DEPARTMENT_ID;
        [Display(Name = "學系代碼")]
        public string ISCED_ID;
        [Display(Name = "學系名稱")]
        public string DEPARTMENT_NAME;
        [Display(Name = "計劃主持人類別")]
        public string DIRECTOR_TYPE;
        public string DIRECTOR;
        [Display(Name = "計畫類別")]
        public string PROJECT_ID;
        [Display(Name = "計畫名稱")]
        public string PROJECT_NAME;

        public List<Sponsor> SponsorList;
    }

    public class Sponsor
    {
        [Display(Name = "資助部門")]
        public string SPONSOR;
        [Display(Name = "金額")]
        public int DOLLAR;
    }
}
