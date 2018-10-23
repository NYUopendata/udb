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

namespace ImportExcel
{
    public partial class FrmRptResearch2 : BaseForm
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        XSSFWorkbook workbook;
        ISheet ISheet;
        public FrmRptResearch2()
        {
            InitializeComponent();
        }

        public FrmRptResearch2(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        private void FrmRptReseach2_Load(object sender, EventArgs e)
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
        public DataTable Research2()
        {
            DataTable obj = new DataTable();
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("UNIVERSITY_ID");
            obj.Columns.Add("UNIVERSITY_NAME");
            obj.Columns.Add("NATIONAL_SCIENCE", typeof(int));
            obj.Columns.Add("INTERNATIONAL_SCIENCE", typeof(int));
            obj.Columns.Add("NATIONAL_OTHER", typeof(int));
            obj.Columns.Add("INTERNATIONAL_OTHER", typeof(int));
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

                    DataTable table = Research2();
                    if (ISheet == null)
                        continue;
                    StudentImport(ISheet, ref table);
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
                        if (headerRow.GetCell(j).ToString().Trim() == "年度")
                        {
                            strYear = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學校代碼")
                        {
                            dr["UNIVERSITY_ID"] = crow.GetCell(j).ToString().PadLeft(4, '0');
                            dr["UNIVERSITY_KEY"] = Public.GetUniversityKey(dr["UNIVERSITY_ID"].ToString());
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "獲學術榮譽獎總人次全國性")
                        {
                            dr["NATIONAL_SCIENCE"] = crow.GetCell(j).ToString().Replace("_", "").Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "獲學術榮譽獎總人次國際性")
                        {
                            dr["INTERNATIONAL_SCIENCE"] = crow.GetCell(j).ToString().Replace("_", "").Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "獲創作、競賽、展演等榮譽獎項總人次全國性")
                        {
                            dr["NATIONAL_OTHER"] = crow.GetCell(j).ToString().Replace("_", "").Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "獲創作、競賽、展演等榮譽獎項總人次國際性")
                        {
                            dr["INTERNATIONAL_OTHER"] = crow.GetCell(j).ToString().Replace("_","").Trim();
                        }
                    }
                }
                if (!string.IsNullOrEmpty(dr["UNIVERSITY_ID"].ToString().Trim()) && strYear == this.strYear)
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
            string Mstkey = Public.GetRptMstKey((int.Parse(this.strYear)).ToString(), "1");
            List<string> lstsql = new List<string>();
            foreach (DataRow dr in data.Rows)
            {

                string key = Agent_Conn.ActiveucClient.GetHexKey(Agent_Conn.ActiveucClient.GetSysKey("SEQ_RPT"));


                string Sql = string.Format(@"
INSERT INTO SYS_RPT_RESEARCH2
(RPT_KEY,RPT_SERIAL_KEY,RPT_MST_KEY
,UNIVERSITY_KEY,NATIONAL_SCIENCE,INTERNATIONAL_SCIENCE
,NATIONAL_OTHER,INTERNATIONAL_OTHER
,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}')"
                    , key, 1, Mstkey, dr["UNIVERSITY_KEY"]
                    , dr["NATIONAL_SCIENCE"], dr["INTERNATIONAL_SCIENCE"], dr["NATIONAL_OTHER"], dr["INTERNATIONAL_OTHER"]
                    , 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "0000001", 1);
                lstsql.Add(Sql);
            }
            string Error = string.Empty;
            Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
        }
    }
}
