using NPOI.XSSF.UserModel;
using NPOI.SS.UserModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using ImportExcel.UlistInputModel;

namespace ImportExcel
{
    public partial class Form1 : Form
    {
        private XSSFWorkbook workbook;
        private ISheet sheet;

        private string[] SheetNames = { "學校", "學校(2)", "校區", "學院", "學系", "一系多所", "學制", "系聘教師", "系所主管", "院聘教師", "院聘主管", "行政主管", "行政教師" };
        private ConnDB objConn = new ConnDB();
        private Dictionary<string, Organization> UniversityList;
        private DataTable dtUniversity;
        private DataTable dtUniversityArea;
        private DataTable dtCollege;
        private DataTable dtCollegeGroup;
        private DataTable dtDepartmentDet;
        private DataTable dtDepartment;
        private DataTable dtDepartmentTeacher;
        private DataTable dtColegeTeacher;
        private DataTable dtUniversityTeacher;
        private DataTable dtTeacher;

        public Form1()
        {
            InitializeComponent();
        }

        public void InitialTable()
        {
            //dtUniversity = objConn.GetDataReader("SELECT * FROM SYS_B_UNIVERSITY", "University");
            //dtUniversityArea = objConn.GetDataReader("SELECT * FROM SYS_B_UNIVERSITY_AREA", "");
            //dtCollege = objConn.GetDataReader("SELECT * FROM SYS_B_COLLEGE", "");
            //dtCollegeGroup = objConn.GetDataReader("SELECT * FROM SYS_B_COLLEGE_GROUP", "");
            //dtDepartment = objConn.GetDataReader("SELECT * FROM SYS_B_DEPARTMENT", "");
            //dtDepartmentDet = objConn.GetDataReader("SELECT * FROM SYS_B_DEP_DET", "");
            //dtDepartmentTeacher = objConn.GetDataReader("SELECT * FROM SYS_B_DEP_TEA", "");
            //dtColegeTeacher = objConn.GetDataReader("SELECT * FROM SYS_B_COL_TEA", "");
            //dtUniversityTeacher = objConn.GetDataReader("SELECT * FROM SYS_B_UNI_TEA ", "");
            //dtTeacher = objConn.GetDataReader("SELECT * FROM SYS_B_TEACHER", "");
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                InitialDirectory = "c:\\",
                Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*",
                FilterIndex = 2,
                RestoreDirectory = true
            };
            InitialTable();
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                if (!File.Exists(openFileDialog.FileName))
                {
                    return;
                }
                FileStream fs = File.OpenRead(openFileDialog.FileName);
                workbook = new XSSFWorkbook(fs);
                UniversityList = new Dictionary<string, Organization>();
                for (int i = 0; i < SheetNames.Length; i++)
                {
                    if (i >= workbook.NumberOfSheets)
                        continue;
                    sheet = workbook.GetSheetAt(i);

                    DataTable table = new DataTable();
                    if (sheet == null)
                        continue;
                    //StartImport(sheet, table);
                }
                //ImportUniversity(UniversityList);

                workbook = null;
                sheet = null;
            }
        }

        #region 匯入統計處代碼

        private void btnImportCode_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                InitialDirectory = "c:\\",
                Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*",
                FilterIndex = 2,
                RestoreDirectory = true
            };
            InitialTable();
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                if (!File.Exists(openFileDialog.FileName))
                {
                    return;
                }
                FileStream fs = File.OpenRead(openFileDialog.FileName);
                workbook = new XSSFWorkbook(fs);
                UniversityList = new Dictionary<string, Organization>();
                for (int i = 0; i < 1; i++)
                {
                    sheet = workbook.GetSheetAt(i);

                    DataTable table = new DataTable();
                    if (sheet == null)
                        continue;
                    StartImportCode(sheet, table);
                }

                workbook = null;
                sheet = null;
            }
        }

        private bool StartImportCode(ISheet Sheet, DataTable dt)
        {
            int startRowCnt = 1;
            //if (!GetFirstRowData(ref sheet))
            //{
            //    return false;
            //}
            string sheetName = sheet.SheetName;
            for (int i = startRowCnt; i < sheet.LastRowNum + 1; i++)
            {
                DataRow dr = dt.NewRow();
                IRow crow = sheet.GetRow(i);
                IRow headerRow = sheet.GetRow(0);
                if (crow == null)
                    continue;
                string Id = string.Empty;
                string Name = string.Empty;
                for (int j = crow.FirstCellNum; j < crow.LastCellNum; j++)
                {
                    if (crow != null && crow.GetCell(j) != null && crow.GetCell(j).ToString() != "")
                    {
                        if (headerRow.GetCell(j).ToString().Trim() == "代碼")
                            Id = crow.GetCell(j).ToString().Trim();
                        if (headerRow.GetCell(j).ToString().Trim() == "系所名稱")
                            Name = crow.GetCell(j).ToString().Trim();
                    }
                }
                if (Id.Length == 6)
                    ImportCode(Id, Name);
            }
            return true;
        }

        private void ImportCode(string ID, string Name)
        {
            string CodeSql = string.Format(@"SELECT DEP_CODE_KEY
FROM SYS_DEP_CODE_DET
WHERE DEPARTMENT_ID='{0}' ", ID);
            DataTable Codedt = objConn.GetDataReader(CodeSql, "");
            if (Codedt.Rows.Count > 0)
                return;
            String Sql = string.Format(@"SELECT DEP_CODE_KEY
FROM SYS_DEP_CODE
WHERE CLASS_ID='{0}' ", ID.Substring(0, 4));
            DataTable objdt = objConn.GetDataReader(Sql, "");
            if (objdt.Rows.Count == 0)
                return;
            string Mstkey = objdt.Rows[0][0].ToString();
            string DetKey = objConn.GetHexKey(objConn.GetSysKey("SEQ_RPT"));
            string InsertSql = string.Format(@"
  INSERT INTO SYS_DEP_CODE_DET
  (CODE_DET_KEY,CODE_DET_SERIAL_KEY,DEP_CODE_KEY
  ,DEPARTMENT_ID,DEPARTMENT_NAME
  ,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
  VALUES
  ('{0}','{1}','{2}'
  ,'{3}','{4}','{5}'
  ,'{6}','{7}','{8}')", DetKey, 1, Mstkey, ID, Name, 'Y', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "0000001", 1);
            string Error = string.Empty;
            List<string> lstSql = new List<string>();
            lstSql.Add(InsertSql);
            objConn.SQLExec(lstSql.ToArray(), out Error);
        }

        #endregion 匯入統計處代碼
    }
}
