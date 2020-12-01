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
    public partial class FrmMoeNonRegularTeacherAvgSalary : BaseForm, InputDataAction<MoeNonRegularTeacherAvgSalary>
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public string DataSource = string.Empty;
        public string StudentStatus = string.Empty;
        public string FileName = string.Empty;
        public string YearType = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmMoeNonRegularTeacherAvgSalary()
        {
            InitializeComponent();
        }

        public FrmMoeNonRegularTeacherAvgSalary(string strGet)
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
            if (FileName.Contains("會計處"))
                DataSource = "ACCOUNTING";
            if (FileName.Contains("教育部"))
                DataSource = "MOE";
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
            List<MoeNonRegularTeacherAvgSalary> requirementList = new List<MoeNonRegularTeacherAvgSalary>();
            while (rows.MoveNext())
            {
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                MoeNonRegularTeacherAvgSalary objRequirement = new MoeNonRegularTeacherAvgSalary();
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學年度"))
                        objRequirement.YEAR = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學期"))
                        objRequirement.SEMESTER = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學校代碼"))
                    {
                        objRequirement.UNIVERSITY_ID = cellValue.PadLeft(4, '0');
                        objRequirement.UNIVERSITY_KEY = Public.GetUniversityKey(objRequirement.UNIVERSITY_ID);
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("編制內/外"))
                        objRequirement.OFFICIAL_POST = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("教師類別"))
                    {
                        switch (cellValue)
                        {
                            case "專案教學人員":
                                objRequirement.TEACHER_KIND = "ProjectTeachingStaff";
                                break;

                            case "專業技術人員":
                                objRequirement.TEACHER_KIND = "ProjectTechStaff";
                                break;

                            case "專業技術教師":
                                objRequirement.TEACHER_KIND = "ProjectTechTeacher";
                                break;

                            default:
                                objRequirement.TEACHER_KIND = cellValue;
                                break;
                        }
                    }

                    //教師類別
                    //編制外專任教授平均支給數額   編制外專任教授與公立學校支給數額相較之比率
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("專任教授平均支給數額"))
                    {
                        if (decimal.TryParse(cellValue, out decimal Salary))
                            objRequirement.AvgSalaryInfoList.Add(new AvgSalaryInfo { CONTRACT_RANK = "PROF", AVG_SALARY = Math.Round(Salary, 0, MidpointRounding.AwayFromZero).ToString("#,0") });
                        else
                            objRequirement.AvgSalaryInfoList.Add(new AvgSalaryInfo { CONTRACT_RANK = "PROF", AVG_SALARY = cellValue });
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("專任教授與公立學校支給數額相較之比率"))
                    {
                        if (objRequirement.AvgSalaryInfoList.Any(x => x.CONTRACT_RANK.Equals("PROF")))
                        {
                            if (decimal.TryParse(cellValue, out decimal SalaryRatio))
                                objRequirement.AvgSalaryInfoList.Where(x => x.CONTRACT_RANK.Equals("PROF")).SingleOrDefault().AVG_RATIO = (Math.Round(SalaryRatio * 100, 2, MidpointRounding.AwayFromZero)).ToString();
                            else
                                objRequirement.AvgSalaryInfoList.Where(x => x.CONTRACT_RANK.Equals("PROF")).SingleOrDefault().AVG_RATIO = cellValue;
                        }
                        continue;
                    }
                    //編制外專任副教授平均支給數額  編制外專任副教授與公立學校支給數額相較之比率
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("專任副教授平均支給數額"))
                    {
                        if (decimal.TryParse(cellValue, out decimal Salary))
                            objRequirement.AvgSalaryInfoList.Add(new AvgSalaryInfo { CONTRACT_RANK = "AP", AVG_SALARY = Math.Round(Salary, 0, MidpointRounding.AwayFromZero).ToString("#,0") });
                        else
                            objRequirement.AvgSalaryInfoList.Add(new AvgSalaryInfo { CONTRACT_RANK = "AP", AVG_SALARY = cellValue });
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("專任副教授與公立學校支給數額相較之比率"))
                    {
                        if (objRequirement.AvgSalaryInfoList.Any(x => x.CONTRACT_RANK.Equals("AP")))
                        {
                            if (decimal.TryParse(cellValue, out decimal SalaryRatio))
                                objRequirement.AvgSalaryInfoList.Where(x => x.CONTRACT_RANK.Equals("AP")).SingleOrDefault().AVG_RATIO = (Math.Round(SalaryRatio * 100, 2, MidpointRounding.AwayFromZero)).ToString();
                            else
                                objRequirement.AvgSalaryInfoList.Where(x => x.CONTRACT_RANK.Equals("AP")).SingleOrDefault().AVG_RATIO = cellValue;
                        }
                        continue;
                    }
                    //編制外專任助理教授平均支給數額 編制外專任助理教授與公立學校支給數額相較之比率
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("專任助理教授平均支給數額"))
                    {
                        if (decimal.TryParse(cellValue, out decimal Salary))
                            objRequirement.AvgSalaryInfoList.Add(new AvgSalaryInfo { CONTRACT_RANK = "ASST_PROF", AVG_SALARY = Math.Round(Salary, 0, MidpointRounding.AwayFromZero).ToString("#,0") });
                        else
                            objRequirement.AvgSalaryInfoList.Add(new AvgSalaryInfo { CONTRACT_RANK = "ASST_PROF", AVG_SALARY = cellValue });
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("專任助理教授與公立學校支給數額相較之比率"))
                    {
                        if (objRequirement.AvgSalaryInfoList.Any(x => x.CONTRACT_RANK.Equals("ASST_PROF")))
                        {
                            if (decimal.TryParse(cellValue, out decimal SalaryRatio))
                                objRequirement.AvgSalaryInfoList.Where(x => x.CONTRACT_RANK.Equals("ASST_PROF")).SingleOrDefault().AVG_RATIO = (Math.Round(SalaryRatio * 100, 2, MidpointRounding.AwayFromZero)).ToString();
                            else
                                objRequirement.AvgSalaryInfoList.Where(x => x.CONTRACT_RANK.Equals("ASST_PROF")).SingleOrDefault().AVG_RATIO = cellValue;
                        }
                        continue;
                    }
                    //編制外專任講師平均支給數額   編制外專任講師與公立學校支給數額相較之比率
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("專任講師平均支給數額"))
                    {
                        if (decimal.TryParse(cellValue, out decimal Salary))
                            objRequirement.AvgSalaryInfoList.Add(new AvgSalaryInfo { CONTRACT_RANK = "INSTRUCTOR", AVG_SALARY = Math.Round(Salary, 0, MidpointRounding.AwayFromZero).ToString("#,0") });
                        else
                            objRequirement.AvgSalaryInfoList.Add(new AvgSalaryInfo { CONTRACT_RANK = "INSTRUCTOR", AVG_SALARY = cellValue });
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("專任講師與公立學校支給數額相較之比率"))
                    {
                        if (objRequirement.AvgSalaryInfoList.Any(x => x.CONTRACT_RANK.Equals("INSTRUCTOR")))
                        {
                            if (decimal.TryParse(cellValue, out decimal SalaryRatio))
                                objRequirement.AvgSalaryInfoList.Where(x => x.CONTRACT_RANK.Equals("INSTRUCTOR")).SingleOrDefault().AVG_RATIO = (Math.Round(SalaryRatio * 100, 2, MidpointRounding.AwayFromZero)).ToString();
                            else
                                objRequirement.AvgSalaryInfoList.Where(x => x.CONTRACT_RANK.Equals("INSTRUCTOR")).SingleOrDefault().AVG_RATIO = cellValue;
                        }
                        continue;
                    }
                }

                #endregion Cell填值

                requirementList.Add(objRequirement);
            }
            Execute(requirementList);
            return true;
        }

        public void Execute(IEnumerable<MoeNonRegularTeacherAvgSalary> dataList)
        {
            dataList.ToList().ForEach(x => x.DATA_SOURCE = DataSource);
            int dataRowCount = dataList.FirstOrDefault().AvgSalaryInfoList.Count();
            List<string> lstsql = new List<string>();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count() * dataRowCount);
            int i = 0;
            DataTable insertDataTable = Data();
            insertDataTable.TableName = "MOE_TEACHER_AVG_SALARY";
            foreach (var data in dataList)
            {
                foreach (var item in data.AvgSalaryInfoList)
                {
                    DataRow dr = insertDataTable.NewRow();
                    dr["NON_REGULAR_AVG_SALARY_KEY"] = key[i].Trim();
                    dr["NON_REGULAR_AVG_SALARY_SERIAL_KEY"] = 1;
                    dr["YEAR"] = data.YEAR;
                    dr["DATA_SOURCE"] = data.DATA_SOURCE;
                    dr["UNIVERSITY_KEY"] = data.UNIVERSITY_KEY;
                    dr["OFFICIAL_POST"] = data.OFFICIAL_POST;
                    dr["TEACHER_KIND"] = data.TEACHER_KIND;
                    dr["CONTRACT_RANK"] = item.CONTRACT_RANK;
                    dr["AVG_SALARY"] = item.AVG_SALARY;
                    dr["AVG_RATIO"] = item.AVG_RATIO;
                    dr["HAVE_DATA"] = Public.YN.Y.ToString();
                    dr["ACTIVE"] = Public.YN.N.ToString();
                    dr["TRX_DATE"] = IPEntities.GetSysDateTime();
                    dr["TRX_USER_KEY"] = "Robot";
                    dr["TRX_USER_SERIAL_KEY"] = 1;
                    insertDataTable.Rows.Add(dr);
                    i++;
                }
            }
            string Error = string.Empty;
            Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(insertDataTable);
        }

        public DataTable Data()
        {
            DataTable obj = new DataTable();
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("NON_REGULAR_AVG_SALARY_KEY");
            obj.Columns.Add("NON_REGULAR_AVG_SALARY_SERIAL_KEY", typeof(int));
            obj.Columns.Add("YEAR", typeof(int));
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("OFFICIAL_POST");
            obj.Columns.Add("TEACHER_KIND");
            obj.Columns.Add("CONTRACT_RANK");
            obj.Columns.Add("AVG_SALARY");
            obj.Columns.Add("AVG_RATIO");
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }
    }
}