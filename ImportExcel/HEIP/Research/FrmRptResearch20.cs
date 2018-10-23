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

namespace ImportExcel
{
    public partial class FrmRptResearch20 : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmRptResearch20()
        {
            InitializeComponent();
        }

        public FrmRptResearch20(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        private void FrmRptResearch20_Load(object sender, EventArgs e)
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

        public bool StudentImport(NPOI.SS.UserModel.ISheet Sheet, ref DataTable dt)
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
                        if (headerRow.GetCell(j).ToString().Trim() == "公司名稱")
                        {
                            dr["NAME"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "統一編號")
                        {
                            dr["UNICODE"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "成立時間")
                        {
                            dr["B_DATE"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "曾任職於學校之專任教師")
                        {
                            dr["T1_COUNT"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "現職為專任教師並兼職公司職務者")
                        {
                            dr["T2_COUNT"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "現職專任教師借調至公司擔任職務者")
                        {
                            dr["T3_COUNT"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "在學學生")
                        {
                            dr["S1_COUNT"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "休退學生")
                        {
                            dr["S3_COUNT"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "近5學年畢業之學生")
                        {
                            dr["S3"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "其他")
                        {
                            dr["OTHER_COUNT"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "年營業額")
                        {
                            dr["A1"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學校資金投入")
                        {
                            dr["A2"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學校技術入股")
                        {
                            dr["A3"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "非本校資金投入")
                        {
                            dr["A4"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "回饋學校之金額")
                        {
                            dr["A5"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "是否曾進駐育成單位")
                        {
                            dr["YN_UNIT"] = crow.GetCell(j).ToString().Trim();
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
                                dr["UNIT_B_DATE"] = obj[0].ToString();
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
INSERT INTO SYS_RPT_RESEARCH20
(RPT_KEY,RPT_SERIAL_KEY,RPT_MST_KEY,UNIVERSITY_KEY
,NAME,UNICODE,B_DATE,T1_COUNT,T2_COUNT,T3_COUNT,S1_COUNT,S3_COUNT,S3
,OTHER_COUNT,A1,A2,A3,A4,A5,YN_UNIT,UNIT_B_DATE,UNIT_E_DATE
,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}','{15}','{16}','{17}','{18}','{19}','{20}','{21}','{22}','{23}','{24}','{25}')"
                    , key, 1, Mstkey, dr["UNIVERSITY_KEY"]
                    , dr["NAME"], dr["UNICODE"], dr["B_DATE"], dr["T1_COUNT"], dr["T2_COUNT"], dr["T3_COUNT"], dr["S1_COUNT"], dr["S3_COUNT"], dr["S3"]
                    , dr["OTHER_COUNT"], dr["A1"], dr["A2"], dr["A3"], dr["A4"], dr["A5"], dr["YN_UNIT"], dr["UNIT_B_DATE"], dr["UNIT_E_DATE"]
                    , 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "0000001", 1);
                lstsql.Add(Sql);
            }
            string Error = string.Empty;
            Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
        }

        public DataTable Data()
        {
            DataTable obj = new DataTable();
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("UNIVERSITY_ID");
            obj.Columns.Add("NAME");
            obj.Columns.Add("UNICODE");
            obj.Columns.Add("B_DATE");
            obj.Columns.Add("T1_COUNT");
            obj.Columns.Add("T2_COUNT");
            obj.Columns.Add("T3_COUNT");
            obj.Columns.Add("S1_COUNT");
            obj.Columns.Add("S3_COUNT");
            obj.Columns.Add("S3");
            obj.Columns.Add("OTHER_COUNT");
            obj.Columns.Add("A1");
            obj.Columns.Add("A2");
            obj.Columns.Add("A3");
            obj.Columns.Add("A4");
            obj.Columns.Add("A5");
            obj.Columns.Add("YN_UNIT");
            obj.Columns.Add("UNIT_B_DATE");
            obj.Columns.Add("UNIT_E_DATE");
            return obj;
        }
    }
}