using HEIP.Web.Api;
using NPOI.XSSF.UserModel;
using NPOI.SS.UserModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using IP_Web.DataAccess.IP;

namespace ImportExcel
{
    public partial class FrmRptStudent20 : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        XSSFWorkbook workbook;
        ISheet sheet;
        public FrmRptStudent20()
        {
            InitializeComponent();
        }

        public FrmRptStudent20(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        private void FrmRptStudent20_Load(object sender, EventArgs e)
        {
            if (strAuto != "Y") return;
            try
            {
                ProcessSummary();
            }
            catch (Exception ex)
            {
            }
        }

        public bool ProcessSummary()
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.InitialDirectory = "c:\\";
            openFileDialog.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*";
            openFileDialog.FilterIndex = 2;
            openFileDialog.RestoreDirectory = true;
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
                    sheet = workbook.GetSheetAt(i);

                    DataTable table = Data();
                    if (sheet == null)
                        continue;
                    try
                    {
                        StudentImport(sheet, ref table);
                    }
                    catch (Exception ex)
                    {
                    }
                }


                workbook = null;
                sheet = null;
            }
            return true;
        }

        public bool StudentImport(NPOI.SS.UserModel.ISheet Sheet, ref DataTable dt)
        {
            int startRowCnt = 1;
            string sheetName = sheet.SheetName;
            string[] TYPE = { "新生招生名額", "報名人數", "錄取人數", "實際註冊人數" };
            for (int i = startRowCnt; i < sheet.LastRowNum + 1; i++)
            {
                DataRow dr = dt.NewRow();
                IRow crow = sheet.GetRow(i);
                IRow headerRow = sheet.GetRow(0);
                if (crow == null)
                    continue;
                Student1 S1 = new Student1();
                string GroupName = string.Empty;
                string GroupId = string.Empty;
                bool Insert = true;
                for (int j = crow.FirstCellNum; j < crow.LastCellNum; j++)
                {
                    if (crow != null && crow.GetCell(j) != null && crow.GetCell(j).ToString().Trim() != string.Empty)
                    {
                        if (headerRow.GetCell(j).ToString() == "學年度")
                            dr["YEAR"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString() == "學期")
                            dr["SEMESTER"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString() == "學校代碼")
                        {

                            dr["UNIVERSITY_ID"] = crow.GetCell(j).ToString().PadLeft(4, '0');
                            dr["UNIVERSITY_KEY"] = Public.GetUniversityKey(dr["UNIVERSITY_ID"].ToString());
                        }
                        if (headerRow.GetCell(j).ToString() == "學校名稱")
                        {
                            dr["UNIVERSITY_NAME"] = crow.GetCell(j).ToString();
                            UniName = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學院名稱")
                        {
                            dr["COLLEGE_NAME"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "新制學系代碼")
                        {
                            dr["ISCED_ID"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "舊制學系代碼")
                        {
                            dr["DEPARTMENT_ID"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString() == "學系名稱")
                        {
                            dr["DEPARTMENT_NAME"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString() == "學制代碼")
                            dr["DEP_DET_ID"] = Public.GetSchoolSystembyID(crow.GetCell(j).ToString().Trim());
                        if (headerRow.GetCell(j).ToString() == "學制名稱")
                            dr["DEP_DET_ID"] = Public.GetSchoolSystembyName(crow.GetCell(j).ToString().Trim());
                        foreach (string objtype in TYPE)
                        {
                            if (headerRow.GetCell(j).ToString().Trim().Contains(objtype))
                            {
                                switch (objtype)
                                {
                                    case "新生招生名額":
                                        dr["KIND"] = "A";
                                        break;
                                    case "報名人數":
                                        dr["KIND"] = "B";
                                        break;
                                    case "錄取人數":
                                        dr["KIND"] = "C";
                                        break;
                                    case "實際註冊人數":
                                        dr["KIND"] = "D";
                                        break;
                                }
                            }
                            if (objtype == "實際註冊人數")
                            {
                                if (headerRow.GetCell(j).ToString() == string.Format("{0}全職", objtype))
                                    dr["AUDITION_COUNT"] = crow.GetCell(j).ToString();
                                if (headerRow.GetCell(j).ToString() == string.Format("{0}兼職", objtype))
                                    dr["EXAMINATION_COUNT"] = crow.GetCell(j).ToString();
                                if (headerRow.GetCell(j).ToString() == string.Format("{0}未在職者", objtype))
                                {
                                    dr["PHD_COUNT"] = crow.GetCell(j).ToString();
                                    DataRow newdr = dt.NewRow();
                                    newdr.ItemArray = dr.ItemArray;
                                    dt.Rows.Add(newdr);
                                }
                                    
                            }
                            else
                            {
                                if (headerRow.GetCell(j).ToString() == string.Format("{0}甄試", objtype))
                                    dr["AUDITION_COUNT"] = crow.GetCell(j).ToString();
                                if (headerRow.GetCell(j).ToString() == string.Format("{0}考試", objtype))
                                    dr["EXAMINATION_COUNT"] = crow.GetCell(j).ToString();
                                if (headerRow.GetCell(j).ToString() == string.Format("{0}逕修讀博士學位", objtype))
                                {
                                    dr["PHD_COUNT"] = crow.GetCell(j).ToString();
                                    DataRow newdr = dt.NewRow();
                                    newdr.ItemArray = dr.ItemArray;
                                    dt.Rows.Add(newdr);
                                }
                                    
                            }
                            
                        }
                    }
                }
                //if (!string.IsNullOrEmpty(dr["UNIVERSITY_ID"].ToString().Trim()))
                //{
                //    dt.Rows.Add(dr);
                //}

            }
            SqlExecute(dt);
            return true;
        }

        public void SqlExecute(DataTable data)
        {
            if (data.Rows.Count == 0)
                return;
            string Mstkey = Public.GetRptMstKey(data.Rows[0]["YEAR"].ToString(), data.Rows[0]["SEMESTER"].ToString());
            List<string> lstsql = new List<string>();
            SysSeq api = new SysSeq();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", data.Rows.Count);
            int i = 0;
            foreach (DataRow dr in data.Rows)
            {

                //SysSeq api = new SysSeq();
                //string key = api.GetSysKey("SEQ_RPT");
                string Sql = string.Format(@"
INSERT INTO SYS_RPT_STUDENT20
(RPT_KEY,RPT_SERIAL_KEY,RPT_MST_KEY
,UNIVERSITY_KEY,COLLEGE_NAME,DEPARTMENT_ID,DEPARTMENT_NAME,DEP_DET_ID
,KIND,AUDITION_COUNT,EXAMINATION_COUNT,PHD_COUNT
,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,ISCED_ID)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}',N'{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}','{15}','{16}')"
                    , key[i].Replace('[', ' ').Replace(']', ' ').Trim(), 1, Mstkey, dr["UNIVERSITY_KEY"], dr["COLLEGE_NAME"]
                    , dr["DEPARTMENT_ID"], dr["DEPARTMENT_NAME"], dr["DEP_DET_ID"]
                    , dr["KIND"], dr["AUDITION_COUNT"], dr["EXAMINATION_COUNT"], dr["PHD_COUNT"]
                    , 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "0000001", 1, dr["ISCED_ID"]);
                lstsql.Add(Sql);
                i++;
            }
            string Error = string.Empty;
            Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
        }

        public DataTable Data()
        {
            DataTable obj = new DataTable();
            obj.Columns.Add("YEAR");
            obj.Columns.Add("SEMESTER");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("UNIVERSITY_ID");
            obj.Columns.Add("UNIVERSITY_NAME");
            obj.Columns.Add("COLLEGE_NAME");
            obj.Columns.Add("ISCED_ID");
            
            obj.Columns.Add("DEPARTMENT_ID");
            obj.Columns.Add("DEPARTMENT_NAME");
            obj.Columns.Add("DEP_DET_ID");
            obj.Columns.Add("KIND");
            obj.Columns.Add("AUDITION_COUNT", typeof(int));
            obj.Columns.Add("EXAMINATION_COUNT", typeof(int));
            obj.Columns.Add("PHD_COUNT", typeof(int));
            return obj;
        }
    }
}
