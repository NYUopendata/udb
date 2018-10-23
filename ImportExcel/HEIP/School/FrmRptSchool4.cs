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
    public partial class FrmRptSchool4 : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        XSSFWorkbook workbook;
        ISheet sheet;
        public FrmRptSchool4()
        {
            InitializeComponent();
        }
        public FrmRptSchool4(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }
        private void FrmRptSchool4_Load(object sender, EventArgs e)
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

        public bool StudentImport(ISheet sheet, ref DataTable dt)
        {
            int startRowCnt = 1;
            //if (!GetFirstRowData(ref sheet))
            //{
            //    return false;
            //}
            string sheetName = sheet.SheetName;
            string GradeCol = string.Empty;
            string GradeValue = string.Empty;
            string GenderCol = string.Empty;
            string GenderValue = string.Empty;
            string strYear = string.Empty;

            for (int i = startRowCnt; i < sheet.LastRowNum + 1; i++)
            {
                DataRow dr = dt.NewRow();
                IRow crow = sheet.GetRow(i);
                IRow headerRow = sheet.GetRow(0);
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
                        if (headerRow.GetCell(j).ToString().Trim() == "建築名稱")
                        {
                            dr["ARCHITECTRUE_NAME"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "機構(或公司/業主)")
                        {
                            dr["PROPRIETOR"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "縣市別")
                        {
                            dr["CITY"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "租賃合約年數")
                        {
                            dr["RENT_YEAR"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "合約是否經法院公證")
                        {
                            switch (crow.GetCell(j).ToString().Trim())
                            {
                                case "是":
                                    dr["IS_NOTARIZE"] = "Y";
                                    break;
                                case "否":
                                    dr["IS_NOTARIZE"] = "N";
                                    break;
                                default:
                                    dr["IS_NOTARIZE"] = crow.GetCell(j).ToString().Trim();
                                    break;
                            }
                            
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "床位數(床)男")
                        {
                            dr["BUNK_MALE"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "床位數(床)女")
                        {
                            dr["BUNK_FEMALE"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "收費標準最高")
                        {
                            dr["MAX_OUTLAYS"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "收費標準最低")
                        {
                            dr["MIN_OUTLAYS"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "所有權狀面積")
                        {

                            decimal.TryParse(crow.GetCell(j).ToString().Trim().Replace("'", "''").Replace(",", "").Replace("_", "").Trim(), out AREA_TYPE_A);
                            dr["MUNIMENT_AREA"] = AREA_TYPE_A;
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "使用執照面積")
                        {

                            decimal.TryParse(crow.GetCell(j).ToString().Trim().Replace("'", "''").Replace(",", "").Replace("_", "").Trim(), out AREA_TYPE_A);
                            dr["LICENSE_NAME"] = AREA_TYPE_A;
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "租約開始時間")
                        {
                            dr["BEGIN_DATE"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "租約結束時間")
                        {
                            dr["END_DATE"] = crow.GetCell(j).ToString().Trim();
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
            string Mstkey = Public.GetRptMstKey(data.Rows[0]["YEAR"].ToString(), data.Rows[0]["SEMESTER"].ToString());
            List<string> lstsql = new List<string>();
            SysSeq api = new SysSeq();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", data.Rows.Count);
            int i = 0;
            foreach (DataRow dr in data.Rows)
            {

                //string key = Agent_Conn.ActiveucClient.GetHexKey(Agent_Conn.ActiveucClient.GetSysKey("SEQ_RPT"));
                string Sql = string.Format(@"
INSERT INTO SYS_RPT_SCHOOL4
(RPT_KEY,RPT_SERIAL_KEY,RPT_MST_KEY

,UNIVERSITY_KEY,ARCHITECTRUE_NAME,PROPRIETOR,CITY,RENT_YEAR,IS_NOTARIZE
,MUNIMENT_AREA,LICENSE_NAME,BEGIN_DATE,END_DATE,MAX_OUTLAYS
,MIN_OUTLAYS,BUNK_FEMALE,BUNK_MALE

,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}',N'{4}',N'{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}','{15}','{16}','{17}','{18}','{19}','{20}')"
                    , key[i], 1, Mstkey, dr["UNIVERSITY_KEY"]
                    , dr["ARCHITECTRUE_NAME"], dr["PROPRIETOR"], dr["CITY"], dr["RENT_YEAR"], dr["IS_NOTARIZE"]
                    , dr["MUNIMENT_AREA"], dr["LICENSE_NAME"], dr["BEGIN_DATE"], dr["END_DATE"], dr["MAX_OUTLAYS"]
                    , dr["MIN_OUTLAYS"], dr["BUNK_FEMALE"], dr["BUNK_MALE"]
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
            obj.Columns.Add("ARCHITECTRUE_NAME");
            obj.Columns.Add("PROPRIETOR");
            obj.Columns.Add("CITY");
            obj.Columns.Add("RENT_YEAR");
            obj.Columns.Add("IS_NOTARIZE");
            obj.Columns.Add("MUNIMENT_AREA");
            obj.Columns.Add("LICENSE_NAME");
            obj.Columns.Add("BEGIN_DATE");
            obj.Columns.Add("END_DATE");
            obj.Columns.Add("MAX_OUTLAYS");
            obj.Columns.Add("MIN_OUTLAYS");
            obj.Columns.Add("BUNK_FEMALE");
            obj.Columns.Add("BUNK_MALE");
            return obj;
        }
    }
}
