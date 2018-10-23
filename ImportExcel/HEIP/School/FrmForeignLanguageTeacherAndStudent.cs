using HEIP.Web.Api;
using ImportExcel.ExternalInputModel;
using IP_Web.DataAccess.IP;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ImportExcel
{
    public partial class FrmForeignLanguageTeacherAndStudent : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        XSSFWorkbook workbook;
        ISheet ISheet;
        public FrmForeignLanguageTeacherAndStudent()
        {
            InitializeComponent();
        }


        public FrmForeignLanguageTeacherAndStudent(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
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

        public bool StudentImport(ISheet Sheet, ref DataTable dt)
        {
            DataFormatter dataFormatter = new DataFormatter(CultureInfo.CurrentCulture);
            IRow iheaderRow = ISheet.GetRow(0);
            IEnumerator rows = ISheet.GetRowEnumerator();
            List<ForeignLanguageTeacherAndStudent> ForeignLanguageList = new List<ForeignLanguageTeacherAndStudent>();

            while (rows.MoveNext())
            {
                //DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;
                #region Cell填值
                ForeignLanguageTeacherAndStudent objForeignLanguage = new ForeignLanguageTeacherAndStudent();
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell);
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學年度")
                        objForeignLanguage.YEAR = cellValue.ToString();
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學期")
                    {
                        switch (cellValue.ToString())
                        {
                            case "上":
                                objForeignLanguage.SEMESTER = "1";
                                break;
                            case "下":
                                objForeignLanguage.SEMESTER = "2";
                                break;
                            default:
                                objForeignLanguage.SEMESTER = cellValue.ToString();
                                break;
                        }
                    }
                    if ((iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學校代碼"))
                    {
                        objForeignLanguage.UNIVERSITY_ID = cellValue.PadLeft(4, '0');
                        objForeignLanguage.UNIVERSITY_KEY = Public.GetUniversityKey(objForeignLanguage.UNIVERSITY_ID);
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學院")
                    {
                        objForeignLanguage.COLLAGE_NAME = cellValue.ToString();
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "舊制學系代碼")
                    {
                        objForeignLanguage.DEPARTMENT_ID = cellValue.ToString();
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "新制學系代碼")
                    {
                        objForeignLanguage.ISCED_ID = cellValue.ToString();
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學系名稱")
                    {
                        objForeignLanguage.DEPARTMENT_NAME = cellValue.ToString();
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學制代碼")
                        objForeignLanguage.DEP_DET_ID = Public.GetSchoolSystembyID(cellValue.ToString().Trim());
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學制名稱")
                        objForeignLanguage.DEP_DET_ID = Public.GetSchoolSystembyName(cellValue.ToString().Trim());
                    //授課語言 本國學生男   本國學生女 境外學生男   境外學生女 專任師資    兼任師資 支援專任師資

                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "授課語言")
                    {
                        objForeignLanguage.LANGUAGE_OF_TEACHING = cellValue.ToString();
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "本國學生男")
                    {
                        objForeignLanguage.NATIVE_MALE = cellValue.ToString();
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "本國學生女")
                    {
                        objForeignLanguage.NATIVE_FEMALE = cellValue.ToString();
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "境外學生男")
                    {
                        objForeignLanguage.FOREIGN_MALE = cellValue.ToString();
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "境外學生女")
                    {
                        objForeignLanguage.FOREIGN_FEMALE = cellValue.ToString();
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "專任師資")
                    {
                        objForeignLanguage.REGULAL_TEACHER = cellValue.ToString();
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "兼任師資")
                    {
                        objForeignLanguage.PART_TIME_TEACHER = cellValue.ToString();
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "支援專任師資")
                    {
                        objForeignLanguage.SUPPORT_REGULAL_TEACHER = cellValue.ToString();
                    }

                }
                ForeignLanguageList.Add(objForeignLanguage);
                #endregion
            }
            SqlobjExecute(ForeignLanguageList);
            return true;
        }
        public void SqlobjExecute(List<ForeignLanguageTeacherAndStudent> requirementList)
        {
            List<string> lstsql = new List<string>();
            try
            {
                string Mstkey = Public.GetRptMstKey(requirementList.FirstOrDefault().YEAR, requirementList.FirstOrDefault().SEMESTER);
                var UniversityList = requirementList.Select(x => new
                {
                    UNIVERSITY_KEY = x.UNIVERSITY_KEY,
                    COLLAGE_NAME = x.COLLAGE_NAME,
                    ISCED_ID=x.ISCED_ID,
                    DEPARTMENT_ID = x.DEPARTMENT_ID,
                    DEPARTMENT_NAME = x.DEPARTMENT_NAME,
                    DEP_DET_ID = x.DEP_DET_ID,
                    LANGUAGE_OF_TEACHING = x.LANGUAGE_OF_TEACHING,
                }).Distinct().ToList();
                SysSeq api = new SysSeq();
                string[] key = IPEntities.GetsysKey("SEQ_RPT", UniversityList.Count());
                int i = 0;
                foreach (var uniKey in UniversityList)
                {
                    requirementList.Where(
                       u => u.UNIVERSITY_KEY.Equals(uniKey.UNIVERSITY_KEY)
                       && u.COLLAGE_NAME.Equals(uniKey.COLLAGE_NAME)
                        && u.ISCED_ID.Equals(uniKey.ISCED_ID)
                    && u.DEPARTMENT_ID.Equals(uniKey.DEPARTMENT_ID)
                    && u.DEPARTMENT_NAME.Equals(uniKey.DEPARTMENT_NAME)
                    && u.LANGUAGE_OF_TEACHING.Equals(uniKey.LANGUAGE_OF_TEACHING)
                    && u.DEP_DET_ID.Equals(uniKey.DEP_DET_ID)
                    ).ToList()
                        .ForEach(x =>
                        {
                            x.FOREIGN_LANGUAGE_KEY = key[i].Replace('[', ' ').Replace(']', ' ').Trim();
                            x.FOREIGN_LANGUAGE_SERIAL_KEY = 1;
                            x.RPT_MST_KEY = Mstkey;
                        });
                    i++;
                }
                var MstUniversityQuery = requirementList.Select(x => new
                {
                    FOREIGN_LANGUAGE_KEY = x.FOREIGN_LANGUAGE_KEY,
                    FOREIGN_LANGUAGE_SERIAL_KEY = x.FOREIGN_LANGUAGE_SERIAL_KEY,
                    RPT_MST_KEY = x.RPT_MST_KEY,
                    UNIVERSITY_KEY = x.UNIVERSITY_KEY,
                    COLLAGE_NAME = x.COLLAGE_NAME,
                    ISCED_ID = x.ISCED_ID,
                    DEPARTMENT_ID = x.DEPARTMENT_ID,
                    DEPARTMENT_NAME = x.DEPARTMENT_NAME,
                    LANGUAGE_OF_TEACHING = x.LANGUAGE_OF_TEACHING,
                    DEP_DET_ID = x.DEP_DET_ID,
                }).Distinct().ToList();

                foreach (var obj in MstUniversityQuery)
                {
                    string Sql = string.Format(@"
INSERT INTO SBR_FOREIGN_LANGUAGE_TEACHER_AND_STUDENT_STATISTIC
(FOREIGN_LANGUAGE_KEY
,FOREIGN_LANGUAGE_SERIAL_KEY
,RPT_MST_KEY
,UNIVERSITY_KEY
,COLLAGE_NAME
,DEPARTMENT_ID
,DEPARTMENT_NAME
,DEP_DET_ID
,LANGUAGE_OF_TEACHING
,ACTIVE
,TRX_DATE
,TRX_USER_KEY
,TRX_USER_SERIAL_KEY,ISCED_ID)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}')"
                        , obj.FOREIGN_LANGUAGE_KEY, obj.FOREIGN_LANGUAGE_SERIAL_KEY
                        , obj.RPT_MST_KEY, obj.UNIVERSITY_KEY, obj.COLLAGE_NAME, "N", obj.DEPARTMENT_NAME, obj.DEP_DET_ID, obj.LANGUAGE_OF_TEACHING
                        , 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "Robot", 1,obj.ISCED_ID);
                    lstsql.Add(Sql);
                    var DetailQuery = requirementList.Where(
                        x => x.UNIVERSITY_KEY.Equals(obj.UNIVERSITY_KEY)
                        && x.COLLAGE_NAME.Equals(obj.COLLAGE_NAME)
                            && x.ISCED_ID.Equals(obj.ISCED_ID)
                        && x.DEPARTMENT_ID.Equals(obj.DEPARTMENT_ID)
                     && x.DEPARTMENT_NAME.Equals(obj.DEPARTMENT_NAME)
                     && x.DEP_DET_ID.Equals(obj.DEP_DET_ID)
                     && x.LANGUAGE_OF_TEACHING.Equals(obj.LANGUAGE_OF_TEACHING)
                     ).ToList();
                    if (DetailQuery != null || DetailQuery.Count() > 0)
                    {
                        string[] DetailQuerykey = IPEntities.GetsysKey("SEQ_RPT", DetailQuery.Count() * 7);
                        int intDetailQuery = 0;
                        foreach (ForeignLanguageTeacherAndStudent Detailobj in DetailQuery)
                        {
                            int Count = 0;
                            int.TryParse(Detailobj.NATIVE_MALE, out Count);
                            lstsql.Add(CreateStudentSql(Detailobj, DetailQuerykey[intDetailQuery].Replace('[', ' ').Replace(']', ' ').Trim(), "Native", "Male", Count));
                            intDetailQuery++;
                            int.TryParse(Detailobj.NATIVE_FEMALE, out Count);
                            lstsql.Add(CreateStudentSql(Detailobj, DetailQuerykey[intDetailQuery].Replace('[', ' ').Replace(']', ' ').Trim(), "Native", "Female", Count));
                            intDetailQuery++;
                            int.TryParse(Detailobj.FOREIGN_MALE, out Count);
                            lstsql.Add(CreateStudentSql(Detailobj, DetailQuerykey[intDetailQuery].Replace('[', ' ').Replace(']', ' ').Trim(), "Foreign", "Male", Count));
                            intDetailQuery++;
                            int.TryParse(Detailobj.FOREIGN_FEMALE, out Count);
                            lstsql.Add(CreateStudentSql(Detailobj, DetailQuerykey[intDetailQuery].Replace('[', ' ').Replace(']', ' ').Trim(), "Foreign", "Female", Count));
                            intDetailQuery++;

                            int.TryParse(Detailobj.REGULAL_TEACHER, out Count);
                            lstsql.Add(CreateTeacherSql(Detailobj, DetailQuerykey[intDetailQuery].Replace('[', ' ').Replace(']', ' ').Trim(), "Full", Count));
                            intDetailQuery++;
                            int.TryParse(Detailobj.PART_TIME_TEACHER, out Count);
                            lstsql.Add(CreateTeacherSql(Detailobj, DetailQuerykey[intDetailQuery].Replace('[', ' ').Replace(']', ' ').Trim(), "Part", Count));
                            intDetailQuery++;
                            int.TryParse(Detailobj.SUPPORT_REGULAL_TEACHER, out Count);
                            lstsql.Add(CreateTeacherSql(Detailobj, DetailQuerykey[intDetailQuery].Replace('[', ' ').Replace(']', ' ').Trim(), "Support", Count));
                            intDetailQuery++;
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
            string Error = string.Empty;
            Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
        }
        public string CreateStudentSql(ForeignLanguageTeacherAndStudent obj, string key,string Nation, string Gender, int Count)
        {
            string SubYMaleQuerySql = string.Format(@"INSERT INTO 
RPT_STUDY_FOREIGN_LANGUAGE
(RPT_KEY
,RPT_SERIAL_KEY
,FOREIGN_LANGUAGE_TEACHING_KEY
,NATIVE
,GENDER
,COUNT
,HAVE_DATA
,ACTIVE
,TRX_DATE
,TRX_USER_KEY
,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}')",
key
, 1
, obj.FOREIGN_LANGUAGE_KEY
, Nation
, Gender
, Count, "Y"
, 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "Robot", 1);
            return SubYMaleQuerySql;
        }

        public string CreateTeacherSql(ForeignLanguageTeacherAndStudent obj, string key,string regularType, int Count)
        {
            string SubYMaleQuerySql = string.Format(@"INSERT INTO 
RPT_FOREIGN_LANGUAGE_RESOURCE
(RPT_KEY
,RPT_SERIAL_KEY
,FOREIGN_LANGUAGE_TEACHING_KEY
,REGULAR_TYPE
,COUNT
,HAVE_DATA
,ACTIVE
,TRX_DATE
,TRX_USER_KEY
,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}')",
key
, 1
, obj.FOREIGN_LANGUAGE_KEY
, regularType
, Count, "Y"
, 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "Robot", 1);
            return SubYMaleQuerySql;
        }

        public void SqlExecute(DataTable data)
        {
            throw new NotImplementedException();
        }

        public DataTable Data()
        {
            DataTable obj = new DataTable();
            return obj;
        }
    }
}
