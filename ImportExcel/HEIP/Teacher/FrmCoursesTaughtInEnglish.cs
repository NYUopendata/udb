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
    public partial class FrmCoursesTaughtInEnglish : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmCoursesTaughtInEnglish()
        {
            InitializeComponent();
        }

        public FrmCoursesTaughtInEnglish(string strGet)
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
            List<CoursesTaughtInEnglish> requirementList = new List<CoursesTaughtInEnglish>();
            while (rows.MoveNext())
            {
                //DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                CoursesTaughtInEnglish objRequirement = new CoursesTaughtInEnglish();
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell);
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學年度")
                        objRequirement.YEAR = cellValue.ToString();
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學期")
                    {
                        switch (cellValue.ToString())
                        {
                            case "上":
                                objRequirement.SEMESTER = "1";
                                break;

                            case "下":
                                objRequirement.SEMESTER = "2";
                                break;

                            default:
                                objRequirement.SEMESTER = cellValue.ToString();
                                break;
                        }
                    }
                    if ((iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學校代碼"))
                    {
                        objRequirement.UNIVERSITY_ID = cellValue.PadLeft(4, '0');
                        objRequirement.UNIVERSITY_KEY = Public.GetUniversityKey(objRequirement.UNIVERSITY_ID);
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "任職狀態")
                    {
                        switch (cellValue.ToString().Trim())
                        {
                            case "新任":
                                objRequirement.STATUS = "001";
                                break;

                            case "續聘":
                                objRequirement.STATUS = "001";
                                break;

                            case "留職停薪_因育嬰":
                                objRequirement.STATUS = "003";
                                break;

                            case "留職停薪_因進修、研究、學術交流":
                                objRequirement.STATUS = "003";
                                break;

                            case "留職停薪_其他因素":
                                objRequirement.STATUS = "003";
                                break;

                            case "留職停薪_因侍親":
                                objRequirement.STATUS = "003";
                                break;

                            case "帶職帶薪_因進修、研究、學術交流":
                                objRequirement.STATUS = "002";
                                break;

                            case "帶職帶薪_其他因素":
                                objRequirement.STATUS = "002";
                                break;

                            default:
                                objRequirement.STATUS = cellValue.ToString().Trim().PadLeft(3, '0');
                                break;
                        }
                        continue;
                    }

                    //英語類專任男 英語類專任女  英語類兼任男 英語類兼任女  非英語類專任男 非英語類專任女 非英語類兼任男 非英語類兼任女

                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "英語類專任男")
                        objRequirement.ENGLISH_REGULAR_MALE = int.Parse(cellValue.ToString());

                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "英語類專任女")
                        objRequirement.ENGLISH_REGULAR_FEMALE = int.Parse(cellValue.ToString());

                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "英語類兼任男")
                        objRequirement.ENGLISH_PARTTIME_MALE = int.Parse(cellValue.ToString());

                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "英語類兼任女")
                        objRequirement.ENGLISH_PARTTIME_FEMALE = int.Parse(cellValue.ToString());

                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "非英語類專任男")
                        objRequirement.NONENGLISH_REGULAR_MALE = int.Parse(cellValue.ToString());

                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "非英語類專任女")
                        objRequirement.NONENGLISH_REGULAR_FEMALE = int.Parse(cellValue.ToString());

                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "非英語類兼任男")
                        objRequirement.NONENGLISH_PARTTIME_MALE = int.Parse(cellValue.ToString());

                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "非英語類兼任女")
                        objRequirement.NONENGLISH_PARTTIME_FEMALE = int.Parse(cellValue.ToString());
                }

                #endregion Cell填值

                requirementList.Add(objRequirement);
            }
            List<CoursesTaughtInEnglish> GroupSum = (from p in requirementList
                                                     group p by new { p.YEAR, p.SEMESTER, p.UNIVERSITY_ID, p.UNIVERSITY_KEY, p.STATUS } into g
                                                     select new CoursesTaughtInEnglish
                                                     {
                                                         YEAR = g.Key.YEAR
                                                     ,
                                                         SEMESTER = g.Key.SEMESTER
                                                     ,
                                                         UNIVERSITY_KEY = g.Key.UNIVERSITY_KEY
                                                     ,
                                                         STATUS = g.Key.STATUS
                                                     ,
                                                         ENGLISH_REGULAR_MALE = g.Sum(p => p.ENGLISH_REGULAR_MALE)
                                                     ,
                                                         ENGLISH_REGULAR_FEMALE = g.Sum(p => p.ENGLISH_REGULAR_FEMALE)
                                                     ,
                                                         ENGLISH_PARTTIME_MALE = g.Sum(p => p.ENGLISH_PARTTIME_MALE)
                                                     ,
                                                         ENGLISH_PARTTIME_FEMALE = g.Sum(p => p.ENGLISH_PARTTIME_FEMALE)
                                                     ,
                                                         NONENGLISH_REGULAR_MALE = g.Sum(p => p.NONENGLISH_REGULAR_MALE)
                                                     ,
                                                         NONENGLISH_REGULAR_FEMALE = g.Sum(p => p.NONENGLISH_REGULAR_FEMALE)
                                                     ,
                                                         NONENGLISH_PARTTIME_MALE = g.Sum(p => p.NONENGLISH_PARTTIME_MALE)
                                                     ,
                                                         NONENGLISH_PARTTIME_FEMALE = g.Sum(p => p.NONENGLISH_PARTTIME_FEMALE)
                                                     }).ToList();

            SqlobjExecute(GroupSum);
            return true;
        }

        public void SqlobjExecute(List<CoursesTaughtInEnglish> requirementList)
        {
            List<string> lstsql = new List<string>();
            string Mstkey = Public.GetRptMstKey(requirementList.FirstOrDefault().YEAR, requirementList.FirstOrDefault().SEMESTER);
            requirementList.ForEach(x => x.RPT_MST_KEY = Mstkey);
            List<CoursesTaughtInEnglish> Query = (from ENGLISH_REGULAR_MALE in requirementList
                                                  select new CoursesTaughtInEnglish()
                                                  {
                                                      TAUGHT_IN_ENGLISH_KEY = ENGLISH_REGULAR_MALE.TAUGHT_IN_ENGLISH_KEY,
                                                      TAUGHT_IN_ENGLISH_SERIAL_KEY = ENGLISH_REGULAR_MALE.TAUGHT_IN_ENGLISH_SERIAL_KEY,
                                                      RPT_MST_KEY = ENGLISH_REGULAR_MALE.TAUGHT_IN_ENGLISH_KEY,
                                                      UNIVERSITY_KEY = ENGLISH_REGULAR_MALE.UNIVERSITY_KEY,
                                                      STATUS = ENGLISH_REGULAR_MALE.STATUS,
                                                      DEPARTMENT_TYPE = "English",
                                                      REGULAR = "Full",
                                                      GENDER = "Male",
                                                      COUNT = ENGLISH_REGULAR_MALE.ENGLISH_REGULAR_MALE
                                                  }).Union(
                        from ENGLISH_REGULAR_MALE in requirementList
                        select new CoursesTaughtInEnglish()
                        {
                            TAUGHT_IN_ENGLISH_KEY = ENGLISH_REGULAR_MALE.TAUGHT_IN_ENGLISH_KEY,
                            TAUGHT_IN_ENGLISH_SERIAL_KEY = ENGLISH_REGULAR_MALE.TAUGHT_IN_ENGLISH_SERIAL_KEY,
                            RPT_MST_KEY = ENGLISH_REGULAR_MALE.TAUGHT_IN_ENGLISH_KEY,
                            UNIVERSITY_KEY = ENGLISH_REGULAR_MALE.UNIVERSITY_KEY,
                            STATUS = ENGLISH_REGULAR_MALE.STATUS,
                            DEPARTMENT_TYPE = "English",
                            REGULAR = "Full",
                            GENDER = "Female",
                            COUNT = ENGLISH_REGULAR_MALE.ENGLISH_REGULAR_FEMALE
                        }).Union(from ENGLISH_REGULAR_MALE in requirementList
                                 select new CoursesTaughtInEnglish()
                                 {
                                     TAUGHT_IN_ENGLISH_KEY = ENGLISH_REGULAR_MALE.TAUGHT_IN_ENGLISH_KEY,
                                     TAUGHT_IN_ENGLISH_SERIAL_KEY = ENGLISH_REGULAR_MALE.TAUGHT_IN_ENGLISH_SERIAL_KEY,
                                     RPT_MST_KEY = ENGLISH_REGULAR_MALE.TAUGHT_IN_ENGLISH_KEY,
                                     UNIVERSITY_KEY = ENGLISH_REGULAR_MALE.UNIVERSITY_KEY,
                                     STATUS = ENGLISH_REGULAR_MALE.STATUS,
                                     DEPARTMENT_TYPE = "English",
                                     REGULAR = "Part",
                                     GENDER = "Male",
                                     COUNT = ENGLISH_REGULAR_MALE.ENGLISH_PARTTIME_MALE
                                 }).Union(from ENGLISH_REGULAR_MALE in requirementList
                                          select new CoursesTaughtInEnglish()
                                          {
                                              TAUGHT_IN_ENGLISH_KEY = ENGLISH_REGULAR_MALE.TAUGHT_IN_ENGLISH_KEY,
                                              TAUGHT_IN_ENGLISH_SERIAL_KEY = ENGLISH_REGULAR_MALE.TAUGHT_IN_ENGLISH_SERIAL_KEY,
                                              RPT_MST_KEY = ENGLISH_REGULAR_MALE.TAUGHT_IN_ENGLISH_KEY,
                                              UNIVERSITY_KEY = ENGLISH_REGULAR_MALE.UNIVERSITY_KEY,
                                              STATUS = ENGLISH_REGULAR_MALE.STATUS,
                                              DEPARTMENT_TYPE = "English",
                                              REGULAR = "Part",
                                              GENDER = "Female",
                                              COUNT = ENGLISH_REGULAR_MALE.ENGLISH_PARTTIME_FEMALE
                                          }).Union(from ENGLISH_REGULAR_MALE in requirementList
                                                   select new CoursesTaughtInEnglish()
                                                   {
                                                       TAUGHT_IN_ENGLISH_KEY = ENGLISH_REGULAR_MALE.TAUGHT_IN_ENGLISH_KEY,
                                                       TAUGHT_IN_ENGLISH_SERIAL_KEY = ENGLISH_REGULAR_MALE.TAUGHT_IN_ENGLISH_SERIAL_KEY,
                                                       RPT_MST_KEY = ENGLISH_REGULAR_MALE.TAUGHT_IN_ENGLISH_KEY,
                                                       UNIVERSITY_KEY = ENGLISH_REGULAR_MALE.UNIVERSITY_KEY,
                                                       STATUS = ENGLISH_REGULAR_MALE.STATUS,
                                                       DEPARTMENT_TYPE = "NonEnglish",
                                                       REGULAR = "Full",
                                                       GENDER = "Male",
                                                       COUNT = ENGLISH_REGULAR_MALE.NONENGLISH_REGULAR_MALE
                                                   }).Union(from ENGLISH_REGULAR_MALE in requirementList
                                                            select new CoursesTaughtInEnglish()
                                                            {
                                                                TAUGHT_IN_ENGLISH_KEY = ENGLISH_REGULAR_MALE.TAUGHT_IN_ENGLISH_KEY,
                                                                TAUGHT_IN_ENGLISH_SERIAL_KEY = ENGLISH_REGULAR_MALE.TAUGHT_IN_ENGLISH_SERIAL_KEY,
                                                                RPT_MST_KEY = ENGLISH_REGULAR_MALE.TAUGHT_IN_ENGLISH_KEY,
                                                                UNIVERSITY_KEY = ENGLISH_REGULAR_MALE.UNIVERSITY_KEY,
                                                                STATUS = ENGLISH_REGULAR_MALE.STATUS,
                                                                DEPARTMENT_TYPE = "NonEnglish",
                                                                REGULAR = "Full",
                                                                GENDER = "Female",
                                                                COUNT = ENGLISH_REGULAR_MALE.NONENGLISH_REGULAR_FEMALE
                                                            }).Union(from ENGLISH_REGULAR_MALE in requirementList
                                                                     select new CoursesTaughtInEnglish()
                                                                     {
                                                                         TAUGHT_IN_ENGLISH_KEY = ENGLISH_REGULAR_MALE.TAUGHT_IN_ENGLISH_KEY,
                                                                         TAUGHT_IN_ENGLISH_SERIAL_KEY = ENGLISH_REGULAR_MALE.TAUGHT_IN_ENGLISH_SERIAL_KEY,
                                                                         RPT_MST_KEY = ENGLISH_REGULAR_MALE.TAUGHT_IN_ENGLISH_KEY,
                                                                         UNIVERSITY_KEY = ENGLISH_REGULAR_MALE.UNIVERSITY_KEY,
                                                                         STATUS = ENGLISH_REGULAR_MALE.STATUS,
                                                                         DEPARTMENT_TYPE = "NonEnglish",
                                                                         REGULAR = "Part",
                                                                         GENDER = "Male",
                                                                         COUNT = ENGLISH_REGULAR_MALE.NONENGLISH_PARTTIME_MALE
                                                                     }).Union(from ENGLISH_REGULAR_MALE in requirementList
                                                                              select new CoursesTaughtInEnglish()
                                                                              {
                                                                                  TAUGHT_IN_ENGLISH_KEY = ENGLISH_REGULAR_MALE.TAUGHT_IN_ENGLISH_KEY,
                                                                                  TAUGHT_IN_ENGLISH_SERIAL_KEY = ENGLISH_REGULAR_MALE.TAUGHT_IN_ENGLISH_SERIAL_KEY,
                                                                                  RPT_MST_KEY = ENGLISH_REGULAR_MALE.TAUGHT_IN_ENGLISH_KEY,
                                                                                  UNIVERSITY_KEY = ENGLISH_REGULAR_MALE.UNIVERSITY_KEY,
                                                                                  STATUS = ENGLISH_REGULAR_MALE.STATUS,
                                                                                  DEPARTMENT_TYPE = "NonEnglish",
                                                                                  REGULAR = "Part",
                                                                                  GENDER = "Female",
                                                                                  COUNT = ENGLISH_REGULAR_MALE.NONENGLISH_PARTTIME_FEMALE
                                                                              }).ToList();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", Query.Count());
            int i = 0;
            foreach (CoursesTaughtInEnglish obj in Query)
            {
                string Sql = string.Format(@"
                    INSERT INTO SBR_COURSES_TAUGHT_IN_ENGLISH
                    (TAUGHT_IN_ENGLISH_KEY
                    ,TAUGHT_IN_ENGLISH_SERIAL_KEY
                    ,RPT_MST_KEY
                    ,UNIVERSITY_KEY
                    ,DEPARTMENT_TYPE
                    ,STATUS
                    ,REGULAR
                    ,GENDER
                    ,COUNT
                    ,HAVE_DATA
                    ,ACTIVE
                    ,TRX_DATE
                    ,TRX_USER_KEY
                    ,TRX_USER_SERIAL_KEY)
                    VALUES
                    ('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}')"
            , key[i].Replace('[', ' ').Replace(']', ' ').Trim(), 1
            , obj.RPT_MST_KEY, obj.UNIVERSITY_KEY, obj.DEPARTMENT_TYPE, obj.STATUS, obj.REGULAR, obj.GENDER, obj.COUNT, "Y"
            , 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "Robot", 1);
                i++;
                lstsql.Add(Sql);
            }
            string Error = string.Empty;
            Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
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