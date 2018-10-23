namespace IP_Web.Models
{
    public static class DBParameterChar
    {
        private static string paramChar = "@";
        private static string sysDateTimeString = "SELECT REPLACE(CONVERT(varchar, GETDATE(), 120), '-', '/')";
        private static string plusChar = "+";
        private static string fromdual = "";

        /// <summary>資料庫類型
        ///
        /// </summary>
        public static string DBType
        {
            get { return "MSSQL"; }
        }

        /// <summary>
        /// 取得MSSQL SUBSTRING的字串
        /// </summary>
        public static string SubChar
        {
            get { return "SUBSTRING"; }
        }

        /// <summary>
        /// 取得MSSQL的字串連接符號
        /// </summary>
        public static string PlusChar
        {
            get { return DBParameterChar.plusChar; }
        }

        /// <summary>
        /// 取得SQL取SysDateTime的欄位語法(不含Select .... from)
        /// </summary>
        public static string SysDateTimeString
        {
            get { return DBParameterChar.sysDateTimeString; }
        }

        /// <summary>
        /// 取得MSSQL DBParameter的字元
        /// </summary>
        public static string ParamChar
        {
            get { return DBParameterChar.paramChar; }
        }

        /// <summary>取得MSSQL 使用Case When 時結尾 補助詞
        ///
        /// </summary>
        public static string FromDual
        {
            get { return DBParameterChar.fromdual; }
        }

        /// <summary>DB系統中紀錄table欄位資料的系統table
        ///
        /// </summary>
        public static string SavedTableDataTableName
        {
            get { return "COL"; }
        }

        /// <summary>DB系統table資料中，儲存table名稱的欄位
        ///
        /// </summary>
        public static string SavedTableDataColumnTableName
        {
            get { return "TNAME"; }
        }

        /// <summary>DB系統table資料中，儲存column名稱的欄位
        ///
        /// </summary>
        public static string SavedTableDataColumnColumnName
        {
            get { return "CNAME"; }
        }

        /// <summary>
        /// 資料庫函數，將 NULL 取代成指定值的函數，T-SQL 為 ISNULL
        /// </summary>
        public static string DBNullReplace
        {
            get { return "ISNULL"; }
        }

        /// <summary>
        /// 資料庫函數，將資料表中的欄位資訊抓出來的SQL語法
        /// </summary>
        /// <param name="TableName">欲取得欄位資訊的資料表</param>
        /// <returns>SQL語法(欄位 COLUMN_NAME,NULLABLE,DATA_TYPE,DATA_LENGTH)</returns>
        public static string GetColInfo(string TableName)
        {
            string sql = @"Select COLUMN_NAME
    ,CASE IS_NULLABLE WHEN 'YES' THEN 'Y' ELSE 'N' END NULLABLE
    ,CASE DATA_TYPE WHEN 'varchar' THEN 'string'
                    WHEN 'NUMERIC' THEN 'number'
                    ELSE '' END DATA_TYPE
    ,CHARACTER_MAXIMUM_LENGTH 'DATA_LENGTH'
FROM Information_Schema.Columns
WHERE TABLE_NAME ='{0}'";
            sql = string.Format(sql, TableName);
            return sql;
        }

        /// <summary>資料庫函數 ,數值轉字串
        ///
        /// </summary>
        /// <param name="Value"></param>
        /// <returns></returns>
        public static string ToChar(string Value)
        {
            return string.Format("CONVERT(VARCHAR,{0})", Value);
        }

        /// <summary>
        /// 例外狀況物件Exception的名稱
        /// </summary>
        public static string ExceptionName
        {
            get { return "SqlException"; }
        }
    }
}