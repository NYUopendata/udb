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
    public class SirdUniversityAdjunctAssistantPaymentAmountViewModel : AbstractViewModel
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

        [Display(Name = "工作月數代碼")]
        public int MONTH_NUMBER { get; set; }

        [Display(Name = "工作月數")]
        public string MONTH { get; set; }

        [Display(Name = "月領3,000元以下")]
        public int AWARD_COLLAR_3K { get; set; }

        [Display(Name = "月領3,001~6,000元以下")]
        public int AWARD_COLLAR_6K { get; set; }
        [Display(Name = "月領6,001~9,000元以下")]
        public int AWARD_COLLAR_9K { get; set; }
          
        [Display(Name = "月領9,001~基本工資一半以下")]
        public int AWARD_COLLAR_9K_A_HALF { get; set; }
        
        [Display(Name = "月領基本工資一半以上~未達基本工資以下")]
        public int AWARD_COLLAR_BASE_A_HALF { get; set; }

        [Display(Name = "月領基本工資以上")]
        public int AWARD_COLLAR_BASE { get; set; }

        [Display(Name = "月領3,000元以下")]
        public int LABOR_COLLAR_3K { get; set; }       
        [Display(Name = "月領3,001~6,000元以下")]
        public int LABOR_COLLAR_6K { get; set; }
        [Display(Name = "月領6,001~9,000元以下")]
        public int LABOR_COLLAR_9K { get; set; }

        [Display(Name = "月領9,001~基本工資一半以下")]
        public int LABOR_COLLAR_9K_A_HALF { get; set; }
        [Display(Name = "月領基本工資一半以上~未達基本工資以下")]
        public int LABOR_COLLAR_BASE_A_HALF { get; set; }
        [Display(Name = "月領基本工資以上")]
        public int LABOR_COLLAR_BASE { get; set; }

        public override bool UseGenerateValues => true;

        public override IEnumerable<object> ManualFlattenValue()
        {
            throw new NotImplementedException();
        }
    }
}
