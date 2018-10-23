using IP_Web.Domain.Common.ViewModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.System.ViewModel
{
    public class AccountingWebViewModel : BaseViewModel
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public int RPT_SEQ { get; set; }

        [Key]
        [Display(Name = "識別碼")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
		public string WEB_ADDRESS_KEY { get; set; }

		[Display(Name = "資料修改次數")]
		[DataType(DataType.Text)]
		[Required(AllowEmptyStrings = false, ErrorMessage = "資料修改次數為必填欄位")]
		public int WEB_ADDRESS_SERIAL_KEY { get; set; }
		[Display(Name ="年度")]
		public int YEAR { get; set; }	
		[Display(Name ="資料來源")]
		public string DATA_SOURCE { get; set; }
		[Display(Name ="學校識別碼")]
		public string UNIVERSITY_KEY { get; set; }

		[Display(Name = "學校名稱")]
		public string UNIVERSITY_NAME { get; set; }

		[Display(Name = "學校編號")]
		public string UNIVERSITY_ID { get; set; }		

		[Display(Name = "公私立代碼")]
		public string BUILD_TYPE_ID { get; set; }

		[Display(Name = "體制代碼")]
		public string UNIVERSITY_TYPE_ID { get; set; }

		[Display(Name = "網址")]
        public string WEB_ADDRESS { get; set; }
        [Display(Name = "本表是否有資料")]
        public string HAVE_DATA { get; set; }
			   
	}
}
