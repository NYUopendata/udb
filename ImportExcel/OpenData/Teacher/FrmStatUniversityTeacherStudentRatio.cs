using ImportExcel.Interface;
using ImportExcel.OpenDataInputModel.Teacher;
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

namespace ImportExcel.OpenData.Teacher
{
    public partial class FrmStatUniversityTeacherStudentRatio : BaseForm, InputDataAction<StatUniversityTeacherStudentRatio>
    {
        private string FileName = string.Empty;
        public string DataSource = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmStatUniversityTeacherStudentRatio()
        {
            InitializeComponent();
        }

        public FrmStatUniversityTeacherStudentRatio(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        public bool Initial()
        {
            if (FileName.Contains("高教"))
                DataSource = "HEDB";
            if (FileName.Contains("技專"))
                DataSource = "TVEDB";
            if (FileName.Contains("統計處"))
                DataSource = "STAT";
            return true;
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
                FileName = openFileDialog.FileName;
                Initial();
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
            List<StatUniversityTeacherStudentRatio> requirementList = new List<StatUniversityTeacherStudentRatio>();
            while (rows.MoveNext())
            {
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                StatUniversityTeacherStudentRatio objRequirement = new StatUniversityTeacherStudentRatio();
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();

                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學年度"))
                        objRequirement.Year = int.Parse(cellValue);
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學校代碼"))
                    {
                        objRequirement.UniversityId = cellValue;
                        objRequirement.UniversityKey = Public.GetUniversityKey(objRequirement.UniversityId);
                    }

                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("日間學生數"))
                        objRequirement.StudentCount = int.Parse(cellValue);
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("日間專任教師(含助教)"))
                        objRequirement.TeacherCount = int.Parse(cellValue);
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("日間生師比"))
                        objRequirement.Ratio = Math.Round(decimal.Parse(cellValue), 2,MidpointRounding.AwayFromZero);
                }

                #endregion Cell填值

                requirementList.Add(objRequirement);
            }
            Execute(requirementList);
            return true;
        }

        public void Execute(IEnumerable<StatUniversityTeacherStudentRatio> dataList)
        {
            DataSource = "STAT";
            dataList.ToList().ForEach(x => x.DataSource = DataSource);
            string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count());
            DataTable insertDataTable = Data();
            insertDataTable.TableName = "STAT_UNIVERSITY_TEACHER_STUDENT_RATIO";
            int i = 0;
            foreach (var data in dataList)
            {
                DataRow dr = insertDataTable.NewRow();
                dr["TEACHER_STUDENT_RATIO_KEY"] = key[i].Replace('[', ' ').Replace(']', ' ').Trim();
                dr["TEACHER_STUDENT_RATIO_SERIAL_KEY"] = 1;
                dr["DATA_SOURCE"] = data.DataSource;
                dr["YEAR"] = data.Year;
                dr["UNIVERSITY_KEY"] = data.UniversityKey;
                dr["STUDENT_COUNT"] = data.StudentCount;
                dr["TEACHER_COUNT"] = data.TeacherCount;
                dr["RATIO"] = data.Ratio;
                dr["HAVE_DATA"] = Public.YN.Y.ToString();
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
            obj.Columns.Add("TEACHER_STUDENT_RATIO_KEY");
            obj.Columns.Add("TEACHER_STUDENT_RATIO_SERIAL_KEY", typeof(int));
            obj.Columns.Add("YEAR", typeof(int));
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("STUDENT_COUNT", typeof(int));
            obj.Columns.Add("TEACHER_COUNT", typeof(int));
            obj.Columns.Add("RATIO", typeof(decimal));
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }
    }
}