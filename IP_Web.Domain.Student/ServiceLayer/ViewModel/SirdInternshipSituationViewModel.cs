using IP_Web.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Student.ServiceLayer.ViewModel
{
    public class SirdInternshipSituationViewModel : AbstractViewModel
    {
        [Display(Name = "學年度")]
        public int YEAR { get; set; }
        [Display(Name = "公私立代碼")]
        public string BUILD_TYPE_ID { get; set; }
        [Display(Name = "體制代碼")]
        public string UNIVERSITY_TYPE_ID { get; set; }
        [Display(Name = "學校類別")]
        public string UNIVERSITY_TYPE_NAME { get; set; }

        [Display(Name = "設立別")]
        public string BUILD_TYPE_NAME { get; set; }
        [Display(Name = "學校統計處代碼")]
        public string UNIVERSITY_ID { get; set; }
        [Display(Name = "學校名稱")]
        public string UNIVERSITY_NAME { get; set; }


        [Display(Name = "系所代碼")]
        public string ISCED_ID { get; set; }
        [Display(Name = "系所名稱")]
        public string DEPARTMENT_NAME { get; set; }
        [Display(Name = "學制代碼")]
        public string HEIP_SYSTEM_ID { get; set; }

        [Display(Name = "學制班別")]
        public string HEIP_SYSTEM_NAME { get; set; }
        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY { get; set; }



        [Display(Name = "男")]
        public int winder_internship_male { get; set; }
        [Display(Name = "女")]
        public int winder_internship_female { get; set; }
        [Display(Name = "總時數")]
        public decimal winder_internship_hours { get; set; }

        [Display(Name = "男")]
        public int summer_internship_male { get; set; }
        [Display(Name = "女")]
        public int summer_internship_female { get; set; }
        [Display(Name = "總時數")]
        public decimal summer_internship_hours { get; set; }

        [Display(Name = "男")]
        public int semester_internship_male { get; set; }
        [Display(Name = "女")]
        public int semester_internship_female { get; set; }
        [Display(Name = "總時數")]
        public decimal semester_internship_hours { get; set; }

        [Display(Name = "男")]
        public int in_semester_internship_male { get; set; }
        [Display(Name = "女")]
        public int in_semester_internship_female { get; set; }
        [Display(Name = "總時數")]
        public decimal in_semester_internship_hours { get; set; }


        [Display(Name = "男")]
        public int year_internship_male { get; set; }

        [Display(Name = "女")]
        public int year_internship_female { get; set; }
        [Display(Name = "總時數")]
        public decimal year_internship_hours { get; set; }



        [Display(Name = "有效資料")]
        public string ACTIVE { get; set; }
        [Display(Name = "排序")]
        public int seq { get; set; }


        public override bool UseGenerateValues => true;

        public override IEnumerable<object> ManualFlattenValue()
        {
            throw new NotImplementedException();
        }
    }
}
