using IP_Web.Service.ReportBase.Specifications;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Finance.ServiceLayer.ViewModel
{
    public class AccountingPrivateCashFlowsStatementViewModel : IHasUniversityId
    {
        [Display(Name = "學年度")]
        public int YEAR { get; set; }

        [Display(Name = "計算年度")]
        public string YEAR_TYPE { get; set; }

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

        [DisplayFormat(DataFormatString = "{0:#,0}")]
        [Display(Name = "可用資金(千元)")]
        public decimal AVAILABLE_FUNDS { get; set; }

        [DisplayFormat(DataFormatString = "{0:#,0}")]
        [Display(Name = "業務活動之淨現金流入(出)")]
        public decimal BUSINESS { get; set; }

        [DisplayFormat(DataFormatString = "{0:#,0}")]
        [Display(Name = "投資活動之淨現金流入(出)")]
        public decimal INVESTMENT { get; set; }

        [DisplayFormat(DataFormatString = "{0:#,0}")]
        [Display(Name = "融資活動之淨現金流入(出)")]
        public decimal FINANCING { get; set; }

        [DisplayFormat(DataFormatString = "{0:#,0}")]
        [Display(Name = "匯率變動影響數(107新增)")]
        public string REMITTANCE_SPREAD { get; set; }

        //[DisplayFormat(DataFormatString = "{0:0,0}")]
        [DisplayFormat(DataFormatString = "{0:#,0}")]
        [Display(Name = "小計")]
        public decimal TOTAL { get; set; }

        [Display(Name = "有效資料")]
        public string ACTIVE { get; set; }
    }
}