using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Data.SqlClient;
using System.Data;
using System.Web.UI.WebControls;

namespace OpenData.Helpers
{
    public class DB
    {
		private SqlConnection objConn;
		private SqlCommand objCmd;          //SqlCommand:對資料來源執行命令
		private SqlDataAdapter objDa;
		private DataTable dtTemp = new DataTable();

		
		public DataSet TableData(string Sqlstr)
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
                string strerror=(ex.Message);
            }
            return ds;
        }
		
		public string ExecuteQuery(string sql)
		{
			string sResult = "";

			try
			{
				objCmd = new SqlCommand(sql, objConn);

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
	
	}
}