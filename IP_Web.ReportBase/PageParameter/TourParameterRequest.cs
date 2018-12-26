using IP_Web.ReportBase.DataRequest;

namespace IP_Web.ReportBase.PageParameter
{
    public class TourParameterRequest : ParameterRequest
    {
        public string[] Year { get; set; }

        /// <summary>
        /// 縣市代碼
        /// </summary>
        public string AreaId { get; set; }

        /// <summary>
        /// 縣市名稱
        /// </summary>
        public string AreaName { get; set; }

        /// <summary>
        /// 學校識別碼
        /// </summary>
        public string UniversityKey { get; set; }

        /// <summary>
        /// 統計處學校代碼
        /// </summary>
        public string UniversityId { get; set; }

        /// <summary>
        /// 學校名稱
        /// </summary>
        public string UniversityName { get; set; }

        /// <summary>
        /// 國際標準學科代碼
        /// </summary>
        public string IscedId { get; set; }

        /// <summary>
        /// 國際標準學科分類名稱
        /// </summary>
        public string IscedName { get; set; }

        /// <summary>
        /// 整合學制代碼
        /// </summary>
        public string EduSystemId { get; set; }

        /// <summary>
        /// 整合學制名稱
        /// </summary>
        public string EduSystemName { get; set; }
    }
}