using ImportExcel.Interface;
using ImportExcel.OpenDataInputModel.Student.MoePartTimeStudentAssistant;
using ImportExcel.OpenDataInputModel.Student.MoePartTimeStudentAssistant.Entity;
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
    public partial class FrmMoePartTimeStudentAssistantAvgSalary : BaseForm, InputDataAction<MoePartTimeStudentAssistant>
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
        public FrmMoePartTimeStudentAssistantAvgSalary()
        {
            InitializeComponent();
        }

        public FrmMoePartTimeStudentAssistantAvgSalary(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        public bool Check()
        {
            throw new NotImplementedException();
        }

        public void Execute(IEnumerable<MoePartTimeStudentAssistant> dataList)
        {
            dataList.ToList().ForEach(x => x.DataSource = DataSource);
            string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count() * 12*2*6);
            DataTable insertDataTable = Data();
            insertDataTable.TableName = "MOE_PART_TIME_STUDENT_ASSISTANT_AVG_SALARY";
            int i = 0;
            foreach (var data in dataList)
            {
                foreach (var avg in data.AvgSalaries)
                {
                    foreach(var salary in avg.Salaries)
                    {
                        DataRow dr = insertDataTable.NewRow();
                        dr["ASSISTANT_IMPLEMENTATION_KEY"] = key[i].Replace('[', ' ').Replace(']', ' ').Trim();
                        dr["ASSISTANT_IMPLEMENTATION_SERIAL_KEY"] = 1;
                        dr["YEAR"] = data.Year;
                        dr["DATA_SOURCE"] = data.DataSource;
                        dr["UNIVERSITY_KEY"] = data.UniversityKey;
                        dr["WORKING_MONTH"] = avg.WorkingMonth;
                        dr["ASSISTANT_TYPE"] = salary.AssistantType;
                        dr["SALARY_TYPE"] = salary.SalaryType;
                        dr["COUNT"] = salary.Count;
                        dr["HAVE_DATA"] = Public.YN.Y.ToString();
                        dr["ACTIVE"] = Public.YN.N.ToString();
                        dr["TRX_DATE"] = IPEntities.GetSysDateTime();
                        dr["TRX_USER_KEY"] = "Robot";
                        dr["TRX_USER_SERIAL_KEY"] = 1;
                        insertDataTable.Rows.Add(dr);
                        i++;
                    }
                }
            }
            string Error = string.Empty;
            Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(insertDataTable);
        }

        public bool Initial()
        {
            throw new NotImplementedException();
        }

        public DataTable Data()
        {
            DataTable obj = new DataTable();
            DataColumn dc = obj.Columns.Add("RptSeq", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("ASSISTANT_IMPLEMENTATION_KEY");
            obj.Columns.Add("ASSISTANT_IMPLEMENTATION_SERIAL_KEY", typeof(int));
            obj.Columns.Add("YEAR");
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("WORKING_MONTH");
            obj.Columns.Add("ASSISTANT_TYPE");
            obj.Columns.Add("SALARY_TYPE");
            obj.Columns.Add("COUNT", typeof(int));
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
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
                if (openFileDialog.FileName.Contains("統計處"))
                    DataSource = "STAT";
                if (openFileDialog.FileName.Contains("會計處"))
                    DataSource = "ACCOUNTING";
                if (openFileDialog.FileName.Contains("教育部"))
                    DataSource = "MOE";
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
            List<MoePartTimeStudentAssistant> requirementList = new List<MoePartTimeStudentAssistant>();
            while (rows.MoveNext())
            {
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                MoePartTimeStudentAssistant objRequirement = new MoePartTimeStudentAssistant();
                AvgSalary avgSalary = new AvgSalary();
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();
                    string headerValue = iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim();
                    if (headerValue.Equals("學年度"))
                        objRequirement.Year = cellValue;
                    if (headerValue.Equals("學校代碼"))
                    {
                        objRequirement.UniversityId = cellValue;
                        objRequirement.UniversityKey = Public.GetUniversityKey(objRequirement.UniversityId);
                    }
                    if (headerValue.Equals("學校名稱"))
                        objRequirement.UniversityName = cellValue;
                    if (headerValue.Equals("工作月數"))
                    {
                        avgSalary.UpdateWorkingMonth(cellValue);
                    }
                    if (headerValue.Equals("獎助生月支領金額人數月領3,000元以下"))
                    {
                        avgSalary.AddSalary(Salary.FromValue("獎助生", "3000", int.Parse(cellValue)));
                    }
                    if (headerValue.Equals("獎助生月支領金額人數月領3,001~6, 000元以下"))
                    {
                        avgSalary.AddSalary(Salary.FromValue("獎助生", "6000", int.Parse(cellValue)));
                    }
                    if (headerValue.Equals("獎助生月支領金額人數月領6,001~9, 000元以下"))
                    {
                        avgSalary.AddSalary(Salary.FromValue("獎助生", "9000", int.Parse(cellValue)));
                    }
                    if (headerValue.Equals("獎助生月支領金額人數月領9,001~基本工資一半以下"))
                    {
                        avgSalary.AddSalary(Salary.FromValue("獎助生", "9000-half", int.Parse(cellValue)));
                    }
                    if (headerValue.Equals("獎助生月支領金額人數月領基本工資一半以上~未達基本工資以下"))
                    {
                        avgSalary.AddSalary(Salary.FromValue("獎助生", "half-base", int.Parse(cellValue)));
                    }
                    if (headerValue.Equals("獎助生月支領金額人數月領基本工資以上"))
                    {
                        avgSalary.AddSalary(Salary.FromValue("獎助生", "base", int.Parse(cellValue)));
                    }
                    if (headerValue.Equals("勞僱型學生兼任助理月支領金額人數月領3,000元以下"))
                    {
                        avgSalary.AddSalary(Salary.FromValue("勞僱型學生兼任助理", "3000", int.Parse(cellValue)));
                    }
                    if (headerValue.Equals("勞僱型學生兼任助理月支領金額人數月領3,001~6, 000元以下"))
                    {
                        avgSalary.AddSalary(Salary.FromValue("勞僱型學生兼任助理", "6000", int.Parse(cellValue)));
                    }
                    if (headerValue.Equals("勞僱型學生兼任助理月支領金額人數月領6,001~9, 000元以下"))
                    {
                        avgSalary.AddSalary(Salary.FromValue("勞僱型學生兼任助理", "9000", int.Parse(cellValue)));
                    }
                    if (headerValue.Equals("勞僱型學生兼任助理月支領金額人數月領9,001~基本工資一半以下"))
                    {
                        avgSalary.AddSalary(Salary.FromValue("勞僱型學生兼任助理", "9000-half", int.Parse(cellValue)));
                    }
                    if (headerValue.Equals("勞僱型學生兼任助理月支領金額人數月領基本工資一半以上~未達基本工資以下"))
                    {
                        avgSalary.AddSalary(Salary.FromValue("勞僱型學生兼任助理", "half-base", int.Parse(cellValue)));
                    }
                    if (headerValue.Equals("勞僱型學生兼任助理月支領金額人數月領基本工資以上"))
                    {
                        avgSalary.AddSalary(Salary.FromValue("勞僱型學生兼任助理", "base", int.Parse(cellValue)));
                    }
                }
                objRequirement.AddAvgSalary(avgSalary);
                #endregion Cell填值
                requirementList.Add(objRequirement);
            }
            Execute(requirementList);
            return true;
        }
    }
}
