using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.IO;
using System.Reflection;
using System.Text;

namespace IP_Web.Models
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

        private string strSysDateTime = "";
        private bool KeepTrans = false;
        private DbTransaction dbTrans = null;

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
                dbCommand.CommandTimeout = 40;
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

        #endregion GetDataReader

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

        #endregion GetDataSet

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

        #endregion GetDataTable

        #region SqlExec

        public void SQLExec(string sql, out string DBErrMsg)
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
                DBErrMsg = e.Message.ToString();
                throw e;
                //return;
            }
        }

        #endregion SqlExec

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

        #endregion UpdateDataSet(DataTable)

        /// <summary>
        /// 取得資料庫(系統)日期時間
        /// </summary>
        /// <returns>日期時間</returns>
        public string GetCurrentSysDateTime()
        {
            string SQL_GetSysDateTime = DBParameterChar.SysDateTimeString;
            if (dbConnection == null)
                throw new Exception("Connection is null");
            dbConnection.Open();
            DbCommand dbCommand = dbProviderFactory.CreateCommand();
            DbTransaction dbTrans = dbConnection.BeginTransaction();

            //if (this.dbTrans == null)
            //{
            //    this.dbTrans = this.dbConnection.BeginTransaction();
            //}

            dbCommand.CommandText = SQL_GetSysDateTime;     //SQL
            dbCommand.Transaction = dbTrans;
            dbCommand.Connection = this.dbConnection;
            DbDataReader dataReader = null;

            try
            {
                //dbConnection.Open();
                dataReader = dbCommand.ExecuteReader();
                dataReader.Read();
                strSysDateTime = dataReader[0].ToString();
                dataReader.Close();

                if (!this.KeepTrans)
                {
                    this.DoCommitTransaction();
                    dbConnection.Close();
                }
            }
            catch (Exception e)
            {
                if (this.KeepTrans)
                {
                    this.DoRollbackTransaction();
                }

                dbCommand.Dispose();

                if (dataReader != null)
                    dataReader.Close();

                this.dbConnection.Close();
                throw e;
            }
            return strSysDateTime;
        }

        /// <summary>
        /// 目前APServer使用的Transaction,若沒有的話會自行new一個transaction
        /// </summary>
        public DbTransaction Transaction
        {
            get
            {
                CheckDbConnection();
                return dbTrans;
            }
        }

        /// <summary>
        /// 將之前發生的交易完成(Commit)，並Dispose Transaction物件
        /// </summary>
        internal void DoCommitTransaction()
        {
            if (this.dbTrans != null)
            {
                this.KeepTrans = false;
                this.dbTrans.Commit();
                this.dbTrans.Dispose();
                this.dbTrans = null;
            }
        }

        /// <summary>
        /// 將交易取消，並Dispose Transaction物件
        /// </summary>
        internal void DoRollbackTransaction()
        {
            if (dbTrans != null)
            {
                this.KeepTrans = false;
                dbTrans.Rollback();
                dbTrans.Dispose();
                dbTrans = null;
            }
        }

        /// <summary>
        /// 檢查connection狀態
        /// </summary>
        private void CheckDbConnection()
        {
            if (dbConnection == null)
            {
                throw new Exception("Connection is null");
            }
        }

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

        public string GetKey(string SeqID)
        {
            string Key = GetHexKey(GetSysKey(SeqID));
            return Key;
        }

        public string[] GetKey(string SeqID, int Count)
        {
            List<string> lstKey = new List<string>();
            for (int i = 0; i < Count; i++)
            {
                lstKey.Add(GetHexKey(GetSysKey(SeqID)));
            }
            return lstKey.ToArray();
        }

        private int GetSysKey(string sID)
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

        private string GetHexKey(int int10)
        {
            string rStr = String.Format("{0:X}", int10);
            return rStr.PadLeft(12, '0');
        }
    }

    public static class DataReaderExtension
    {
        public class EnumeratorWrapper<T>
        {
            private readonly Func<bool> moveNext;
            private readonly Func<T> current;

            public EnumeratorWrapper(Func<bool> moveNext, Func<T> current)
            {
                this.moveNext = moveNext;
                this.current = current;
            }

            public EnumeratorWrapper<T> GetEnumerator()
            {
                return this;
            }

            public bool MoveNext()
            {
                return moveNext();
            }

            public T Current
            {
                get { return current(); }
            }
        }

        private static IEnumerable<T> BuildEnumerable<T>(
                Func<bool> moveNext, Func<T> current)
        {
            var po = new EnumeratorWrapper<T>(moveNext, current);
            foreach (var s in po)
                yield return s;
        }

        public static IEnumerable<T> AsDataReaderEnumerable<T>(this T source) where T : IDataReader
        {
            return BuildEnumerable(source.Read, () => source);
        }

        public static DataTable ToDataTable<T>(this IEnumerable<T> source) where T : DataRow
        {
            DataTable dt = new DataTable();
            Type t = typeof(T);
            PropertyInfo[] pia = t.GetProperties();
            foreach (PropertyInfo pi in pia)
            {
                dt.Columns.Add(pi.Name, pi.PropertyType);
            }
            foreach (T item in source)
            {
                DataRow dr = dt.NewRow();
                dr.BeginEdit();
                foreach (PropertyInfo pi in pia)
                {
                    dr[pi.Name] = pi.GetValue(item, null);
                }
                dr.EndEdit();
                dt.Rows.Add(dr);
            }
            return dt;
        }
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
}