using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System.IO;
using HEIP.Web.Api;
using IP_Web.DataAccess.IP;

namespace ImportExcel
{
    public partial class FrmRptTeacherResearchSponsor : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;
        public FrmRptTeacherResearchSponsor()
        {
            InitializeComponent();
        }

        public FrmRptTeacherResearchSponsor(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        public DataTable Data()
        {
            DataTable obj = new DataTable();
            obj.Columns.Add("YEAR");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("UNIVERSITY_ID");
            obj.Columns.Add("DEPARTMENT_ID");
            obj.Columns.Add("DEPARTMENT_NAME");
            obj.Columns.Add("DIRECTOR_TYPE");
            obj.Columns.Add("DIRECTOR");
            obj.Columns.Add("PROJECT_ID");
            obj.Columns.Add("PROJECT_NAME");
            obj.Columns.Add("SPONSOR");
            obj.Columns.Add("DOLLAR", typeof(int));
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

        public void SqlExecute(DataTable data)
        {
            string Mstkey = Public.GetRptMstKey(data.Rows[0]["YEAR"].ToString(), "0");
            List<string> lstsql = new List<string>();
            //string[] key = Agent_Conn.ActiveucClient.GetHexKey(Agent_Conn.ActiveucClient.GetSysKey("SEQ_RPT"),);
            SysSeq api = new SysSeq();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", data.Rows.Count);
            int i = 0;
            foreach (DataRow dr in data.Rows)
            {
                
                string Sql = string.Format(@"
INSERT INTO SYS_RPT_TEACHER_RESEARCH_SPONSOR
(RPT_KEY,
RPT_SERIAL_KEY,
RPT_MST_KEY,
UNIVERSITY_KEY,
DEPARTMENT_ID,
DEPARTMENT_NAME,
DIRECTOR_TYPE,
DIRECTOR,
PROJECT_ID,
PROJECT_NAME,
SPONSOR,
DOLLAR,
ACTIVE,
TRX_DATE,
TRX_USER_KEY,
TRX_USER_SERIAL_KEY
)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}',N'{9}'
,'{10}','{11}','{12}','{13}','{14}','{15}')"
                    , key[i].Replace('[', ' ').Replace(']', ' ').Trim(), 1, Mstkey, dr["UNIVERSITY_KEY"]
                    , dr["DEPARTMENT_ID"], dr["DEPARTMENT_NAME"], dr["DIRECTOR_TYPE"], dr["DIRECTOR"], dr["PROJECT_ID"], dr["PROJECT_NAME"]
                    , dr["SPONSOR"], dr["DOLLAR"]
                    , 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "0000001", 1);
                lstsql.Add(Sql);
                i++;
            }
            string Error = string.Empty;
            Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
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
                            dr["YEAR"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學校代碼")
                        {
                            dr["UNIVERSITY_ID"] = crow.GetCell(j).ToString().PadLeft(4, '0');
                            dr["UNIVERSITY_KEY"] = Public.GetUniversityKey(dr["UNIVERSITY_ID"].ToString());
                        }
                        if (headerRow.GetCell(j).ToString() == "學校名稱")
                        {
                            UniName = crow.GetCell(j).ToString();
                        }
                        //if (headerRow.GetCell(j).ToString().Trim() == "單位代碼")
                        //{
                        //    dr["DEPARTMENT_ID"] = Public.Hedb_Department_ID_Transfer(crow.GetCell(j).ToString().Trim());
                        //}
                        if (headerRow.GetCell(j).ToString().Trim() == "學系代碼")
                        {
                            dr["DEPARTMENT_ID"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學系名稱")
                        {
                            dr["DEPARTMENT_NAME"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "計畫主持人類別")
                        {
                            dr["DIRECTOR_TYPE"] = Public.GetCombolist_DataID(crow.GetCell(j).ToString().Trim(), "RESEARCH4");
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "計畫主持人類別代碼")
                        {
                            dr["DIRECTOR_TYPE"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "計畫主持人姓名")
                        {
                            dr["DIRECTOR"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "計畫編號")
                        {
                            dr["PROJECT_ID"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "計畫名稱")
                        {
                            dr["PROJECT_NAME"] = crow.GetCell(j).ToString().Trim().Replace("'", "''");
                        }

                        //教育部 科技部 經濟部 勞動部 農委會 其他政府部門  小計 企業資助金額  其他單位資助金額 學校自籌金額

                        if (headerRow.GetCell(j).ToString().Trim() == "教育部")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString().Trim() == "科技部")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString().Trim() == "經濟部")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString().Trim() == "勞動部")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString().Trim() == "農委會")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString().Trim() == "其他政府部門")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString().Trim() == "企業資助金額")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString().Trim() == "其他單位資助金額")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString().Trim() == "學校自籌金額")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                    }
                }
            }
            SqlExecute(dt);
            return true;
        }

        public void InsertDataRow(string Header, string Cell, DataRow dr, ref DataTable dt)
        {
            //G1：教育部
            //G2：科技部
            //G3：經濟部
            //G4：勞動部
            //G5：農委會
            //G6：其他政府部門
            //E：企業資助
            //O：其他單位資助
            //S：學校自籌

            double Count = 0;
            double.TryParse(Cell.Replace(",", "").Replace("_", "").Trim(), out Count);
            dr["DOLLAR"] = Count;
            if (Header.Contains("教育部"))
                dr["SPONSOR"] = "G1";
            if (Header.Contains("科技部"))
                dr["SPONSOR"] = "G2";
            if (Header.Contains("經濟部"))
                dr["SPONSOR"] = "G3";
            else if (Header.Contains("勞動部"))
                dr["SPONSOR"] = "G4";
            else if (Header.Contains("農委會"))
                dr["SPONSOR"] = "G5";
            else if (Header.Contains("其他政府部門"))
                dr["SPONSOR"] = "G6";
            else if (Header.Contains("企業資助金額"))
                dr["SPONSOR"] = "E";
            else if (Header.Contains("其他單位資助金額"))
                dr["SPONSOR"] = "O";
            else if (Header.Contains("學校自籌金額"))
                dr["SPONSOR"] = "S";
            DataRow newdr = dt.NewRow();
            newdr.ItemArray = dr.ItemArray;
            dt.Rows.Add(newdr);
        }

        private void FrmRptTeacherResearchSponsor_Load(object sender, EventArgs e)
        {

        }
    }
}
