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
using HEIP.Web.Api;
using IP_Web.DataAccess.IP;

namespace ImportExcel
{
    public partial class FrmRptSchool7 : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        XSSFWorkbook workbook;
        ISheet Sheet;
        public FrmRptSchool7()
        {
            InitializeComponent();
        }
        public FrmRptSchool7(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }
        private void FrmRptSchool7_Load(object sender, EventArgs e)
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
                    Sheet = workbook.GetSheetAt(i);

                    DataTable table = Data();
                    if (Sheet == null)
                        continue;
                    try
                    {
                        StudentImport(Sheet, ref table);
                    }
                    catch (Exception ex)
                    {
                    }
                }


                workbook = null;
                Sheet = null;
            }
            return true;
        }

        public bool StudentImport(ISheet Sheet, ref DataTable dt)
        {
            int startRowCnt = 1;
            //if (!GetFirstRowData(ref ISheet))
            //{
            //    return false;
            //}
            string SheetName = Sheet.SheetName;
            string GradeCol = string.Empty;
            string GradeValue = string.Empty;
            string GenderCol = string.Empty;
            string GenderValue = string.Empty;
            string strYear = string.Empty;

            for (int i = startRowCnt; i < Sheet.LastRowNum + 1; i++)
            {
                DataRow dr = dt.NewRow();
                IRow crow = Sheet.GetRow(i);
                IRow headerRow = Sheet.GetRow(0);
                if (crow == null)
                    continue;
                bool Insert = true;
                for (int j = crow.FirstCellNum; j < crow.LastCellNum; j++)
                {
                    if (crow != null && crow.GetCell(j) != null && crow.GetCell(j).ToString().Trim() != string.Empty)
                    {
                        decimal AREA_TYPE_A = 0;
                        if (headerRow.GetCell(j).ToString().Trim() == "學年度")
                        {
                            dr["YEAR"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學期")
                        {
                            dr["SEMESTER"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學校代碼")
                        {
                            dr["UNIVERSITY_ID"] = crow.GetCell(j).ToString().PadLeft(4, '0');
                            dr["UNIVERSITY_KEY"] = Public.GetUniversityKey(dr["UNIVERSITY_ID"].ToString());
                            UniName = dr["UNIVERSITY_KEY"].ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "圖書閱覽座位數")
                        {
                            decimal.TryParse(crow.GetCell(j).ToString().Trim().Replace("'", "''").Replace(",", "").Replace("_", "").Trim(), out AREA_TYPE_A);
                            dr["COUNT"] = AREA_TYPE_A;
                            dr["CATEGORY"] = "A";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "借書(含視聽資料及其他館藏)人次")
                        {
                            decimal.TryParse(crow.GetCell(j).ToString().Trim().Replace("'", "''").Replace(",", "").Replace("_", "").Trim(), out AREA_TYPE_A);
                            dr["COUNT"] = AREA_TYPE_A;
                            dr["CATEGORY"] = "B";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "圖書(含視聽資料及其他館藏)借閱冊數")
                        {
                            decimal.TryParse(crow.GetCell(j).ToString().Trim().Replace("'", "''").Replace(",", "").Replace("_", "").Trim(), out AREA_TYPE_A);
                            dr["COUNT"] = AREA_TYPE_A;
                            dr["CATEGORY"] = "C";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "線上及光碟資料庫(含電子書及電子期刊)檢索人次")
                        {
                            decimal.TryParse(crow.GetCell(j).ToString().Trim().Replace("'", "''").Replace(",", "").Replace("_", "").Trim(), out AREA_TYPE_A);
                            dr["COUNT"] = AREA_TYPE_A;
                            dr["CATEGORY"] = "D";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "國內貸入(件)")
                        {
                            decimal.TryParse(crow.GetCell(j).ToString().Trim().Replace("'", "''").Replace(",", "").Replace("_", "").Trim(), out AREA_TYPE_A);
                            dr["COUNT"] = AREA_TYPE_A;
                            dr["CATEGORY"] = "E";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "國內借出(件)")
                        {
                            decimal.TryParse(crow.GetCell(j).ToString().Trim().Replace("'", "''").Replace(",", "").Replace("_", "").Trim(), out AREA_TYPE_A);
                            dr["COUNT"] = AREA_TYPE_A;
                            dr["CATEGORY"] = "F";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "國外貸入(件)")
                        {
                            decimal.TryParse(crow.GetCell(j).ToString().Trim().Replace("'", "''").Replace(",", "").Replace("_", "").Trim(), out AREA_TYPE_A);
                            dr["COUNT"] = AREA_TYPE_A;
                            dr["CATEGORY"] = "H";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "國外借出(件)")
                        {
                            decimal.TryParse(crow.GetCell(j).ToString().Trim().Replace("'", "''").Replace(",", "").Replace("_", "").Trim(), out AREA_TYPE_A);
                            dr["COUNT"] = AREA_TYPE_A;
                            dr["CATEGORY"] = "G";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                    }
                }
                //if (!string.IsNullOrEmpty(dr["UNIVERSITY_ID"].ToString().Trim()))
                //{
                //        dt.Rows.Add(dr);
                //}
                //if (TempUniName == string.Empty)
                //    TempUniName = UniName;
                //else if (TempUniName != string.Empty && TempUniName != UniName)
                //{
                //    SqlExecute(dt);
                //    dt.Rows.Clear();
                //    TempUniName = UniName;
                //}
            }
            SqlExecute(dt);
            return true;
        }

        public void SqlExecute(DataTable data)
        {
            if (data.Rows.Count == 0)
                return;
            string Mstkey = Public.GetRptMstKey(data.Rows[0]["YEAR"].ToString(), "0");
            List<string> lstsql = new List<string>();
            SysSeq api = new SysSeq();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", data.Rows.Count);
            int i = 0;
            foreach (DataRow dr in data.Rows)
            {

                //string key = Agent_Conn.ActiveucClient.GetHexKey(Agent_Conn.ActiveucClient.GetSysKey("SEQ_RPT"));
                string Sql = string.Format(@"
INSERT INTO SYS_RPT_SCHOOL7
(RPT_KEY,RPT_SERIAL_KEY,RPT_MST_KEY
,UNIVERSITY_KEY,CATEGORY,COUNT
,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}',N'{4}',N'{5}','{6}','{7}','{8}','{9}')"
                    , key[i], 1, Mstkey, dr["UNIVERSITY_KEY"], dr["CATEGORY"], dr["COUNT"]
                    , 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "0000001", 1);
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
            obj.Columns.Add("CATEGORY");
            obj.Columns.Add("COUNT");
            return obj;
        }
    }
}
