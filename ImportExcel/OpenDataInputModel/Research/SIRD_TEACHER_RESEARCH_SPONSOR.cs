using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel
{
    public class SIRD_TEACHER_RESEARCH_SPONSOR
    {
        public SIRD_TEACHER_RESEARCH_SPONSOR()
        {
            _sponsors = new List<Sponsor>();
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
        public string UniversityName { get; set; }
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

        public IReadOnlyCollection<Sponsor> SponsorList => _sponsors.AsReadOnly();

        private List<Sponsor> _sponsors { get; set; }

        public void AddSponsor(string headerName,string value)
        {
            if(!_sponsors.Any(x=>x.SPONSOR== headerName))
            {
                int dollar = int.Parse(value, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign);
                _sponsors.Add(new Sponsor(headerName, dollar));
            }
        }
    }

    public class Sponsor
    {
        [Display(Name = "資助部門")]
        public string SPONSOR { get;}
        public string SponsorId { get {
                string sponsorId = string.Empty;
            switch(SPONSOR)
                {
                    case "教育部":
                        sponsorId = "G1";
                        break;
                    case "科技部":
                        sponsorId = "G2";
                        break;
                    case "經濟部":
                        sponsorId = "G3";
                        break;
                    case "勞動部":
                        sponsorId = "G4";
                        break;
                    case "農委會":
                        sponsorId = "G5";
                        break;
                    case "其他政府部門":
                        sponsorId = "G6";
                        break;
                    case "企業資助金額(B)":
                        sponsorId = "E";
                        break;
                    case "其他單位資助金額(C)":
                        sponsorId = "O";
                        break;
                    case "學校自籌金額(D)":
                        sponsorId = "S";
                        break;
                    default:
                        break;
                }
                return sponsorId;
            } }
        [Display(Name = "金額")]
        public int DOLLAR;

        public Sponsor(string headerName, int dollar) => (SPONSOR, DOLLAR) = (headerName, dollar);
    }
}
