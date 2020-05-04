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
    public class DownloadLogViewModel : BaseViewModel
    {
		[Key]
		[Display(Name = "識別碼")]
		[RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
		public string DOWNLOAD_LOG_KEY { get; set; }

		public int DOWNLOAD_LOG_SERIAL_KEY { get; set; }
		public string USER_ID { get; set; }
		public string IP_ADR { get; set; }
		public string ACTION { get; set; }
		public string RPT_NAME { get; set; }
		public string SYSTEM_NAME { get; set; }

		public string CONTROLLER_NAME { get; set; }

		public string RPT_CLASS { get; set; }


		public IEnumerable<DownloadLogViewModel> DownloadLogList { get; set; }		

	}
}