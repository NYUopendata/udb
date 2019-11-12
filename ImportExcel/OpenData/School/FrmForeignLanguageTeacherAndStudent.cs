using ImportExcel.Interface;
using ImportExcel.OpenDataInputModel.School;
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

namespace ImportExcel.OpenData.School
{
    public partial class FrmForeignLanguageTeacherAndStudent : BaseForm, InputDataAction<ForeignLanguageTeacherAndStudent>
    {
        public string DataSource = string.Empty;
        public string FileName = string.Empty;
        public string Regular = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmForeignLanguageTeacherAndStudent()
        {
            InitializeComponent();
        }

        public FrmForeignLanguageTeacherAndStudent(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        public bool Check()
        {
            throw new NotImplementedException();
        }

        public bool Initial()
        {
            if (FileName.Contains("高教"))
                DataSource = "HEDB";
            if (FileName.Contains("技專"))
                DataSource = "TVEDB";
            if (FileName.Contains("統計處"))
                DataSource = "STAT";
            if (FileName.Contains("專任"))
                Regular = Public.RegularTeacher.Full.ToString();
            if (FileName.Contains("兼任"))
                Regular = Public.RegularTeacher.Part.ToString();
            return true;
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
                this.FileName = openFileDialog.FileName;

                workbook = new XSSFWorkbook(fs);
                for (int i = 0; i < 1; i++)
                {
                    ISheet = workbook.GetSheetAt(i);
                    if (ISheet == null)
                        continue;
                    try
                    {
                        Initial();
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
            List<ForeignLanguageTeacherAndStudent> requirementList = new List<ForeignLanguageTeacherAndStudent>();
            while (rows.MoveNext())
            {
                //DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                ForeignLanguageTeacherAndStudent objRequirement = new ForeignLanguageTeacherAndStudent();
                string PromoionType = string.Empty;
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();
                    string HeaderValue = iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim();
                    //學年度 學校代碼   學校名稱 學校財團法人名稱    類別 性別  姓名 本屆屆數    本屆任期起日 本屆任期迄日

                    if (HeaderValue == "學年度")
                    {
                        objRequirement.Year = cellValue.ToString();
                    }
                    if (HeaderValue.Trim() == "學期")
                    {
                        switch (cellValue.ToString())
                        {
                            case "上":
                                objRequirement.Semester = "1";
                                break;

                            case "下":
                                objRequirement.Semester = "2";
                                break;

                            default:
                                objRequirement.Semester = cellValue.ToString();
                                break;
                        }
                    }
                    if (HeaderValue.Trim() == "學校代碼")
                    {
                        objRequirement.UniversityId = cellValue.ToString().PadLeft(4, '0');
                        objRequirement.UniversityKey = Public.GetUniversityKey(objRequirement.UniversityId.ToString());
                    }
                    if (HeaderValue.Trim() == "新制學系代碼")
                    {
                        objRequirement.IscedId = cellValue.ToString();
                    }
                    if (HeaderValue.Trim() == "學系名稱")
                    {
                        objRequirement.IscedName = cellValue.ToString();
                    }
                    if (HeaderValue.Trim() == "學制代碼")
                        objRequirement.EduSystemId = Public.GetSchoolSystembyID(cellValue.ToString().Trim());
                    if (HeaderValue.Trim() == "學制名稱")
                        objRequirement.EduSystemId = Public.GetSchoolSystembyName(cellValue.ToString().Trim());
                    //授課語言 本國學生男   本國學生女 境外學生男   境外學生女 專任師資    兼任師資 支援專任師資

                    if (HeaderValue.Trim() == "授課語言")
                    {
                        objRequirement.TeachingLanguage = cellValue.ToString();
                    }
                    if (HeaderValue.Trim() == "本國學生男")
                    {
                        objRequirement.NativeMale = int.Parse(cellValue.ToString());
                    }
                    if (HeaderValue.Trim() == "本國學生女")
                    {
                        objRequirement.NativeFemale = int.Parse(cellValue.ToString());
                    }
                    if (HeaderValue.Trim() == "境外學生男")
                    {
                        objRequirement.ForeignMale = int.Parse(cellValue.ToString());
                    }
                    if (HeaderValue.Trim() == "境外學生女")
                    {
                        objRequirement.ForeignFemale = int.Parse(cellValue.ToString());
                    }
                    if (HeaderValue.Trim() == "專任師資")
                    {
                        objRequirement.FullTimeTeacher = int.Parse(cellValue.ToString());
                    }
                    if (HeaderValue.Trim() == "兼任師資")
                    {
                        objRequirement.PartTimeTeacher = int.Parse(cellValue.ToString());
                    }
                    //if (HeaderValue.Trim() == "支援專任師資")
                    //{
                    //    objRequirement.SUPPORT_REGULAL_TEACHER = cellValue.ToString();
                    //}
                }

                #endregion Cell填值

                requirementList.Add(objRequirement);
            }
            Execute(requirementList);
            return true;
        }

        public void Execute(IEnumerable<ForeignLanguageTeacherAndStudent> dataList)
        {
            var periods = dataList.Select(x => new { Year = x.Year, Semester = "1" }).Distinct().ToList();
            foreach (var period in periods)
            {
                string Mstkey = Public.GetRptMstKey(period.Year, period.Semester);
                dataList.Where(x => x.Year.Equals(period.Year)).ToList().ForEach(x => x.PeriodKey = Mstkey);
            }

            dataList.ToList().ForEach(x => x.DataSource = DataSource);
            List<string> lstsql = new List<string>();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count());
            int i = 0;
            DataTable insertDataTable = Data();
            insertDataTable.TableName = "SIRD_SCHOOL_ESTABLISH_FOREIGHN_LANGUAGE_ONLY_PROGRAM_TEACHING_STASTIC";
            foreach (var data in dataList)
            {
                DataRow dr = insertDataTable.NewRow();
                dr["RPT_MST_KEY"] = data.PeriodKey;
                dr["DATA_SOURCE"] = data.DataSource;
                dr["UNIVERSITY_KEY"] = data.UniversityKey;
                dr["TEACHING_UNIT_CHINESE_NAME"] = data.IscedName;
                dr["ISCED_ID"] = data.IscedId;
                dr["EDU_SYSTEM_ID"] = data.EduSystemId;
                dr["TEACHING_LANGUAGE"] = data.TeachingLanguage;
                dr["DOMESTIC_STUDENT_MALE_COUNT"] = data.NativeMale;
                dr["DOMESTIC_STUDENT_FEMALE_COUNT"] = data.NativeFemale;
                dr["FOREIGN_STUDENT_MALE_COUNT"] = data.ForeignMale;
                dr["FOREIGN_STUDENT_FEMALE_COUNT"] = data.ForeignFemale;
                dr["FULL_TIME_TEACHER"] = data.FullTimeTeacher;
                dr["PART_TIME_TEACHER"] = data.PartTimeTeacher;
                dr["HAVE_DATA"] = Public.YN.Y.ToString();
                dr["ACTIVE"] = Public.YN.N.ToString();
                dr["TRX_DATE"] = IPEntities.GetSysDateTime();
                dr["TRX_USER_KEY"] = "Robot";
                dr["TRX_USER_SERIAL_KEY"] = 1;
                insertDataTable.Rows.Add(dr);
                i++;
            }
            Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(insertDataTable);
        }

        public DataTable Data()
        {
            DataTable obj = new DataTable();
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("RPT_MST_KEY");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("TEACHING_UNIT_CHINESE_NAME");
            obj.Columns.Add("ISCED_ID");
            obj.Columns.Add("EDU_SYSTEM_ID");
            obj.Columns.Add("TEACHING_LANGUAGE");
            obj.Columns.Add("DOMESTIC_STUDENT_MALE_COUNT", typeof(int));
            obj.Columns.Add("DOMESTIC_STUDENT_FEMALE_COUNT", typeof(int));
            obj.Columns.Add("FOREIGN_STUDENT_MALE_COUNT", typeof(int));
            obj.Columns.Add("FOREIGN_STUDENT_FEMALE_COUNT", typeof(int));
            obj.Columns.Add("FULL_TIME_TEACHER", typeof(int));
            obj.Columns.Add("PART_TIME_TEACHER", typeof(int));
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }
    }
}