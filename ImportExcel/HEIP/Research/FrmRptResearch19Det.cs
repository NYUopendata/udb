using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ImportExcel.HEIP.Research
{
    public partial class FrmRptResearch19Det : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;
        public FrmRptResearch19Det()
        {
            InitializeComponent();
        }

        public FrmRptResearch19Det(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        public DataTable Data()
        {
            DataTable obj = new DataTable();
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("UNIVERSITY_ID");
            obj.Columns.Add("NAME");
            obj.Columns.Add("UNICODE");
            obj.Columns.Add("UNIT_NAME");
            obj.Columns.Add("UNIT_B_DATE");
            obj.Columns.Add("UNIT_E_DATE");
            return obj;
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
                    ISheet = workbook.GetSheetAt(i);

                    DataTable table = Data();
                    if (ISheet == null)
                        continue;
                    StudentImport(ISheet, ref table);
                }

                workbook = null;
                ISheet = null;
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
            string SheetName = ISheet.SheetName;
            string GradeCol = string.Empty;
            string GradeValue = string.Empty;
            string GenderCol = string.Empty;
            string GenderValue = string.Empty;
            string strYear = string.Empty;
            for (int i = startRowCnt; i < ISheet.LastRowNum + 1; i++)
            {
                DataRow dr = dt.NewRow();
                IRow crow = ISheet.GetRow(i);
                IRow headerRow = ISheet.GetRow(0);
                if (crow == null)
                    continue;
                bool Insert = true;
                for (int j = crow.FirstCellNum; j < crow.LastCellNum; j++)
                {
                    if (crow != null && crow.GetCell(j) != null && crow.GetCell(j).ToString().Trim() != string.Empty)
                    {
                        if (headerRow.GetCell(j).ToString().Trim() == "年度")
                        {
                            strYear = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學校代碼")
                        {
                            dr["UNIVERSITY_ID"] = crow.GetCell(j).ToString().PadLeft(4, '0');
                            dr["UNIVERSITY_KEY"] = Public.GetUniversityKey(dr["UNIVERSITY_ID"].ToString());
                            UniName = dr["UNIVERSITY_KEY"].ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "公司(行號)名稱")
                        {
                            dr["NAME"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "統一編號")
                        {
                            dr["UNICODE"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "育成單位名稱")
                        {
                            dr["UNIT_NAME"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "進駐期間起")
                        {
                            dr["UNIT_B_DATE"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "進駐期間迄")
                        {
                            dr["UNIT_E_DATE"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "進駐期間")
                        {
                            if (crow.GetCell(j).ToString().Trim().Length > 0)
                            {
                                string[] obj = crow.GetCell(j).ToString().Trim().Split('~');
                                if (obj[0].Length > 0)
                                    dr["UNIT_B_DATE"] = obj[0].ToString();
                                if (obj[1].Length>0)
                                    dr["UNIT_E_DATE"] = obj[1].ToString();
                            }
                        }
                    }
                }
                if (!string.IsNullOrEmpty(dr["UNIVERSITY_ID"].ToString().Trim()))
                {
                    dt.Rows.Add(dr);
                }
                if (TempUniName == string.Empty)
                    TempUniName = UniName;
                else if (TempUniName != string.Empty && TempUniName != UniName)
                {
                    SqlExecute(dt);
                    dt.Rows.Clear();
                    TempUniName = UniName;
                }
            }
            SqlExecute(dt);
            return true;
        }

        public void SqlExecute(DataTable data)
        {
            string Mstkey = Public.GetRptMstKey((int.Parse(this.strYear)).ToString(), this.strSemester);
            List<string> lstsql = new List<string>();
            foreach (DataRow dr in data.Rows)
            {
                string key = Agent_Conn.ActiveucClient.GetHexKey(Agent_Conn.ActiveucClient.GetSysKey("SEQ_RPT"));
                string Sql = string.Format(@"
INSERT INTO SYS_RPT_RESEARCH19_DET
(RPT_KEY
,RPT_SERIAL_KEY
,RPT_MST_KEY
,NAME
,UNICODE
,UNIVERSITY_KEY
,UNIT_NAME
,UNIT_B_DATE
,UNIT_E_DATE
,ACTIVE
,TRX_DATE
,TRX_USER_KEY
,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}','{4}',N'{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}')"
                    , key, 1, Mstkey, dr["NAME"], dr["UNICODE"], dr["UNIVERSITY_KEY"]
                    , dr["UNIT_NAME"], dr["UNIT_B_DATE"]
                    , dr["UNIT_E_DATE"]
                    , 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "0000001", 1);
                lstsql.Add(Sql);
            }
            string Error = string.Empty;
            Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
        }
    }
}
