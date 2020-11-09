using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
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
            _DetailProject = new List<ResearchProject>();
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
        public string UniversityName { get; set; }
        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY;

        public IReadOnlyCollection<ResearchProject> DetailProject => _DetailProject.AsReadOnly();

        private List<ResearchProject> _DetailProject { get; set; }

        public void AddProjectDetail(string headerName, string value)
        {
            if(!_DetailProject.Any(x=>x.FundCategroy==headerName))
            {
                decimal dollar = 0;
                dollar = decimal.Parse(value, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign);
                _DetailProject.Add(new ResearchProject(headerName, Math.Round(dollar, 0, MidpointRounding.AwayFromZero)));
            }
        }

    }

    public class  ResearchProject
    {
        [Display(Name = "經費項目")]
        public string FundCategroy { get; set; }
        private string _FundCategoryId { get; set; }
        public string FundCategoryId { get {
                string fundCategoryId = string.Empty;
                if (FundCategroy.Contains("全校總經費"))
                    fundCategoryId = "T";
                if (FundCategroy.Contains("政府部門"))
                    fundCategoryId = "G";
                if (FundCategroy.Contains("企業部門"))
                    fundCategoryId = "E";
                if (FundCategroy.Contains("其他單位"))
                    fundCategoryId = "O";
                return fundCategoryId;
            } }
        public string ProjectCategoryId { get {
                string projectCategory = string.Empty;
                if (FundCategroy.Contains("全校總經費"))
                    projectCategory = "N";
                if (FundCategroy.Contains("產學合作計畫"))
                    projectCategory = "A";
                if (FundCategroy.Contains("產學合作基礎/環境建構之補助計畫"))
                    projectCategory = "B";
                if (FundCategroy.Contains("學術研究計畫"))
                    projectCategory = "C";
                if (FundCategroy.Contains("委訓計畫"))
                    projectCategory = "D";
                if (FundCategroy.Contains("其他計畫"))
                    projectCategory = "E1";
                return projectCategory;
            } }
        [Display(Name = "金額")]
        public decimal NT;

        public ResearchProject(string headerName, decimal dollar) =>(FundCategroy, NT)=(headerName, dollar);
    }
}
