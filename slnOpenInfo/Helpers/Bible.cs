using IP_Web.DataAccess.Heip;
using OpenData.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace OpenData.Helpers
{
    public class Bible
    {
       /// <summary>
       /// List 設定項
       /// </summary>
       /// <param name="obj_List_Data"></param>
       /// <param name="strValue"></param>
       /// <param name="strText"></param>
       /// <param name="blSelected"></param>
       /// 
           //[List清單設定選取]
        public void fun_List_Selected(ref List<SelectListItem> obj_List_Data, string strValue, string strText
                           , bool blSelected)
        {
            obj_List_Data.Add(new SelectListItem
            {
                Value = strValue,
                Text = strText,
                Selected = true
            }
            );
        }

		
		/// <summary>
		/// DB
		/// </summary>
		private SqlConnection objConn;
		private SqlCommand objCmd;          //SqlCommand:對資料來源執行命令
		private SqlDataAdapter objDa;
		private DataTable dtTemp = new DataTable();
		//private string strConnectionString;
		private string strConnectionString { get; set; }

		public string funConnetDB(string sConnString)
		{
			string result = "";
			try
			{
				strConnectionString = ConfigurationManager.ConnectionStrings[sConnString].ConnectionString;				
				result = "ok";
			}
			catch (Exception e)
			{
				 result = e.Message.ToString();
			}

			return result;
		}
		
		public void funOpenDB()
		{
			objConn = new SqlConnection(strConnectionString);
			objConn.Open();
		}

		//關閉資料庫
		public void funCloseDB()
		{
			String strConnState = objConn.State.ToString().ToUpper();
			//判斷資料庫是否打開
			if (strConnState == "OPEN")
			{
				objConn.Close();
				objConn.Dispose();
			}
		}

		public IQueryable QueryAsQueryable(string sql)
		{
			DataTable DtSqlView = GetDataReader(sql, "");			

			return DtSqlView.AsEnumerable().AsQueryable();

			
		}

		#region GetDataReader
		public DataTable GetDataReader(string sql, string name)
		{
			try
			{
				DbConnection dbConnection = null;
				dbConnection.Open();
				DbCommand dbCommand = dbProviderFactory.CreateCommand();
				dbCommand.Connection = dbConnection;
				dbCommand.CommandText = sql;
				dbCommand.CommandTimeout = 60;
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


	public string ExecuteQuery(string sql)
		{
			string sResult = "";

			try
			{
				funOpenDB();

				objCmd = new SqlCommand(sql, objConn);

				objCmd.ExecuteNonQuery();

				funCloseDB();
				//執行成功
				sResult = "ok";
			}
			catch (Exception e)
			{
				sResult = e.Message.ToString();
			}

			return sResult;

		}

		//Insert/Update/Delete SQL使用,不必回傳資料
		public string funNonQuery(string strSQL)
		{

			string sResult = "";

			try
			{
				objCmd = new SqlCommand(strSQL, objConn);

				objCmd.ExecuteNonQuery();

				//執行成功
				sResult = "ok";
			}
			catch (Exception e)
			{
				sResult = e.Message.ToString();
			}

			return sResult;

		}

		//執行多筆SQL
		public void funNonQuery_Multi(string[] arSQL)
		{
			string sError_Msg = "", sSQL = "";
			int iRow = 0;

			try
			{
				//建立-Cmd 
				objCmd = objConn.CreateCommand();

				//建立-Transaction
				SqlTransaction objTS = objConn.BeginTransaction("SampleTransaction");

				//設定-連線DB
				objCmd.Connection = objConn;

				//設定-Transaction
				objCmd.Transaction = objTS;

				for (iRow = 0; iRow < arSQL.Length; iRow++)
				{
					//sSQL變數儲存SQL語法,當錯誤時,可以顯示錯誤的SQL                    
					sSQL = arSQL[iRow];

					//Array長度有可能給過大,如果SQL語法是null就不要執行,避免錯誤
					if (sSQL != null)
					{
						//指定SQL
						objCmd.CommandText = sSQL;

						//執行SQL
						objCmd.ExecuteNonQuery();
					}
				}

				//交易確定
				objTS.Commit();

			}
			catch (Exception e)
			{
				sError_Msg = "第" + iRow.ToString() + "筆SQL發生錯誤 \r\n\r\n";
				sError_Msg += "================ 錯誤SQL語法 ================== \r\n";
				sError_Msg += sSQL + "\r\n\r\n";
				sError_Msg += "============================================= \r\n";
				sError_Msg += "錯誤訊息:" + e.Message.ToString();

				throw new Exception(sError_Msg);
			}

		}

		//sql轉dataset
		public DataSet GetDataSet(string Sqlstr)
		{
			DataSet ds = new DataSet();
			try
			{

				// step 1 . using System.Data.SqlClient;

				// step 2 . 宣告連接字串

				//string Constr = @"Persist Security Info=True;Initial Catalog=OpenInfo_Test_01;
				//        User ID=OpenInfo;password=3edc$RFV;Server=140.125.243.88";


				string Constr = System.Web.Configuration.WebConfigurationManager.ConnectionStrings["OpenInfo"].ConnectionString;

				// step 3 . 建立SqlConnection
				SqlConnection conn = new SqlConnection(Constr);

				// step 4 . 宣告查詢字串
				//string Sqlstr = "select * from Tbl_Student_01";

				// step 5. 建立SqlDataAdapter
				SqlDataAdapter da = new SqlDataAdapter(Sqlstr, conn);

				// step 6. 建立DataSet來儲存Table
				//DataSet ds = new DataSet();

				// step 7. 將DataAdapter查詢之後的結果，填充至DataSet
				da.Fill(ds);

				// step 8 . 用DataGridView1 顯示出來
				// this.dataGrid.ItemsSource = ds.Tables[0].DefaultView;
				//ds.Tables[0].DefaultView;


			}
			catch (Exception ex)
			{
				string strerror = (ex.Message);
			}
			return ds;
		}

		private DbProviderFactory dbProviderFactory = null;
		private DbConnection dbConnection = null;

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

		public void WriteLogFile()
		{
			//static object lockLog = new object();
			var lockLog = "";

			DateTime date = DateTime.Now;

			string todaytime = date.ToString("yyyy/MM/dd HH:mm:ss");
			string today = date.ToString("yyy-MM-dd");

			if (!Directory.Exists(@"e:\log"))
			{
				Directory.CreateDirectory(@"e:\log");
			}


			//DownloadCout();

			lock (lockLog)
			{
				//File.AppendAllText(@"e:\log\" + "1" + ".txt", "\r\n" + todaytime + ":"  + " "  + " 下載:" + downloadcount);
				//File.AppendAllText(@"e:\log\" + today + ".txt", "\r\n" + todaytime + ":" + USER_ID + " " + SYSTEM_NAME + " 下載:" + downloadcount);
			}
		}

		public void WriteLogFile(string message,string path)
		{
			//static object lockLog = new object();
			var lockLog = "";

			DateTime date = DateTime.Now;

			string todaytime = date.ToString("yyyy/MM/dd HH:mm:ss");
			string today = date.ToString("yyy-MM-dd");

			if (!Directory.Exists(path))
			{
				Directory.CreateDirectory(path);
			}


			//DownloadCout();

			lock (lockLog)
			{
				//File.AppendAllText(@"H:\Log\" + "1" + ".txt", "\r\n" + todaytime + ":" + " " + " 下載:" + downloadcount);
				File.AppendAllText(path + @"\" + today + ".txt", "\r\n" + todaytime + ":" + message);
			}
		}

		public int downloadcount { get; set; }
		public void DownloadCout()
		{
			downloadcount += 1;
		}

		private HEIPEntities HeipDb = new HEIPEntities();
		private ProjectEntities db = new ProjectEntities();

		public string GetFinUrlUpdateTime()
		{

			//取得財務4 資料更新日期
			//string sUpdateTime = (from A in HeipDb.OPENDATA_ACCOUNTING_FINANCE_URL_UPDATE_TIME
			//                     // where A.CLASS_ID == sClass_ID
			//                      select A.UPDATE_TIME).First().ToString();

			//2018.9.25 更新 取最新一筆更新表異動日 TRX_DATE
			string sUpdateTime = (from A in HeipDb.ACCOUNTING_WEB_ADDRESS
									  // where A.CLASS_ID == sClass_ID
									  orderby A.TRX_DATE descending
								  select A.TRX_DATE).First().ToString();
			
			return sUpdateTime;
		}

	}
}