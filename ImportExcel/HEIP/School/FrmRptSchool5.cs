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
    public partial class FrmRptSchool5 : BaseForm, ImportAction
    {
          public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        XSSFWorkbook workbook;
        ISheet ISheet;
        public FrmRptSchool5()
        {
            InitializeComponent();
        }
        public FrmRptSchool5(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }
        private void FrmRptSchool5_Load(object sender, EventArgs e)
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
                        if (headerRow.GetCell(j).ToString().Trim() == "縣市別代碼")
                        {
                            dr["COUNTY"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "縣市別")
                        {
                            dr["COUNTY"] = Public.GetCountID(crow.GetCell(j).ToString().Trim());
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學生類別")
                        {
                            switch(crow.GetCell(j).ToString().Trim())
                            {
                                case "一年級學生":
                                    dr["RESIDENT_IDENTIFICATION"] = "Y";
                                    break;
                                case "非一年級學生":
                                    dr["RESIDENT_IDENTIFICATION"] = "N";
                                    break;
                                case "其他":
                                    dr["RESIDENT_IDENTIFICATION"] = "O";
                                    break;
                                default:
                                    dr["RESIDENT_IDENTIFICATION"] = crow.GetCell(j).ToString().Trim();
                                    break;
                            }
                            
                        }
                        string Gender = "女";
                        if (headerRow.GetCell(j).ToString().Trim() == string.Format("申請學校宿舍人數({0})",Gender))
                        {
                            decimal.TryParse(crow.GetCell(j).ToString().Trim().Replace("'", "''").Replace(",", "").Replace("_", "").Trim(), out AREA_TYPE_A);
                            dr["COUNT"] = AREA_TYPE_A;
                            if (headerRow.GetCell(j).ToString().Trim().Contains("女"))
                                dr["GENDER"] = "Female";
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            dr["DORMITORY_TYPE"] = "A";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == string.Format("學校自有宿舍住宿人數({0})", Gender))
                        {
                            decimal.TryParse(crow.GetCell(j).ToString().Trim().Replace("'", "''").Replace(",", "").Replace("_", "").Trim(), out AREA_TYPE_A);
                            dr["COUNT"] = AREA_TYPE_A;
                            if (headerRow.GetCell(j).ToString().Trim().Contains("女"))
                                dr["GENDER"] = "Female";
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            dr["DORMITORY_TYPE"] = "B";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == string.Format("學校租賃宿舍住宿人數({0})", Gender))
                        {
                            decimal.TryParse(crow.GetCell(j).ToString().Trim().Replace("'", "''").Replace(",", "").Replace("_", "").Trim(), out AREA_TYPE_A);
                            dr["COUNT"] = AREA_TYPE_A;
                            if (headerRow.GetCell(j).ToString().Trim().Contains("女"))
                                dr["GENDER"] = "Female";
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            dr["DORMITORY_TYPE"] = "C";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == string.Format("校外租屋學生數({0})", Gender))
                        {
                            decimal.TryParse(crow.GetCell(j).ToString().Trim().Replace("'", "''").Replace(",", "").Replace("_", "").Trim(), out AREA_TYPE_A);
                            dr["COUNT"] = AREA_TYPE_A;
                            if (headerRow.GetCell(j).ToString().Trim().Contains("女"))
                                dr["GENDER"] = "Female";
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            dr["DORMITORY_TYPE"] = "D";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                    }
                }
                //if (!string.IsNullOrEmpty(dr["UNIVERSITY_ID"].ToString().Trim())
                //    && !string.IsNullOrEmpty(dr["COUNTY"].ToString().Trim()))
                //{
                //    DataRow[] drold = dt.Select(string.Format(@"UNIVERSITY_ID='{0}' AND COUNTY='{1}' AND YEAR='{2}'"
                //       , dr["UNIVERSITY_ID"].ToString(), dr["COUNTY"].ToString(), dr["YEAR"].ToString()));
                //    if (drold.Length > 0)
                //        drold[0]["COUNT"] = int.Parse(drold[0]["COUNT"].ToString()) + int.Parse(dr["COUNT"].ToString());
                //    else
                //        dt.Rows.Add(dr);
                //}
                //else
                //{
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
            
            List<string> lstsql = new List<string>();
            SysSeq api = new SysSeq();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", data.Rows.Count);
            int i = 0;
            foreach (DataRow dr in data.Rows)
            {
                string Mstkey = Public.GetRptMstKey(dr["YEAR"].ToString(), dr["SEMESTER"].ToString());
                //string key = Agent_Conn.ActiveucClient.GetHexKey(Agent_Conn.ActiveucClient.GetSysKey("SEQ_RPT"));
                string Sql = string.Format(@"
INSERT INTO SYS_RPT_SCHOOL5
(RPT_KEY,RPT_SERIAL_KEY,RPT_MST_KEY
,UNIVERSITY_KEY,COUNTY,DORMITORY_TYPE,GENDER,COUNT
,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,RESIDENT_IDENTIFICATION)
VALUES
('{0}','{1}','{2}','{3}',N'{4}',N'{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}')"
                    , key[i], 1, Mstkey, dr["UNIVERSITY_KEY"]
                    , dr["COUNTY"], dr["DORMITORY_TYPE"], dr["GENDER"], dr["COUNT"]
                    , 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "0000001", 1, dr["RESIDENT_IDENTIFICATION"]);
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
            obj.Columns.Add("COUNTY");
            obj.Columns.Add("DORMITORY_TYPE");
            obj.Columns.Add("RESIDENT_IDENTIFICATION");
            obj.Columns.Add("GENDER");
            obj.Columns.Add("COUNT");
            return obj;
        }
    }
}
