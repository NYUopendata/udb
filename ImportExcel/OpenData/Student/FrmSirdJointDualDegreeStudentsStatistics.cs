using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using ImportExcel.Interface;
using ImportExcel.OpenDataInputModel;
using System.IO;
using System.Globalization;
using System.Collections;
using IP_Web.DataAccess.IP;
using Infrastructure.Helper.Validation;
using System.Text.RegularExpressions;
using Infrastructure.Helper.Extension;

namespace ImportExcel
{
    public partial class FrmSirdJointDualDegreeStudentsStatistics : BaseForm, InputDataAction<SIRD_JOINT_DUAL_DEGREE_STUDENTS_STATISTICS>
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public string DataSource = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmSirdJointDualDegreeStudentsStatistics()
        {
            InitializeComponent();
        }

        public FrmSirdJointDualDegreeStudentsStatistics(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        public bool Initial()
        {
            throw new NotImplementedException();
        }

        public bool Check()
        {
            throw new NotImplementedException();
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
                if (openFileDialog.FileName.Contains("高教"))
                    DataSource = "HEDB";
                if (openFileDialog.FileName.Contains("技專"))
                    DataSource = "TVEDB";
                workbook = new XSSFWorkbook(fs);
                for (int i = 0; i < 1; i++)
                {
                    ISheet = workbook.GetSheetAt(i);
                    if (ISheet == null)
                        continue;
                    try
                    {
                        StudentImport(ISheet);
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

        public bool StudentImport(ISheet Sheet)
        {
            DataFormatter dataFormatter = new DataFormatter(CultureInfo.CurrentCulture);
            IRow iheaderRow = ISheet.GetRow(0);
            IEnumerator rows = ISheet.GetRowEnumerator();
            List<SIRD_JOINT_DUAL_DEGREE_STUDENTS_STATISTICS> requirementList = new List<SIRD_JOINT_DUAL_DEGREE_STUDENTS_STATISTICS>();
            while (rows.MoveNext())
            {
                //DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                SIRD_JOINT_DUAL_DEGREE_STUDENTS_STATISTICS objRequirement = new SIRD_JOINT_DUAL_DEGREE_STUDENTS_STATISTICS();
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學年度"))
                        objRequirement.YEAR = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學期"))
                    {
                        switch (cellValue)
                        {
                            case "上":
                                objRequirement.SEMESTER = "1";
                                break;

                            case "下":
                                objRequirement.SEMESTER = "2";
                                break;

                            default:
                                objRequirement.SEMESTER = cellValue;
                                break;
                        }
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學校代碼"))
                    {
                        objRequirement.UNIVERSITY_ID = cellValue;
                        objRequirement.UNIVERSITY_KEY = Public.GetUniversityKey(objRequirement.UNIVERSITY_ID);
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學院名稱"))
                        objRequirement.COLLEGE_NAME = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("舊制統計處代碼"))
                        objRequirement.DEPARTMENT_ID = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("資料庫學系識別碼"))
                        objRequirement.EXTERNAL_DEPARTMENT_ID = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("新制統計處代碼"))
                        objRequirement.ISCED_ID = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學系名稱"))
                        objRequirement.DEPARTMENT_NAME = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學制代碼"))
                        objRequirement.SYSTEM_ID = Public.GetSchoolSystembyID(cellValue); ;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學制名稱"))
                        objRequirement.SYSTEM_ID = Public.GetSchoolSystembyName(cellValue);
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("授予學位名稱"))
                        objRequirement.DEGREE = Public.GetGive_Gegree(cellValue);
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("授予學位代碼"))
                        objRequirement.DEGREE = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("合作學校中文名稱"))
                        objRequirement.COOPERATION_NAME = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("合作學校英文名稱"))
                        objRequirement.COOPERATION_E_NAME = cellValue.ToString().Replace("'", "''").Trim();
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("合作學校國別代碼"))
                        objRequirement.AREA = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("修讀學生數本國學生男"))
                        objRequirement.NATIVE_MALE_COUNT = int.Parse(cellValue);
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("修讀學生數本國學生女"))
                        objRequirement.NATIVE_FEMALE_COUNT = int.Parse(cellValue);
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("修讀學生數對方學校學生男"))
                        objRequirement.OPPOSITE_MALE_COUNT = int.Parse(cellValue);
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("修讀學生數對方學校學生女"))
                        objRequirement.OPPOSITE_FEMALE_COUNT = int.Parse(cellValue);
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("已取得學位之累計學生數本國學生男"))
                        objRequirement.T_NATIVE_MALE_COUNT = int.Parse(cellValue);
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("已取得學位之累計學生數本國學生女"))
                        objRequirement.T_NATIVE_FEMALE_COUNT = int.Parse(cellValue);
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("已取得學位之累計學生數對方學校學生男"))
                        objRequirement.T_OPPOSITE_MALE_COUNT = int.Parse(cellValue);
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("已取得學位之累計學生數對方學校學生女"))
                        objRequirement.T_OPPOSITE_FEMALE_COUNT = int.Parse(cellValue);
                }

                #endregion Cell填值

                if (!Regex.IsMatch(objRequirement.COOPERATION_E_NAME, RegularExpressPattern.EnglishEduationOrganizeName))
                {
                    Console.WriteLine($"學校代碼：{objRequirement.UNIVERSITY_ID}；對方英文學校名稱{objRequirement.COOPERATION_E_NAME}；原因：英文學校名稱含有其他字元");
                }
                if (!string.IsNullOrEmpty(objRequirement.COOPERATION_NAME))
                    if (!objRequirement.COOPERATION_NAME.IsChinese())
                        Console.WriteLine($"學校代碼：{objRequirement.UNIVERSITY_ID}；對方中文學校名稱：{objRequirement.COOPERATION_NAME}；原因：對方中文學校名稱含有其他字元");

                requirementList.Add(objRequirement);
            }
            Execute(requirementList);
            return true;
        }

        public string CreateSql(SIRD_JOINT_DUAL_DEGREE_STUDENTS_STATISTICS obj, string key)
        {
            string ExecuteSql = string.Format(@"INSERT INTO SIRD_JOINT_DUAL_DEGREE_STUDENTS_STATISTICS
(
JOINT_DUAL_KEY
,JOINT_DUAL_SERIAL_KEY
,RPT_MST_KEY
,DATA_SOURCE
,UNIVERSITY_KEY
,COLLEGE_NAME
,ISCED_ID
,EXTERNAL_DEPARTMENT_ID
,DEPARTMENT_ID
,DEPARTMENT_NAME
,SYSTEM_ID
,AREA
,COOPERATION_NAME
,COOPERATION_E_NAME
,DEGREE
,GENDER
,NATIVE_COUNT
,OPPOSITE_COUNT
,T_NATIVE_COUNT
,T_OPPOSITE_COUNT
,HAVE_DATA
,ACTIVE
,TRX_DATE
,TRX_USER_KEY
,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}','{15}','{16}','{17}','{18}','{19}','{20}','{21}','{22}','{23}','{24}')",
key
, 1
, obj.RPT_MST_KEY
, obj.DATA_SOURCE
, obj.UNIVERSITY_KEY
, obj.COLLEGE_NAME
, obj.ISCED_ID
, obj.EXTERNAL_DEPARTMENT_ID
, obj.DEPARTMENT_ID
, obj.DEPARTMENT_NAME
, obj.SYSTEM_ID
, obj.AREA
, obj.COOPERATION_NAME
, obj.COOPERATION_E_NAME
, obj.DEGREE
, obj.GENDER
, obj.NATIVE_COUNT
, obj.OPPOSITE_COUNT
, obj.T_NATIVE_COUNT
, obj.T_OPPOSITE_COUNT
, 'Y'
, 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "Robot", 1);
            return ExecuteSql;
        }

        public void Execute(IEnumerable<SIRD_JOINT_DUAL_DEGREE_STUDENTS_STATISTICS> dataList)
        {
            var periods = dataList.Select(x => new { Year = x.YEAR, Semester = x.SEMESTER }).Distinct().ToList();
            foreach (var period in periods)
            {
                string Mstkey = Public.GetRptMstKey(period.Year, period.Semester);
                dataList.Where(x => x.YEAR.Equals(period.Year) && x.SEMESTER.Equals(period.Semester)).ToList().ForEach(x => x.RPT_MST_KEY = Mstkey);
            }
            List<string> lstsql = new List<string>();
            //SysSeq api = new SysSeq();

            var MaleData = dataList.Select(x => new SIRD_JOINT_DUAL_DEGREE_STUDENTS_STATISTICS
            {
                JOINT_DUAL_KEY = x.JOINT_DUAL_KEY
                ,
                JOINT_DUAL_SERIAL_KEY = x.JOINT_DUAL_SERIAL_KEY
                ,
                RPT_MST_KEY = x.RPT_MST_KEY
                ,
                DATA_SOURCE = DataSource
                ,
                UNIVERSITY_ID = x.UNIVERSITY_ID
                ,
                UNIVERSITY_KEY = x.UNIVERSITY_KEY
                ,
                COLLEGE_NAME = x.COLLEGE_NAME
                ,
                ISCED_ID = x.ISCED_ID
                ,
                EXTERNAL_DEPARTMENT_ID = x.EXTERNAL_DEPARTMENT_ID
                ,
                DEPARTMENT_ID = x.DEPARTMENT_ID
                ,
                DEPARTMENT_NAME = x.DEPARTMENT_NAME
                ,
                SYSTEM_ID = x.SYSTEM_ID,
                AREA = x.AREA
                ,
                COOPERATION_NAME = x.COOPERATION_NAME
                ,
                COOPERATION_E_NAME = x.COOPERATION_E_NAME
                ,
                DEGREE = x.DEGREE,
                GENDER = "Male",
                NATIVE_COUNT = x.NATIVE_MALE_COUNT,
                OPPOSITE_COUNT = x.OPPOSITE_MALE_COUNT,
                T_NATIVE_COUNT = x.T_NATIVE_MALE_COUNT,
                T_OPPOSITE_COUNT = x.T_OPPOSITE_MALE_COUNT
            }).ToList();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", MaleData.Count());
            int i = 0;
            foreach (var data in MaleData)
            {
                lstsql.Add(CreateSql(data, key[i].Replace('[', ' ').Replace(']', ' ').Trim()));
                i++;
            }

            var FemaleData = dataList.Select(x => new SIRD_JOINT_DUAL_DEGREE_STUDENTS_STATISTICS
            {
                JOINT_DUAL_KEY = x.JOINT_DUAL_KEY
               ,
                JOINT_DUAL_SERIAL_KEY = x.JOINT_DUAL_SERIAL_KEY
               ,
                RPT_MST_KEY = x.RPT_MST_KEY
               ,
                DATA_SOURCE = DataSource
               ,
                UNIVERSITY_ID = x.UNIVERSITY_ID
               ,
                UNIVERSITY_KEY = x.UNIVERSITY_KEY
               ,
                COLLEGE_NAME = x.COLLEGE_NAME
               ,
                ISCED_ID = x.ISCED_ID
               ,
                EXTERNAL_DEPARTMENT_ID = x.EXTERNAL_DEPARTMENT_ID
               ,
                DEPARTMENT_ID = x.DEPARTMENT_ID
               ,
                DEPARTMENT_NAME = x.DEPARTMENT_NAME
               ,
                SYSTEM_ID = x.SYSTEM_ID,
                AREA = x.AREA
               ,
                COOPERATION_NAME = x.COOPERATION_NAME
               ,
                COOPERATION_E_NAME = x.COOPERATION_E_NAME
               ,
                DEGREE = x.DEGREE,
                GENDER = "Female",
                NATIVE_COUNT = x.NATIVE_FEMALE_COUNT,
                OPPOSITE_COUNT = x.OPPOSITE_FEMALE_COUNT,
                T_NATIVE_COUNT = x.T_NATIVE_FEMALE_COUNT,
                T_OPPOSITE_COUNT = x.T_OPPOSITE_FEMALE_COUNT
            }).ToList();
            string[] Femalekey = IPEntities.GetsysKey("SEQ_RPT", FemaleData.Count());
            int Female = 0;
            foreach (var data in FemaleData)
            {
                lstsql.Add(CreateSql(data, Femalekey[Female].Replace('[', ' ').Replace(']', ' ').Trim()));
                Female++;
            }
            string Error = string.Empty;
            Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
        }
    }
}