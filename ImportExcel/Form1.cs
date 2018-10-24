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

namespace ImportExcel
{
    public partial class Form1 : Form
    {
        private XSSFWorkbook workbook;
        private ISheet sheet;

        private string[] SheetNames = { "學校", "學校(2)", "校區", "學院", "學系", "一系多所", "學制", "系聘教師", "系所主管", "院聘教師", "院聘主管", "行政主管", "行政教師" };
        private ConnDB objConn = new ConnDB();
        private Dictionary<string, Univerty> UniversityList;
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
            OpenFileDialog openFileDialog = new OpenFileDialog();

            openFileDialog.InitialDirectory = "c:\\";
            openFileDialog.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*";
            openFileDialog.FilterIndex = 2;
            openFileDialog.RestoreDirectory = true;
            InitialTable();
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                if (!File.Exists(openFileDialog.FileName))
                {
                    return;
                }
                FileStream fs = File.OpenRead(openFileDialog.FileName);
                workbook = new XSSFWorkbook(fs);
                UniversityList = new Dictionary<string, Univerty>();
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
            OpenFileDialog openFileDialog = new OpenFileDialog();

            openFileDialog.InitialDirectory = "c:\\";
            openFileDialog.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*";
            openFileDialog.FilterIndex = 2;
            openFileDialog.RestoreDirectory = true;
            InitialTable();
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                if (!File.Exists(openFileDialog.FileName))
                {
                    return;
                }
                FileStream fs = File.OpenRead(openFileDialog.FileName);
                workbook = new XSSFWorkbook(fs);
                UniversityList = new Dictionary<string, Univerty>();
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

        #region 整合平台

        private void btnStudent1_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();

            openFileDialog.InitialDirectory = "c:\\";
            openFileDialog.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*";
            openFileDialog.FilterIndex = 2;
            openFileDialog.RestoreDirectory = true;
            InitialTable();
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                if (!File.Exists(openFileDialog.FileName))
                {
                    return;
                }
                FileStream fs = File.OpenRead(openFileDialog.FileName);
                workbook = new XSSFWorkbook(fs);
                UniversityList = new Dictionary<string, Univerty>();
                for (int i = 0; i < 1; i++)
                {
                    sheet = workbook.GetSheetAt(i);

                    DataTable table = STUDENT1();
                    if (sheet == null)
                        continue;
                    StartImportStudent1(sheet, ref table);
                }

