using System;
using System.Collections.Generic;
using System.Web;
using System.Data;
using System.Text;
using System.IO;
using System.Data.Common;
using System.Configuration;
namespace ImportExcel
{
    public class ConnDB
    {
        private DbConnection dbConnection = null;
        public string strConnectionString;
        //db 元件提供者，用來判斷使用的是oledb或是sql
        public string strDataProviderName;
        private DbProviderFactory dbProviderFactory = null;

        //private int GetCommandTimeOut()
        //{
        //    return EssentialConfig.DBCommandTimeOut;
        //}
        private string GetConnectionSTRByName(string dsn)
        {
            return ConfigurationManager.ConnectionStrings[dsn].ConnectionString;
        }
        private string GetProviderNameByName(string dsn)
        {
            return ConfigurationManager.ConnectionStrings[dsn].ProviderName;
        }

        /// <summary>
        /// 建構式多載，傳遞指定的連線參數
        /// </summary>
        public ConnDB()
        {
            try
            {
                initConn();
                StartConnDB();
                //GetSysDateTime();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public ConnDB(string connKey)
        {
            try
            {
                initConn(connKey);
                StartConnDB();
                //GetSysDateTime();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public ConnDB(string connStr, string prodName)
        {
            try
            {
                initConn(connStr, prodName);
                StartConnDB();
                //GetSysDateTime();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void StartConnDB()
        {
            dbProviderFactory = DbProviderFactories.GetFactory(strDataProviderName);
            dbConnection = dbProviderFactory.CreateConnection();
            dbConnection.ConnectionString = strConnectionString;
        }

        /// <summary>
        /// 涵式多載，傳遞建立連線的字串進來
        /// </summary>
        private void initConn()
        {
            strConnectionString = GetConnectionSTRByName(ConfigurationManager.AppSettings["DefaultConnectionStringName"]);
            strDataProviderName = GetProviderNameByName(ConfigurationManager.AppSettings["DefaultConnectionStringName"]);
        }

        private void initConn(string connKey)
        {
            strConnectionString = GetConnectionSTRByName(connKey);
            strDataProviderName = GetProviderNameByName(connKey);
        }

        private void initConn(string connStr, string prodName)
        {
            strConnectionString = connStr;
            strDataProviderName = prodName;
        }

        #region GetDataReader
        public DataTable GetDataReader(string sql, string name)
        {
            try
            {
                dbConnection.Open();
                DbCommand dbCommand = dbProviderFactory.CreateCommand();
                dbCommand.Connection = dbConnection;
                dbCommand.CommandText = sql;
                //dbCommand.CommandTimeout = GetCommandTimeOut();
                DbDataReader DataReader = dbCommand.ExecuteReader(CommandBehavior.CloseConnection);
                DataTable dt = new DataTable(name);
                dt.Load(DataReader);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                dbConnection.Close();
            }
        }
        #endregion

        #region GetDataSet
        /// <summary>
        /// 由sql 指令取得所要的dataset 
        /// </summary>
        /// <param name="sql">傳入sql的查詢select語法</param>
        /// <param name="name">此語法命名</param>
        /// <returns></returns>
        public DataSet GetDataSet(string sql, string name)
        {
            //TraceLog.Write("SAPServer.GetDataSet[" + sql + "," + name + "]", LogCategory.Trace); 寫LOG
            //if (dbConnection == null)
            //{
            //    throw new Error("Connection is null", "999");
            //}
            try
            {
                DbCommand dbCommand = dbProviderFactory.CreateCommand();
                
                dbCommand.Connection = dbConnection;
                DbDataAdapter dbDataAdapter = dbProviderFactory.CreateDataAdapter();
                dbCommand.CommandText = sql;
                //dbCommand.CommandTimeout = GetCommandTimeOut();
                dbDataAdapter.SelectCommand = dbCommand;
                DataSet ds = new DataSet();

                if (name == "")
                {
                    dbDataAdapter.Fill(ds);
                }
                else
                {
                    dbDataAdapter.Fill(ds, name);
                }

                //ds.ExtendedProperties.Add("CreateDate", ExtendTableFactory.ExtendCreateDate);
                return ds;

            }
            catch (Exception ex)
            {
                throw ex;
                //return null;
            }
        }
        /// <summary>
        /// 取得dataset
        /// </summary>
        /// <param name="sql">傳入sql的查詢select語法</param>
        /// <param name="name">此語法命名</param>
        /// <param name="act">其它相關項目所要的資料</param>
        /// <returns></returns>
        public DataSet GetDataSet(string sql, string name, MissingSchemaAction act)
        {
            //if (dbConnection == null)
            //{
            //    throw new Error("Connection is null", "999");
            //}
            try
            {
                DbCommand dbCommand = dbProviderFactory.CreateCommand();
                dbCommand.Connection = dbConnection;
                DbDataAdapter dbDataAdapter = dbProviderFactory.CreateDataAdapter();
                dbCommand.CommandText = sql;
                //dbCommand.CommandTimeout = GetCommandTimeOut();
                dbDataAdapter.SelectCommand = dbCommand;
                dbDataAdapter.MissingSchemaAction = act;
                DataSet ds = new DataSet();

                if (name == "")
                {
                    dbDataAdapter.Fill(ds);
                }
                else
                {
                    dbDataAdapter.Fill(ds, name);
                }
                //ds.ExtendedProperties.Add("CreateDate", ExtendTableFactory.ExtendCreateDate);
                return ds;
            }
            catch (Exception ex)
            {
                //TraceLog.Write(ex.Message, LogCategory.Error, LogPriority.High, "MESDB_GetDataSet(" + sql + "," + name + "," + act.ToString() + ")");
                throw ex;
                //return null;
            }
        }

        /// <summary>
        /// 由sql 指令取得所要的dataset 
        /// </summary>
        /// <param name="sql">傳入sql的查詢select語法</param>
        /// <returns>DataSet</returns>
        public DataSet GetDataSet(string sql)
        {
            return GetDataSet(sql, "");
        }

        /// <summary>
        /// 由sql 指令取得所要的dataset 
        /// </summary>
        /// <param name="sqlList">傳入sql的查詢select語法,多句</param>
        /// <returns>DataSet</returns>
        public DataSet GetDataSetbyListString(List<string> sqlList)
        {
            try
            {
                string sSql = "";
                DataSet ds = new DataSet();
                for (int i = 0; i < sqlList.Count; i++)
                {
                    sSql = sqlList[i].ToString();
                    ds.Tables.Add(this.GetDataTable(sqlList[i], i.ToString()));
                }
                //ds.ExtendedProperties.Add("CreateDate", ExtendTableFactory.ExtendCreateDate);
                return ds;
            }
            catch (Exception ex)
            {
                //TraceLog.Write(ex.Message, LogCategory.Error, LogPriority.High, "MESDB_GetDataSetbyListString(sqlList)");
                return null;
            }

        }

        #endregion

        #region GetDataTable
        /// <summary>
        /// 由sql 指令取得所要的datatable
        /// </summary>
        /// <param name="sql">傳入sql的查詢select語法</param>
        /// <param name="name">table名稱</param>
        /// <returns>DataTable</returns>
        public DataTable GetDataTable(string sql, string name)
        {
            try
            {
                //if (dbConnection == null)
                //{
                //    throw new Error("Connection is null", "999");
                //}
                DataTable dt = new DataTable(name);
                DbCommand dbCommand = dbProviderFactory.CreateCommand();
                dbCommand.Connection = dbConnection;
                DbDataAdapter dbDataAdapter = dbProviderFactory.CreateDataAdapter();
                dbCommand.CommandText = sql;
                //dbCommand.CommandTimeout = GetCommandTimeOut();
                dbDataAdapter.SelectCommand = dbCommand;
                dbDataAdapter.Fill(dt);
                return dt;

            }
            catch (Exception ex)
            {
                //TraceLog.Write(ex.Message, LogCategory.Error, LogPriority.High, "MESDB_GetDataTable(" + sql + "," + name + ")");
                throw ex;
                //return null;
            }
        }

        #endregion

        #region SqlExec
        public void SQLExec(string sql, int count, out string DBErrMsg)
        {
            DbCommand dbDcmd = dbProviderFactory.CreateCommand();
            try
            {
                dbConnection.Open();
                dbDcmd.Connection = dbConnection;
                dbDcmd.Transaction = dbConnection.BeginTransaction();
                dbDcmd.CommandText = sql;
                //dbDcmd.CommandTimeout = GetCommandTimeOut();
                int icount = dbDcmd.ExecuteNonQuery();
                //if (icount != count)
                //{
                //    dbDcmd.Transaction.Rollback();
                //    dbDcmd.Dispose();
                //    dbConnection.Close();
                //    DBErrMsg = "筆數有錯";
                //    return;
                //}
                dbDcmd.Transaction.Commit();
                dbDcmd.Transaction = null;
                dbConnection.Close();
                DBErrMsg = "";
                return;

            }
            catch (DbException e)
            {
                dbDcmd.Transaction.Rollback();
                dbDcmd.Dispose();
                dbConnection.Close();
                DBErrMsg = e.Message.ToString();
                throw e;
                //return;
            }
        }

        public void SQLExec(string[] sql, out string DBErrMsg)
        {
            DbCommand dbDcmd = dbProviderFactory.CreateCommand();
            int RowStart = 0;
            try
            {
                dbConnection.Open();
                dbDcmd.Connection = dbConnection;
                dbDcmd.Transaction = dbConnection.BeginTransaction();
                //dbDcmd.CommandTimeout = GetCommandTimeOut();

                for (int i = 0; i < sql.Length; i++)
                {
                    dbDcmd.CommandText = sql[i];
                    dbDcmd.ExecuteNonQuery();
                    RowStart = i;
                }
                dbDcmd.Transaction.Commit();
                dbDcmd.Transaction = null;
                dbConnection.Close();
                DBErrMsg = "";
                return;
            }
             catch (DbException e)
            {

                dbDcmd.Transaction.Rollback();
                dbDcmd.Dispose();
                dbConnection.Close();
                DBErrMsg = e.Message.ToString() + RowStart.ToString() ;
                throw e;
                //return;                
            }

        }
        #endregion

        #region UpdateDataSet(DataTable)
        /// <summary>
        /// 上傳DataTable更新資料，DataTable的名稱請跟資料表一樣
        /// </summary>
        /// <param name="dt"></param>
        /// <returns></returns>
        public bool UpdateDataTable(DataTable dt, out string DBErrMsg)
        {

            dbConnection.Open();
            DbTransaction dbTrans = dbConnection.BeginTransaction();    //產生一個交易物件
            DbCommand dbCmd = dbProviderFactory.CreateCommand();        //產生一個Command
            DbDataAdapter dbAdapter = dbProviderFactory.CreateDataAdapter();    //產生一個Adapter
            DbCommandBuilder dbCmdBuilder = dbProviderFactory.CreateCommandBuilder();   //產生一個CommandBuilder
            try
            {
                //設定上傳資料庫時物件之間的關連
                dbCmd.Connection = dbConnection;
                dbAdapter.SelectCommand = dbCmd;
                dbCmdBuilder.DataAdapter = dbAdapter;
                dbCmd.Transaction = dbTrans;

                dbCmd.CommandText = "select * from " + dt.TableName;
                //dbCmd.CommandTimeout = GetCommandTimeOut();
                dbCmdBuilder.DataAdapter = null;
                dbCmdBuilder.DataAdapter = dbAdapter;
                dbAdapter.Update(dt);

                dbTrans.Commit();
                dbTrans.Dispose();
                dbConnection.Close();
                DBErrMsg = "";
                return true;
            }
            catch (Exception e)
            {
                dbTrans.Rollback();     //交易失敗時，取消交易
                dbTrans.Dispose();
                dbConnection.Close();
                DBErrMsg = e.Message.ToString();
                throw e;
                //return false;
                //throw e;
            }
        }

        /// <summary>
        /// 由DataSet資料更新DB，一次commit，無法自行使用sql語句更新
        /// </summary>
        /// <param name="ds">要更新的DataSet,內部DataTable的名稱要與實際Table名稱相同</param>
        /// <returns></returns>
        public bool UpdateDataSet(DataSet ds, out string DBErrMsg)
        {
            dbConnection.Open();
            DbTransaction dbTrans = dbConnection.BeginTransaction();    //產生一個交易物件
            DbCommand dbCmd = dbProviderFactory.CreateCommand();        //產生一個Command
            DbDataAdapter dbAdapter = dbProviderFactory.CreateDataAdapter();    //產生一個Adapter
            DbCommandBuilder dbCmdBuilder = dbProviderFactory.CreateCommandBuilder();   //產生一個CommandBuilder
            try
            {
                //設定上傳資料庫時物件之間的關連
                dbCmd.Connection = dbConnection;
                dbAdapter.SelectCommand = dbCmd;
                dbCmdBuilder.DataAdapter = dbAdapter;
                dbCmd.Transaction = dbTrans;
                //dbCmd.CommandTimeout = GetCommandTimeOut();

                //DataSet展成DataTable，由Select * from TableName為命令，產生更新資料庫的指令
                for (int i = 0; i < ds.Tables.Count; i++)
                {
                    DataTable dt = ds.Tables[i];
                    dbCmd.CommandText = "select * from " + dt.TableName;
                    dbCmdBuilder.DataAdapter = null;
                    dbCmdBuilder.DataAdapter = dbAdapter;
                    dbAdapter.Update(dt);
                }
                dbTrans.Commit();
                dbTrans.Dispose();
                dbConnection.Close();
                DBErrMsg = "";
                return true;
            }
            catch (Exception e)
            {
                dbTrans.Rollback();     //交易失敗時，取消交易
                dbTrans.Dispose();
                dbConnection.Close();
                DBErrMsg = e.Message.ToString();
                throw e;
                //return false;
                //throw e;
            }
        }
        #endregion

        public void UpdateAdapter(string SqlTxt, DataTable dt)
        {
            DbCommand dbCommand = dbProviderFactory.CreateCommand();
            dbCommand.Connection = dbConnection;

            DbDataAdapter dbDataAdapter = dbProviderFactory.CreateDataAdapter();

            dbCommand.CommandText = SqlTxt;
            //dbCommand.CommandTimeout = GetCommandTimeOut();
            dbDataAdapter.SelectCommand = dbCommand;

            // Create the DbCommandBuilder.
            DbCommandBuilder builder = dbProviderFactory.CreateCommandBuilder();
            builder.DataAdapter = dbDataAdapter;

            dbDataAdapter.Update(dt);
        }

        public void WriteLog(string strFilePath, string strDateTime, string strErrMessage, bool flgNew)
        {

            string strMSG = "[" + strDateTime + "]   " + strErrMessage + Environment.NewLine;
            string strPathFileName = strFilePath + "\\ErrLog.txt";
            if (flgNew == true)
            {
                File.WriteAllText(strPathFileName, strMSG, Encoding.GetEncoding("BIG5"));
            }
            else
            {
                if (!File.Exists(strPathFileName))
                {
                    File.WriteAllText(strPathFileName, strMSG, Encoding.GetEncoding("BIG5"));
                }
                else
                {
                    string appendText = strMSG + Environment.NewLine;
                    File.AppendAllText(strPathFileName, appendText, Encoding.GetEncoding("BIG5"));
                }
                // Open the file to read from.
                //string readText = File.ReadAllText(strPathFileName, Encoding.GetEncoding("BIG5"));
                //Console.WriteLine(readText);
            }
        }

        //public string GetTableName(ReturnTableName rtn)
        //{
        //    //string IndependentTable = System.Web.Configuration.WebConfigurationManager.AppSettings["IndependentTable"];
        //    bool fg = EssentialConfig.UseIndependentTable;
        //    //if (!String.IsNullOrEmpty(IndependentTable))
        //    //{
        //    //    fg = (IndependentTable.ToLower().Trim() == "true") ? true : false;
        //    //}
        //    string rStr = "";
        //    switch (rtn)
        //    {
        //        case ReturnTableName.USER:
        //            rStr = "USER";
        //            break;
        //        case ReturnTableName.USER_GROUP:
        //            rStr = "USER_GROUP";
        //            break;
        //        case ReturnTableName.USER_USER_GROUP:
        //            rStr = "USER_USER_GROUP";
        //            break;
        //    }

        //    if (fg)
        //        return "SBRM_RPT_" + rStr;
        //    else
        //        return "SBRM_" + rStr;
        //}
        public int GetSysKey()
        {
            return GetSysKey("");
        }
        public int GetSysKey(string sID)
        {
            int int10;
            string SeqID;
            if (sID == "")
                SeqID = "SEQ_RPT";
            else
                SeqID = sID;

            StringBuilder SqlTxt = new StringBuilder();
            SqlTxt.AppendFormat(@"
SELECT *
FROM SYS_SEQ
WHERE ID = '{0}'
", SeqID);
            try
            {
                DataTable dt = GetDataSet(SqlTxt.ToString()).Tables[0];
                if (dt.Rows.Count == 0)
                {
                    int10 = 256 + 1;

                    DataRow dr0 = dt.NewRow();
                    dr0["ID"] = SeqID;
                    dr0["DESCRIPTION"] = "Report的SYS_KEY";
                    dr0["NOW_VALUE"] = int10;
                    dr0["START_VAL"] = 0;
                    dr0["MAX_VAL"] = 999999999999;
                    dr0["ID_LEN"] = 12;

                    dt.Rows.Add(dr0);
                }
                else
                {
                    DataRow dr = dt.Rows[0];
                    int10 = Convert.ToInt32(dr["NOW_VALUE"]) + 1;
                    dr["NOW_VALUE"] = int10;
                }
                UpdateAdapter(SqlTxt.ToString(), dt);
            }
            catch (Exception ex)
            {
                throw ex;
                //return -1;
            }

            return int10;
        }
        public string GetHexKey(int int10)
        {
            string rStr = String.Format("{0:X}", int10);
            return rStr.PadLeft(12, '0');
        }
        //        public string GetUserID(string ukey)
        //        {
        //            StringBuilder SqlTxt = new StringBuilder();
        //            SqlTxt.AppendFormat(@"
        //SELECT USER_ID
        //FROM {1}
        //WHERE USER_KEY = '{0}'
        //", ukey, GetTableName(ReturnTableName.USER));
        //            DataTable dt = GetDataSet(SqlTxt.ToString()).Tables[0];

        //            if (dt.Rows.Count > 0)
        //                return dt.Rows[0]["USER_ID"].ToString();
        //            else
        //                return null;
        //        }
        //        public bool IsAdministrator(string ukey)
        //        {
        //            StringBuilder SqlTxt = new StringBuilder();
        //            SqlTxt.AppendFormat(@"
        //select uug.USER_KEY, ug.USER_GROUP_ID, u.USER_ID
        //FROM {1} u 
        //Left outer join {3} uug on u.USER_KEY = uug.USER_KEY
        //Left outer join {2} ug on uug.USER_GROUP_KEY = ug.USER_GROUP_KEY
        //WHERE u.USER_KEY = '{0}' AND u.ACTIVE = 'Y'
        //", ukey, GetTableName(ReturnTableName.USER), GetTableName(ReturnTableName.USER_GROUP), GetTableName(ReturnTableName.USER_USER_GROUP));
        //            DataTable dt = GetDataSet(SqlTxt.ToString()).Tables[0];

        //            foreach (DataRow dr in dt.Rows)
        //            {
        //                if (dr["USER_ID"].ToString().ToLower() == "administrator" || dr["USER_GROUP_ID"].ToString().ToLower() == "administrators")
        //                {
        //                    return true;
        //                }
        //            }

        //            return false;
        //        }
    }

    public static class JsonMethods
    {
        private static List<Dictionary<string, object>>
            RowsToDictionary(DataTable table)
        {
            List<Dictionary<string, object>> objs =
                new List<Dictionary<string, object>>();
            foreach (DataRow dr in table.Rows)
            {
                Dictionary<string, object> drow = new Dictionary<string, object>();
                for (int i = 0; i < table.Columns.Count; i++)
                {
                    drow.Add(table.Columns[i].ColumnName, dr[i]);
                }
                objs.Add(drow);
            }

            return objs;
        }

        public static Dictionary<string, object> ToJson(DataTable table)
        {
            Dictionary<string, object> d = new Dictionary<string, object>();
            d.Add(table.TableName, RowsToDictionary(table));
            return d;
        }

        public static Dictionary<string, object> ToJson(DataSet data)
        {
            Dictionary<string, object> d = new Dictionary<string, object>();
            foreach (DataTable table in data.Tables)
            {
                d.Add(table.TableName, RowsToDictionary(table));
            }
            return d;
        }
    }

    public static class DBParameterChar
    {
        static string paramChar = "@";
        static string sysDateTimeString = "SELECT REPLACE(CONVERT(varchar, GETDATE(), 120), '-', '/')";
        static string plusChar = "+";
        static string fromdual = "";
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