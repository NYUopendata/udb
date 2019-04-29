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
using IP_Web.DataAccess.IP;

namespace ImportExcel
{
    public partial class FrmRptSchool9 : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmRptSchool9()
        {
            InitializeComponent();
        }

        public FrmRptSchool9(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        private void FrmRptSchool9_Load(object sender, EventArgs e)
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

        public bool StudentImport(ISheet ISheet, ref DataTable dt)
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
                        if (headerRow.GetCell(j).ToString().Trim() == "助學措施類別")
                        {
                            switch (crow.GetCell(j).ToString().Trim())
                            {
                                case "大專校院弱勢學生助學金":
                                    dr["MEASURES_KIND"] = "A";
                                    break;

                                case "工讀助學金":
                                    dr["MEASURES_KIND"] = "E";
                                    break;

                                case "生活助學金":
                                    dr["MEASURES_KIND"] = "B";
                                    break;

                                case "研究生獎助學金":
                                    dr["MEASURES_KIND"] = "F";
                                    break;

                                case "緊急紓困助學金":
                                    dr["MEASURES_KIND"] = "C";
                                    break;

                                case "住宿優惠":
                                    dr["MEASURES_KIND"] = "D";
                                    break;

                                default:
                                    dr["MEASURES_KIND"] = crow.GetCell(j).ToString().Trim();
                                    break;
                            }
                        }
                        //dr["MEASURES_KIND"] = "A";
                        string Gender = "女";
                        if (headerRow.GetCell(j).ToString().Trim() == string.Format("補助人數(次){0}", Gender))
                        {
                            decimal.TryParse(crow.GetCell(j).ToString().Trim().Replace("'", "''").Replace(",", "").Replace("_", "").Trim(), out AREA_TYPE_A);
                            dr["COUNT"] = AREA_TYPE_A;
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            if (headerRow.GetCell(j).ToString().Trim().Contains("女"))
                                dr["GENDER"] = "Female";
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == string.Format("教育部補助經費{0}", Gender))
                        {
                            decimal.TryParse(crow.GetCell(j).ToString().Trim().Replace("'", "''").Replace(",", "").Replace("_", "").Trim(), out AREA_TYPE_A);
                            dr["MOE_DOLLAR"] = AREA_TYPE_A;
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == string.Format("學校自籌經費{0}", Gender))
                        {
                            decimal.TryParse(crow.GetCell(j).ToString().Trim().Replace("'", "''").Replace(",", "").Replace("_", "").Trim(), out AREA_TYPE_A);
                            dr["SCHOOL_DOLLAR"] = AREA_TYPE_A;
                        }
                    }
                }
                if (!string.IsNullOrEmpty(dr["UNIVERSITY_ID"].ToString().Trim()))
                {
                    dt.Rows.Add(dr);
                }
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
            string Mstkey = Public.GetRptMstKey(data.Rows[0]["YEAR"].ToString(), "1");
            string[] key = IPEntities.GetsysKey("SEQ_RPT", data.Rows.Count);
            int i = 0;
            List<string> lstsql = new List<string>();
            foreach (DataRow dr in data.Rows)
            {
                //string key = Agent_Conn.ActiveucClient.GetHexKey(Agent_Conn.ActiveucClient.GetSysKey("SEQ_RPT"));
                string Sql = string.Format(@"
INSERT INTO SYS_RPT_SCHOOL9
(RPT_KEY,RPT_SERIAL_KEY,RPT_MST_KEY
,UNIVERSITY_KEY,MEASURES_KIND,GENDER,COUNT,MOE_DOLLAR,SCHOOL_DOLLAR
,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}',N'{4}',N'{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}')"
                    , key[i], 1, Mstkey, dr["UNIVERSITY_KEY"], dr["MEASURES_KIND"], dr["GENDER"], dr["COUNT"], dr["MOE_DOLLAR"], dr["SCHOOL_DOLLAR"]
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
            obj.Columns.Add("MEASURES_KIND");
            obj.Columns.Add("GENDER");
            obj.Columns.Add("COUNT");
            obj.Columns.Add("MOE_DOLLAR");
            obj.Columns.Add("SCHOOL_DOLLAR");
            return obj;
        }
    }
}