                workbook = null;
                sheet = null;
            }
        }

        private string GetUniversityKey(string id)
        {
            string key = string.Empty;
            string SQL = string.Format(@"SELECT UNIVERSITY_KEY,UNIVERSITY_NAME
FROM SYS_B_UNIVERSITY WHERE UNIVERSITY_ID='{0}'", id);
            DataTable dt = objConn.GetDataReader(SQL, "");
            if (dt.Rows.Count > 0)
                key = dt.Rows[0]["UNIVERSITY_KEY"].ToString().Trim();
            return key;
        }

        private string GetUniversityName(string id)
        {
            string key = string.Empty;
            string SQL = string.Format(@"SELECT UNIVERSITY_KEY,UNIVERSITY_NAME
FROM SYS_B_UNIVERSITY WHERE UNIVERSITY_ID='{0}'", id);
            DataTable dt = objConn.GetDataReader(SQL, "");
            if (dt.Rows.Count > 0)
                key = dt.Rows[0]["UNIVERSITY_NAME"].ToString().Trim();
            return key;
        }

        private string GetDepartmentKey(string Uid, string Did)
        {
            string key = string.Empty;
            string SQL = string.Format(@"SELECT D.DEPARTMENT_KEY FROM SYS_B_COLLEGE C
INNER JOIN SYS_B_UNIVERSITY U ON U.UNIVERSITY_ID=C.UNIVERSITY_ID
INNER JOIN SYS_B_COLLEGE_GROUP CG ON C.COLLEGE_KEY=CG.COLLEGE_KEY
INNER JOIN SYS_B_DEPARTMENT D ON CG.DEPARTMENT_KEY=D.DEPARTMENT_KEY
WHERE U.UNIVERSITY_KEY='{0}' AND D.DEPARTMENT_NAME='{1}'", Uid, Did);
            DataTable dt = objConn.GetDataReader(SQL, "");
            if (dt.Rows.Count > 0)
                key = dt.Rows[0]["DEPARTMENT_KEY"].ToString().Trim();
            return key;
        }

        private string GetDepartmentID(string Uid, string Did)
        {
            string key = string.Empty;
            string SQL = string.Format(@"SELECT D.DEPARTMENT_ID FROM SYS_B_COLLEGE C
INNER JOIN SYS_B_UNIVERSITY U ON U.UNIVERSITY_ID=C.UNIVERSITY_ID
INNER JOIN SYS_B_COLLEGE_GROUP CG ON C.COLLEGE_KEY=CG.COLLEGE_KEY
INNER JOIN SYS_B_DEPARTMENT D ON CG.DEPARTMENT_KEY=D.DEPARTMENT_KEY
WHERE U.UNIVERSITY_KEY='{0}' AND D.DEPARTMENT_NAME='{1}'", Uid, Did);
            DataTable dt = objConn.GetDataReader(SQL, "");
            if (dt.Rows.Count > 0)
                key = dt.Rows[0]["DEPARTMENT_ID"].ToString().Trim();
            return key;
        }

        private string GetDepartmentDet(string Uid, string Did, string Detid)
        {
            string key = string.Empty;
            string SQL = string.Format(@"SELECT DD.DEP_DET_KEY
FROM SYS_B_COLLEGE C
INNER JOIN SYS_B_UNIVERSITY U ON U.UNIVERSITY_ID=C.UNIVERSITY_ID
INNER JOIN SYS_B_COLLEGE_GROUP CG ON C.COLLEGE_KEY=CG.COLLEGE_KEY
INNER JOIN SYS_B_DEPARTMENT D ON CG.DEPARTMENT_KEY=D.DEPARTMENT_KEY
INNER JOIN SYS_B_DEP_DET DD ON D.DEPARTMENT_KEY=DD.DEPARTMENT_KEY
INNER JOIN SYS_SYSTEM_DET SD ON DD.DEP_DET_ID=SD.SYSTEM_DET_KEY
WHERE U.UNIVERSITY_KEY='{0}' AND D.DEPARTMENT_KEY='{1}' AND SD.SCHOOL_SYSTEM='{2}'", Uid, Did, Detid);
            DataTable dt = objConn.GetDataReader(SQL, "");
            if (dt.Rows.Count > 0)
                key = dt.Rows[0]["DEP_DET_KEY"].ToString().Trim();
            return key;
        }

        private string GetSchoolSystem(string Detid)
        {
            string key = string.Empty;
            string SQL = string.Format(@"SELECT * FROM SYS_SYSTEM_DET SD
WHERE  SD.SCHOOL_SYSTEM='{0}'", Detid);
            DataTable dt = objConn.GetDataReader(SQL, "");
            if (dt.Rows.Count > 0)
                key = dt.Rows[0]["SYSTEM_DET_KEY"].ToString().Trim();
            return key;
        }

        private string GetSchoolSystemName(string DetName)
        {
            string key = string.Empty;
            string SQL = string.Format(@"SELECT * FROM SYS_SYSTEM_DET SD
WHERE  SD.SYSTEM_NAME='{0}'", DetName);
            DataTable dt = objConn.GetDataReader(SQL, "");
            if (dt.Rows.Count > 0)
                key = dt.Rows[0]["SYSTEM_DET_KEY"].ToString().Trim();
            return key;
        }

        private string GetDegree(string schoolsystem)
        {
            string key = string.Empty;
            string Sql = string.Format(@"SELECT * FROM SYS_SYSTEM_DET WHERE SCHOOL_SYSTEM='{0}'", schoolsystem);
            DataTable dt = objConn.GetDataReader(Sql, "");
            if (dt.Rows.Count > 0)
                key = dt.Rows[0]["DATA_ID"].ToString();
            return key;
        }

        private string GetCombolist(string Dataid, string DataType)
        {
            string key = string.Empty;
            string sql = string.Format("SELECT * FROM SSYS_COMBOBOX_LIST WHERE DATA_ID='{0}' AND DATA_TYPE='{1}'", Dataid, DataType);
            DataTable dt = objConn.GetDataReader(sql, "");
            if (dt.Rows.Count > 0)
                key = dt.Rows[0][""].ToString();
            return key;
        }

        private string GetNationid(string Name)
        {
            string key = string.Empty;
            string Sql = string.Format(@"SELECT * FROM SYS_NATION WHERE NAME='{0}'", Name);
            DataTable dt = objConn.GetDataReader(Sql, "");
            if (dt.Rows.Count > 0)
                key = dt.Rows[0]["NATION_ID"].ToString();
            return key;
        }

        private string GetUcode(string ID)
        {
            string Code = string.Empty;
            string Sql = string.Format(@"SELECT S_CODE FROM U_CODE
WHERE U_CODE='{0}'", ID);
            DataTable dt = objConn.GetDataReader(Sql, "");
            if (dt.Rows.Count > 0)
                Code = dt.Rows[0]["S_CODE"].ToString();
            return Code;
        }

        private DataTable STUDENT1()
        {
            DataTable obj = new DataTable();
            obj.Columns.Add("YEAR");
            obj.Columns.Add("SEMESTER");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("UNIVERSITY_ID");
            obj.Columns.Add("UNIVERSITY_NAME");
            obj.Columns.Add("DEPARTMENT_KEY");
            obj.Columns.Add("DEPARTMENT_ID");
            obj.Columns.Add("DEPARTMENT_NAME");
            obj.Columns.Add("GROUP_ID");
            obj.Columns.Add("GROUP_NAME");
            obj.Columns.Add("DEP_DET_ID");
            obj.Columns.Add("STATUS");
            obj.Columns.Add("GRADE");
            obj.Columns.Add("GENDER");
            obj.Columns.Add("COUNT", typeof(int));
            return obj;
        }

        public string UniName = string.Empty;
        public string TempUniName = string.Empty;

        private bool StartImportStudent1(ISheet Sheet, ref DataTable dt)
        {
            int startRowCnt = 1;
            //if (!GetFirstRowData(ref sheet))
            //{
            //    return false;
            //}
            string sheetName = sheet.SheetName;
            DataTable S1dt = STUDENT1();
            for (int i = startRowCnt; i < sheet.LastRowNum + 1; i++)
            {
                DataRow dr = dt.NewRow();
                IRow crow = sheet.GetRow(i);
                IRow headerRow = sheet.GetRow(0);
                if (crow == null)
                    continue;
                Student1 S1 = new Student1();
                string GroupName = string.Empty;
                string GroupId = string.Empty;
                bool Insert = true;
                for (int j = crow.FirstCellNum; j < crow.LastCellNum; j++)
                {
                    if (crow != null && crow.GetCell(j) != null && crow.GetCell(j).ToString().Trim() != string.Empty)
                    {
                        if (headerRow.GetCell(j).ToString() == "學年度")
                            dr["YEAR"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString() == "學期")
                            dr["SEMESTER"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString() == "學校代碼")
                        {
                            dr["UNIVERSITY_ID"] = crow.GetCell(j).ToString().PadLeft(4, '0');
                            dr["UNIVERSITY_KEY"] = GetUniversityKey(dr["UNIVERSITY_ID"].ToString());
                        }
                        if (headerRow.GetCell(j).ToString() == "學校名稱")
                        {
                            dr["UNIVERSITY_NAME"] = crow.GetCell(j).ToString();
                            UniName = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學系代碼")
                        {
                            dr["DEPARTMENT_ID"] = Public.Hedb_Department_ID_Transfer(crow.GetCell(j).ToString());
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學系代碼_技專")
                        {
                            dr["DEPARTMENT_ID"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString() == "學系名稱")
                        {
                            dr["DEPARTMENT_NAME"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString() == "群組代碼")
                            dr["GROUP_ID"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString() == "群組名稱")
                            dr["GROUP_NAME"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString() == "學制代碼")
                            dr["DEP_DET_ID"] = GetSchoolSystem(crow.GetCell(j).ToString().Trim());
                        if (headerRow.GetCell(j).ToString() == "學制名稱")
                            dr["DEP_DET_ID"] = GetSchoolSystemName(crow.GetCell(j).ToString().Trim());
                        if (headerRow.GetCell(j).ToString() == "身份類別")
                            dr["STATUS"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString() == "年級")
                        {
                            int GRADE;
                            int.TryParse(crow.GetCell(j).ToString(), out GRADE);
                            dr["GRADE"] = GRADE;
                        }
                        if (headerRow.GetCell(j).ToString() == "性別")
                            dr["GENDER"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString() == "男")
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString(), out Count);
                            dr["COUNT"] = Count;
                        }
                        dr["STATUS"] = "Normal";
                        dr["GENDER"] = "Male";
                    }
                }
                if (TempUniName == string.Empty)
                    TempUniName = UniName;
                else if (TempUniName != string.Empty && TempUniName != UniName)
                {
                    if (dt.Rows.Count > 0)
                        imports1(dt);
                    dt.Rows.Clear();
                    TempUniName = UniName;
                }
                if (!string.IsNullOrEmpty(dr["UNIVERSITY_ID"].ToString().Trim()) && int.Parse(dr["COUNT"].ToString()) > 0)
                {
                    DataRow[] drold = dt.Select(string.Format(@"UNIVERSITY_ID='{0}' AND DEPARTMENT_NAME='{1}'
AND DEP_DET_ID='{2}' AND STATUS='{3}' AND GRADE='{4}' AND GENDER='{5}'"
                        , dr["UNIVERSITY_ID"].ToString(), dr["DEPARTMENT_NAME"].ToString()
                        , dr["DEP_DET_ID"].ToString(), dr["STATUS"].ToString()
                        , dr["GRADE"].ToString(), dr["GENDER"].ToString()));
                    if (drold.Length > 0)
                        drold[0]["COUNT"] = int.Parse(drold[0]["COUNT"].ToString()) + int.Parse(dr["COUNT"].ToString());
                    else
                        dt.Rows.Add(dr);
                }
            }
            return true;
        }

        private string GetMstKey()
        {
            string MstKey = string.Empty;
            string MstSql = string.Format(@"SELECT * FROM SYS_RPT_MST WHERE ACTIVE='Y'");
            DataTable Mstdt = objConn.GetDataReader(MstSql, "");
            if (Mstdt.Rows.Count > 0)
                MstKey = Mstdt.Rows[0]["RPT_MST_KEY"].ToString();
            return MstKey;
        }

        private void imports1(DataTable dt)
        {
            string Mstkey = Public.GetRptMstKey(dt.Rows[0]["YEAR"].ToString(), dt.Rows[0]["SEMESTER"].ToString());
            List<string> lstsql = new List<string>();
            foreach (DataRow dr in dt.Rows)
            {
                string key = objConn.GetHexKey(objConn.GetSysKey("SEQ_RPT"));

                string Sql = string.Format(@"
INSERT INTO SYS_RPT_STUDENT1
(RPT_KEY,RPT_SERIAL_KEY,RPT_MST_KEY,SEMESTER
,UNIVERSITY_KEY,DEPARTMENT_ID,DEPARTMENT_KEY,DEP_DET_KEY,STATUS
,GRADE,GENDER,COUNT,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}','{15}')"
                    , key, 1, Mstkey, dr["SEMESTER"], dr["UNIVERSITY_KEY"], dr["DEPARTMENT_ID"], dr["DEPARTMENT_NAME"], dr["DEP_DET_ID"], dr["STATUS"]
                    , dr["GRADE"], dr["GENDER"], dr["COUNT"], 'Y', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "0000001", 1);
                lstsql.Add(Sql);
            }
            string Error = string.Empty;
            objConn.SQLExec(lstsql.ToArray(), out Error);
        }

        private void ImportS1(Student1 S1)
        {
            string key = objConn.GetHexKey(objConn.GetSysKey("SEQ_RPT"));
            string Mstkey = GetMstKey();

            string Sql = string.Format(@"
INSERT INTO SYS_RPT_STUDENT1
(RPT_KEY,RPT_SERIAL_KEY,RPT_MST_KEY,SEMESTER
,UNIVERSITY_KEY,DEPARTMENT_KEY,DEP_DET_ID,STATUS
,GRADE,GENDER,COUNT,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}')"
                , key, 1, Mstkey, S1.SEMESTER, S1.UNIVERSITY_KEY, S1.DEPARTMENT_KEY, S1.DEP_DET_ID, S1.STATUS
                , S1.GRADE, S1.GENDER, S1.COUNT, 'Y', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "0000001", 1);
        }

        private DataTable STUDENT2()
        {
            DataTable obj = new DataTable();
            obj.Columns.Add("YEAR");
            obj.Columns.Add("SEMESTER");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("UNIVERSITY_ID");
            obj.Columns.Add("UNIVERSITY_NAME");
            obj.Columns.Add("DEPARTMENT_KEY");
            obj.Columns.Add("DEPARTMENT_ID");
            obj.Columns.Add("DEPARTMENT_NAME");
            obj.Columns.Add("GROUP_ID");
            obj.Columns.Add("GROUP_NAME");
            obj.Columns.Add("DEP_DET_ID");
            obj.Columns.Add("STATUS");
            obj.Columns.Add("COLONY");
            obj.Columns.Add("MATRICULATION");
            obj.Columns.Add("GRADE");
            obj.Columns.Add("GENDER");
            obj.Columns.Add("COUNT", typeof(int));
            return obj;
        }

        private void btnStudent02_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();

            openFileDialog.InitialDirectory = "c:\\";
            openFileDialog.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*";
            openFileDialog.FilterIndex = 2;
            openFileDialog.RestoreDirectory = true;
            InitialTable();
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                if (!File.Exists(openFileDialog.FileName))
                {
                    return;
                }
                FileStream fs = File.OpenRead(openFileDialog.FileName);
                workbook = new XSSFWorkbook(fs);
                UniversityList = new Dictionary<string, Univerty>();
                for (int i = 0; i < 1; i++)
                {
                    sheet = workbook.GetSheetAt(i);

                    DataTable table = STUDENT2();
                    if (sheet == null)
                        continue;
                    StartImportStudent2(sheet, ref table);
                }

                workbook = null;
                sheet = null;
            }
        }

        private bool StartImportStudent2(ISheet Sheet, ref DataTable dt)
        {
            int startRowCnt = 1;
            //if (!GetFirstRowData(ref sheet))
            //{
            //    return false;
            //}
            string sheetName = sheet.SheetName;
            DataTable S1dt = STUDENT1();
            for (int i = startRowCnt; i < sheet.LastRowNum + 1; i++)
            {
                DataRow dr = dt.NewRow();
                IRow crow = sheet.GetRow(i);
                IRow headerRow = sheet.GetRow(0);
                if (crow == null)
                    continue;
                Student1 S1 = new Student1();
                string GroupName = string.Empty;
                string GroupId = string.Empty;
                bool Insert = true;
                for (int j = crow.FirstCellNum; j < crow.LastCellNum; j++)
                {
                    if (crow != null && crow.GetCell(j) != null && crow.GetCell(j).ToString().Trim() != string.Empty)
                    {
                        if (headerRow.GetCell(j).ToString() == "學年度")
                            dr["YEAR"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString() == "學期")
                            dr["SEMESTER"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString() == "學校代碼")
                        {
                            dr["UNIVERSITY_ID"] = crow.GetCell(j).ToString().PadLeft(4, '0');
                            dr["UNIVERSITY_KEY"] = GetUniversityKey(dr["UNIVERSITY_ID"].ToString());
                        }
                        if (headerRow.GetCell(j).ToString() == "學校名稱")
                        {
                            dr["UNIVERSITY_NAME"] = crow.GetCell(j).ToString();
                            UniName = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString() == "學系代碼")
                        {
                            dr["DEPARTMENT_ID"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString() == "學系名稱")
                        {
                            //int Areaindex = crow.GetCell(j).ToString().IndexOf("(");
                            //if (Areaindex > 0)
                            //    dr["DEPARTMENT_NAME"] = crow.GetCell(j).ToString().Substring(0, Areaindex);
                            //else
                            dr["DEPARTMENT_NAME"] = crow.GetCell(j).ToString();
                            dr["DEPARTMENT_KEY"] = GetDepartmentKey(dr["UNIVERSITY_KEY"].ToString(), dr["DEPARTMENT_NAME"].ToString());
                        }
                        if (headerRow.GetCell(j).ToString() == "群組代碼")
                            dr["GROUP_ID"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString() == "群組名稱")
                            dr["GROUP_NAME"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString().Trim() == "學制代碼")
                            dr["DEP_DET_ID"] = GetSchoolSystem(crow.GetCell(j).ToString().Trim());
                        if (headerRow.GetCell(j).ToString() == "身份類別")
                            dr["STATUS"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString() == "入學方式")
                            dr["MATRICULATION"] = int.Parse(crow.GetCell(j).ToString());
                        if (headerRow.GetCell(j).ToString() == "僑居地")
                            dr["COLONY"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString() == "僑居地名稱")
                            dr["COLONY"] = GetNationid(crow.GetCell(j).ToString().Trim());
                        if (headerRow.GetCell(j).ToString() == "年級")
                            dr["GRADE"] = int.Parse(crow.GetCell(j).ToString());
                        if (headerRow.GetCell(j).ToString() == "性別")
                            dr["GENDER"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString() == "人數")
                            dr["COUNT"] = int.Parse(crow.GetCell(j).ToString());
                    }
                }
                if (!string.IsNullOrEmpty(dr["UNIVERSITY_ID"].ToString().Trim()) && int.Parse(dr["COUNT"].ToString()) > 0)
                {
                    DataRow[] drold = dt.Select(string.Format(@"UNIVERSITY_ID='{0}' AND DEPARTMENT_NAME='{1}' AND GROUP_ID='{2}'
AND GROUP_NAME='{3}' AND DEP_DET_ID='{4}' AND STATUS='{5}' AND GRADE='{6}' AND GENDER='{7}' AND MATRICULATION='{8}' AND COLONY='{9}'"
                        , dr["UNIVERSITY_ID"].ToString(), dr["DEPARTMENT_NAME"].ToString(), dr["GROUP_ID"].ToString()
                        , dr["GROUP_NAME"].ToString(), dr["DEP_DET_ID"].ToString(), dr["STATUS"].ToString()
                        , dr["GRADE"].ToString(), dr["GENDER"].ToString(), dr["MATRICULATION"].ToString(), dr["COLONY"].ToString()));
                    if (drold.Length > 0)
                        drold[0]["COUNT"] = int.Parse(drold[0]["COUNT"].ToString()) + int.Parse(dr["COUNT"].ToString());
                    else
                        dt.Rows.Add(dr);
                }
                if (TempUniName == string.Empty)
                    TempUniName = UniName;
                else if (TempUniName != string.Empty && TempUniName != UniName)
                {
                    import2(dt);
                    dt.Rows.Clear();
                    TempUniName = UniName;
                }
            }
            import2(dt);
            return true;
        }

        private void import2(DataTable dt)
        {
            string Mstkey = Public.GetRptMstKey(dt.Rows[0]["YEAR"].ToString(), dt.Rows[0]["SEMESTER"].ToString());
            List<string> lstsql = new List<string>();
            foreach (DataRow dr in dt.Rows)
            {
                string key = objConn.GetHexKey(objConn.GetSysKey("SEQ_RPT"));

                string Sql = string.Format(@"
INSERT INTO SYS_RPT_STUDENT3
(RPT_KEY,RPT_SERIAL_KEY,RPT_MST_KEY,SEMESTER
,UNIVERSITY_KEY,DEPARTMENT_ID,DEPARTMENT_NAME,DEP_DET_ID,STATUS
,GRADE,COLONY,MATRICULATION,GENDER,COUNT,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}','{15}','{16}','{17}')"
                    , key, 1, Mstkey, dr["SEMESTER"], dr["UNIVERSITY_KEY"], dr["DEPARTMENT_ID"], dr["DEPARTMENT_NAME"], dr["DEP_DET_ID"], dr["STATUS"]
                    , dr["GRADE"], dr["COLONY"], dr["MATRICULATION"], dr["GENDER"], dr["COUNT"], 'Y', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "0000001", 1);
                lstsql.Add(Sql);
            }
            string Error = string.Empty;
            objConn.SQLExec(lstsql.ToArray(), out Error);
        }

        private DataTable STUDENT4()
        {
            DataTable obj = new DataTable();
            obj.Columns.Add("YEAR");
            obj.Columns.Add("SEMESTER");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("UNIVERSITY_ID");
            obj.Columns.Add("UNIVERSITY_NAME");
            obj.Columns.Add("DEPARTMENT_KEY");
            obj.Columns.Add("DEPARTMENT_ID");
            obj.Columns.Add("DEPARTMENT_NAME");
            obj.Columns.Add("GROUP_ID");
            obj.Columns.Add("GROUP_NAME");
            obj.Columns.Add("DEP_DET_ID");
            obj.Columns.Add("ABROAD_KIND");
            obj.Columns.Add("CONTINENT");
            obj.Columns.Add("AREA");
            obj.Columns.Add("GRADE");
            obj.Columns.Add("GENDER");
            obj.Columns.Add("COUNT", typeof(int));
            return obj;
        }

        private void btnStudent4_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();

            openFileDialog.InitialDirectory = "c:\\";
            openFileDialog.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*";
            openFileDialog.FilterIndex = 2;
            openFileDialog.RestoreDirectory = true;
            InitialTable();
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                if (!File.Exists(openFileDialog.FileName))
                {
                    return;
                }
                FileStream fs = File.OpenRead(openFileDialog.FileName);
                workbook = new XSSFWorkbook(fs);
                UniversityList = new Dictionary<string, Univerty>();
                for (int i = 0; i < 1; i++)
                {
                    sheet = workbook.GetSheetAt(i);

                    DataTable table = STUDENT4();
                    if (sheet == null)
                        continue;
                    StartImportStudent4(sheet, ref table);
                }

                workbook = null;
                sheet = null;
            }
        }

        private bool StartImportStudent4(ISheet Sheet, ref DataTable dt)
        {
            int startRowCnt = 1;
            //if (!GetFirstRowData(ref sheet))
            //{
            //    return false;
            //}
            string sheetName = sheet.SheetName;
            DataTable S1dt = STUDENT4();
            for (int i = startRowCnt; i < sheet.LastRowNum + 1; i++)
            {
                DataRow dr = dt.NewRow();
                IRow crow = sheet.GetRow(i);
                IRow headerRow = sheet.GetRow(0);
                if (crow == null)
                    continue;
                Student1 S1 = new Student1();
                string GroupName = string.Empty;
                string GroupId = string.Empty;
                bool Insert = true;
                for (int j = crow.FirstCellNum; j < crow.LastCellNum; j++)
                {
                    if (crow != null && crow.GetCell(j) != null && crow.GetCell(j).ToString().Trim() != string.Empty)
                    {
                        if (headerRow.GetCell(j).ToString() == "學年度")
                            dr["YEAR"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString() == "學期")
                            dr["SEMESTER"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString() == "學校代碼")
                        {
                            dr["UNIVERSITY_ID"] = crow.GetCell(j).ToString();
                            dr["UNIVERSITY_KEY"] = GetUniversityKey(dr["UNIVERSITY_ID"].ToString());
                        }
                        if (headerRow.GetCell(j).ToString() == "學校名稱")
                        {
                            dr["UNIVERSITY_NAME"] = crow.GetCell(j).ToString();
                            UniName = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString() == "學系代碼")
                        {
                            dr["DEPARTMENT_ID"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString() == "學系名稱")
                        {
                            //int Areaindex = crow.GetCell(j).ToString().IndexOf("(");
                            //if (Areaindex > 0)
                            //    dr["DEPARTMENT_NAME"] = crow.GetCell(j).ToString().Substring(0, Areaindex);
                            //else
                            dr["DEPARTMENT_NAME"] = crow.GetCell(j).ToString();
                            dr["DEPARTMENT_KEY"] = GetDepartmentKey(dr["UNIVERSITY_KEY"].ToString(), dr["DEPARTMENT_NAME"].ToString());
                        }
                        if (headerRow.GetCell(j).ToString() == "群組代碼")
                            dr["GROUP_ID"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString() == "群組名稱")
                            dr["GROUP_NAME"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString() == "學制代碼")
                            dr["DEP_DET_ID"] = GetDepartmentDet(dr["UNIVERSITY_KEY"].ToString(), dr["DEPARTMENT_ID"].ToString(), crow.GetCell(j).ToString());
                        if (headerRow.GetCell(j).ToString() == "洲別")
                            dr["CONTINENT"] = crow.GetCell(j).ToString().Trim();
                        if (headerRow.GetCell(j).ToString() == "國別")
                            dr["AREA"] = crow.GetCell(j).ToString().Trim();
                        if (headerRow.GetCell(j).ToString() == "外國學生分類")
                            dr["ABROAD_KIND"] = crow.GetCell(j).ToString().Trim();
                        if (headerRow.GetCell(j).ToString() == "年級")
                            dr["GRADE"] = int.Parse(crow.GetCell(j).ToString());
                        if (headerRow.GetCell(j).ToString() == "性別")
                            dr["GENDER"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString() == "人數")
                            dr["COUNT"] = int.Parse(crow.GetCell(j).ToString());
                    }
                }
                if (!string.IsNullOrEmpty(dr["UNIVERSITY_ID"].ToString().Trim()))
                {
                    DataRow[] drold = dt.Select(string.Format(@"UNIVERSITY_ID='{0}' AND DEPARTMENT_ID='{1}' AND GROUP_ID='{2}'
AND GROUP_NAME='{3}' AND DEP_DET_ID='{4}' AND ABROAD_KIND='{5}' AND GRADE='{6}' AND GENDER='{7}' AND CONTINENT='{8}' AND AREA='{9}'"
                        , dr["UNIVERSITY_ID"].ToString(), dr["DEPARTMENT_ID"].ToString(), dr["GROUP_ID"].ToString()
                        , dr["GROUP_NAME"].ToString(), dr["DEP_DET_ID"].ToString(), dr["ABROAD_KIND"].ToString()
                        , dr["GRADE"].ToString(), dr["GENDER"].ToString(), dr["CONTINENT"].ToString(), dr["AREA"].ToString()));
                    if (drold.Length > 0)
                        drold[0]["COUNT"] = int.Parse(drold[0]["COUNT"].ToString()) + int.Parse(dr["COUNT"].ToString());
                    else
                        dt.Rows.Add(dr);
                }
                if (TempUniName == string.Empty)
                    TempUniName = UniName;
                else if (TempUniName != string.Empty && TempUniName != UniName)
                {
                    import4(dt);
                    dt.Rows.Clear();
                    TempUniName = UniName;
                }
            }
            import4(dt);
            return true;
        }

        private void import4(DataTable dt)
        {
            string Mstkey = GetMstKey();
            List<string> lstsql = new List<string>();
            foreach (DataRow dr in dt.Rows)
            {
                string key = objConn.GetHexKey(objConn.GetSysKey("SEQ_RPT"));

                string Sql = string.Format(@"
INSERT INTO SYS_RPT_STUDENT4
(RPT_KEY,RPT_SERIAL_KEY,RPT_MST_KEY
,UNIVERSITY_KEY,DEPARTMENT_KEY,DEP_DET_ID,ABROAD_KIND
,GRADE,AREA,CONTINENT,GENDER,COUNT,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}','{15}')"
                    , key, 1, Mstkey, dr["UNIVERSITY_KEY"], dr["DEPARTMENT_KEY"], dr["DEP_DET_ID"], dr["ABROAD_KIND"]
                    , dr["GRADE"], dr["AREA"], dr["CONTINENT"], dr["GENDER"], dr["COUNT"], 'Y', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "0000001", 1);
                lstsql.Add(Sql);
            }
            string Error = string.Empty;
            objConn.SQLExec(lstsql.ToArray(), out Error);
        }

        private DataTable STUDENT5()
        {
            DataTable obj = new DataTable();
            obj.Columns.Add("YEAR");
            obj.Columns.Add("SEMESTER");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("UNIVERSITY_ID");
            obj.Columns.Add("UNIVERSITY_NAME");
            obj.Columns.Add("DEPARTMENT_KEY");
            obj.Columns.Add("COLLEGE_NAME");
            obj.Columns.Add("DEPARTMENT_ID");
            obj.Columns.Add("DEPARTMENT_NAME");
            obj.Columns.Add("GROUP_ID");
            obj.Columns.Add("GROUP_NAME");
            obj.Columns.Add("DEP_DET_ID");
            obj.Columns.Add("AREA");
            obj.Columns.Add("COOPERATION_NAME");
            obj.Columns.Add("COOPERATION_E_NAME");
            obj.Columns.Add("DEGREE");
            obj.Columns.Add("GENDER");
            obj.Columns.Add("NATIVE_COUNT");
            obj.Columns.Add("OPPOSITE_COUNT");
            obj.Columns.Add("T_NATIVE_COUNT");
            obj.Columns.Add("T_OPPOSITE_COUNT");
            obj.Columns.Add("COUNT", typeof(int));
            return obj;
        }

        private void btnstudent5_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();

            openFileDialog.InitialDirectory = "c:\\";
            openFileDialog.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*";
            openFileDialog.FilterIndex = 2;
            openFileDialog.RestoreDirectory = true;
            InitialTable();
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                if (!File.Exists(openFileDialog.FileName))
                {
                    return;
                }
                FileStream fs = File.OpenRead(openFileDialog.FileName);
                workbook = new XSSFWorkbook(fs);
                UniversityList = new Dictionary<string, Univerty>();
                for (int i = 0; i < 1; i++)
                {
                    sheet = workbook.GetSheetAt(i);

                    DataTable table = STUDENT5();
                    if (sheet == null)
                        continue;
                    StartImportStudent5(sheet, ref table);
                }

                workbook = null;
                sheet = null;
            }
        }

        private bool StartImportStudent5(ISheet Sheet, ref DataTable dt)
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
                string GroupName = string.Empty;
                string GroupId = string.Empty;
                bool Insert = true;
                for (int j = crow.FirstCellNum; j < crow.LastCellNum; j++)
                {
                    if (crow != null && crow.GetCell(j) != null && crow.GetCell(j).ToString().Trim() != string.Empty)
                    {
                        if (headerRow.GetCell(j).ToString() == "學年度")
                            dr["YEAR"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString() == "學期")
                            dr["SEMESTER"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString() == "學校代碼")
                        {
                            dr["UNIVERSITY_ID"] = crow.GetCell(j).ToString();
                            dr["UNIVERSITY_KEY"] = GetUniversityKey(dr["UNIVERSITY_ID"].ToString());
                        }
                        if (headerRow.GetCell(j).ToString() == "學校名稱")
                        {
                            dr["UNIVERSITY_NAME"] = crow.GetCell(j).ToString();
                            UniName = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學院名稱")
                        {
                            dr["COLLEGE_NAME"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學系代碼")
                        {
                            dr["DEPARTMENT_ID"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString() == "學系名稱")
                        {
                            dr["DEPARTMENT_NAME"] = crow.GetCell(j).ToString();
                            dr["DEPARTMENT_KEY"] = GetDepartmentKey(dr["UNIVERSITY_KEY"].ToString(), dr["DEPARTMENT_NAME"].ToString());
                        }
                        if (headerRow.GetCell(j).ToString() == "群組代碼")
                            dr["GROUP_ID"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString() == "群組名稱")
                            dr["GROUP_NAME"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString() == "學制代碼")
                        {
                            dr["DEP_DET_ID"] = GetSchoolSystem(crow.GetCell(j).ToString());
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學制名稱")
                        {
                            dr["DEP_DET_ID"] = GetSchoolSystemName(crow.GetCell(j).ToString());
                        }
                        if (headerRow.GetCell(j).ToString() == "授予學位名稱")
                            dr["DEGREE"] = Public.GetGive_Gegree(crow.GetCell(j).ToString());
                        if (headerRow.GetCell(j).ToString() == "授予學位代碼")
                            dr["DEGREE"] = crow.GetCell(j).ToString().Trim();
                        if (headerRow.GetCell(j).ToString() == "合作學校中文名稱")
                            dr["COOPERATION_NAME"] = crow.GetCell(j).ToString().Trim();
                        if (headerRow.GetCell(j).ToString() == "合作學校英文名稱")
                            dr["COOPERATION_E_NAME"] = crow.GetCell(j).ToString().Replace("'", "''").Trim();
                        if (headerRow.GetCell(j).ToString() == "合作學校國別代碼")
                            dr["AREA"] = crow.GetCell(j).ToString().Trim();
                        if (headerRow.GetCell(j).ToString() == "性別")
                            dr["GENDER"] = crow.GetCell(j).ToString();

                        if (headerRow.GetCell(j).ToString() == "修讀學生數本國學生男")
                        {
                            if (headerRow.GetCell(j).ToString().Contains("男"))
                                dr["GENDER"] = "Male";
                            else
                                dr["GENDER"] = "Female";
                            int NATIVE_COUNT;
                            int.TryParse(crow.GetCell(j).ToString(), out NATIVE_COUNT);
                            dr["NATIVE_COUNT"] = NATIVE_COUNT;
                        }
                        if (headerRow.GetCell(j).ToString() == "修讀學生數對方學校學生男")
                        {
                            int OPPOSITE_COUNT;
                            int.TryParse(crow.GetCell(j).ToString(), out OPPOSITE_COUNT);
                            dr["OPPOSITE_COUNT"] = OPPOSITE_COUNT;
                        }
                        if (headerRow.GetCell(j).ToString() == "已取得學位之累計學生數本國學生男")
                        {
                            int T_NATIVE_COUNT;
                            int.TryParse(crow.GetCell(j).ToString(), out T_NATIVE_COUNT);
                            dr["T_NATIVE_COUNT"] = T_NATIVE_COUNT;
                        }
                        if (headerRow.GetCell(j).ToString() == "已取得學位之累計學生數對方學校學生男")
                        {
                            int T_OPPOSITE_COUNT;
                            int.TryParse(crow.GetCell(j).ToString(), out T_OPPOSITE_COUNT);
                            dr["T_OPPOSITE_COUNT"] = T_OPPOSITE_COUNT;
                        }
                    }
                }
                if (!string.IsNullOrEmpty(dr["UNIVERSITY_ID"].ToString().Trim()))
                {
                    //                    DataRow[] drold = dt.Select(string.Format(@"UNIVERSITY_ID='{0}' AND DEPARTMENT_ID='{1}' AND GROUP_ID='{2}'
                    //AND GROUP_NAME='{3}' AND DEP_DET_ID='{4}' AND ABROAD_KIND='{5}' AND GRADE='{6}' AND GENDER='{7}' AND CONTINENT='{8}' AND AREA='{9}'"
                    //                        , dr["UNIVERSITY_ID"].ToString(), dr["DEPARTMENT_ID"].ToString(), dr["GROUP_ID"].ToString()
                    //                        , dr["GROUP_NAME"].ToString(), dr["DEP_DET_ID"].ToString(), dr["ABROAD_KIND"].ToString()
                    //                        , dr["GRADE"].ToString(), dr["GENDER"].ToString(), dr["CONTINENT"].ToString(), dr["AREA"].ToString()));
                    //if (drold.Length > 0)
                    //    drold[0]["COUNT"] = int.Parse(drold[0]["COUNT"].ToString()) + int.Parse(dr["COUNT"].ToString());
                    //else
                    dt.Rows.Add(dr);
                }
                if (TempUniName == string.Empty)
                    TempUniName = UniName;
                else if (TempUniName != string.Empty && TempUniName != UniName)
                {
                    ImportStudent5(dt);
                    dt.Rows.Clear();
                    TempUniName = UniName;
                }
            }
            ImportStudent5(dt);
            return true;
        }

        private void ImportStudent5(DataTable dt)
        {
            if (dt.Rows.Count == 0)
                return;
            string Mstkey = Public.GetRptMstKey(dt.Rows[0]["YEAR"].ToString(), dt.Rows[0]["SEMESTER"].ToString());
            List<string> lstsql = new List<string>();
            foreach (DataRow dr in dt.Rows)
            {
                string key = objConn.GetHexKey(objConn.GetSysKey("SEQ_RPT"));

                string Sql = string.Format(@"
INSERT INTO SYS_RPT_STUDENT5_1
(RPT_KEY,RPT_SERIAL_KEY,RPT_MST_KEY,SEMESTER
,UNIVERSITY_KEY,COLLEGE_NAME,DEPARTMENT_ID,DEPARTMENT_NAME,DEP_DET_ID,AREA
,COOPERATION_NAME,COOPERATION_E_NAME,DEGREE,GENDER,NATIVE_COUNT
,OPPOSITE_COUNT,T_NATIVE_COUNT,T_OPPOSITE_COUNT
,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}','{15}','{16}','{17}','{18}','{19}','{20}','{21}')"
                    , key, 1, Mstkey, dr["SEMESTER"], dr["UNIVERSITY_KEY"], dr["COLLEGE_NAME"], dr["DEPARTMENT_ID"], dr["DEPARTMENT_NAME"], dr["DEP_DET_ID"], dr["AREA"]
                    , dr["COOPERATION_NAME"], dr["COOPERATION_E_NAME"], dr["DEGREE"], dr["GENDER"]
                    , dr["NATIVE_COUNT"], dr["OPPOSITE_COUNT"], dr["T_NATIVE_COUNT"], dr["T_OPPOSITE_COUNT"]
                    , 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "0000001", 1);
                lstsql.Add(Sql);
            }
            string Error = string.Empty;
            objConn.SQLExec(lstsql.ToArray(), out Error);
        }

        private DataTable STUDENT6()
        {
            DataTable obj = new DataTable();
            obj.Columns.Add("YEAR");
            obj.Columns.Add("SEMESTER");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("UNIVERSITY_ID");
            obj.Columns.Add("UNIVERSITY_NAME");
            obj.Columns.Add("DEPARTMENT_KEY");
            obj.Columns.Add("COLLEGE_NAME");
            obj.Columns.Add("DEPARTMENT_ID");
            obj.Columns.Add("DEPARTMENT_NAME");
            obj.Columns.Add("GROUP_ID");
            obj.Columns.Add("GROUP_NAME");
            obj.Columns.Add("DEP_DET_ID");
            obj.Columns.Add("NATION");
            obj.Columns.Add("OPPOSITE_AREA");
            obj.Columns.Add("COOPERATION_NAME");
            obj.Columns.Add("COOPERATION_E_NAME");
            obj.Columns.Add("DATE_TYPE");
            obj.Columns.Add("LEARN_CHINESE");
            obj.Columns.Add("GRADE");
            obj.Columns.Add("GENDER");
            obj.Columns.Add("COUNT", typeof(int));
            return obj;
        }

        private void btnstudent6_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();

            openFileDialog.InitialDirectory = "c:\\";
            openFileDialog.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*";
            openFileDialog.FilterIndex = 2;
            openFileDialog.RestoreDirectory = true;
            InitialTable();
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                if (!File.Exists(openFileDialog.FileName))
                {
                    return;
                }
                FileStream fs = File.OpenRead(openFileDialog.FileName);
                workbook = new XSSFWorkbook(fs);
                UniversityList = new Dictionary<string, Univerty>();
                for (int i = 0; i < 1; i++)
                {
                    sheet = workbook.GetSheetAt(i);

                    DataTable table = STUDENT6();
                    if (sheet == null)
                        continue;
                    StartImportStudent6(sheet, ref table);
                }

                workbook = null;
                sheet = null;
            }
        }

        private bool StartImportStudent6(ISheet sheet, ref DataTable dt)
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
                string GroupName = string.Empty;
                string GroupId = string.Empty;
                bool Insert = true;
                for (int j = crow.FirstCellNum; j < crow.LastCellNum; j++)
                {
                    if (crow != null && crow.GetCell(j) != null && crow.GetCell(j).ToString().Trim() != string.Empty)
                    {
                        if (headerRow.GetCell(j).ToString() == "學年度")
                            dr["YEAR"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString() == "學期")
                            dr["SEMESTER"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString() == "學校代碼")
                        {
                            dr["UNIVERSITY_ID"] = crow.GetCell(j).ToString();
                            dr["UNIVERSITY_KEY"] = GetUniversityKey(dr["UNIVERSITY_ID"].ToString());
                        }
                        if (headerRow.GetCell(j).ToString() == "學校名稱")
                        {
                            dr["UNIVERSITY_NAME"] = crow.GetCell(j).ToString();
                            UniName = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學系代碼")
                        {
                            dr["DEPARTMENT_ID"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學院名稱")
                        {
                            dr["COLLEGE_NAME"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString() == "學系名稱")
                        {
                            dr["DEPARTMENT_NAME"] = crow.GetCell(j).ToString();
                            dr["DEPARTMENT_KEY"] = GetDepartmentKey(dr["UNIVERSITY_KEY"].ToString(), dr["DEPARTMENT_NAME"].ToString());
                        }
                        if (headerRow.GetCell(j).ToString() == "群組代碼")
                            dr["GROUP_ID"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString() == "群組名稱")
                            dr["GROUP_NAME"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString() == "學制代碼")
                        {
                            dr["DEP_DET_ID"] = GetSchoolSystem(crow.GetCell(j).ToString());
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學制名稱")
                        {
                            dr["DEP_DET_ID"] = GetSchoolSystemName(crow.GetCell(j).ToString());
                        }
                        if (headerRow.GetCell(j).ToString() == "國別分類")
                            dr["NATION"] = crow.GetCell(j).ToString().Trim();
                        if (headerRow.GetCell(j).ToString() == "對方學校國別名稱")
                            dr["OPPOSITE_AREA"] = GetNationid(crow.GetCell(j).ToString());
                        if (headerRow.GetCell(j).ToString() == "對方學校國別代碼")
                            dr["OPPOSITE_AREA"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString() == "對方學校中文名稱")
                            dr["COOPERATION_NAME"] = crow.GetCell(j).ToString().Trim().Replace("'", "''").Trim();
                        if (headerRow.GetCell(j).ToString() == "對方學校英文名稱")
                            dr["COOPERATION_E_NAME"] = crow.GetCell(j).ToString().Replace("'", "''").Trim();
                        if (headerRow.GetCell(j).ToString() == "出國進修、交流期間名稱")
                            dr["DATE_TYPE"] = Public.GetCombolist_DataID(crow.GetCell(j).ToString().Trim(), "COMMUNICATE_TIME");
                        if (headerRow.GetCell(j).ToString() == "出國進修、交流期間")
                            dr["DATE_TYPE"] = crow.GetCell(j).ToString().Replace("'", "''").Trim();
                        if (headerRow.GetCell(j).ToString() == "來臺進修、交流期間")
                            dr["DATE_TYPE"] = crow.GetCell(j).ToString().Replace("'", "''").Trim();
                        if (headerRow.GetCell(j).ToString() == "進修、交流期間")
                        {
                            string TypeID = string.Empty;
                            switch (crow.GetCell(j).ToString().Trim())
                            {
                                case "1":
                                    TypeID = "001";
                                    break;

                                case "2":
                                    TypeID = "002";
                                    break;

                                case "3":
                                    TypeID = "003";
                                    break;

                                case "4":
                                    TypeID = "004";
                                    break;

                                case "5":
                                    TypeID = "005";
                                    break;

                                case "6":
                                    TypeID = "006";
                                    break;

                                case "7":
                                    TypeID = "007";
                                    break;

                                case "8":
                                    TypeID = "008";
                                    break;

                                case "9":
                                    TypeID = "009";
                                    break;

                                case "10":
                                    TypeID = "010";
                                    break;

                                default:
                                    TypeID = "000";
                                    break;
                            }
                            dr["DATE_TYPE"] = TypeID;
                        }
                        if (headerRow.GetCell(j).ToString() == "附設華語文中心")
                            dr["LEARN_CHINESE"] = crow.GetCell(j).ToString().Trim();
                        if (headerRow.GetCell(j).ToString() == "年級")
                            dr["GRADE"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString() == "性別")
                            dr["GENDER"] = crow.GetCell(j).ToString();

                        dr["GRADE"] = 0;
                        if (headerRow.GetCell(j).ToString() == "附設華語文中心就讀情形有女")
                        {
                            int Count = 0;
                            int.TryParse(crow.GetCell(j).ToString(), out Count);
                            dr["COUNT"] = Count;
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            if (headerRow.GetCell(j).ToString().Trim().Contains("女"))
                                dr["GENDER"] = "Female";
                            if (headerRow.GetCell(j).ToString().Trim().Contains("有"))
                                dr["LEARN_CHINESE"] = "Y";
                            if (headerRow.GetCell(j).ToString().Trim().Contains("無"))
                                dr["LEARN_CHINESE"] = "N";
                            if (headerRow.GetCell(j).ToString().Trim().Contains("附設華語文中心就讀情形"))
                                dr["NATION"] = "Abroad";
                            //if (!headerRow.GetCell(j).ToString().Trim().Contains("附設華語文中心就讀情形"))
                            //    dr["NATION"] = "Native";
                        }
                    }
                }
                if (TempUniName == string.Empty)
                    TempUniName = UniName;
                else if (TempUniName != string.Empty && TempUniName != UniName)
                {
                    ImportStudent6(dt);
                    dt.Rows.Clear();
                    TempUniName = UniName;
                }
                if (!string.IsNullOrEmpty(dr["UNIVERSITY_ID"].ToString().Trim())

                    && int.Parse(dr["COUNT"].ToString()) > 0)
                {
                    DataRow[] drold = dt.Select(string.Format(@"UNIVERSITY_ID='{0}' AND DEPARTMENT_NAME='{1}'
AND DEP_DET_ID='{2}'  AND NATION='{3}' AND OPPOSITE_AREA='{4}' AND COOPERATION_NAME='{5}' AND COOPERATION_E_NAME='{6}'
AND DATE_TYPE='{7}' AND LEARN_CHINESE='{8}'  AND GENDER='{9}' AND COLLEGE_NAME='{10}' "
                       , dr["UNIVERSITY_ID"].ToString(), dr["DEPARTMENT_NAME"].ToString()
                       , dr["DEP_DET_ID"].ToString(), dr["NATION"].ToString()
                       , dr["OPPOSITE_AREA"].ToString(), dr["COOPERATION_NAME"].ToString(), dr["COOPERATION_E_NAME"].ToString()
                       , dr["DATE_TYPE"].ToString(), dr["LEARN_CHINESE"].ToString(), dr["GENDER"].ToString(), dr["COLLEGE_NAME"].ToString()
                       ));
                    if (drold.Length > 0)
                        drold[0]["COUNT"] = int.Parse(drold[0]["COUNT"].ToString()) + int.Parse(dr["COUNT"].ToString());
                    else
                        dt.Rows.Add(dr);
                }
            }
            ImportStudent6(dt);
            return true;
        }

        private void ImportStudent6(DataTable dt)
        {
            if (dt.Rows.Count == 0)
                return;
            string Mstkey = Public.GetRptMstKey(dt.Rows[0]["YEAR"].ToString(), dt.Rows[0]["SEMESTER"].ToString());
            List<string> lstsql = new List<string>();
            foreach (DataRow dr in dt.Rows)
            {
                string key = objConn.GetHexKey(objConn.GetSysKey("SEQ_RPT"));

                string Sql = string.Format(@"
INSERT INTO SYS_RPT_STUDENT6
(RPT_KEY,RPT_SERIAL_KEY,RPT_MST_KEY,SEMESTER
,UNIVERSITY_KEY,COLLEGE_NAME,DEPARTMENT_ID,DEPARTMENT_NAME,DEP_DET_ID,

NATION,OPPOSITE_AREA,COOPERATION_NAME,COOPERATION_E_NAME
,DATE_TYPE,LEARN_CHINESE,GRADE,GENDER,COUNT

,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}',N'{11}',N'{12}','{13}','{14}','{15}','{16}','{17}','{18}','{19}','{20}','{21}')"
                    , key, 1, Mstkey, dr["SEMESTER"], dr["UNIVERSITY_KEY"], dr["COLLEGE_NAME"], dr["DEPARTMENT_ID"], dr["DEPARTMENT_NAME"], dr["DEP_DET_ID"]
                    , dr["NATION"]
                    , dr["OPPOSITE_AREA"], dr["COOPERATION_NAME"], dr["COOPERATION_E_NAME"], dr["DATE_TYPE"]
                    , dr["LEARN_CHINESE"], dr["GRADE"], dr["GENDER"], dr["COUNT"]
                    , 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "0000001", 1);
                lstsql.Add(Sql);
            }
            string Error = string.Empty;
            objConn.SQLExec(lstsql.ToArray(), out Error);
        }

        private DataTable STUDENT7()
        {
            DataTable obj = new DataTable();
            obj.Columns.Add("YEAR");
            obj.Columns.Add("SEMESTER");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("UNIVERSITY_ID");
            obj.Columns.Add("UNIVERSITY_NAME");
            obj.Columns.Add("DEPARTMENT_KEY");
            obj.Columns.Add("COLLEGE_NAME");
            obj.Columns.Add("DEPARTMENT_ID");
            obj.Columns.Add("DEPARTMENT_NAME");
            obj.Columns.Add("GROUP_ID");
            obj.Columns.Add("GROUP_NAME");
            obj.Columns.Add("DEP_DET_ID");
            obj.Columns.Add("STUDEY_KIND");
            obj.Columns.Add("GENDER");
            obj.Columns.Add("COUNT", typeof(int));
            return obj;
        }

        private void btnstudent7_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();

            openFileDialog.InitialDirectory = "c:\\";
            openFileDialog.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*";
            openFileDialog.FilterIndex = 2;
            openFileDialog.RestoreDirectory = true;
            InitialTable();
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                if (!File.Exists(openFileDialog.FileName))
                {
                    return;
                }
                FileStream fs = File.OpenRead(openFileDialog.FileName);
                workbook = new XSSFWorkbook(fs);
                UniversityList = new Dictionary<string, Univerty>();
                for (int i = 0; i < 1; i++)
                {
                    sheet = workbook.GetSheetAt(i);

                    DataTable table = STUDENT7();
                    if (sheet == null)
                        continue;
                    StartImportStudent7(sheet, ref table);
                }

                workbook = null;
                sheet = null;
            }
        }

        private bool StartImportStudent7(ISheet sheet, ref DataTable dt)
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
                string GroupName = string.Empty;
                string GroupId = string.Empty;
                bool Insert = true;
                for (int j = crow.FirstCellNum; j < crow.LastCellNum; j++)
                {
                    if (crow != null && crow.GetCell(j) != null && crow.GetCell(j).ToString().Trim() != string.Empty)
                    {
                        if (headerRow.GetCell(j).ToString() == "學年度")
                            dr["YEAR"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString() == "學期")
                            dr["SEMESTER"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString() == "學校代碼")
                        {
                            dr["UNIVERSITY_ID"] = crow.GetCell(j).ToString().PadLeft(4, '0');
                            dr["UNIVERSITY_KEY"] = GetUniversityKey(dr["UNIVERSITY_ID"].ToString());
                        }
                        if (headerRow.GetCell(j).ToString() == "學校名稱")
                        {
                            dr["UNIVERSITY_NAME"] = crow.GetCell(j).ToString();
                            UniName = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學系代碼")
                        {
                            dr["DEPARTMENT_ID"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString() == "學系名稱")
                        {
                            dr["DEPARTMENT_NAME"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString() == "群組代碼")
                            dr["GROUP_ID"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString() == "群組名稱")
                            dr["GROUP_NAME"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString() == "學制代碼")
                        {
                            dr["DEP_DET_ID"] = GetSchoolSystem(crow.GetCell(j).ToString());
                            //dr["DEGREE"] = GetDegree(crow.GetCell(j).ToString());
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學制名稱")
                        {
                            dr["DEP_DET_ID"] = GetSchoolSystemName(crow.GetCell(j).ToString());
                        }
                        if (headerRow.GetCell(j).ToString() == "性別")
                            dr["GENDER"] = crow.GetCell(j).ToString().Trim();
                        if (headerRow.GetCell(j).ToString() == "修習類別")
                            dr["STUDEY_KIND"] = crow.GetCell(j).ToString().Trim();
                        if (headerRow.GetCell(j).ToString() == "校際選課人次")
                        {
                            dr["COUNT"] = int.Parse(crow.GetCell(j).ToString());
                            dr["STUDEY_KIND"] = "INTERSCHOLASTIC";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString() == "輔系人次")
                        {
                            dr["COUNT"] = int.Parse(crow.GetCell(j).ToString());
                            dr["STUDEY_KIND"] = "MINOR";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString() == "雙主修人次")
                        {
                            dr["COUNT"] = int.Parse(crow.GetCell(j).ToString());
                            dr["STUDEY_KIND"] = "DOUBLE_MAJOR";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString() == "學分學程人次")
                        {
                            dr["COUNT"] = int.Parse(crow.GetCell(j).ToString());
                            dr["STUDEY_KIND"] = "COURES";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                    }
                }
                //                if (TempUniName == string.Empty)
                //                    TempUniName = UniName;
                //                else if (TempUniName != string.Empty && TempUniName != UniName)
                //                {
                //                    ImportStudent7(dt);
                //                    dt.Rows.Clear();
                //                    TempUniName = UniName;
                //                }
                //                if (!string.IsNullOrEmpty(dr["UNIVERSITY_ID"].ToString().Trim())&& int.Parse(dr["COUNT"].ToString())>0)
                //                {
                //                    DataRow[] drold = dt.Select(string.Format(@"UNIVERSITY_ID='{0}' AND DEPARTMENT_NAME='{1}' AND
                //DEP_DET_ID='{2}' AND STUDEY_KIND='{3}' AND GENDER='{4}'"
                //                        , dr["UNIVERSITY_ID"].ToString(), dr["DEPARTMENT_NAME"].ToString(), dr["DEP_DET_ID"].ToString()
                //                        , dr["STUDEY_KIND"].ToString(), dr["GENDER"].ToString()));
                //                    if (drold.Length > 0)
                //                        drold[0]["COUNT"] = int.Parse(drold[0]["COUNT"].ToString()) + int.Parse(dr["COUNT"].ToString());
                //                    else
                //                    dt.Rows.Add(dr);
                //                }
            }
            ImportStudent7(dt);
            return true;
        }

        private void ImportStudent7(DataTable dt)
        {
            if (dt.Rows.Count == 0)
                return;
            string Mstkey = Public.GetRptMstKey(dt.Rows[0]["YEAR"].ToString(), dt.Rows[0]["SEMESTER"].ToString());
            List<string> lstsql = new List<string>();
            foreach (DataRow dr in dt.Rows)
            {
                string key = objConn.GetHexKey(objConn.GetSysKey("SEQ_RPT"));

                string Sql = string.Format(@"
INSERT INTO SYS_RPT_STUDENT7_1
(RPT_KEY,RPT_SERIAL_KEY,RPT_MST_KEY,SEMESTER
,UNIVERSITY_KEY,DEPARTMENT_ID,DEPARTMENT_NAME,DEP_DET_ID
,GENDER
,STUDEY_KIND,COUNT

,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}')"
                    , key, 1, Mstkey, dr["SEMESTER"], dr["UNIVERSITY_KEY"], dr["DEPARTMENT_ID"], dr["DEPARTMENT_NAME"], dr["DEP_DET_ID"]
                    , dr["GENDER"].ToString(), dr["STUDEY_KIND"], dr["COUNT"]
                    , 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "0000001", 1);
                lstsql.Add(Sql);
            }
            string Error = string.Empty;
            objConn.SQLExec(lstsql.ToArray(), out Error);
        }

        private DataTable STUDENT8()
        {
            DataTable obj = new DataTable();
            obj.Columns.Add("YEAR");
            obj.Columns.Add("SEMESTER");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("UNIVERSITY_ID");
            obj.Columns.Add("UNIVERSITY_NAME");
            obj.Columns.Add("DEPARTMENT_KEY");
            obj.Columns.Add("DEPARTMENT_ID");
            obj.Columns.Add("DEPARTMENT_NAME");
            obj.Columns.Add("GROUP_ID");
            obj.Columns.Add("GROUP_NAME");
            obj.Columns.Add("DEP_DET_ID");
            obj.Columns.Add("TRAINING_AREA");
            obj.Columns.Add("PROOF_DATA");
            obj.Columns.Add("TRAINING_TYPE");
            obj.Columns.Add("FULL_COUNT");
            obj.Columns.Add("PART_COUNT");
            obj.Columns.Add("HOURS");
            return obj;
        }

        private void btnstudent8_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();

            openFileDialog.InitialDirectory = "c:\\";
            openFileDialog.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*";
            openFileDialog.FilterIndex = 2;
            openFileDialog.RestoreDirectory = true;
            InitialTable();
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                if (!File.Exists(openFileDialog.FileName))
                {
                    return;
                }
                FileStream fs = File.OpenRead(openFileDialog.FileName);
                workbook = new XSSFWorkbook(fs);
                UniversityList = new Dictionary<string, Univerty>();
                for (int i = 0; i < 1; i++)
                {
                    sheet = workbook.GetSheetAt(i);

                    DataTable table = STUDENT8();
                    if (sheet == null)
                        continue;
                    StartImportStudent8(sheet, ref table);
                }

                workbook = null;
                sheet = null;
            }
        }

        private bool StartImportStudent8(ISheet sheet, ref DataTable dt)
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
                string GroupName = string.Empty;
                string GroupId = string.Empty;
                bool Insert = true;
                for (int j = crow.FirstCellNum; j < crow.LastCellNum; j++)
                {
                    if (crow != null && crow.GetCell(j) != null && crow.GetCell(j).ToString().Trim() != string.Empty)
                    {
                        if (headerRow.GetCell(j).ToString() == "學年度")
                            dr["YEAR"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString() == "學期")
                            dr["SEMESTER"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString() == "學校代碼")
                        {
                            dr["UNIVERSITY_ID"] = crow.GetCell(j).ToString().PadLeft(4, '0');
                            dr["UNIVERSITY_KEY"] = Public.GetUniversityKey(dr["UNIVERSITY_ID"].ToString());
                        }
                        if (headerRow.GetCell(j).ToString() == "學校名稱")
                        {
                            dr["UNIVERSITY_NAME"] = crow.GetCell(j).ToString();
                            UniName = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學系代碼")
                        {
                            dr["DEPARTMENT_ID"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString() == "學系名稱")
                        {
                            dr["DEPARTMENT_NAME"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString() == "學制代碼")
                        {
                            dr["DEP_DET_ID"] = Public.GetSchoolSystembyID(crow.GetCell(j).ToString());
                        }
                        if (headerRow.GetCell(j).ToString() == "學制名稱")
                        {
                            dr["DEP_DET_ID"] = Public.GetSchoolSystembyName(crow.GetCell(j).ToString());
                        }
                        if (headerRow.GetCell(j).ToString() == "實習場所")
                            dr["TRAINING_AREA"] = crow.GetCell(j).ToString().Trim();
                        if (headerRow.GetCell(j).ToString() == "證明文件類型")
                            dr["PROOF_DATA"] = crow.GetCell(j).ToString().Trim();
                        if (headerRow.GetCell(j).ToString() == "全部學分人數")
                        {
                            int FULL_COUNT, FULL_COUNT1 = 0;
                            int.TryParse(crow.GetCell(j).ToString(), out FULL_COUNT);
                            int.TryParse(dr["FULL_COUNT"].ToString(), out FULL_COUNT1);
                            dr["FULL_COUNT"] = FULL_COUNT1 + FULL_COUNT;
                        }
                        if (headerRow.GetCell(j).ToString() == "部分學分人數")
                        {
                            int PART_COUNT, PART_COUNT1 = 0;
                            int.TryParse(crow.GetCell(j).ToString(), out PART_COUNT);
                            int.TryParse(dr["PART_COUNT"].ToString(), out PART_COUNT1);
                            dr["PART_COUNT"] = PART_COUNT1 + PART_COUNT;
                        }
                        if (headerRow.GetCell(j).ToString() == "實習總時數")
                        {
                            Decimal Hours = 0;
                            Decimal.TryParse(crow.GetCell(j).ToString(), out Hours);
                            dr["HOURS"] = Hours.ToString();
                        }
                    }
                }
                if (TempUniName == string.Empty)
                    TempUniName = UniName;
                else if (TempUniName != string.Empty && TempUniName != UniName)
                {
                    ImportStudent8(dt);
                    dt.Rows.Clear();
                    TempUniName = UniName;
                }
                if (!string.IsNullOrEmpty(dr["UNIVERSITY_ID"].ToString().Trim()))
                {
                    DataRow[] drold = dt.Select(string.Format(@"UNIVERSITY_ID='{0}'  AND DEPARTMENT_NAME='{1}' AND
DEP_DET_ID='{2}' AND TRAINING_AREA='{3}' AND PROOF_DATA='{4}'"
                        , dr["UNIVERSITY_ID"].ToString(), dr["DEPARTMENT_NAME"].ToString(), dr["DEP_DET_ID"].ToString()
                        , dr["TRAINING_AREA"].ToString(), dr["PROOF_DATA"].ToString()));
                    if (drold.Length > 0)
                    {
                        drold[0]["FULL_COUNT"] = int.Parse(drold[0]["FULL_COUNT"].ToString()) + int.Parse(dr["FULL_COUNT"].ToString());
                        drold[0]["PART_COUNT"] = int.Parse(drold[0]["PART_COUNT"].ToString()) + int.Parse(dr["PART_COUNT"].ToString());
                        drold[0]["HOURS"] = Decimal.Parse(drold[0]["HOURS"].ToString()) + Decimal.Parse(dr["HOURS"].ToString());
                    }
                    else
                        dt.Rows.Add(dr);
                }
            }
            ImportStudent8(dt);
            return true;
        }

        private void ImportStudent8(DataTable dt)
        {
            string Mstkey = Public.GetRptMstKey(dt.Rows[0]["YEAR"].ToString(), dt.Rows[0]["SEMESTER"].ToString());
            List<string> lstsql = new List<string>();
            foreach (DataRow dr in dt.Rows)
            {
                string key = objConn.GetHexKey(objConn.GetSysKey("SEQ_RPT"));

                string Sql = string.Format(@"
INSERT INTO SYS_RPT_STUDENT8
(RPT_KEY,RPT_SERIAL_KEY,RPT_MST_KEY
,UNIVERSITY_KEY,DEPARTMENT_ID,DEPARTMENT_NAME,DEP_DET_ID,

TRAINING_AREA,PROOF_DATA,FULL_COUNT,PART_COUNT,HOURS

,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}','{15}')"
                    , key, 1, Mstkey, dr["UNIVERSITY_KEY"], dr["DEPARTMENT_ID"], dr["DEPARTMENT_NAME"], dr["DEP_DET_ID"]
                    , dr["TRAINING_AREA"], dr["PROOF_DATA"], dr["FULL_COUNT"], dr["PART_COUNT"], dr["HOURS"]
                    , 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "0000001", 1);
                lstsql.Add(Sql);
            }
            string Error = string.Empty;
            objConn.SQLExec(lstsql.ToArray(), out Error);
        }

        private DataTable STUDENT9()
        {
            DataTable obj = new DataTable();
            obj.Columns.Add("YEAR");
            obj.Columns.Add("SEMESTER");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("UNIVERSITY_ID");
            obj.Columns.Add("UNIVERSITY_NAME");
            obj.Columns.Add("DEPARTMENT_KEY");
            obj.Columns.Add("DEPARTMENT_ID");
            obj.Columns.Add("DEPARTMENT_NAME");
            obj.Columns.Add("GROUP_ID");
            obj.Columns.Add("GROUP_NAME");
            obj.Columns.Add("DEP_DET_ID");
            obj.Columns.Add("STATUS");
            obj.Columns.Add("GENDER");
            obj.Columns.Add("TERM");
            obj.Columns.Add("FACTOR");
            obj.Columns.Add("COUNT", typeof(int));
            return obj;
        }

        private void btnStudent9_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();

            openFileDialog.InitialDirectory = "c:\\";
            openFileDialog.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*";
            openFileDialog.FilterIndex = 2;
            openFileDialog.RestoreDirectory = true;
            InitialTable();
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                if (!File.Exists(openFileDialog.FileName))
                {
                    return;
                }
                FileStream fs = File.OpenRead(openFileDialog.FileName);
                workbook = new XSSFWorkbook(fs);
                UniversityList = new Dictionary<string, Univerty>();
                for (int i = 0; i < 1; i++)
                {
                    sheet = workbook.GetSheetAt(i);

                    DataTable table = STUDENT9();
                    if (sheet == null)
                        continue;
                    StartImportStudent9(sheet, ref table);
                }

                workbook = null;
                sheet = null;
            }
        }

        private bool StartImportStudent9(ISheet sheet, ref DataTable dt)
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
                string GroupName = string.Empty;
                string GroupId = string.Empty;
                bool Insert = true;
                for (int j = crow.FirstCellNum; j < crow.LastCellNum; j++)
                {
                    if (crow != null && crow.GetCell(j) != null && crow.GetCell(j).ToString().Trim() != string.Empty)
                    {
                        if (headerRow.GetCell(j).ToString() == "學年度")
                            dr["YEAR"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString() == "學期")
                            dr["SEMESTER"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString() == "學校代碼")
                        {
                            dr["UNIVERSITY_ID"] = crow.GetCell(j).ToString();
                            dr["UNIVERSITY_KEY"] = GetUniversityKey(dr["UNIVERSITY_ID"].ToString());
                        }
                        if (headerRow.GetCell(j).ToString() == "學校名稱")
                        {
                            dr["UNIVERSITY_NAME"] = crow.GetCell(j).ToString();
                            UniName = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學系代碼")
                        {
                            dr["DEPARTMENT_ID"] = Public.Hedb_Department_ID_Transfer(crow.GetCell(j).ToString());
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學系代碼_技專")
                        {
                            dr["DEPARTMENT_ID"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString() == "學系名稱")
                        {
                            //int Areaindex = crow.GetCell(j).ToString().IndexOf("(");
                            //if (Areaindex > 0)
                            //    dr["DEPARTMENT_NAME"] = crow.GetCell(j).ToString().Substring(0, Areaindex);
                            //else
                            dr["DEPARTMENT_NAME"] = crow.GetCell(j).ToString();
                            dr["DEPARTMENT_KEY"] = GetDepartmentKey(dr["UNIVERSITY_KEY"].ToString(), dr["DEPARTMENT_NAME"].ToString());
                        }
                        if (headerRow.GetCell(j).ToString() == "群組代碼")
                            dr["GROUP_ID"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString() == "群組名稱")
                            dr["GROUP_NAME"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString() == "學制代碼")
                        {
                            dr["DEP_DET_ID"] = GetSchoolSystem(crow.GetCell(j).ToString());
                            //dr["DEGREE"] = GetDegree(crow.GetCell(j).ToString());
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學制名稱")
                        {
                            dr["DEP_DET_ID"] = GetSchoolSystemName(crow.GetCell(j).ToString());
                            //dr["DEGREE"] = GetDegree(crow.GetCell(j).ToString());
                        }
                        if (headerRow.GetCell(j).ToString() == "身份類別")
                            dr["STATUS"] = crow.GetCell(j).ToString().Trim();
                        if (headerRow.GetCell(j).ToString() == "TERM")
                            dr["TERM"] = crow.GetCell(j).ToString().Trim();
                        if (headerRow.GetCell(j).ToString() == "因素")
                            dr["FACTOR"] = crow.GetCell(j).ToString().PadLeft(3, '0').Trim();
                        if (headerRow.GetCell(j).ToString() == "性別")
                            dr["GENDER"] = crow.GetCell(j).ToString().Trim();
                        if (headerRow.GetCell(j).ToString() == "至學期底總休學人數其他因素")
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString(), out Count);
                            dr["COUNT"] = Count;
                        }
                        dr["TERM"] = "TOTAL";
                        dr["FACTOR"] = "008";
                    }
                }
                if (!string.IsNullOrEmpty(dr["UNIVERSITY_ID"].ToString().Trim()) && int.Parse(dr["COUNT"].ToString()) > 0)
                {
                    DataRow[] drold = dt.Select(string.Format(@"UNIVERSITY_ID='{0}' AND DEPARTMENT_ID='{1}' AND
DEP_DET_ID='{2}' AND STATUS='{3}' AND TERM='{4}' AND FACTOR='{5}' AND GENDER='{6}'"
                       , dr["UNIVERSITY_ID"].ToString(), dr["DEPARTMENT_ID"].ToString(), dr["DEP_DET_ID"].ToString()
                       , dr["STATUS"].ToString(), dr["TERM"].ToString(), dr["FACTOR"].ToString(), dr["GENDER"].ToString()));
                    if (drold.Length > 0)
                        drold[0]["COUNT"] = int.Parse(drold[0]["COUNT"].ToString()) + int.Parse(dr["COUNT"].ToString());
                    else
                        dt.Rows.Add(dr);
                }
                if (TempUniName == string.Empty)
                    TempUniName = UniName;
                else if (TempUniName != string.Empty && TempUniName != UniName)
                {
                    ImportStudent9(dt);
                    dt.Rows.Clear();
                    TempUniName = UniName;
                }
            }
            ImportStudent9(dt);
            return true;
        }

        private void ImportStudent9(DataTable dt)
        {
            if (dt.Rows.Count == 0)
                return;
            string Mstkey = Public.GetRptMstKey(dt.Rows[0]["YEAR"].ToString(), dt.Rows[0]["SEMESTER"].ToString());
            List<string> lstsql = new List<string>();
            foreach (DataRow dr in dt.Rows)
            {
                string key = objConn.GetHexKey(objConn.GetSysKey("SEQ_RPT"));

                string Sql = string.Format(@"
INSERT INTO SYS_RPT_STUDENT9
(RPT_KEY,RPT_SERIAL_KEY,RPT_MST_KEY,SEMESTER
,UNIVERSITY_KEY,DEPARTMENT_ID,DEPARTMENT_NAME,DEP_DET_ID,

STATUS,GENDER,TERM,FACTOR,COUNT

,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}','{15}','{16}')"
                    , key, 1, Mstkey, dr["SEMESTER"], dr["UNIVERSITY_KEY"], dr["DEPARTMENT_ID"], dr["DEPARTMENT_NAME"], dr["DEP_DET_ID"]
                    , dr["STATUS"], dr["GENDER"], dr["TERM"], dr["FACTOR"], dr["COUNT"]
                    , 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "0000001", 1);
                lstsql.Add(Sql);
            }
            string Error = string.Empty;
            objConn.SQLExec(lstsql.ToArray(), out Error);
        }

        private DataTable STUDENT10()
        {
            DataTable obj = new DataTable();
            obj.Columns.Add("YEAR");
            obj.Columns.Add("SEMESTER");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("UNIVERSITY_ID");
            obj.Columns.Add("UNIVERSITY_NAME");
            obj.Columns.Add("DEPARTMENT_KEY");
            obj.Columns.Add("DEPARTMENT_ID");
            obj.Columns.Add("DEPARTMENT_NAME");
            obj.Columns.Add("GROUP_ID");
            obj.Columns.Add("GROUP_NAME");
            obj.Columns.Add("DEP_DET_ID");
            obj.Columns.Add("STATUS");
            obj.Columns.Add("GENDER");
            obj.Columns.Add("FACTOR");
            obj.Columns.Add("COUNT", typeof(int));
            return obj;
        }

        private void btnstudent10_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();

            openFileDialog.InitialDirectory = "c:\\";
            openFileDialog.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*";
            openFileDialog.FilterIndex = 2;
            openFileDialog.RestoreDirectory = true;
            InitialTable();
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                if (!File.Exists(openFileDialog.FileName))
                {
                    return;
                }
                FileStream fs = File.OpenRead(openFileDialog.FileName);
                workbook = new XSSFWorkbook(fs);
                UniversityList = new Dictionary<string, Univerty>();
                for (int i = 0; i < 1; i++)
                {
                    sheet = workbook.GetSheetAt(i);

                    DataTable table = STUDENT10();
                    if (sheet == null)
                        continue;
                    StartImportStudent10(sheet, ref table);
                }

                workbook = null;
                sheet = null;
            }
        }

        private bool StartImportStudent10(ISheet sheet, ref DataTable dt)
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
                string GroupName = string.Empty;
                string GroupId = string.Empty;
                bool Insert = true;
                for (int j = crow.FirstCellNum; j < crow.LastCellNum; j++)
                {
                    if (crow != null && crow.GetCell(j) != null && crow.GetCell(j).ToString().Trim() != string.Empty)
                    {
                        if (headerRow.GetCell(j).ToString().Trim() == "學年度")
                            dr["YEAR"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString().Trim() == "學期")
                            dr["SEMESTER"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString().Trim() == "學校代碼")
                        {
                            dr["UNIVERSITY_ID"] = crow.GetCell(j).ToString();
                            dr["UNIVERSITY_KEY"] = GetUniversityKey(dr["UNIVERSITY_ID"].ToString());
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學校名稱")
                        {
                            dr["UNIVERSITY_NAME"] = crow.GetCell(j).ToString();
                            UniName = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學系代碼")
                        {
                            dr["DEPARTMENT_ID"] = Public.Hedb_Department_ID_Transfer(crow.GetCell(j).ToString());
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學系代碼_技專")
                        {
                            dr["DEPARTMENT_ID"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學系名稱")
                        {
                            //int Areaindex = crow.GetCell(j).ToString().IndexOf("(");
                            //if (Areaindex > 0)
                            //    dr["DEPARTMENT_NAME"] = crow.GetCell(j).ToString().Substring(0, Areaindex);
                            //else
                            dr["DEPARTMENT_NAME"] = crow.GetCell(j).ToString();
                            dr["DEPARTMENT_KEY"] = GetDepartmentKey(dr["UNIVERSITY_KEY"].ToString(), dr["DEPARTMENT_NAME"].ToString());
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "群組代碼")
                            dr["GROUP_ID"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString().Trim() == "群組名稱")
                            dr["GROUP_NAME"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString().Trim() == "學制代碼")
                        {
                            dr["DEP_DET_ID"] = GetSchoolSystem(crow.GetCell(j).ToString());
                            //dr["DEGREE"] = GetDegree(crow.GetCell(j).ToString());
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學制名稱")
                        {
                            dr["DEP_DET_ID"] = GetSchoolSystemName(crow.GetCell(j).ToString());
                            //dr["DEGREE"] = GetDegree(crow.GetCell(j).ToString());
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "身份類別")
                            dr["STATUS"] = crow.GetCell(j).ToString().Trim();
                        if (headerRow.GetCell(j).ToString().Trim() == "因死亡因素")
                        {
                            //dr["FACTOR"] = crow.GetCell(j).ToString().PadLeft(3, '0').Trim();
                            dr["FACTOR"] = "010";
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "性別")
                            dr["GENDER"] = crow.GetCell(j).ToString().Trim();
                        if (headerRow.GetCell(j).ToString().Trim() == "因死亡因素")
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString(), out Count);
                            dr["COUNT"] = Count;
                        }
                    }
                }
                if (!string.IsNullOrEmpty(dr["UNIVERSITY_ID"].ToString().Trim()) && int.Parse(dr["COUNT"].ToString()) > 0)
                {
                    int old, New;
                    DataRow[] drold = dt.Select(string.Format(@"UNIVERSITY_ID='{0}' AND DEPARTMENT_ID='{1}' AND
DEP_DET_ID='{2}' AND STATUS='{3}' AND FACTOR='{4}' AND GENDER='{5}'"
                      , dr["UNIVERSITY_ID"].ToString(), dr["DEPARTMENT_ID"].ToString(), dr["DEP_DET_ID"].ToString()
                      , dr["STATUS"].ToString(), dr["FACTOR"].ToString(), dr["GENDER"].ToString()));
                    if (drold.Length > 0)
                    {
                        int.TryParse(drold[0]["COUNT"].ToString(), out old);
                        int.TryParse(dr["COUNT"].ToString(), out New);
                        drold[0]["COUNT"] = old + New;
                    }
                    else
                        dt.Rows.Add(dr);
                }
                if (TempUniName == string.Empty)
                    TempUniName = UniName;
                else if (TempUniName != string.Empty && TempUniName != UniName)
                {
                    ImportStudent10(dt);
                    dt.Rows.Clear();
                    TempUniName = UniName;
                }
            }
            ImportStudent10(dt);
            return true;
        }

        private void ImportStudent10(DataTable dt)
        {
            if (dt.Rows.Count == 0)
                return;
            string Mstkey = Public.GetRptMstKey(dt.Rows[0]["YEAR"].ToString(), dt.Rows[0]["SEMESTER"].ToString());
            List<string> lstsql = new List<string>();
            foreach (DataRow dr in dt.Rows)
            {
                string key = objConn.GetHexKey(objConn.GetSysKey("SEQ_RPT"));

                string Sql = string.Format(@"
INSERT INTO SYS_RPT_STUDENT10
(RPT_KEY,RPT_SERIAL_KEY,RPT_MST_KEY,SEMESTER
,UNIVERSITY_KEY,DEPARTMENT_ID,DEPARTMENT_NAME,DEP_DET_ID,

STATUS,GENDER,FACTOR,COUNT

,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}','{15}')"
                    , key, 1, Mstkey, dr["SEMESTER"], dr["UNIVERSITY_KEY"], dr["DEPARTMENT_ID"], dr["DEPARTMENT_NAME"], dr["DEP_DET_ID"]
                    , dr["STATUS"], dr["GENDER"], dr["FACTOR"], dr["COUNT"]
                    , 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "0000001", 1);
                lstsql.Add(Sql);
            }
            string Error = string.Empty;
            objConn.SQLExec(lstsql.ToArray(), out Error);
        }

        private DataTable STUDENT11()
        {
            DataTable obj = new DataTable();
            obj.Columns.Add("YEAR");
            obj.Columns.Add("SEMESTER");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("UNIVERSITY_ID");
            obj.Columns.Add("UNIVERSITY_NAME");
            obj.Columns.Add("DEPARTMENT_KEY");
            obj.Columns.Add("DEPARTMENT_ID");
            obj.Columns.Add("DEPARTMENT_NAME");
            obj.Columns.Add("GROUP_ID");
            obj.Columns.Add("GROUP_NAME");
            obj.Columns.Add("DEP_DET_ID");
            obj.Columns.Add("AGE");
            obj.Columns.Add("GENDER");
            obj.Columns.Add("GRADE");
            obj.Columns.Add("COUNT", typeof(int));
            return obj;
        }

        private void btnstudent11_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();

            openFileDialog.InitialDirectory = "c:\\";
            openFileDialog.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*";
            openFileDialog.FilterIndex = 2;
            openFileDialog.RestoreDirectory = true;
            InitialTable();
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                if (!File.Exists(openFileDialog.FileName))
                {
                    return;
                }
                FileStream fs = File.OpenRead(openFileDialog.FileName);
                workbook = new XSSFWorkbook(fs);
                UniversityList = new Dictionary<string, Univerty>();
                for (int i = 0; i < 1; i++)
                {
                    sheet = workbook.GetSheetAt(i);

                    DataTable table = STUDENT11();
                    if (sheet == null)
                        continue;
                    StartImportStudent11(sheet, ref table);
                }

                workbook = null;
                sheet = null;
            }
        }

        private void Student11AddRow(ref DataTable dt, DataRow dr, int count, string age)
        {
            dr["COUNT"] = count;
            dr["AGE"] = age;
            DataRow newdr = dt.NewRow();
            newdr.ItemArray = dr.ItemArray;
            dt.Rows.Add(newdr);
        }

        private bool StartImportStudent11(ISheet sheet, ref DataTable dt)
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
                string GroupName = string.Empty;
                string GroupId = string.Empty;
                bool Insert = true;
                for (int j = crow.FirstCellNum; j < crow.LastCellNum; j++)
                {
                    if (crow != null && crow.GetCell(j) != null && crow.GetCell(j).ToString().Trim() != string.Empty)
                    {
                        if (headerRow.GetCell(j).ToString().Trim() == "學年度")
                            dr["YEAR"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString().Trim() == "學期")
                            dr["SEMESTER"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString().Trim() == "學校代碼")
                        {
                            dr["UNIVERSITY_ID"] = crow.GetCell(j).ToString();
                            dr["UNIVERSITY_KEY"] = GetUniversityKey(dr["UNIVERSITY_ID"].ToString());
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學校名稱")
                        {
                            dr["UNIVERSITY_NAME"] = crow.GetCell(j).ToString();
                            UniName = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學系代碼")
                        {
                            dr["DEPARTMENT_ID"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學系名稱")
                        {
                            dr["DEPARTMENT_NAME"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "群組代碼")
                            dr["GROUP_ID"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString().Trim() == "群組名稱")
                            dr["GROUP_NAME"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString().Trim() == "學制代碼")
                        {
                            dr["DEP_DET_ID"] = GetSchoolSystem(crow.GetCell(j).ToString());
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學制名稱")
                        {
                            dr["DEP_DET_ID"] = GetSchoolSystemName(crow.GetCell(j).ToString());
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "年齡別")
                        {
                            dr["AGE"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "年級")
                            dr["GRADE"] = crow.GetCell(j).ToString().Trim();
                        if (headerRow.GetCell(j).ToString().Trim() == "性別")
                            dr["GENDER"] = crow.GetCell(j).ToString().Trim();
                        if (headerRow.GetCell(j).ToString() == "15歲及以下")
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString(), out Count);
                            Student11AddRow(ref dt, dr, Count, "15");
                        }
                        if (headerRow.GetCell(j).ToString() == "16歲")
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString(), out Count);
                            Student11AddRow(ref dt, dr, Count, "16");
                        }
                        if (headerRow.GetCell(j).ToString() == "17歲")
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString(), out Count);
                            Student11AddRow(ref dt, dr, Count, "17");
                        }
                        if (headerRow.GetCell(j).ToString() == "18歲")
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString(), out Count);
                            Student11AddRow(ref dt, dr, Count, "18");
                        }
                        if (headerRow.GetCell(j).ToString() == "19歲")
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString(), out Count);
                            Student11AddRow(ref dt, dr, Count, "19");
                        }
                        if (headerRow.GetCell(j).ToString() == "20歲")
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString(), out Count);
                            Student11AddRow(ref dt, dr, Count, "20");
                        }
                        if (headerRow.GetCell(j).ToString() == "21歲")
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString(), out Count);
                            Student11AddRow(ref dt, dr, Count, "21");
                        }
                        if (headerRow.GetCell(j).ToString() == "22歲")
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString(), out Count);
                            Student11AddRow(ref dt, dr, Count, "22");
                        }
                        if (headerRow.GetCell(j).ToString() == "23歲")
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString(), out Count);
                            Student11AddRow(ref dt, dr, Count, "23");
                        }
                        if (headerRow.GetCell(j).ToString() == "24歲")
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString(), out Count);
                            Student11AddRow(ref dt, dr, Count, "24");
                        }
                        if (headerRow.GetCell(j).ToString() == "25歲")
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString(), out Count);
                            Student11AddRow(ref dt, dr, Count, "25");
                        }
                        if (headerRow.GetCell(j).ToString() == "26歲")
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString(), out Count);
                            Student11AddRow(ref dt, dr, Count, "26");
                        }
                        if (headerRow.GetCell(j).ToString() == "27歲")
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString(), out Count);
                            Student11AddRow(ref dt, dr, Count, "27");
                        }
                        if (headerRow.GetCell(j).ToString() == "28歲")
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString(), out Count);
                            Student11AddRow(ref dt, dr, Count, "28");
                        }
                        if (headerRow.GetCell(j).ToString() == "29歲")
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString(), out Count);
                            Student11AddRow(ref dt, dr, Count, "29");
                        }
                        if (headerRow.GetCell(j).ToString() == "30-34歲")
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString(), out Count);
                            Student11AddRow(ref dt, dr, Count, "30-34");
                        }
                        if (headerRow.GetCell(j).ToString() == "35-39歲")
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString(), out Count);
                            Student11AddRow(ref dt, dr, Count, "35-39");
                        }
                        if (headerRow.GetCell(j).ToString() == "40-44歲")
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString(), out Count);
                            Student11AddRow(ref dt, dr, Count, "40-44");
                        }
                        ///
                        if (headerRow.GetCell(j).ToString() == "45-49歲")
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString(), out Count);
                            Student11AddRow(ref dt, dr, Count, "45-49");
                        }
                        ///
                        if (headerRow.GetCell(j).ToString() == "50-59歲")
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString(), out Count);
                            Student11AddRow(ref dt, dr, Count, "50-59");
                        }
                        if (headerRow.GetCell(j).ToString() == "60歲及以上")
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString(), out Count);
                            Student11AddRow(ref dt, dr, Count, "60");
                        }
                    }
                }
                //                if (!string.IsNullOrEmpty(dr["UNIVERSITY_ID"].ToString().Trim()) && int.Parse(dr["COUNT"].ToString()) > 0)
                //                {
                //                    DataRow[] drold = dt.Select(string.Format(@"UNIVERSITY_ID='{0}' AND
                //DEP_DET_ID='{1}' AND AGE='{2}'  AND GRADE='{3}'  AND GENDER='{4}'"
                //                      , dr["UNIVERSITY_ID"].ToString(), dr["DEP_DET_ID"].ToString()
                //                      , dr["AGE"].ToString(), dr["GRADE"].ToString(), dr["GENDER"].ToString()));
                //                    if (drold.Length > 0)
                //                        drold[0]["COUNT"] = int.Parse(drold[0]["COUNT"].ToString()) + int.Parse(dr["COUNT"].ToString());
                //                    else
                //                        dt.Rows.Add(dr);
                //                }
                //                if (TempUniName == string.Empty)
                //                    TempUniName = UniName;
                //                else if (TempUniName != string.Empty && TempUniName != UniName)
                //                {
                //                    ImportStudent11(dt);
                //                    dt.Rows.Clear();
                //                    TempUniName = UniName;
                //                }
            }
            ImportStudent11(dt);
            return true;
        }

        private void ImportStudent11(DataTable dt)
        {
            if (dt.Rows.Count == 0)
                return;
            string Mstkey = Public.GetRptMstKey(dt.Rows[0]["YEAR"].ToString(), dt.Rows[0]["SEMESTER"].ToString());
            List<string> lstsql = new List<string>();
            foreach (DataRow dr in dt.Rows)
            {
                string key = objConn.GetHexKey(objConn.GetSysKey("SEQ_RPT"));

                string Sql = string.Format(@"
INSERT INTO SYS_RPT_STUDENT11
(RPT_KEY,RPT_SERIAL_KEY,RPT_MST_KEY
,UNIVERSITY_KEY,DEP_DET_ID,

AGE,GENDER,GRADE,COUNT

,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}')"
                    , key, 1, Mstkey, dr["UNIVERSITY_KEY"], dr["DEP_DET_ID"]
                    , dr["AGE"], dr["GENDER"], dr["GRADE"], dr["COUNT"]
                    , 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "0000001", 1);
                lstsql.Add(Sql);
            }
            string Error = string.Empty;
            objConn.SQLExec(lstsql.ToArray(), out Error);
        }

        private DataTable STUDENT12()
        {
            DataTable obj = new DataTable();
            obj.Columns.Add("YEAR");
            obj.Columns.Add("SEMESTER");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("UNIVERSITY_ID");
            obj.Columns.Add("UNIVERSITY_NAME");
            obj.Columns.Add("DEPARTMENT_KEY");
            obj.Columns.Add("DEPARTMENT_ID");
            obj.Columns.Add("DEPARTMENT_NAME");
            obj.Columns.Add("GROUP_ID");
            obj.Columns.Add("GROUP_NAME");
            obj.Columns.Add("DEP_DET_ID");
            obj.Columns.Add("PERSON_COUNT", typeof(int));
            obj.Columns.Add("PERSON_TOTAL", typeof(int));
            obj.Columns.Add("GROUP_COUNT", typeof(int));
            obj.Columns.Add("GROUP_TOTAL", typeof(int));
            obj.Columns.Add("CLASS_COUNT", typeof(int));
            obj.Columns.Add("CLASS_TOTAL", typeof(int));
            return obj;
        }

        private void btnstudent12_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();

            openFileDialog.InitialDirectory = "c:\\";
            openFileDialog.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*";
            openFileDialog.FilterIndex = 2;
            openFileDialog.RestoreDirectory = true;
            InitialTable();
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                if (!File.Exists(openFileDialog.FileName))
                {
                    return;
                }
                FileStream fs = File.OpenRead(openFileDialog.FileName);
                workbook = new XSSFWorkbook(fs);
                UniversityList = new Dictionary<string, Univerty>();
                for (int i = 0; i < 1; i++)
                {
                    sheet = workbook.GetSheetAt(i);

                    DataTable table = STUDENT12();
                    if (sheet == null)
                        continue;
                    StartImportStudent12(sheet, ref table);
                }

                workbook = null;
                sheet = null;
            }
        }

        private bool StartImportStudent12(ISheet sheet, ref DataTable dt)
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
                string GroupName = string.Empty;
                string GroupId = string.Empty;
                bool Insert = true;
                for (int j = crow.FirstCellNum; j < crow.LastCellNum; j++)
                {
                    if (crow != null && crow.GetCell(j) != null && crow.GetCell(j).ToString().Trim() != string.Empty)
                    {
                        if (headerRow.GetCell(j).ToString().Trim() == "學年度")
                            dr["YEAR"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString().Trim() == "學期")
                            dr["SEMESTER"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString().Trim() == "學校代碼")
                        {
                            dr["UNIVERSITY_ID"] = crow.GetCell(j).ToString();
                            dr["UNIVERSITY_KEY"] = GetUniversityKey(dr["UNIVERSITY_ID"].ToString());
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學校名稱")
                        {
                            dr["UNIVERSITY_NAME"] = crow.GetCell(j).ToString();
                            UniName = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學系代碼")
                        {
                            dr["DEPARTMENT_ID"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學系名稱")
                        {
                            //int Areaindex = crow.GetCell(j).ToString().IndexOf("(");
                            //if (Areaindex > 0)
                            //    dr["DEPARTMENT_NAME"] = crow.GetCell(j).ToString().Substring(0, Areaindex);
                            //else
                            dr["DEPARTMENT_NAME"] = crow.GetCell(j).ToString();
                            dr["DEPARTMENT_KEY"] = GetDepartmentKey(dr["UNIVERSITY_KEY"].ToString(), dr["DEPARTMENT_NAME"].ToString());
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "群組代碼")
                            dr["GROUP_ID"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString().Trim() == "群組名稱")
                            dr["GROUP_NAME"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString().Trim() == "學制代碼")
                        {
                            dr["DEP_DET_ID"] = GetSchoolSystem(crow.GetCell(j).ToString());
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學制名稱")
                        {
                            dr["DEP_DET_ID"] = GetSchoolSystemName(crow.GetCell(j).ToString());
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "個別諮商人數")
                            dr["PERSON_COUNT"] = int.Parse(crow.GetCell(j).ToString().Trim());
                        if (headerRow.GetCell(j).ToString().Trim() == "個別諮商人次")
                            dr["PERSON_TOTAL"] = int.Parse(crow.GetCell(j).ToString().Trim());
                        if (headerRow.GetCell(j).ToString().Trim() == "團體輔導場次")
                            dr["GROUP_COUNT"] = int.Parse(crow.GetCell(j).ToString().Trim());
                        if (headerRow.GetCell(j).ToString().Trim() == "團體輔導人次")
                            dr["GROUP_TOTAL"] = int.Parse(crow.GetCell(j).ToString().Trim());
                        if (headerRow.GetCell(j).ToString().Trim() == "班級輔導場次")
                            dr["CLASS_COUNT"] = int.Parse(crow.GetCell(j).ToString().Trim());
                        if (headerRow.GetCell(j).ToString().Trim() == "班級輔導人次")
                            dr["CLASS_TOTAL"] = int.Parse(crow.GetCell(j).ToString().Trim());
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
                    ImportStudent12(dt);
                    dt.Rows.Clear();
                    TempUniName = UniName;
                }
            }
            ImportStudent12(dt);
            return true;
        }

        private void ImportStudent12(DataTable dt)
        {
            if (dt.Rows.Count == 0)
                return;
            string Mstkey = Public.GetRptMstKey(dt.Rows[0]["YEAR"].ToString(), dt.Rows[0]["SEMESTER"].ToString());
            List<string> lstsql = new List<string>();
            foreach (DataRow dr in dt.Rows)
            {
                string key = objConn.GetHexKey(objConn.GetSysKey("SEQ_RPT"));

                string Sql = string.Format(@"
INSERT INTO SYS_RPT_STUDENT12
(RPT_KEY,RPT_SERIAL_KEY,RPT_MST_KEY,SEMESTER
,UNIVERSITY_KEY,

PERSON_COUNT,PERSON_TOTAL,GROUP_COUNT,GROUP_TOTAL,CLASS_COUNT,CLASS_TOTAL

,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}')"
                    , key, 1, Mstkey, dr["SEMESTER"], dr["UNIVERSITY_KEY"], dr["PERSON_COUNT"]
                    , dr["PERSON_TOTAL"], dr["GROUP_COUNT"], dr["GROUP_TOTAL"], dr["CLASS_COUNT"], dr["CLASS_TOTAL"]
                    , 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "0000001", 1);
                lstsql.Add(Sql);
            }
            string Error = string.Empty;
            objConn.SQLExec(lstsql.ToArray(), out Error);
        }

        private DataTable STUDENT13()
        {
            DataTable obj = new DataTable();
            obj.Columns.Add("YEAR");
            obj.Columns.Add("SEMESTER");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("UNIVERSITY_ID");
            obj.Columns.Add("UNIVERSITY_NAME");
            obj.Columns.Add("DEPARTMENT_KEY");
            obj.Columns.Add("DEPARTMENT_ID");
            obj.Columns.Add("DEPARTMENT_NAME");
            obj.Columns.Add("GROUP_ID");
            obj.Columns.Add("GROUP_NAME");
            obj.Columns.Add("DEP_DET_ID");
            obj.Columns.Add("STUDY_SITUATION");
            obj.Columns.Add("EXAM_TYPE");
            obj.Columns.Add("EXAM_NAME");
            obj.Columns.Add("IS_CEFB1");
            obj.Columns.Add("RANK");
            obj.Columns.Add("COUNT", typeof(int));
            obj.Columns.Add("TOTAL_COUNT", typeof(int));
            return obj;
        }

        private void btnstudent13_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();

            openFileDialog.InitialDirectory = "c:\\";
            openFileDialog.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*";
            openFileDialog.FilterIndex = 2;
            openFileDialog.RestoreDirectory = true;
            InitialTable();
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                if (!File.Exists(openFileDialog.FileName))
                {
                    return;
                }
                FileStream fs = File.OpenRead(openFileDialog.FileName);
                workbook = new XSSFWorkbook(fs);
                UniversityList = new Dictionary<string, Univerty>();
                for (int i = 0; i < 1; i++)
                {
                    sheet = workbook.GetSheetAt(i);

                    DataTable table = STUDENT13();
                    if (sheet == null)
                        continue;
                    StartImportStudent13(sheet, ref table);
                }

                workbook = null;
                sheet = null;
            }
        }

        private bool StartImportStudent13(ISheet sheet, ref DataTable dt)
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
                string GroupName = string.Empty;
                string GroupId = string.Empty;
                bool Insert = true;
                for (int j = crow.FirstCellNum; j < crow.LastCellNum; j++)
                {
                    if (crow != null && crow.GetCell(j) != null && crow.GetCell(j).ToString().Trim() != string.Empty)
                    {
                        if (headerRow.GetCell(j).ToString().Trim() == "學年度")
                            dr["YEAR"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString().Trim() == "學期")
                            dr["SEMESTER"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString().Trim() == "學校代碼")
                        {
                            dr["UNIVERSITY_ID"] = crow.GetCell(j).ToString().PadLeft(4, '0'); ;
                            dr["UNIVERSITY_KEY"] = GetUniversityKey(dr["UNIVERSITY_ID"].ToString());
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學校名稱")
                        {
                            dr["UNIVERSITY_NAME"] = crow.GetCell(j).ToString();
                            UniName = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學系代碼")
                        {
                            dr["DEPARTMENT_ID"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "系所代碼")
                        {
                            dr["DEPARTMENT_KEY"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學系名稱")
                        {
                            dr["DEPARTMENT_NAME"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "群組代碼")
                            dr["GROUP_ID"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString().Trim() == "群組名稱")
                            dr["GROUP_NAME"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString().Trim() == "學制代碼")
                        {
                            dr["DEP_DET_ID"] = GetSchoolSystem(crow.GetCell(j).ToString());
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學制名稱")
                        {
                            dr["DEP_DET_ID"] = GetSchoolSystemName(crow.GetCell(j).ToString());
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "在學情況")
                            dr["STUDY_SITUATION"] = crow.GetCell(j).ToString().Trim();
                        if (headerRow.GetCell(j).ToString().Trim() == "證照類別")
                            dr["EXAM_TYPE"] = crow.GetCell(j).ToString().Trim();
                        if (headerRow.GetCell(j).ToString().Trim() == "檢測中文名稱")
                            dr["EXAM_NAME"] = crow.GetCell(j).ToString().Trim().Replace("'", "''");
                        if (headerRow.GetCell(j).ToString().Trim() == "是否為CEFB1等級")
                            dr["IS_CEFB1"] = crow.GetCell(j).ToString().Trim();
                        if (headerRow.GetCell(j).ToString().Trim() == "等級")
                            dr["RANK"] = crow.GetCell(j).ToString().Trim();
                        if (headerRow.GetCell(j).ToString().Trim() == "通過公職考試人次")
                        {
                            dr["COUNT"] = int.Parse(crow.GetCell(j).ToString().Trim());
                            dr["EXAM_TYPE"] = "Public";
                            dr["IS_CEFB1"] = "N";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "通過臺灣地區證照之人次")
                        {
                            dr["COUNT"] = int.Parse(crow.GetCell(j).ToString().Trim());
                            dr["EXAM_TYPE"] = "Taiwan";
                            dr["IS_CEFB1"] = "N";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "通過大陸地區(含香港、澳門)證照之人次")
                        {
                            dr["COUNT"] = int.Parse(crow.GetCell(j).ToString().Trim());
                            dr["EXAM_TYPE"] = "China";
                            dr["IS_CEFB1"] = "N";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "通過其他地區證照之人次")
                        {
                            dr["COUNT"] = int.Parse(crow.GetCell(j).ToString().Trim());
                            dr["EXAM_TYPE"] = "Other";
                            dr["IS_CEFB1"] = "N";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "通過人次")
                        {
                            dr["COUNT"] = int.Parse(crow.GetCell(j).ToString().Trim());
                            dr["EXAM_TYPE"] = "English";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "非英語類通過人次")
                        {
                            dr["COUNT"] = int.Parse(crow.GetCell(j).ToString().Trim());
                            dr["EXAM_TYPE"] = "NonEnglish";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }

                        //dr["IS_CEFB1"] = "N";
                        //if (headerRow.GetCell(j).ToString().Trim() == "")
                        //    dr["TOTAL_COUNT"] = int.Parse(crow.GetCell(j).ToString().Trim());
                    }
                }
                //                if (!string.IsNullOrEmpty(dr["UNIVERSITY_ID"].ToString().Trim()))
                //                {
                //                    DataRow[] drold = dt.Select(string.Format(@"UNIVERSITY_ID='{0}' AND DEPARTMENT_ID='{1}' AND
                //DEP_DET_ID='{2}' AND STUDY_SITUATION='{3}' AND EXAM_TYPE='{4}' AND EXAM_NAME='{5}' AND RANK='{6}'"
                //                      , dr["UNIVERSITY_ID"].ToString(), dr["DEPARTMENT_ID"].ToString(), dr["DEP_DET_ID"].ToString()
                //                      , dr["STUDY_SITUATION"].ToString(), dr["EXAM_TYPE"].ToString(), dr["EXAM_NAME"].ToString(), dr["RANK"].ToString()));
                //                    if (drold.Length > 0)
                //                        drold[0]["COUNT"] = int.Parse(drold[0]["COUNT"].ToString()) + int.Parse(dr["COUNT"].ToString());
                //                    else
                //                        dt.Rows.Add(dr);
                //                }
                //if (TempUniName == string.Empty)
                //    TempUniName = UniName;
                //else if (TempUniName != string.Empty && TempUniName != UniName)
                //{
                //    ImportStudent13(dt);
                //    dt.Rows.Clear();
                //    TempUniName = UniName;
                //}
            }
            ImportStudent13(dt);
            return true;
        }

        private void ImportStudent13(DataTable dt)
        {
            if (dt.Rows.Count == 0)
                return;
            string Mstkey = Public.GetRptMstKey(dt.Rows[0]["YEAR"].ToString(), dt.Rows[0]["SEMESTER"].ToString());
            List<string> lstsql = new List<string>();
            foreach (DataRow dr in dt.Rows)
            {
                string key = objConn.GetHexKey(objConn.GetSysKey("SEQ_RPT"));

                string Sql = string.Format(@"
INSERT INTO SYS_RPT_STUDENT13
(RPT_KEY,RPT_SERIAL_KEY,RPT_MST_KEY
,UNIVERSITY_KEY,CUSTOM_DEP_KEY,DEPARTMENT_ID,DEPARTMENT_NAME,DEP_DET_ID,

STUDY_SITUATION,EXAM_TYPE,EXAM_NAME,IS_CEFB1,RANK,COUNT

,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}'
,'{3}','{4}','{5}','{6}','{7}'
,'{8}','{9}',N'{10}','{11}',N'{12}','{13}'
,'{14}','{15}','{16}','{17}')"
                    , key, 1, Mstkey, dr["UNIVERSITY_KEY"], dr["DEPARTMENT_KEY"], dr["DEPARTMENT_ID"], dr["DEPARTMENT_NAME"], dr["DEP_DET_ID"]
                    , dr["STUDY_SITUATION"], dr["EXAM_TYPE"], dr["EXAM_NAME"], dr["IS_CEFB1"], dr["RANK"].ToString().Trim(), dr["COUNT"]
                    , 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "0000001", 1);
                lstsql.Add(Sql);
            }
            string Error = string.Empty;
            objConn.SQLExec(lstsql.ToArray(), out Error);
        }

        private DataTable TEACHER1()
        {
            DataTable obj = new DataTable();
            obj.Columns.Add("YEAR");
            obj.Columns.Add("SEMESTER");
            obj.Columns.Add("UNIVERSITY_KEY");

            obj.Columns.Add("UNIVERSITY_NAME");
            obj.Columns.Add("UNIVERSITY_ID");
            obj.Columns.Add("NAME");
            obj.Columns.Add("GENDER");
            obj.Columns.Add("BIRTH_DATE");
            obj.Columns.Add("NATION");
            obj.Columns.Add("POSITION");
            obj.Columns.Add("HOST_HIRES_ID");
            obj.Columns.Add("HOST_HIRES");
            obj.Columns.Add("GATHERS_HIRES_ID");
            obj.Columns.Add("GATHERS_HIRES");
            obj.Columns.Add("TEACHER_KIND");
            obj.Columns.Add("CONTRACT_RANK");
            obj.Columns.Add("CONTRACT_ID");
            obj.Columns.Add("HIGHEST_BACKGROUND");
            obj.Columns.Add("HIGHEST_DEPARTMENT");
            obj.Columns.Add("HIGHEST_DEGREE");
            obj.Columns.Add("CLASS_HOUR");
            obj.Columns.Add("ELASTICITY_PAY");
            obj.Columns.Add("STATUS");
            obj.Columns.Add("FIRST_FULL_A");
            obj.Columns.Add("IS_NATIVE");
            obj.Columns.Add("EDU_RANK");
            obj.Columns.Add("IN_OUT");
            obj.Columns.Add("TEMPORARILY");
            obj.Columns.Add("IS_BOOK");
            obj.Columns.Add("IS_MANAGER");
            obj.Columns.Add("QUALIFY");

            return obj;
        }

        private void btnTeacher1_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();

            openFileDialog.InitialDirectory = "c:\\";
            openFileDialog.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*";
            openFileDialog.FilterIndex = 2;
            openFileDialog.RestoreDirectory = true;
            InitialTable();
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                if (!File.Exists(openFileDialog.FileName))
                {
                    return;
                }
                FileStream fs = File.OpenRead(openFileDialog.FileName);
                workbook = new XSSFWorkbook(fs);
                UniversityList = new Dictionary<string, Univerty>();
                for (int i = 0; i < 1; i++)
                {
                    sheet = workbook.GetSheetAt(i);

                    DataTable table = TEACHER1();
                    if (sheet == null)
                        continue;
                    StartImportTeacher1(sheet, ref table);
                }

                workbook = null;
                sheet = null;
            }
        }

        private bool StartImportTeacher1(ISheet sheet, ref DataTable dt)
        {
            int startRowCnt = 1;
            string sheetName = sheet.SheetName;
            for (int i = startRowCnt; i < sheet.LastRowNum + 1; i++)
            {
                DataRow dr = dt.NewRow();
                IRow crow = sheet.GetRow(i);
                IRow headerRow = sheet.GetRow(0);
                if (crow == null)
                    continue;
                string GroupName = string.Empty;
                string GroupId = string.Empty;
                string BirthYear = string.Empty;
                string BirthMonth = string.Empty;
                string Year = string.Empty;
                string Semester = string.Empty;
                bool Insert = true;
                for (int j = crow.FirstCellNum; j < crow.LastCellNum; j++)
                {
                    if (crow != null && crow.GetCell(j) != null && crow.GetCell(j).ToString().Trim() != string.Empty)
                    {
                        if (headerRow.GetCell(j).ToString().Trim() == "學年度")
                        {
                            dr["YEAR"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學期")
                        {
                            dr["SEMESTER"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學校代碼")
                        {
                            dr["UNIVERSITY_ID"] = crow.GetCell(j).ToString().PadLeft(4, '0');
                            dr["UNIVERSITY_KEY"] = GetUniversityKey(dr["UNIVERSITY_ID"].ToString());
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學校名稱")
                        {
                            dr["UNIVERSITY_NAME"] = crow.GetCell(j).ToString();
                            UniName = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "姓名")
                            dr["NAME"] = crow.GetCell(j).ToString().Replace("'", "''");
                        if (headerRow.GetCell(j).ToString().Trim() == "性別")
                            dr["GENDER"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString().Trim() == "出生年月日")
                        {
                            DateTime Time = DateTime.Parse(crow.GetCell(j).ToString());
                            dr["BIRTH_DATE"] = Time.ToString("yyyy/MM/dd");
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "出生年月")
                        {
                            string[] date = crow.GetCell(j).ToString().Trim().Split('/');
                            DateTime Time = DateTime.Parse(string.Format("19{0}/{1}/{2}", date[2], date[0], date[1]));

                            dr["BIRTH_DATE"] = Time.ToString("yyyy/MM/dd");
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "出生年")
                        {
                            BirthYear = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "出生月")
                        {
                            BirthMonth = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "國籍")
                            dr["NATION"] = GetNationid(crow.GetCell(j).ToString().Trim());
                        if (headerRow.GetCell(j).ToString().Trim() == "國籍代碼")
                            dr["NATION"] = crow.GetCell(j).ToString().Trim();
                        if (headerRow.GetCell(j).ToString().Trim() == "專兼任")
                            dr["POSITION"] = crow.GetCell(j).ToString().Trim();

                        if (headerRow.GetCell(j).ToString().Trim() == "主聘單位")
                            dr["HOST_HIRES"] = crow.GetCell(j).ToString().Trim().Replace("'", "''");
                        if (headerRow.GetCell(j).ToString().Trim() == "主聘單位代碼")
                            dr["HOST_HIRES_ID"] = crow.GetCell(j).ToString().Trim().Replace("'", "''");
                        if (headerRow.GetCell(j).ToString().Trim() == "合聘單位")
                            dr["GATHERS_HIRES"] = crow.GetCell(j).ToString().Trim().Replace("'", "''");
                        if (headerRow.GetCell(j).ToString().Trim() == "合聘單位代碼")
                            dr["GATHERS_HIRES_ID"] = crow.GetCell(j).ToString().Trim().Replace("'", "''");
                        if (headerRow.GetCell(j).ToString().Trim() == "教師分類")
                            dr["TEACHER_KIND"] = crow.GetCell(j).ToString().Trim().Replace("'", "''");
                        if (headerRow.GetCell(j).ToString().Trim() == "聘書職級")
                            dr["CONTRACT_RANK"] = crow.GetCell(j).ToString().Trim().Replace("'", "''");
                        if (headerRow.GetCell(j).ToString().Trim() == "證書職級")
                            dr["EDU_RANK"] = crow.GetCell(j).ToString().Trim().Replace("'", "''");
                        if (headerRow.GetCell(j).ToString().Trim() == "聘書字號")
                            dr["CONTRACT_ID"] = crow.GetCell(j).ToString().Trim().Replace("'", "''");
                        if (headerRow.GetCell(j).ToString().Trim() == "最高學歷學校")
                            dr["HIGHEST_BACKGROUND"] = crow.GetCell(j).ToString().Trim().Replace("'", "''");
                        if (headerRow.GetCell(j).ToString().Trim() == "最高學歷學系")
                            dr["HIGHEST_DEPARTMENT"] = crow.GetCell(j).ToString().Trim().Replace("'", "''");
                        if (headerRow.GetCell(j).ToString().Trim() == "最高學位")
                            dr["HIGHEST_DEGREE"] = crow.GetCell(j).ToString().Trim();
                        if (headerRow.GetCell(j).ToString().Trim() == "每周授課時數")
                        {
                            Decimal Hours = 0;
                            Decimal.TryParse(crow.GetCell(j).ToString(), out Hours);
                            dr["CLASS_HOUR"] = Hours.ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "編制內/外")
                            dr["IN_OUT"] = crow.GetCell(j).ToString().Trim();
                        if (headerRow.GetCell(j).ToString().Trim() == "借調")
                            dr["TEMPORARILY"] = crow.GetCell(j).ToString().Trim();
                        if (headerRow.GetCell(j).ToString().Trim() == "教師證書資格審定別")
                            dr["QUALIFY"] = crow.GetCell(j).ToString().Trim();
                        if (headerRow.GetCell(j).ToString().Trim() == "專任教師是否擔任產學合作計畫或委訓計畫主持人")
                            dr["IS_MANAGER"] = crow.GetCell(j).ToString().Trim();
                        if (headerRow.GetCell(j).ToString().Trim() == "是否列帳於薪資帳冊")
                            dr["IS_BOOK"] = crow.GetCell(j).ToString().Trim();

                        if (headerRow.GetCell(j).ToString().Trim() == "是否支領彈性薪資")
                            dr["ELASTICITY_PAY"] = crow.GetCell(j).ToString().Trim();
                        if (headerRow.GetCell(j).ToString().Trim() == "任職狀態")
                            dr["STATUS"] = crow.GetCell(j).ToString().Trim().PadLeft(3, '0');
                        if (headerRow.GetCell(j).ToString().Trim() == "是否第1次擔任專任助理教授者")
                            dr["FIRST_FULL_A"] = crow.GetCell(j).ToString().Trim();
                        if (headerRow.GetCell(j).ToString().Trim() == "專任教師是否為原住民籍")
                            dr["IS_NATIVE"] = crow.GetCell(j).ToString().Trim();
                    }
                }
                if (!string.IsNullOrEmpty(BirthYear) && !string.IsNullOrEmpty(BirthMonth))
                    dr["BIRTH_DATE"] = (int.Parse(BirthYear) + 1911).ToString() + "/" + BirthMonth.PadLeft(2, '0');
                if (!string.IsNullOrEmpty(dr["UNIVERSITY_KEY"].ToString().Trim()))
                {
                    dt.Rows.Add(dr);
                }
                else
                {
                    string A = "1";
                }
                if (TempUniName == string.Empty)
                    TempUniName = UniName;
                else if (TempUniName != string.Empty && TempUniName != UniName)
                {
                    ImportTeacher1(dt);
                    dt.Rows.Clear();
                    TempUniName = UniName;
                }
            }
            ImportTeacher1(dt);
            return true;
        }

        private void ImportTeacher1(DataTable dt)
        {
            string Mstkey = Public.GetRptMstKey(dt.Rows[0]["YEAR"].ToString(), dt.Rows[0]["SEMESTER"].ToString());
            List<string> lstsql = new List<string>();
            foreach (DataRow dr in dt.Rows)
            {
                string key = objConn.GetHexKey(objConn.GetSysKey("SEQ_RPT"));

                string Sql = string.Format(@"
INSERT INTO SYS_RPT_TEACHER1
(RPT_KEY,RPT_SERIAL_KEY,RPT_MST_KEY,SEMESTER
,UNIVERSITY_KEY,NAME,GENDER,BIRTH_DATE,NATION,

POSITION,HOST_HIRES,HOST_HIRES_ID,GATHERS_HIRES,GATHERS_HIRES_ID,TEACHER_KIND,CONTRACT_RANK,CONTRACT_ID
,HIGHEST_BACKGROUND,HIGHEST_DEPARTMENT,HIGHEST_DEGREE
,CLASS_HOUR,ELASTICITY_PAY,STATUS,FIRST_FULL_A,IS_NATIVE
,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY
,IN_OUT,TEMPORARILY,IS_BOOK,IS_MANAGER,QUALIFY,EDU_RANK
)
VALUES
('{0}','{1}','{2}','{3}'
,'{4}',N'{5}','{6}','{7}','{8}'
,'{9}','{10}','{11}','{12}','{13}','{14}'
,N'{15}',N'{16}','{17}'
,'{18}','{19}','{20}','{21}','{22}','{23}','{24}','{25}','{26}','{27}','{28}'
,'{29}','{30}','{31}','{32}','{33}','{34}')"
                    , key, 1, Mstkey, dr["SEMESTER"], dr["UNIVERSITY_KEY"], dr["NAME"], dr["GENDER"], dr["BIRTH_DATE"], dr["NATION"]
                    , dr["POSITION"], dr["HOST_HIRES"], dr["HOST_HIRES_ID"], dr["GATHERS_HIRES"], dr["GATHERS_HIRES_ID"], dr["TEACHER_KIND"], dr["CONTRACT_RANK"], dr["CONTRACT_ID"], dr["HIGHEST_BACKGROUND"]
                    , dr["HIGHEST_DEPARTMENT"], dr["HIGHEST_DEGREE"], dr["CLASS_HOUR"], dr["ELASTICITY_PAY"], dr["STATUS"], dr["FIRST_FULL_A"], dr["IS_NATIVE"]
                    , 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "0000001", 1
                    , dr["IN_OUT"], dr["TEMPORARILY"], dr["IS_BOOK"], dr["IS_MANAGER"], dr["QUALIFY"], dr["EDU_RANK"]);
                lstsql.Add(Sql);
            }
            string Error = string.Empty;
            objConn.SQLExec(lstsql.ToArray(), out Error);
        }

        private DataTable TEACHER2()
        {
            DataTable obj = new DataTable();
            obj.Columns.Add("YEAR");
            obj.Columns.Add("SEMESTER");
            obj.Columns.Add("UNIVERSITY_KEY");

            obj.Columns.Add("UNIVERSITY_NAME");
            obj.Columns.Add("UNIVERSITY_ID");
            obj.Columns.Add("NAME");
            obj.Columns.Add("GENDER");
            obj.Columns.Add("IS_AGENCY");
            obj.Columns.Add("IS_NATIVE");
            obj.Columns.Add("PHONE");
            obj.Columns.Add("EXTENSION");
            obj.Columns.Add("FAX");
            obj.Columns.Add("EMAIL");
            return obj;
        }

        private void btnTeacher2_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();

            openFileDialog.InitialDirectory = "c:\\";
            openFileDialog.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*";
            openFileDialog.FilterIndex = 2;
            openFileDialog.RestoreDirectory = true;
            InitialTable();
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                if (!File.Exists(openFileDialog.FileName))
                {
                    return;
                }
                FileStream fs = File.OpenRead(openFileDialog.FileName);
                workbook = new XSSFWorkbook(fs);
                UniversityList = new Dictionary<string, Univerty>();
                for (int i = 0; i < 1; i++)
                {
                    sheet = workbook.GetSheetAt(i);

                    DataTable table = TEACHER2();
                    if (sheet == null)
                        continue;
                    StartImportTeacher2(sheet, ref table);
                }

                workbook = null;
                sheet = null;
            }
        }

        private bool StartImportTeacher2(ISheet sheet, ref DataTable dt)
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
                string GroupName = string.Empty;
                string GroupId = string.Empty;
                string BirthYear = string.Empty;
                string BirthMonth = string.Empty;
                string JobTitle = string.Empty;
                bool Insert = true;
                for (int j = crow.FirstCellNum; j < crow.LastCellNum; j++)
                {
                    if (crow != null && crow.GetCell(j) != null && crow.GetCell(j).ToString().Trim() != string.Empty)
                    {
                        if (headerRow.GetCell(j).ToString().Trim() == "學年度")
                            dr["YEAR"] = crow.GetCell(j).ToString();
                        dr["SEMESTER"] = 0;
                        if (headerRow.GetCell(j).ToString().Trim() == "學校代碼")
                        {
                            dr["UNIVERSITY_ID"] = crow.GetCell(j).ToString();
                            dr["UNIVERSITY_KEY"] = GetUniversityKey(dr["UNIVERSITY_ID"].ToString());
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學校名稱")
                        {
                            dr["UNIVERSITY_NAME"] = crow.GetCell(j).ToString();
                            UniName = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學系代碼")
                        {
                            dr["DEPARTMENT_ID"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "職稱")
                        {
                            JobTitle = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "系所代碼")
                        {
                            dr["DEPARTMENT_KEY"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學系名稱")
                        {
                            //int Areaindex = crow.GetCell(j).ToString().IndexOf("(");
                            //if (Areaindex > 0)
                            //    dr["DEPARTMENT_NAME"] = crow.GetCell(j).ToString().Substring(0, Areaindex);
                            //else
                            dr["DEPARTMENT_NAME"] = crow.GetCell(j).ToString();
                            //dr["DEPARTMENT_KEY"] = GetDepartmentKey(dr["UNIVERSITY_KEY"].ToString(), dr["DEPARTMENT_NAME"].ToString());
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "姓名")
                            dr["NAME"] = crow.GetCell(j).ToString().Replace("'", "''");
                        if (headerRow.GetCell(j).ToString().Trim() == "性別")
                            dr["GENDER"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString().Trim() == "現職是否由代理人擔任")
                        {
                            dr["IS_AGENCY"] = crow.GetCell(j).ToString();
                            //dr["DEGREE"] = GetDegree(crow.GetCell(j).ToString());
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "是否為原住民籍")
                        {
                            dr["IS_NATIVE"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "電話號碼")
                        {
                            dr["PHONE"] = crow.GetCell(j).ToString().Trim();
                            string[] Text = { "轉", "#", "*", "分機" };
                            string Phone = string.Empty;
                            string Extension = string.Empty;
                            foreach (string FindText in Text)
                            {
                                if (string.IsNullOrEmpty(dr["PHONE"].ToString()))
                                    break;
                                string Temp = dr["PHONE"].ToString();
                                int k = Temp.LastIndexOf(FindText);
                                if (k < 0)
                                    continue;
                                Phone = Temp.Substring(0, k);

                                if (string.IsNullOrEmpty(Extension))
                                {
                                    Extension = Temp.Substring(k, Temp.Length - k).Replace(FindText, "").Trim();
                                    if (Extension.Substring(Extension.Length - 1, 1).ToString() == "-")
                                        Extension = Extension.Substring(0, Extension.Length - 1);
                                }
                                if (k > 0)
                                    break;
                            }
                            dr["EXTENSION"] = Extension;
                            if (string.IsNullOrEmpty(Phone))
                                dr["PHONE"] = crow.GetCell(j).ToString().Trim();
                            else
                                dr["PHONE"] = Phone;
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "分機號碼")
                            dr["EXTENSION"] = crow.GetCell(j).ToString().Trim();
                        if (headerRow.GetCell(j).ToString().Trim() == "傳真號碼")
                            dr["FAX"] = crow.GetCell(j).ToString().Trim();
                        if (headerRow.GetCell(j).ToString().Trim() == "電子信箱")
                            dr["EMAIL"] = crow.GetCell(j).ToString().Trim().Replace("'", "''");
                    }
                }
                if (!string.IsNullOrEmpty(dr["UNIVERSITY_KEY"].ToString().Trim()))
                {
                    dt.Rows.Add(dr);
                }
                if (TempUniName == string.Empty)
                    TempUniName = UniName;
                else if (TempUniName != string.Empty && TempUniName != UniName)
                {
                    ImportTeacher2(dt);
                    dt.Rows.Clear();
                    TempUniName = UniName;
                }
            }
            ImportTeacher2(dt);
            return true;
        }

        private void ImportTeacher2(DataTable dt)
        {
            string Mstkey = Public.GetRptMstKey(dt.Rows[0]["YEAR"].ToString(), dt.Rows[0]["SEMESTER"].ToString());
            List<string> lstsql = new List<string>();
            foreach (DataRow dr in dt.Rows)
            {
                string key = objConn.GetHexKey(objConn.GetSysKey("SEQ_RPT"));

                string Sql = string.Format(@"
INSERT INTO SYS_RPT_TEACHER2
(RPT_KEY,RPT_SERIAL_KEY,RPT_MST_KEY
,UNIVERSITY_KEY,NAME,GENDER,IS_AGENCY,IS_NATIVE,
PHONE,EXTENSION,FAX,EMAIL
,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}','{15}')"
                    , key, 1, Mstkey, dr["UNIVERSITY_KEY"], dr["NAME"], dr["GENDER"], dr["IS_AGENCY"], dr["IS_NATIVE"]
                    , dr["PHONE"], dr["EXTENSION"], dr["FAX"], dr["EMAIL"]
                    , 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "0000001", 1);
                lstsql.Add(Sql);
            }
            string Error = string.Empty;
            objConn.SQLExec(lstsql.ToArray(), out Error);
        }

        private DataTable TEACHER6()
        {
            DataTable obj = new DataTable();
            obj.Columns.Add("YEAR");
            obj.Columns.Add("SEMESTER");
            obj.Columns.Add("UNIVERSITY_KEY");

            obj.Columns.Add("UNIVERSITY_NAME");
            obj.Columns.Add("UNIVERSITY_ID");
            obj.Columns.Add("SERVICE_KIND");
            obj.Columns.Add("NormalCOUNT_Y");
            obj.Columns.Add("NormalCOUNT_N");
            obj.Columns.Add("JobCOUNT_Y");
            obj.Columns.Add("JobCOUNT_N");
            return obj;
        }

        private void btnTeacher06_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();

            openFileDialog.InitialDirectory = "c:\\";
            openFileDialog.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*";
            openFileDialog.FilterIndex = 2;
            openFileDialog.RestoreDirectory = true;
            InitialTable();
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                if (!File.Exists(openFileDialog.FileName))
                {
                    return;
                }
                FileStream fs = File.OpenRead(openFileDialog.FileName);
                workbook = new XSSFWorkbook(fs);
                UniversityList = new Dictionary<string, Univerty>();
                for (int i = 0; i < 1; i++)
                {
                    sheet = workbook.GetSheetAt(i);

                    DataTable table = TEACHER6();
                    if (sheet == null)
                        continue;
                    StartImportTeacher6(sheet, ref table);
                }

                workbook = null;
                sheet = null;
            }
        }

        private int NormalCOUNT;
        private int NormalCOUNT_Y;

        private bool StartImportTeacher6(ISheet sheet, ref DataTable dt)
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
                string GroupName = string.Empty;
                string GroupId = string.Empty;
                string BirthYear = string.Empty;
                string BirthMonth = string.Empty;
                string JobTitle = string.Empty;
                bool Insert = true;
                for (int j = crow.FirstCellNum; j < crow.LastCellNum; j++)
                {
                    if (crow != null && crow.GetCell(j) != null && crow.GetCell(j).ToString().Trim() != string.Empty)
                    {
                        if (headerRow.GetCell(j).ToString().Trim() == "學年度")
                        {
                            dr["YEAR"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學期")
                            dr["SEMESTER"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString().Trim() == "學校代碼")
                        {
                            dr["UNIVERSITY_ID"] = crow.GetCell(j).ToString().PadLeft(4, '0');
                            dr["UNIVERSITY_KEY"] = GetUniversityKey(dr["UNIVERSITY_ID"].ToString());
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學校名稱")
                        {
                            dr["UNIVERSITY_NAME"] = crow.GetCell(j).ToString();
                            UniName = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學系代碼")
                        {
                            dr["DEPARTMENT_ID"] = crow.GetCell(j).ToString();
                        }

                        if (headerRow.GetCell(j).ToString().Trim() == "專兼任")
                            dr["SERVICE_KIND"] = crow.GetCell(j).ToString().Replace("'", "''");

                        //if (headerRow.GetCell(j).ToString().Trim() == "兼任人數")
                        //    NormalCOUNT = int.Parse(crow.GetCell(j).ToString());

                        if (headerRow.GetCell(j).ToString().Trim() == "輔導人員數-具專業證照")
                        {
                            dr["NormalCOUNT_Y"] = crow.GetCell(j).ToString();
                            NormalCOUNT_Y = int.Parse(crow.GetCell(j).ToString());
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "輔導人員數-不具專業證照")
                        {
                            dr["NormalCOUNT_N"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "就業輔導人員數-具專業證照")
                        {
                            dr["JobCOUNT_Y"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "就業輔導人員數-不具專業證照")
                            dr["JobCOUNT_N"] = crow.GetCell(j).ToString().Trim();
                    }
                }
                if (!string.IsNullOrEmpty(dr["UNIVERSITY_KEY"].ToString().Trim()))
                {
                    dt.Rows.Add(dr);
                }
                if (TempUniName == string.Empty)
                    TempUniName = UniName;
                else if (TempUniName != string.Empty && TempUniName != UniName)
                {
                    ImportTeacher6(dt);
                    dt.Rows.Clear();
                    TempUniName = UniName;
                }
            }
            ImportTeacher6(dt);
            return true;
        }

        private void ImportTeacher6(DataTable dt)
        {
            //            if (dt.Rows.Count == 0)
            //                return;
            //            string Mstkey = Public.GetRptMstKey(dt.Rows[0]["YEAR"].ToString(), dt.Rows[0]["SEMESTER"].ToString());
            //            List<string> lstsql = new List<string>();
            //            SysSeq api = new SysSeq();
            //            string[] key = api.GetSysKey("SEQ_RPT", dt.Rows.Count);
            //            int i = 0;
            //            foreach (DataRow dr in dt.Rows)
            //            {
            //                //string key = objConn.GetHexKey(objConn.GetSysKey("SEQ_RPT"));

            //                string Sql = string.Format(@"
            //INSERT INTO SYS_RPT_JOB4
            //(RPT_KEY,RPT_SERIAL_KEY,RPT_MST_KEY
            //,UNIVERSITY_KEY,SEMESTER,SERVICE_KIND,NormalCOUNT_Y,NormalCOUNT_N,JobCOUNT_Y,
            //JobCOUNT_N
            //,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
            //VALUES
            //('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}')"
            //                    , key[i].Replace('[', ' ').Replace(']', ' ').Trim(), 1, Mstkey, dr["UNIVERSITY_KEY"], dr["SEMESTER"], dr["SERVICE_KIND"], dr["NormalCOUNT_Y"], dr["NormalCOUNT_N"], dr["JobCOUNT_Y"]
            //                    , dr["JobCOUNT_N"]
            //                    , 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "0000001", 1);
            //                lstsql.Add(Sql);
            //                i++;
            //            }
            //            string Error = string.Empty;
            //            objConn.SQLExec(lstsql.ToArray(), out Error);
        }

        private DataTable Teacher3()
        {
            DataTable obj = new DataTable();
            obj.Columns.Add("YEAR");
            obj.Columns.Add("SEMESTER");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("UNIVERSITY_NAME");
            obj.Columns.Add("UNIVERSITY_ID");
            obj.Columns.Add("DATA_TYPE");
            obj.Columns.Add("UNIT");
            obj.Columns.Add("JOB_TITLE");
            obj.Columns.Add("NAME");
            obj.Columns.Add("GENDER");
            obj.Columns.Add("IS_AGENCY");
            obj.Columns.Add("IS_NATIVE");
            obj.Columns.Add("PHONE");
            obj.Columns.Add("EXTENSION");
            obj.Columns.Add("FAX");
            obj.Columns.Add("EMAIL");
            obj.Columns.Add("COMMENT");
            return obj;
        }

        private void btnTeacher3_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();

            openFileDialog.InitialDirectory = "c:\\";
            openFileDialog.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*";
            openFileDialog.FilterIndex = 2;
            openFileDialog.RestoreDirectory = true;
            InitialTable();
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                if (!File.Exists(openFileDialog.FileName))
                {
                    return;
                }
                FileStream fs = File.OpenRead(openFileDialog.FileName);
                workbook = new XSSFWorkbook(fs);
                UniversityList = new Dictionary<string, Univerty>();
                for (int i = 0; i < 1; i++)
                {
                    sheet = workbook.GetSheetAt(i);

                    DataTable table = Teacher3();
                    if (sheet == null)
                        continue;
                    StartImportTeacher3(sheet, ref table);
                }

                workbook = null;
                sheet = null;
            }
        }

        private bool StartImportTeacher3(ISheet sheet, ref DataTable dt)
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
                string GroupName = string.Empty;
                string GroupId = string.Empty;
                string BirthYear = string.Empty;
                string BirthMonth = string.Empty;
                string JobTitle = string.Empty;
                bool Insert = true;
                for (int j = crow.FirstCellNum; j < crow.LastCellNum; j++)
                {
                    if (crow != null && crow.GetCell(j) != null && crow.GetCell(j).ToString().Trim() != string.Empty)
                    {
                        if (headerRow.GetCell(j).ToString().Trim() == "學年度")
                            dr["YEAR"] = crow.GetCell(j).ToString();
                        dr["SEMESTER"] = 0;
                        if (headerRow.GetCell(j).ToString().Trim() == "學校代碼")
                        {
                            //dr["UNIVERSITY_ID"] = GetUcode(crow.GetCell(j).ToString());
                            dr["UNIVERSITY_ID"] = crow.GetCell(j).ToString();
                            dr["UNIVERSITY_KEY"] = GetUniversityKey(dr["UNIVERSITY_ID"].ToString());
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學校名稱")
                        {
                            dr["UNIVERSITY_NAME"] = crow.GetCell(j).ToString();
                            UniName = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學系代碼")
                        {
                            dr["DEPARTMENT_ID"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "職稱")
                        {
                            JobTitle = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "系所代碼")
                        {
                            dr["DEPARTMENT_KEY"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學系名稱")
                        {
                            //int Areaindex = crow.GetCell(j).ToString().IndexOf("(");
                            //if (Areaindex > 0)
                            //    dr["DEPARTMENT_NAME"] = crow.GetCell(j).ToString().Substring(0, Areaindex);
                            //else
                            dr["DEPARTMENT_NAME"] = crow.GetCell(j).ToString();
                            //dr["DEPARTMENT_KEY"] = GetDepartmentKey(dr["UNIVERSITY_KEY"].ToString(), dr["DEPARTMENT_NAME"].ToString());
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "姓名")
                            dr["NAME"] = crow.GetCell(j).ToString().Replace("'", "''");
                        if (headerRow.GetCell(j).ToString().Trim() == "性別")
                            dr["GENDER"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString().Trim() == "職稱")
                            dr["JOB_TITLE"] = crow.GetCell(j).ToString();
                        //dr["JOB_TITLE"] = "校長";
                        if (headerRow.GetCell(j).ToString().Trim() == "單位類別")
                            dr["DATA_TYPE"] = crow.GetCell(j).ToString();
                        dr["DATA_TYPE"] = "Science";
                        if (headerRow.GetCell(j).ToString().Trim() == "單位")
                            dr["UNIT"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString().Trim() == "是否為代理")
                            dr["IS_AGENCY"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString().Trim() == "是否為原住民")
                            dr["IS_NATIVE"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString().Trim() == "電話號碼")
                        {
                            dr["PHONE"] = crow.GetCell(j).ToString().Trim();
                            string[] Text = { "轉", "#", "*", "分機" };
                            string Phone = string.Empty;
                            string Extension = string.Empty;
                            foreach (string FindText in Text)
                            {
                                if (string.IsNullOrEmpty(dr["PHONE"].ToString()))
                                    break;
                                string Temp = dr["PHONE"].ToString();
                                int k = Temp.LastIndexOf(FindText);
                                if (k < 0)
                                    continue;
                                Phone = Temp.Substring(0, k);

                                if (string.IsNullOrEmpty(Extension))
                                {
                                    Extension = Temp.Substring(k, Temp.Length - k).Replace(FindText, "").Trim();
                                    if (Extension.Substring(Extension.Length - 1, 1).ToString() == "-")
                                        Extension = Extension.Substring(0, Extension.Length - 1);
                                }
                                if (k > 0)
                                    break;
                            }
                            dr["EXTENSION"] = Extension;
                            if (string.IsNullOrEmpty(Phone))
                                dr["PHONE"] = crow.GetCell(j).ToString().Trim();
                            else
                                dr["PHONE"] = Phone;
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "分機號碼")
                            dr["EXTENSION"] = crow.GetCell(j).ToString().Trim();
                        if (headerRow.GetCell(j).ToString().Trim() == "傳真號碼")
                            dr["FAX"] = crow.GetCell(j).ToString().Trim();
                        if (headerRow.GetCell(j).ToString().Trim() == "電子信箱")
                            dr["EMAIL"] = crow.GetCell(j).ToString().Trim().Replace("'", "''");
                        if (headerRow.GetCell(j).ToString().Trim() == "備註")
                            dr["COMMENT"] = crow.GetCell(j).ToString().Trim().Replace("'", "''");
                        if (dr["UNIT"].ToString() == string.Empty)
                            dr["UNIT"] = GetUniversityName(dr["UNIVERSITY_ID"].ToString());
                    }
                }
                if (!string.IsNullOrEmpty(dr["UNIVERSITY_KEY"].ToString().Trim()))
                {
                    dt.Rows.Add(dr);
                }
            }
            ImportTeacher3(dt);
            return true;
        }

        private void ImportTeacher3(DataTable dt)
        {
            string Mstkey = Public.GetRptMstKey(dt.Rows[0]["YEAR"].ToString(), dt.Rows[0]["SEMESTER"].ToString());
            List<string> lstsql = new List<string>();
            foreach (DataRow dr in dt.Rows)
            {
                string key = objConn.GetHexKey(objConn.GetSysKey("SEQ_RPT"));

                string Sql = string.Format(@"
INSERT INTO SYS_RPT_TEACHER3
(RPT_KEY,RPT_SERIAL_KEY,RPT_MST_KEY
,UNIVERSITY_KEY,DATA_TYPE,UNIT,JOB_TITLE,NAME,GENDER,IS_AGENCY,IS_NATIVE
,PHONE,EXTENSION,FAX,EMAIL
,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,COMMENT)
VALUES
('{0}','{1}','{2}'
,'{3}','{4}','{5}',N'{6}',N'{7}','{8}','{9}','{10}',
'{11}','{12}','{13}','{14}'
,'{15}','{16}','{17}','{18}','{19}')"
                    , key, 1, Mstkey, dr["UNIVERSITY_KEY"], dr["DATA_TYPE"], dr["UNIT"], dr["JOB_TITLE"], dr["NAME"], dr["GENDER"]
                    , dr["IS_AGENCY"], dr["IS_NATIVE"], dr["PHONE"], dr["EXTENSION"], dr["FAX"], dr["EMAIL"]
                    , 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "0000001", 1, dr["COMMENT"].ToString());
                lstsql.Add(Sql);
            }
            string Error = string.Empty;
            objConn.SQLExec(lstsql.ToArray(), out Error);
        }

        private void btnjob4_Click(object sender, EventArgs e)
        {
        }

        private DataTable Sutdetn14()
        {
            DataTable obj = new DataTable();
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("UNIVERSITY_NAME");
            obj.Columns.Add("UNIVERSITY_ID");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("DEP_DET_KEY");
            obj.Columns.Add("STATUS");
            obj.Columns.Add("GENDER");
            obj.Columns.Add("COUNT");
            return obj;
        }

        private void btnstudent14_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();

            openFileDialog.InitialDirectory = "c:\\";
            openFileDialog.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*";
            openFileDialog.FilterIndex = 2;
            openFileDialog.RestoreDirectory = true;
            InitialTable();
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                if (!File.Exists(openFileDialog.FileName))
                {
                    return;
                }
                FileStream fs = File.OpenRead(openFileDialog.FileName);
                workbook = new XSSFWorkbook(fs);
                UniversityList = new Dictionary<string, Univerty>();
                for (int i = 0; i < 1; i++)
                {
                    sheet = workbook.GetSheetAt(i);

                    DataTable table = Sutdetn14();
                    if (sheet == null)
                        continue;
                    StartImportTeacher3(sheet, ref table);
                }

                workbook = null;
                sheet = null;
            }
        }

        private bool StartImportStudetn14(ISheet sheet, ref DataTable dt)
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
                string GroupName = string.Empty;
                string GroupId = string.Empty;
                string BirthYear = string.Empty;
                string BirthMonth = string.Empty;
                string JobTitle = string.Empty;
                bool Insert = true;
                for (int j = crow.FirstCellNum; j < crow.LastCellNum; j++)
                {
                    if (crow != null && crow.GetCell(j) != null && crow.GetCell(j).ToString().Trim() != string.Empty)
                    {
                        if (headerRow.GetCell(j).ToString().Trim() == "學期")
                            dr["SEMESTER"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString().Trim() == "學校代碼")
                        {
                            //dr["UNIVERSITY_ID"] = GetUcode(crow.GetCell(j).ToString());
                            dr["UNIVERSITY_ID"] = crow.GetCell(j).ToString();
                            dr["UNIVERSITY_KEY"] = GetUniversityKey(dr["UNIVERSITY_ID"].ToString());
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學校名稱")
                        {
                            dr["UNIVERSITY_NAME"] = crow.GetCell(j).ToString();
                            UniName = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學系代碼")
                        {
                            dr["DEPARTMENT_ID"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "職稱")
                        {
                            JobTitle = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "系所代碼")
                        {
                            dr["DEPARTMENT_KEY"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學系名稱")
                        {
                            //int Areaindex = crow.GetCell(j).ToString().IndexOf("(");
                            //if (Areaindex > 0)
                            //    dr["DEPARTMENT_NAME"] = crow.GetCell(j).ToString().Substring(0, Areaindex);
                            //else
                            dr["DEPARTMENT_NAME"] = crow.GetCell(j).ToString();
                            //dr["DEPARTMENT_KEY"] = GetDepartmentKey(dr["UNIVERSITY_KEY"].ToString(), dr["DEPARTMENT_NAME"].ToString());
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "姓名")
                            dr["NAME"] = crow.GetCell(j).ToString().Replace("'", "''");
                        if (headerRow.GetCell(j).ToString().Trim() == "性別")
                            dr["GENDER"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString().Trim() == "職稱")
                            dr["JOB_TITLE"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString().Trim() == "單位類別")
                            dr["DATA_TYPE"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString().Trim() == "單位")
                            dr["UNIT"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString().Trim() == "是否為代理")
                            dr["IS_AGENCY"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString().Trim() == "是否為原住民")
                            dr["IS_NATIVE"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString().Trim() == "公務聯絡電話")
                        {
                            dr["PHONE"] = crow.GetCell(j).ToString().Trim();
                            string[] Text = { "轉", "#", "*", "分機" };
                            string Phone = string.Empty;
                            string Extension = string.Empty;
                            foreach (string FindText in Text)
                            {
                                if (string.IsNullOrEmpty(dr["PHONE"].ToString()))
                                    break;
                                string Temp = dr["PHONE"].ToString();
                                int k = Temp.LastIndexOf(FindText);
                                if (k < 0)
                                    continue;
                                Phone = Temp.Substring(0, k);

                                if (string.IsNullOrEmpty(Extension))
                                {
                                    Extension = Temp.Substring(k, Temp.Length - k).Replace(FindText, "").Trim();
                                    if (Extension.Substring(Extension.Length - 1, 1).ToString() == "-")
                                        Extension = Extension.Substring(0, Extension.Length - 1);
                                }
                                if (k > 0)
                                    break;
                            }
                            dr["EXTENSION"] = Extension;
                            if (string.IsNullOrEmpty(Phone))
                                dr["PHONE"] = crow.GetCell(j).ToString().Trim();
                            else
                                dr["PHONE"] = Phone;
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "公務傳真電話")
                            dr["FAX"] = crow.GetCell(j).ToString().Trim();
                        if (headerRow.GetCell(j).ToString().Trim() == "公務電子郵件信箱")
                            dr["EMAIL"] = crow.GetCell(j).ToString().Trim().Replace("'", "''");
                        if (dr["UNIT"].ToString() == string.Empty)
                            dr["UNIT"] = GetUniversityName(dr["UNIVERSITY_ID"].ToString());
                    }
                }
                if (!string.IsNullOrEmpty(dr["UNIVERSITY_KEY"].ToString().Trim()))
                {
                    dt.Rows.Add(dr);
                }
                if (TempUniName == string.Empty)
                    TempUniName = UniName;
                else if (TempUniName != string.Empty && TempUniName != UniName)
                {
                    ImportTeacher3(dt);
                    dt.Rows.Clear();
                    TempUniName = UniName;
                }
            }
            ImportTeacher3(dt);
            return true;
        }

        private void ImportSutdetn14(DataTable dt)
        {
            string Mstkey = GetMstKey();
            List<string> lstsql = new List<string>();
            foreach (DataRow dr in dt.Rows)
            {
                string key = objConn.GetHexKey(objConn.GetSysKey("SEQ_RPT"));
                string Sql = string.Format(@"
INSERT INTO SYS_RPT_STUDENT14
(RPT_KEY,RPT_SERIAL_KEY,RPT_MST_KEY
,UNIVERSITY_KEY,DEPARTMENT_ID,DEPARTMENT_NAME,DEP_DET_KEY,STATUS,GENDER,COUNT
,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}','{15}')"
                    , key, 1, Mstkey, dr["UNIVERSITY_KEY"], dr["DEPARTMENT_ID"], dr["DEPARTMENT_NAME"], dr["DEP_DET_KEY"], dr["STATUS"], dr["GENDER"]
                    , dr["COUNT"]
                    , 'Y', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "0000001", 1);
                lstsql.Add(Sql);
            }
            string Error = string.Empty;
            objConn.SQLExec(lstsql.ToArray(), out Error);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            //SysSeq api = new SysSeq();
            //TestTextbox.Text = TEST("SYS_TEST", 1);
        }

        private string TEST(string ID, int Count)
        {
            string result = null;
            var serializer = new JavaScriptSerializer();
            var jsonText = serializer.Serialize(string.Format(@"ID={0}&COUNT={1}", ID, 1));
            var jsonBytes = Encoding.UTF8.GetBytes(jsonText);
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create("http://140.125.243.72/api/Values/GetSysKey");
            request.Method = WebRequestMethods.Http.Post;
            request.ContentType = "application/json";
            request.ContentLength = jsonBytes.Length;

            using (var requestStream = request.GetRequestStream())
            {
                requestStream.Write(jsonBytes, 0, jsonBytes.Length);
                requestStream.Flush();
            }

            using (var response = (HttpWebResponse)request.GetResponse())
            {
                using (var stream = response.GetResponseStream())
                using (var reader = new StreamReader(stream))
                {
                    result = reader.ReadToEnd();
                }
            }

            return result;
        }

        #endregion 整合平台
    }
}