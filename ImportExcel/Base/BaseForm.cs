using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using NPOI.XSSF.UserModel;
using System.IO;
using NPOI.SS.UserModel;
using ImportExcel.Queries;

namespace ImportExcel
{
    public partial class BaseForm : Form
    {
         #region 變數
        //訊息類型
        public enum MsgType
        {
            OK,
            Error
        }
        public string strAuto = "";                        //是否為自動模式
        public bool blnRedo =false;                       //是否為重補登
        public string strRedoDate = "";                //重補登日期
        public string strRedoShift = "";                //重補登班別
        public string strShowMsg = "Y";              //是否顯示訊息

        public const string strPlusChar = "||";
        public const string strIsNull = "NVL";
        public const string strGetSysHour = "TO_CHAR(SYSDATE,'HH24')";
        public const string strGetSysDate = "TO_CHAR(SYSDATE,'yyyy/mm/dd')";
        public const string strGetSysYesterday = "TO_CHAR(SYSDATE-1,'yyyy/mm/dd')";
        public const string strGetSysTomorrow = "TO_CHAR(SYSDATE+1,'yyyy/mm/dd')";
        public const string strGetSysDateTime = "TO_CHAR(SYSDATE,'yyyy/mm/dd HH24:mi:ss')";
        public const string strWIPCustStatus = "CUST_STATUS IN ('Wait','Hold','Initial','Run','Idle','ProcessEnd','Out','FactoryTransfer','WaitOut')";
        public DataTable BaseData;
        public Agent_Conn AC ;
        XSSFWorkbook workbook;
        ISheet Sheet;
        #endregion

        #region 建構子
        public BaseForm()
        {
            InitializeComponent();
            BaseData = new DataTable();
            AC = new Agent_Conn();
        }

        public BaseForm(string strMode)
        {
            InitializeComponent();
            strAuto = strMode;
            
        }
        #endregion

        public bool BaseProcessSummary()
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                InitialDirectory = "c:\\",
                Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*",
                FilterIndex = 2,
                RestoreDirectory = true
            };
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                if (!File.Exists(openFileDialog.FileName))
                {
                    return false;
                }
                FileStream fs = File.OpenRead(openFileDialog.FileName);
                workbook = new XSSFWorkbook(fs);
                for (int i = 0; i < 1; i++)
                {
                    Sheet = workbook.GetSheetAt(i);

                    DataTable table = BaseData;
                    if (Sheet == null)
                        continue;
                    BaseStudentImport(Sheet, ref table);
                }


