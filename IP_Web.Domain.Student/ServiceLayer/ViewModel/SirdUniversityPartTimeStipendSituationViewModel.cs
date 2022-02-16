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
    public class SirdUniversityPartTimeStipendSituationViewModel : AbstractViewModel
    {
        [Display(Name = "學年度")]
        public int YEAR { get; set; }
        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID { get; set; }
        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY { get; set; }
        [Display(Name = "公私立代碼")]
        public string BUILD_TYPE_ID { get; set; }
        [Display(Name = "體制代碼")]
        public string UNIVERSITY_TYPE_ID { get; set; }
        [Display(Name = "設立別")]
        public string BUILD_TYPE_NAME { get; set; }
        [Display(Name = "學校類別")]
        public string UNIVERSITY_TYPE_NAME { get; set; }
        [Display(Name = "學校名稱")]
        public string UNIVERSITY_NAME { get; set; }
        [Display(Name = "有效資料")]
        public string ACTIVE { get; set; }

        [Display(Name = "人數")]
        public int PART_TIME_LEARN_COUNT { get; set; }
        [Display(Name = "金額")]
        public decimal PART_TIME_LEARN_NT { get; set; }
        [Display(Name = "時數")]
        public decimal PART_TIME_LEARN_HOUR { get; set; }

        [Display(Name = "人數")]
        public int PART_TIME_LABOR_COUNT { get; set; }
        [Display(Name = "金額")]
        public decimal PART_TIME_LABOR_NT { get; set; }
        [Display(Name = "時數")]
        public decimal PART_TIME_LABOR_HOUR { get; set; }

        [Display(Name = "人數")]
        public int PART_TIME_APPEND_COUNT { get; set; }
        [Display(Name = "金額")]
        public decimal PART_TIME_APPEND_NT { get; set; }
        [Display(Name = "時數")]
        public decimal PART_TIME_APPEND_HOUR { get; set; }

        [Display(Name = "人數")]
        public int LIFE_LEARN_COUNT { get; set; }
        [Display(Name = "金額")]
        public decimal LIFE_LEARN_NT { get; set; }
        [Display(Name = "時數")]
        public decimal LIFE_LEARN_HOUR { get; set; }

        [Display(Name = "人數")]
        public int LIFE_APPEND_COUNT { get; set; }
        [Display(Name = "金額")]
        public decimal LIFE_APPEND_NT { get; set; }
        [Display(Name = "時數")]
        public decimal LIFE_APPEND_HOUR { get; set; }

        public override bool UseGenerateValues => true;

        public override IEnumerable<object> ManualFlattenValue()
        {
            throw new NotImplementedException();
        }
    }
}
