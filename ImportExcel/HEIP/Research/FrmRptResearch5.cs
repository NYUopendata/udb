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
    public partial class FrmRptResearch5 : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        XSSFWorkbook workbook;
        ISheet sheet;
        public FrmRptResearch5()
        {
            InitializeComponent();
        }

        public FrmRptResearch5(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }
        private void FrmRptResearch5_Load(object sender, EventArgs e)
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
                        if (headerRow.GetCell(j).ToString().Trim() == "舉辦方式")
                        {
                            switch (crow.GetCell(j).ToString().Trim())
                            {
                                case "學校主辦":
                                    dr["EXHIBITION_MODE"] = "A";
                                    break;
                                case "學校協辦":
                                    dr["EXHIBITION_MODE"] = "B";
                                    break;
                                default:
                                    dr["EXHIBITION_MODE"] = crow.GetCell(j).ToString().Trim();
                                    break;
                            }
                        }
                        if (headerRow.GetCell(j).ToString() == "會議舉行國家/地區名稱")
                            dr["AREA"] = Public.GetNationid(crow.GetCell(j).ToString());
                        if (headerRow.GetCell(j).ToString().Trim() == "會議舉行國家/地區代碼")
                        {
                            dr["AREA"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "會議名稱")
                        {
                            dr["CONFERENCE_NAME"] = crow.GetCell(j).ToString().Trim().Replace("'", "''");
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "開始日期")
                        {

                            DateTime Date = new DateTime();
                             DateTime.TryParse(crow.GetCell(j).ToString().Trim(),out Date );
                            dr["BEGIN_DATE"] = Date.ToString("yyyy/MM/dd");
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "結束日期")
                        {
                            DateTime Date = new DateTime();
                            DateTime.TryParse(crow.GetCell(j).ToString().Trim(), out Date);
                            dr["END_DATE"] = Date.ToString("yyyy/MM/dd");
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
            string Mstkey = Public.GetRptMstKey(data.Rows[0]["YEAR"].ToString(), "0");
            List<string> lstsql = new List<string>();
            SysSeq api = new SysSeq();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", data.Rows.Count);
            int i = 0;
            foreach (DataRow dr in data.Rows)
            {

                //string key = Agent_Conn.ActiveucClient.GetHexKey(Agent_Conn.ActiveucClient.GetSysKey("SEQ_RPT"));
                string Sql = string.Format(@"
INSERT INTO SYS_RPT_RESEARCH5
(RPT_KEY,RPT_SERIAL_KEY,RPT_MST_KEY
,UNIVERSITY_KEY,EXHIBITION_MODE,AREA,CONFERENCE_NAME,BEGIN_DATE,END_DATE
,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}','{4}',N'{5}',N'{6}','{7}','{8}','{9}','{10}','{11}','{12}')"
                    , key[i], 1, Mstkey, dr["UNIVERSITY_KEY"]
                    , dr["EXHIBITION_MODE"], dr["AREA"], dr["CONFERENCE_NAME"], dr["BEGIN_DATE"], dr["END_DATE"]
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
            obj.Columns.Add("EXHIBITION_MODE");
            obj.Columns.Add("AREA");
            obj.Columns.Add("CONFERENCE_NAME");
            obj.Columns.Add("BEGIN_DATE");
            obj.Columns.Add("END_DATE");
            return obj;
        }
    }
}
