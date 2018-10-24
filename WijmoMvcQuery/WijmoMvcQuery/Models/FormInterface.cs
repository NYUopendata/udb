namespace WijmoMvcQuery.Models
{
    public interface FormAction
    {
        /// <summary>
        /// 資料查詢
        /// </summary>
        /// <param name="PageSize">每頁頁數</param>
        /// <param name="Page">頁碼</param>
        /// <param name="Filter">查詢條件</param>
        void DataFilter(int PageSize, int Page);

        /// <summary>
        /// 分頁
        /// </summary>
        /// <param name="PageSize">每頁頁數</param>
        /// <param name="Page">頁碼</param>
        void DataPager(int PageSize, int Page);

        void SortFilter();

        /// <summary>
        /// 建立下拉式清單
        /// </summary>
        /// <param name="FilterName">查詢條件名稱</param>
        /// <param name="DataType">下拉式選單項目</param>
        void CreateFilter(string Type, string Id, string Name, string FilterName, string DataType);

        void CreateOtherFilter(string Type, string Id, string Name, string FilterName, string Table, string Fliter, string DisplayName, string DisplayValue);

        void CreateQueryFilter(string Type, string Id, string Name, string Key, string Value);

        string EmptyData(string BuildType, string UnivertyType, int YEAR, string UniversityID);

        void InitalExport();
    }
}