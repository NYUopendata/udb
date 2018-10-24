namespace WijmoMvcQuery.Models
{
    public class FilterCollection
    {
        /// <summary>
        /// model名稱
        /// </summary>
        //[AllowHtml]
        public string QueryForm { get; set; }

        /// <summary>
        /// 每頁筆數
        /// </summary>
        //[AllowHtml]
        public int Pagesize { get; set; }

        /// <summary>
        /// 頁數
        /// </summary>
        //[AllowHtml]
        public int Page { get; set; }

        /// <summary>
        /// 總筆數
        /// </summary>
        //[AllowHtml]
        public int Totalcount { get; set; }

        /// <summary>
        /// 簡易查詢查詢條件
        /// </summary>
        //[MaxLength(10, ErrorMessage = "超出限制字元長度")]
        //[AllowHtml]
        public string QUERYITEM { get; set; }

        /// <summary>
        /// 簡易查詢關鍵字
        /// </summary>

        //[MaxLength(10, ErrorMessage = "超出限制字元長度")]
        //[AllowHtml]
        public string KeyWord { get; set; }

        /// <summary>
        /// 地區識別碼
        /// </summary>
        //[AllowHtml]
        public string Area { get; set; }

        /// <summary>
        /// 學門/學類識別碼
        /// </summary>
        //[AllowHtml]
        //[MaxLength(6, ErrorMessage = "超出限制字元長度")]
        public string DepartmentId { get; set; }

        //[AllowHtml]
        //[MaxLength(4, ErrorMessage = "超出限制字元長度")]
        public string UniversityId { get; set; }

        //[AllowHtml]
        //[MaxLength(12, ErrorMessage = "超出限制字元長度")]
        public string UniversityKey { get; set; }

        //[AllowHtml]
        //[MaxLength(12, ErrorMessage = "超出限制字元長度")]
        public string DepartmentKey { get; set; }

        //[AllowHtml]
        //[MaxLength(2, ErrorMessage = "超出限制字元長度")]
        public string CITY { get; set; }

        //[AllowHtml]
        //[MaxLength(30, ErrorMessage = "超出限制字元長度")]
        public string UNIVERSITY_NAME { get; set; }

        //[AllowHtml]
        //[MaxLength(30, ErrorMessage = "超出限制字元長度")]
        public string COLLEGE_NAME { get; set; }

        //[AllowHtml]
        //[MaxLength(30, ErrorMessage = "超出限制字元長度")]
        public string DEPARTMENT_NAME { get; set; }

        //[AllowHtml]
        //[MaxLength(2, ErrorMessage = "超出限制字元長度")]
        public string LEVEL { get; set; }

        /// <summary>
        /// 公私立
        /// </summary>
        //[AllowHtml]
        //[MaxLength(8, ErrorMessage = "超出限制字元長度")]
        public string[] BUILD_TYPE { get; set; }

        /// <summary>
        /// 體制
        /// </summary>
        //[AllowHtml]
        //[MaxLength(8, ErrorMessage = "超出限制字元長度")]
        public string[] UNIVERSITY_TYPE { get; set; }

        /// <summary>
        /// 學校
        /// </summary>
        //[AllowHtml]
        //[MaxLength(30, ErrorMessage = "超出限制字元長度")]
        public string[] UNIVERSITY { get; set; }

        /// <summary>
        /// 學類
        /// </summary>
        //[AllowHtml]
        //[MaxLength(6, ErrorMessage = "超出限制字元長度")]
        public string[] DEP_CODE { get; set; }

        /// <summary>
        /// 專兼任
        /// </summary>
        //[AllowHtml]
        //[MaxLength(6, ErrorMessage = "超出限制字元長度")]
        public string[] WORK_TYPE { get; set; }

        /// <summary>
        /// 聘書職級
        /// </summary>
        //[AllowHtml]
        //[MaxLength(6, ErrorMessage = "超出限制字元長度")]
        public string[] RANK { get; set; }

        /// <summary>
        /// 教師姓名
        /// </summary>
        //[AllowHtml]
        //[MaxLength(40, ErrorMessage = "超出限制字元長度")]
        public string TeacherName { get; set; }
    }
}