                workbook = null;
                Sheet = null;
            }
            return true;
        }

        public virtual bool BaseStudentImport(ISheet Sheet, ref DataTable dt)
        {
            return true;
        }
        #region Close Form
        protected void CloseForm(MsgType MsgType)
        {
            if (strAuto != "Y" && MsgType == MsgType.Error)
            {
                MessageBox.Show(this, AC.ShowErrMsg(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (strAuto != "Y" && MsgType == MsgType.OK)
            {
                if (strShowMsg == "Y")
                {
                    MessageBox.Show(this, AC.ShowErrMsg(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                return;
            }

            if (!AC.DisConnDB())
            {
                if (strAuto != "Y")
                    MessageBox.Show(this, AC.ShowErrMsg(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            AC.SetErrMsg(AC.G_FUNC_NAME + " End!");
            AC.WriteLog();
            this.Close();
        }
        #endregion

        #region FormClosing
        private void FrmBase_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (strAuto == "N")
            {
                AC.SetErrMsg(AC.G_FUNC_NAME + " End!");
                AC.WriteLog();
            }
        }
        #endregion

        #region SELECT SQL
        public DataTable GetDataTableBySql(string sql)
        {
            DataTable dt = new DataTable();
            if (!AC.ConnectDb)
            {
                CloseForm(MsgType.Error);
                return dt;
            }
            if (!AC.GetDataTable(ref dt, sql, ""))
            {
                CloseForm(MsgType.Error);
                return dt;
            }
            if (!AC.DisConnDB())
            {
                CloseForm(MsgType.Error);
                return dt;
            }
            return dt;
        }
        #endregion

        #region 取班別,工廠日，起始時間，結束日期
        public bool GetProcessShift(ref string StartDateTime, ref string EndDateTime, string ShiftID)
        {
            string strSql = string.Format(@"SELECT START_TIME,END_TIME,PROCESS_SHIFT_ID 
FROM SBRM_PROCESS_SHIFT 
WHERE PROCESS_SHIFT_ID='{0}' AND ACTIVE = 'Y' ", ShiftID);
            DataTable dt = GetDataTableBySql(strSql);

            if (dt.Rows.Count == 0) return false;
            string StartTime = dt.Rows[0]["START_TIME"].ToString();
            string EndTime = dt.Rows[0]["END_TIME"].ToString();

            StartDateTime = string.Format("{0} {1}:00", strRedoDate, StartTime, ":00");
            if (StartTime.CompareTo(EndTime) > 0)
                EndDateTime = string.Format("{0} {1}:00", Convert.ToDateTime(strRedoDate).AddDays(1).ToString("yyyy/MM/dd").Substring(0,10).Trim(), EndTime, ":00");
            else
                EndDateTime = string.Format("{0} {1}:00", strRedoDate, EndTime, ":00");
            return true;
        }

        /// <summary>
        /// 取班別,工廠日
        /// </summary>
        /// <param name="CompareDateTime"></param>
        /// <param name="ProcessDate"></param>
        /// <param name="ProcessShift"></param>
        public bool GetProcessShift(string CompareDateTime, ref string ProcessDate, ref string ProcessShift)
        {
            string StartDateTime = "";
            string EndDateTime = "";
            GetProcessShift(CompareDateTime, ref ProcessDate, ref ProcessShift, ref StartDateTime,ref EndDateTime);
            return true;
        }

        /// <summary>
        /// 取班別,工廠日，起始時間，結束日期
        /// </summary>
        /// <param name="CompareDateTime"></param>
        /// <param name="ProcessDate"></param>
        /// <param name="ProcessShift"></param>
        /// <param name="StartDateTime"></param>
        /// <param name="EndDateTime"></param>
        public bool GetProcessShift(string CompareDateTime, ref string ProcessShift, ref string ProcessDate,ref string StartDateTime,ref string EndDateTime)
        {
            string  strJobShiftId = "";
            string strFactoryDate = "";
            string dateNow =CompareDateTime;
            string timeNow = CompareDateTime.Substring(11, 8);
            string strSql = "SELECT START_TIME,END_TIME,PROCESS_SHIFT_ID FROM SBRM_PROCESS_SHIFT WHERE ACTIVE = 'Y' ORDER BY PROCESS_SHIFT_ID ";

            DataTable dt = GetDataTableBySql(strSql);

            if (dt.Rows.Count == 0) return false;

            foreach (DataRow dr in dt.Rows)
            {
                 string StartTime= dr["START_TIME"].ToString();
                 string EndTime = dr["END_TIME"].ToString();
                 int compare = StartTime.CompareTo(EndTime);
                 switch (compare)
                 {
                     //起始時間小於結束時間，表示班別是同一天
                     case -1:
                         if (timeNow.CompareTo(StartTime + ":00") >= 0 && timeNow.CompareTo(EndTime + ":59") <= 0)
                         {
                             strJobShiftId = dr["PROCESS_SHIFT_ID"].ToString();
                             strFactoryDate = dateNow.Substring(0, 10);
                             StartDateTime = string.Format("{0} {1}:00", strFactoryDate, StartTime, ":00");
                             EndDateTime = string.Format("{0} {1}:00", strFactoryDate, EndTime, ":00");
                         }
                         break;
                     //兩者時間相同，表示一天只有一班
                     case 0:
                         strJobShiftId = dr["PROCESS_SHIFT_ID"].ToString();
                         strFactoryDate = dateNow.Substring(0, 10);
                         StartDateTime = string.Format("{0} {1}:00", strFactoryDate, StartTime, ":00");
                         EndDateTime = string.Format("{0} {1}:00", strFactoryDate, EndTime, ":00");
                         break;
                     //起始時間大於結束時間，表示班別跨天
                     case 1:
                         //現在時間大於起始時間，而且小於 24:00
                         if (timeNow.CompareTo(StartTime + ":00") >= 0 && timeNow.CompareTo("24:00:00") < 0)
                         {
                             strJobShiftId = dr["PROCESS_SHIFT_ID"].ToString();
                             strFactoryDate = dateNow.Substring(0, 10);
                             string DT = Convert.ToDateTime(dateNow).AddDays(+1).ToString("yyyy/MM/dd");
                             StartDateTime = string.Format("{0} {1}:00", strFactoryDate, StartTime, ":00");
                             EndDateTime = string.Format("{0} {1}:00", DT, EndTime, ":00");
                         }
                         //現在時間小於起始時間，而且現在時間小於結束時間，表示已為第二天
                         else if (timeNow.CompareTo(StartTime + ":00") < 0 && timeNow.CompareTo(EndTime + ":59") <= 0)
                         {
                             strJobShiftId = dr["PROCESS_SHIFT_ID"].ToString();
                             strFactoryDate = Convert.ToDateTime(dateNow).AddDays(-1).ToString("yyyy/MM/dd");

                             StartDateTime = string.Format("{0} {1}:00", strFactoryDate, StartTime, ":00");
                             EndDateTime = string.Format("{0} {1}:00", dateNow.Substring(0, 10), EndTime, ":00");
                         }
                         break;
                 }

                if (strFactoryDate != "" && strJobShiftId != "")
                    break;
            }


            ProcessDate = strFactoryDate;
            ProcessShift = strJobShiftId;
            return true;
        }
        #endregion

        #region GetSysDateTime
        public string GetSysDateTime()
        {
            string SysDateTime = "";
            string sql = "select to_char(sysdate,'YYYY/MM/DD hh24:mi:ss') AS SYS_DATE from dual";
            DataTable dt = GetDataTableBySql(sql);
            if (dt.Rows.Count > 0)
                SysDateTime = dt.Rows[0]["SYS_DATE"].ToString();
            return SysDateTime;
        }

        /// <summary>
        /// 取得前/後n天之資料，如取前一天，則傳-1，後一天則傳+1
        /// </summary>
        /// <param name="Time">前/後n天</param>
        /// <returns></returns>
        public string GetSysDateTime(string Time)
        {
            string SysDateTime = "";
            string sql =string.Format( "select to_char(sysdate {0},'YYYY/MM/DD hh24:mi:ss') AS SYS_DATE from dual",Time);
            DataTable dt = GetDataTableBySql(sql);
            if (dt.Rows.Count > 0)
                SysDateTime = dt.Rows[0]["SYS_DATE"].ToString();
            return SysDateTime;
        }
        #endregion

        #region Execute SQL
        public bool ExecuteSQL(List<string> lstSql)
        {
            AC.G_FUNC_ID = AC.G_FUNC_NAME;
            AC.SetErrMsg(AC.G_FUNC_NAME + " Start!");
            AC.WriteLog();
            try
            {
                #region ConnDB
                if (!AC.ConnectDb)
                {
                    CloseForm(MsgType.Error);
                    return false;
                }
                #endregion

                #region ExecuteData
                int iResult = 0;
                if (!AC.ExecuteData(ref iResult, lstSql))
                {
                    CloseForm(MsgType.Error);
                    return false;
                }
                    
                #endregion

                #region DisConnDB
                AC.SetErrMsg(AC.G_FUNC_NAME + " Success!");
                AC.WriteLog();
                CloseForm(MsgType.OK);
                #endregion
            }
            catch (Exception ex)
            {
                #region Error
                AC.SetErrMsg(AC.G_FUNC_NAME + " Err:" + ex.Message);
                if (strAuto == "Y")
                {
                    AC.WriteLog();
                }
                CloseForm(MsgType.Error);
                return false;
                #endregion
            }
            return true;

        }
        #endregion
    }
}
