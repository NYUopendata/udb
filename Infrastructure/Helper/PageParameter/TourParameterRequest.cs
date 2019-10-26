namespace Infrastructure.Helper.PageParameter
{
    public class TourParameterRequest : ParameterRequest
    {
        public string[] Year { get; set; }

        /// <summary>
        /// 縣市代碼
        /// </summary>
        public string AreaId { get => _AreaId ?? "N"; set => _AreaId = value; }

        private string _AreaId { get; set; }

        /// <summary>
        /// 縣市名稱
        /// </summary>
        public string AreaName { get => _AreaName ?? "N"; set => _AreaName = value; }

        private string _AreaName { get; set; }

        /// <summary>
        /// 學校識別碼
        /// </summary>
        public string UniversityKey { get; set; }

        /// <summary>
        /// 統計處學校代碼
        /// </summary>
        public string UniversityId { get; set; }

        public string[] UniversityList { get; set; }

        /// <summary>
        /// 學校名稱
        /// </summary>
        public string UniversityName { get; set; }

        /// <summary>
        /// 國際標準學科代碼
        /// </summary>
        public string IscedId { get => _IscedId ?? "N"; set => _IscedId = value; }

        private string _IscedId { get; set; }

        /// <summary>
        /// 國際標準學科分類名稱
        /// </summary>
        public string IscedName { get => _IscedName ?? "N"; set => _IscedName = value; }

        private string _IscedName { get; set; }

        /// <summary>
        /// 整合學制代碼
        /// </summary>
        public string EduSystemId { get => _EduSystemId ?? "N"; set => _EduSystemId = value; }

        private string _EduSystemId { get; set; }

        /// <summary>
        /// 整合學制名稱
        /// </summary>
        public string EduSystemName { get => _EduSystemName ?? "N"; set => _EduSystemName = value; }

        private string _EduSystemName { get; set; }
    }
}