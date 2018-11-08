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
    public partial class FrmSirdStudentOutSideSchoolTraining : BaseForm, InputDataAction<SirdStudentOutSideSchoolTraining>
    {
        private string FileName = string.Empty;
        public string DataSource = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmSirdStudentOutSideSchoolTraining()
        {
            InitializeComponent();
        }

        public FrmSirdStudentOutSideSchoolTraining(string strGet)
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
            List<SirdStudentOutSideSchoolTraining> requirementList = new List<SirdStudentOutSideSchoolTraining>();
            while (rows.MoveNext())
            {
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                SirdStudentOutSideSchoolTraining objRequirement = new SirdStudentOutSideSchoolTraining();
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();

                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學年度"))
                        objRequirement.Year = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學校代碼"))
                    {
                        objRequirement.UniversityId = cellValue;
                        objRequirement.UniversityKey = Public.GetUniversityKey(objRequirement.UniversityId);
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學系代碼"))
                        objRequirement.IscedId = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學系名稱"))
                        objRequirement.DepartmentName = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學制代碼"))
                        objRequirement.SchoolSystem = Public.GetSchoolSystembyID(cellValue); ;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學制名稱"))
                        objRequirement.SchoolSystem = Public.GetSchoolSystembyName(cellValue);
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("必修"))
                        objRequirement.TrainingCredit = string.Format("必修：{0}", cellValue);
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("選修"))
                        objRequirement.TrainingCredit += " " + string.Format("選修：{0}", cellValue);

                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("實習屬性"))
                        objRequirement.TrainingCredit = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("實習場所"))
                        objRequirement.TrainingArea = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("國別代碼"))
                        objRequirement.Nation = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("實習時間"))
                        objRequirement.TrainingPeriod = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("人數(次)"))
                        objRequirement.Count = int.Parse(cellValue.Trim());
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("總時數"))
                        objRequirement.Hour = decimal.Parse(cellValue.Trim());
                }

                #endregion Cell填值

                requirementList.Add(objRequirement);
            }
            Execute(requirementList);
            return true;
        }

        public void Execute(IEnumerable<SirdStudentOutSideSchoolTraining> dataList)
        {
            dataList.ToList().ForEach(x => x.DataSource = DataSource);
            string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count());
            DataTable insertDataTable = Data();
            insertDataTable.TableName = "SIRD_STUDENT_OUTSIDE_SCHOOL_TRAINING";
            int i = 0;
            foreach (var data in dataList)
            {
                DataRow dr = insertDataTable.NewRow();
                dr["TRAINING_KEY"] = key[i].Replace('[', ' ').Replace(']', ' ').Trim();
                dr["TRAINING_SERIAL_KEY"] = 1;
                dr["DATA_SOURCE"] = data.DataSource;
                dr["YEAR"] = data.Year;
                dr["UNIVERSITY_KEY"] = data.UniversityKey;
                dr["ISCED_ID"] = data.IscedId;
                dr["DEPARTMENT_NAME"] = data.DepartmentName;
                dr["SYSTEM_ID"] = data.SchoolSystem;
                dr["NATION"] = data.Nation;
                dr["TRAINING_CREDIT"] = data.TrainingCredit;
                dr["TRAINING_AREA"] = data.TrainingArea;
                dr["TRAINING_PERIOD"] = data.TrainingPeriod;
                dr["HOUR"] = data.Hour;
                dr["COUNT"] = data.Count;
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
            obj.Columns.Add("TRAINING_KEY");
            obj.Columns.Add("TRAINING_SERIAL_KEY", typeof(int));
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("YEAR", typeof(int));
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("ISCED_ID");
            obj.Columns.Add("DEPARTMENT_NAME");
            obj.Columns.Add("SYSTEM_ID");
            obj.Columns.Add("NATION");
            obj.Columns.Add("TRAINING_CREDIT");
            obj.Columns.Add("TRAINING_AREA");
            obj.Columns.Add("TRAINING_PERIOD");
            obj.Columns.Add("HOUR", typeof(decimal));
            obj.Columns.Add("COUNT", typeof(int));
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }
    }
}