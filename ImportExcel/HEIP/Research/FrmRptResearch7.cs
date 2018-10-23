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
    public partial class FrmRptResearch7 : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmRptResearch7()
        {
            InitializeComponent();
        }

        public FrmRptResearch7(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        private void FrmRptResearch7_Load(object sender, EventArgs e)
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
                    try
                    {
                        StudentImport(ISheet, ref table);
                    }
                    catch (Exception ex)
                    {
                    }
                }

                workbook = null;
                ISheet = null;
            }
            return true;
        }

        public string GetFund_Category(string obj)
        {
            string Result = string.Empty;

            if (obj.Contains("全校總經費"))
                Result = "T";
            if (obj.Contains("政府部門資助"))
                Result = "G";
            if (obj.Contains("企業部門資助"))
                Result = "E";
            if (obj.Contains("其他單位資助"))
                Result = "O";
            return Result;
        }

        public string GetProject_Category(string obj)
        {
            string Result = string.Empty;

            if (obj.Contains("產學合作計畫"))
                Result = "A";
            if (obj.Contains("產學合作基礎/環境建構之補助計畫"))
                Result = "B";
            if (obj.Contains("學術研究計畫"))
                Result = "C";
            if (obj.Contains("委訓計畫"))
                Result = "D";
            if (obj.Contains("其他計畫"))
                Result = "E1";
            if (obj.Contains("全校總經費"))
                Result = "N";
            return Result;
        }

        public void InsertDataRow(string Header, string Cell, DataRow dr, ref DataTable dt)
        {
            double Count = 0;
            double.TryParse(Cell.Replace(",", "").Replace("_", "").Trim(), out Count);
            dr["DOLLAR"] = Count;
            dr["FUND_CATEGORY"] = GetFund_Category(Header);
            dr["PROJECT_CATEGORY"] = GetProject_Category(Header);
            DataRow newdr = dt.NewRow();
            newdr.ItemArray = dr.ItemArray;
            dt.Rows.Add(newdr);
        }

        public bool StudentImport(ISheet ISheet, ref DataTable dt)
        {
            int startRowCnt = 1;
            //if (!GetFirstRowData(ref ISheet))
            //{
            //    return false;
            //}
            string SheetName = ISheet.SheetName;
            string ProjectKind = string.Empty;
            string ProjectKindName = string.Empty;
            string Object = string.Empty;
            string ObjectName = string.Empty;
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
                            dr["YEAR"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學校代碼")
                        {
                            dr["UNIVERSITY_ID"] = crow.GetCell(j).ToString().PadLeft(4, '0');
                            dr["UNIVERSITY_KEY"] = Public.GetUniversityKey(dr["UNIVERSITY_ID"].ToString());
                        }
                        //if (headerRow.GetCell(j).ToString().Trim() == "學校代碼")
                        //{
                        //    dr["UNIVERSITY_ID"] = Public.GetTechUniversityID(crow.GetCell(j).ToString().PadLeft(4, '0')).PadLeft(4, '0');
                        //    dr["UNIVERSITY_KEY"] = Public.GetUniversityKey(dr["UNIVERSITY_ID"].ToString());
                        //}

                        //全校總經費	政府部門資助產學合作計畫	政府部門資助產學合作基礎/環境建構之補助計畫	政府部門資助學術研究計畫	政府部門資助委訓計畫	政府部門資助其他計畫	企業部門資助產學合作計畫	企業部門資助產學合作基礎/環境建構之補助計畫	企業部門資助委訓計畫	其他單位資助產學合作計畫	其他單位資助產學合作基礎/環境建構之補助計畫	其他單位資助委訓計畫

                        if (headerRow.GetCell(j).ToString().Trim() == "全校總經費")
                        {
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                            //double Count, OrgCount = 0;
                            //double.TryParse(crow.GetCell(j).ToString().Replace(",", "").Replace("_", "").Trim(), out Count);
                            //double.TryParse(dr["DOLLAR"].ToString().Replace(",", "").Replace("_", "").Trim(), out OrgCount);
                            //dr["DOLLAR"] = Count + OrgCount;
                            //dr["FUND_CATEGORY"] = GetFund_Category(headerRow.GetCell(j).ToString().Trim());
                            //dr["PROJECT_CATEGORY"] = GetProject_Category(headerRow.GetCell(j).ToString().Trim());
                            //DataRow newdr = dt.NewRow();
                            //newdr.ItemArray = dr.ItemArray;
                            //dt.Rows.Add(newdr);
                        }

                        if (headerRow.GetCell(j).ToString().Trim() == "政府部門資助產學合作計畫")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString().Trim() == "政府部門資助產學合作基礎/環境建構之補助計畫")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString().Trim() == "政府部門資助學術研究計畫")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString().Trim() == "政府部門資助委訓計畫")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString().Trim() == "政府部門資助其他計畫")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString().Trim() == "企業部門資助產學合作計畫")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString().Trim() == "企業部門資助產學合作基礎/環境建構之補助計畫")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString().Trim() == "企業部門資助委訓計畫")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString().Trim() == "其他單位資助產學合作計畫")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString().Trim() == "其他單位資助產學合作基礎/環境建構之補助計畫")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString().Trim() == "其他單位資助委訓計畫")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);

                        //if (headerRow.GetCell(j).ToString().Trim().Contains("其他單位資助委訓計畫"))
                        //{
                        //    if (headerRow.GetCell(j).ToString().Trim().Contains("全校總經費"))
                        //        dr["FUND_CATEGORY"] = 'T';
                        //    if (headerRow.GetCell(j).ToString().Trim().Contains("政府部門資助"))
                        //        dr["FUND_CATEGORY"] = 'G';
                        //    if (headerRow.GetCell(j).ToString().Trim().Contains("企業部門資助"))
                        //        dr["FUND_CATEGORY"] = 'E';
                        //    if (headerRow.GetCell(j).ToString().Trim().Contains("其他單位資助"))
                        //        dr["FUND_CATEGORY"] = 'O';
                        //    if (headerRow.GetCell(j).ToString().Trim().Contains("產學合作計畫"))
                        //        dr["PROJECT_CATEGORY"] = 'A';
                        //    if (headerRow.GetCell(j).ToString().Trim().Contains("產學合作基礎/環境建構之補助計畫"))
                        //        dr["PROJECT_CATEGORY"] = 'B';
                        //    if (headerRow.GetCell(j).ToString().Trim().Contains("學術研究計畫"))
                        //        dr["PROJECT_CATEGORY"] = 'C';
                        //    if (headerRow.GetCell(j).ToString().Trim().Contains("委訓計畫"))
                        //        dr["PROJECT_CATEGORY"] = 'D';
                        //    if (headerRow.GetCell(j).ToString().Trim().Contains("其他計畫"))
                        //        dr["PROJECT_CATEGORY"] = "E1";
                        //    if (headerRow.GetCell(j).ToString().Trim().Contains("全校總經費"))
                        //        dr["PROJECT_CATEGORY"] = 'N';
                        //    double Count, OrgCount = 0;
                        //    double.TryParse(crow.GetCell(j).ToString().Replace(",", "").Replace("_", "").Trim(), out Count);
                        //    double.TryParse(dr["DOLLAR"].ToString().Replace(",", "").Replace("_", "").Trim(), out OrgCount);
                        //    dr["DOLLAR"] = Count + OrgCount;
                        //}
                    }
                }
                //if (!string.IsNullOrEmpty(dr["UNIVERSITY_ID"].ToString().Trim()))
                //{
                //    dt.Rows.Add(dr);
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
            string Mstkey = Public.GetRptMstKey((int.Parse(data.Rows[0]["YEAR"].ToString())).ToString(), this.strSemester);
            List<string> lstsql = new List<string>();
            foreach (DataRow dr in data.Rows)
            {
                string key = Agent_Conn.ActiveucClient.GetHexKey(Agent_Conn.ActiveucClient.GetSysKey("SEQ_RPT"));
                string Sql = string.Format(@"
INSERT INTO SYS_RPT_RESEARCH7
(RPT_KEY,RPT_SERIAL_KEY,RPT_MST_KEY
,UNIVERSITY_KEY,FUND_CATEGORY,PROJECT_CATEGORY,DOLLAR
,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}')"
                    , key, 1, Mstkey, dr["UNIVERSITY_KEY"]
                    , dr["FUND_CATEGORY"], dr["PROJECT_CATEGORY"], dr["DOLLAR"]
                    , 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "0000001", 1);
                lstsql.Add(Sql);
            }
            string Error = string.Empty;
            Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
        }

        public DataTable Data()
        {
            DataTable obj = new DataTable();
            obj.Columns.Add("YEAR");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("UNIVERSITY_ID");
            obj.Columns.Add("FUND_CATEGORY");
            obj.Columns.Add("PROJECT_CATEGORY");
            obj.Columns.Add("DOLLAR", typeof(double));
            return obj;
        }
    }
}