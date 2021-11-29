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

        [Display(Name = "助學金類別代碼")]
        public string STIPENDS_TYPE_ID { get; set; }
        [Display(Name = "助學金類別")]
        public string STIPENDS_TYPE { get; set; }

        [Display(Name = "助學方式代碼")]
        public string STIPENDS_METHOD_ID { get; set; }
        [Display(Name = "助學方式")]
        public string STIPENDS_METHOD { get; set; }

        [Display(Name = "參與人數")]
        public int PARTICIPANTS { get; set; }
        [Display(Name = "領取金額(單位：元)")]
        public int AMOUNT_RECEIVED { get; set; }
          
        [Display(Name = "服務(工作)時數")]
        public decimal HOUR { get; set; }
     

        public override bool UseGenerateValues => true;

        public override IEnumerable<object> ManualFlattenValue()
        {
            throw new NotImplementedException();
        }
    }
}
