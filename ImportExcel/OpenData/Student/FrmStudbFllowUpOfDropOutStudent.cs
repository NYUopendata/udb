using ImportExcel.Interface;
using ImportExcel.OpenDataInputModel.Student;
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

namespace ImportExcel.OpenData.Student
{
    public partial class FrmStudbFllowUpOfDropOutStudent : BaseForm, InputDataAction<StudbFllowUpOfDropOutStudentModel>
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public string DataSource = string.Empty;
        public string StudentStatus = string.Empty;
        public string FileName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmStudbFllowUpOfDropOutStudent()
        {
            InitializeComponent();
        }

        public FrmStudbFllowUpOfDropOutStudent(string strGet)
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
            if (FileName.Contains("學基庫"))
                DataSource = "STUDB";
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
            List<StudbFllowUpOfDropOutStudentModel> requirementList = new List<StudbFllowUpOfDropOutStudentModel>();
            while (rows.MoveNext())
            {
                //DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                StudbFllowUpOfDropOutStudentModel objRequirement = new StudbFllowUpOfDropOutStudentModel();
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();
                    string HeaderValue = iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim();
                    StatImportFormatby108(HeaderValue, cellValue, ref objRequirement);
                }

                #endregion Cell填值

                bool Validation = true;

                if (Validation)
                    requirementList.Add(objRequirement);
            }
            Execute(requirementList);
            return true;
        }

        public void StatImportFormatby108(string headerValue, string cellValue, ref StudbFllowUpOfDropOutStudentModel objRequirement)
        {
            if (headerValue == "學年度")
            {
                objRequirement.Year = int.Parse(cellValue.ToString());
            }
            if (headerValue.Trim() == "學校代碼")
            {
                objRequirement.UniversityId = cellValue.ToString().PadLeft(4, '0');
                objRequirement.UniversityKey = Public.GetUniversityKey(objRequirement.UniversityId.ToString());
            }
            if (headerValue.Trim() == "學位")
            {
                objRequirement.EdySystemId = Public.GetHeipEduSystemIdByName(cellValue.ToString());
            }
            if (headerValue.Trim() == "就學情形")
            {
                switch (cellValue.ToString())
                {
                    case "休學":
                        objRequirement.Status = "Suspension";
                        break;

                    case "退學":
                        objRequirement.Status = "DropOut";
                        break;

                    default:
                        objRequirement.Status = cellValue.ToString();
                        break;
                }
            }
            //該學年度至學期底總退學人數 次學年度第1學期原校在學 次學年度第1學期他校在學  次學年度第1學期未在學者 原校在學同學位 原校在學不同學位 他校在學同學位 他校在學不同學位

            if (headerValue.Trim() == "該學年度至學期底總退學人數")
            {
                objRequirement.TotalSuspensionByYear = int.Parse(cellValue.ToString());
            }
            if (headerValue.Trim() == "次學年度第1學期原校在學")
            {
                objRequirement.StudyInOriginalSchoolOnFirstSemesterOfNextYear = int.Parse(cellValue.ToString());
            }
            if (headerValue.Trim() == "次學年度第1學期他校在學")
            {
                objRequirement.StudyInOtherSchoolOnFirstSemesterOfNextYear = int.Parse(cellValue.ToString());
            }
            if (headerValue.Trim() == "次學年度第1學期未在學者")
            {
                objRequirement.NotStudyOnFirstSemesterOfNextYear = int.Parse(cellValue.ToString());
            }
            if (headerValue.Trim() == "原校在學同學位")
            {
                objRequirement.StudyInOrginalSameSystem = int.Parse(cellValue.ToString());
            }
            if (headerValue.Trim() == "原校在學不同學位")
            {
                objRequirement.StudyInOrginalDiffSystem = int.Parse(cellValue.ToString());
            }
            if (headerValue.Trim() == "他校在學同學位")
            {
                objRequirement.StudyInOtherSameSystem = int.Parse(cellValue.ToString());
            }
            if (headerValue.Trim() == "他校在學不同學位")
            {
                objRequirement.StudyInOtherDiffSystem = int.Parse(cellValue.ToString());
            }
        }

        public void Execute(IEnumerable<StudbFllowUpOfDropOutStudentModel> dataList)
        {
            dataList.ToList().ForEach(x => x.DataSource = DataSource);
            List<string> lstsql = new List<string>();
            int i = 0;
            DataTable insertDataTable = Data();
            insertDataTable.TableName = "STUDB_FOLLOW_UP_THE_STATUS_OF_CHINESE_DEGREE_DROP_UP_STUDENT";
            foreach (var data in dataList)
            {
                DataRow dr = insertDataTable.NewRow();
                dr["YEAR"] = data.Year;
                dr["DATA_SOURCE"] = data.DataSource;
                dr["UNIVERSITY_KEY"] = data.UniversityKey;
                dr["EDU_SYSTEM_ID"] = data.EdySystemId;
                dr["TOTAL_DROP_UP_BY_YEAR"] = data.TotalSuspensionByYear;
                dr["STUDY_IN_ORIGINAL_SCHOOL_ON_FIRST_SEMISTER_OF_NEXT_YEAR"] = data.StudyInOriginalSchoolOnFirstSemesterOfNextYear;
                dr["STUDY_IN_OTHER_SCHOOL_ON_FIRST_SEMISTER_OF_NEXT_YEAR"] = data.StudyInOtherSchoolOnFirstSemesterOfNextYear;
                dr["NOT_STUDY_ON_FIRST_SEMISTER_OF_NEXT_YEAR"] = data.NotStudyOnFirstSemesterOfNextYear;
                dr["STUDY_IN_ORIGINAL_SAME_SYSTEM"] = data.StudyInOrginalSameSystem;
                dr["STUDY_IN_ORIGINAL_DIFF_SYSTEM"] = data.StudyInOrginalDiffSystem;
                dr["STUDY_IN_OTHER_SAME_SYSTEM"] = data.StudyInOtherSameSystem;
                dr["STUDY_IN_OTHER_DIFF_SYSTEM"] = data.StudyInOtherDiffSystem;
                //dr["HAVE_DATA"] = Public.YN.Y.ToString();
                dr["ACTIVE"] = Public.YN.N.ToString();
                dr["TRX_DATE"] = IPEntities.GetSysDateTime();
                dr["TRX_USER_KEY"] = "Robot";
                dr["TRX_USER_SERIAL_KEY"] = 1;
                insertDataTable.Rows.Add(dr);
                i++;
            }
            string Error = string.Empty;
            Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(insertDataTable);
        }

        public DataTable Data()
        {
            DataTable obj = new DataTable();
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("YEAR", typeof(int));
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("EDU_SYSTEM_ID");
            obj.Columns.Add("TOTAL_DROP_UP_BY_YEAR", typeof(int));
            obj.Columns.Add("STUDY_IN_ORIGINAL_SCHOOL_ON_FIRST_SEMISTER_OF_NEXT_YEAR", typeof(int));
            obj.Columns.Add("STUDY_IN_OTHER_SCHOOL_ON_FIRST_SEMISTER_OF_NEXT_YEAR", typeof(int));
            obj.Columns.Add("NOT_STUDY_ON_FIRST_SEMISTER_OF_NEXT_YEAR", typeof(int));
            obj.Columns.Add("STUDY_IN_ORIGINAL_SAME_SYSTEM", typeof(int));
            obj.Columns.Add("STUDY_IN_ORIGINAL_DIFF_SYSTEM", typeof(int));
            obj.Columns.Add("STUDY_IN_OTHER_SAME_SYSTEM", typeof(int));
            obj.Columns.Add("STUDY_IN_OTHER_DIFF_SYSTEM", typeof(int));
            //obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }
    }
}