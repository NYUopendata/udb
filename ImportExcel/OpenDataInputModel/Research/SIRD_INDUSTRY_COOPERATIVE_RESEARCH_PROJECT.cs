using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel
{
    /// <summary>
    /// 學校承接各單位資助「產學合作」計畫經費
    /// </summary>
    public class SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT: BaseInputModel
    {

        public SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT()
        {
            DetailProject = new List<ResearchProject>();
        }

        [Display(Name = "學年度")]
        public string YEAR;
        [Display(Name = "學期")]
        public string SEMESTER;
        [Display(Name = "識別碼")]
        public string RESEARCH_PROJECT_KEY;
        [Display(Name = "修改次數")]
        public int RESEARCH_PROJECT_SERIAL_KEY;
        [Display(Name = "總表識別碼")]
        public string RPT_MST_KEY;
        [Display(Name = "資料來源")]
        public string DATA_SOURCE;
        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID;
        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY;

        public List<ResearchProject> DetailProject;

    }

    public class  ResearchProject
    {
        [Display(Name = "經費項目")]
        public string FUND_CATEGORY;
        [Display(Name = "計畫類型")]
        public string PROJECT_CATEGORY;
        [Display(Name = "金額")]
        public decimal NT;
        


    }
}
