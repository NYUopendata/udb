using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Transactions;
using System.Windows.Forms;

namespace ImportExcel
{
    public partial class Agent_Conn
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

        public bool ConnectDb;

        /// <summary>
        /// 建構式多載，傳遞指定的連線參數
        /// </summary>
        public Agent_Conn()
        {
            try
            {
                initConn();
                StartConnDB();
                //GetSysDateTime();
            }
            catch (Exception ex)
            {
                //throw ex;
            }
        }

        public Agent_Conn(string connKey)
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

        public Agent_Conn(string connStr, string prodName)
        {
            try
            {
                initConn(connStr, prodName);
                StartConnDB();
                ConnectDb = true;
                //GetSysDateTime();
            }
            catch (Exception ex)
            {
                ConnectDb = false;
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

        #region Close DB

        public bool ConnDb()
        {
            try
            {
                if (dbConnection.State.ToString().ToUpper() != "OPEN")
                {
                    dbConnection.ConnectionString = strConnectionString; // "User Id=PMESWIPDA1;Password=PMESWIPDA1;Data Source=DP_TN";
                    dbConnection.Open();
                }
                return true;
            }
            catch (Exception ex)
            {
                strErrMsg = "ConnDB() Err:" + ex.Message;
                WriteLog();
                return false;
            }
        }

        public bool DisConnDB()
        {
            try
            {
                dbConnection.Close();

                return true;
            }
            catch (Exception ex)
            {
                strErrMsg = "DisConnDB() Err:" + ex.Message;
                WriteLog();
                return false;
            }
        }

        #endregion Close DB

        #region GetDataReader

        public DataTable GetDataReader(string sql, string name)
        {
            try
            {
                if (dbConnection.State == ConnectionState.Closed)
                    dbConnection.Open();
                DbCommand dbCommand = dbProviderFactory.CreateCommand();
                dbCommand.Connection = dbConnection;
                dbCommand.CommandText = sql;
                dbCommand.CommandTimeout = 50000000;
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

        public bool GetDataTable(ref DataTable dtData, string strSQL, string strTableName)
        {
            DataSet dsInfo = new DataSet();
            try
            {
                if (strTableName == "")
                    strTableName = "DATA";
                dtData = GetDataTable(strSQL, strTableName);
                return true;
            }
            catch (Exception ex)
            {
                strErrMsg = "GetDataTable() Err:" + ex.Message;
                WriteLog();
                return false;
            }
        }

        #endregion GetDataTable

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
                    if (!string.IsNullOrEmpty(dbDcmd.CommandText))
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
                DBErrMsg = e.Message.ToString() + RowStart.ToString();
                throw e;
                //return;
            }
        }

        public bool ExecuteData(ref int iResult, List<string> lstSql)
        {
            try
            {
                string Error = string.Empty;
                SQLExec(lstSql.ToArray(), out Error);
                return true;
            }
            catch (Exception ex)
            {
                strErrMsg = string.Format("ExecuteData() Err:{0} Sql:{1}", ex.Message, lstSql.ToString());
                WriteLog();
                return false;
            }
        }

        public void ExecuteSqlBulkInsert(DataTable dt)
        {
            try
            {
                using (TransactionScope TransactionScope = new TransactionScope(TransactionScopeOption.Suppress))
                {
                    using (DataTable dataTable = dt)
                    {
                        dbConnection.Open();
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(dbConnection.ConnectionString, SqlBulkCopyOptions.KeepNulls))
                        {
                            sqlBulkCopy.BatchSize = 5000;
                            sqlBulkCopy.DestinationTableName = string.Format("dbo.{0}", dataTable.TableName);

                            sqlBulkCopy.WriteToServer(dataTable);
                            TransactionScope.Complete();
                        }
                    }
                }
                dbConnection.Close();
            }
            catch (SqlException ex)
            {
                dbConnection.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.StackTrace);
            }
            finally
            {
                dbConnection.Close();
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

        #region LOG

        private string strErrMsg = "";
        public string G_FUNC_ID = "";//執行的功能代碼
        public string G_FUNC_NAME = "";//執行的功能名稱

        #region Write Log

        public void WriteLog()
        {
            string FilePath = Application.StartupPath + "\\Log";
            if (G_FUNC_ID.Trim() != "") FilePath = FilePath + "\\" + G_FUNC_ID.Trim();
            if (!System.IO.Directory.Exists(FilePath))
                Directory.CreateDirectory(FilePath);
            DateTime DT = DateTime.Now;
            string str = FilePath + "\\" + DT.ToString("yyyyMMdd") + ".txt";
            FileStream stream = new FileStream(str, FileMode.Append);
            StreamWriter writer = new StreamWriter(stream);
            writer.WriteLine(DT.ToString("HH:mm:ss") + "  " + strErrMsg);
            writer.Flush();
            stream.Close();
        }

        public void WriteLog(string FileName)
        {
            if (!System.IO.Directory.Exists(Application.StartupPath + "\\Log"))
                Directory.CreateDirectory(Application.StartupPath + "\\Log");
            DateTime DT = DateTime.Now;
            string str = Application.StartupPath + "\\Log\\" + FileName + "_" + DT.ToString("yyyyMMdd") + ".txt";
            FileStream stream = new FileStream(str, FileMode.Append);
            StreamWriter writer = new StreamWriter(stream);
            writer.WriteLine(DT.ToString("HH:mm:ss") + "  " + strErrMsg);
            writer.Flush();
            stream.Close();
        }

        #endregion Write Log

        public void SetErrMsg(string strMsg)
        {
            strErrMsg = strMsg;
        }

        public string ShowErrMsg()
        {
            return strErrMsg;
        }

        #endregion LOG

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
    }
}