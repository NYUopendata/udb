using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OpenData.Models.ViewModel
{
	/// <summary>
	///  DetailReportList
	/// </summary>
	public class DetailReportListViewModel
	{
		public string RptType { get; set; }
		public string partialReportListPage { get; set; }

		public IEnumerable<ReportViewModel> ReportList { get; set; }

		//public List<ReportViewModel> ReportList { get; set; }

	}


	public class ReportViewModel
	{
		public string REPORT_GROUP_KEY { get; set; }
		public string GROUP_ID { get; set; }
		public string GROUP_NAME { get; set; }
		public string REPORT_ID { get; set; }
		public string REPORT_NAME { get; set; }
		public string COLLECTION_TIME { get; set; }
		public string DEPLAY_ON_OPENDATA { get; set; }
		public string LINE_WRAP { get; set; }
		public string DATA_YEAR { get; set; }
		public string DATA_UN_UPDATE { get; set; }
	}
}