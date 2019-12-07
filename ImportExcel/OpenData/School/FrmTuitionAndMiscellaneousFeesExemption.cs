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
    public partial class FrmTuitionAndMiscellaneousFeesExemption : BaseForm, InputDataAction<TuitionAndMiscellaneousFeesExemption>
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

        public FrmTuitionAndMiscellaneousFeesExemption()
        {
            InitializeComponent();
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
                YearType = "MOE";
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
            List<TuitionAndMiscellaneousFeesExemption> requirementList = new List<TuitionAndMiscellaneousFeesExemption>();
            while (rows.MoveNext())
            {
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                TuitionAndMiscellaneousFeesExemption objRequirement = new TuitionAndMiscellaneousFeesExemption();
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學年度"))
                        objRequirement.Year = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學期"))
                        objRequirement.Semester = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學校代碼"))
                    {
                        objRequirement.UniversityId = cellValue;
                        objRequirement.UniversityKey = Public.GetUniversityKey(objRequirement.UniversityId);
                    }
                    //低收入戶學生人數
                    //中低收入戶學生人數
                    //身心障礙學生及身心障礙人士子女人數
                    //特殊境遇家庭之子女人數
                    //原住民學生人數

                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("低收入戶學生人數"))
                    {
                        objRequirement.ExemptionKindList.Add(new ExemptionKind { Kind = "Low-Income", Count = int.Parse(cellValue) });
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("中低收入戶學生人數"))
                    {
                        objRequirement.ExemptionKindList.Add(new ExemptionKind { Kind = "Middle-low-Income", Count = int.Parse(cellValue) });
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("身心障礙學生及身心障礙人士子女人數"))
                    {
                        objRequirement.ExemptionKindList.Add(new ExemptionKind { Kind = "Disability", Count = int.Parse(cellValue) });
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("特殊境遇家庭之子女人數"))
                    {
                        objRequirement.ExemptionKindList.Add(new ExemptionKind { Kind = "SpecialSituation", Count = int.Parse(cellValue) });
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("原住民學生人數"))
                    {
                        objRequirement.ExemptionKindList.Add(new ExemptionKind { Kind = "Native", Count = int.Parse(cellValue) });
                        continue;
                    }
                }

                #endregion Cell填值

                requirementList.Add(objRequirement);
            }
            Execute(requirementList);
            return true;
        }

        public void Execute(IEnumerable<TuitionAndMiscellaneousFeesExemption> dataList)
        {
            var periods = dataList.Select(x => new { Year = x.Year, Semester = x.Semester }).Distinct().ToList();
            foreach (var period in periods)
            {
                string Mstkey = Public.GetRptMstKey(period.Year, period.Semester);
                dataList.Where(x => x.Year.Equals(period.Year) && x.Semester.Equals(period.Semester)).ToList().ForEach(x => x.PeriodKey = Mstkey);
            }
            dataList.ToList().ForEach(x => x.DataSource = DataSource);
            List<string> lstsql = new List<string>();
            int dataRowCount = dataList.FirstOrDefault().ExemptionKindList.Count();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count() * dataRowCount);
            int i = 0;
            DataTable insertDataTable = Data();
            insertDataTable.TableName = "MOE_TUITION_AND_MISCELLANEOUS_FEES_EXEMPTION";
            foreach (var data in dataList)
            {
                foreach (var item in data.ExemptionKindList)
                {
                    DataRow dr = insertDataTable.NewRow();
                    dr["FEES_EXEMPTION_KEY"] = key[i].Trim();
                    dr["FEES_EXEMPTION_SERIAL_KEY"] = 1;
                    dr["RPT_MST_KEY"] = data.PeriodKey;
                    dr["DATA_SOURCE"] = data.DataSource;
                    dr["UNIVERSITY_KEY"] = data.UniversityKey;
                    dr["KIND"] = item.Kind;
                    dr["COUNT"] = item.Count;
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
            obj.Columns.Add("FEES_EXEMPTION_KEY");
            obj.Columns.Add("FEES_EXEMPTION_SERIAL_KEY", typeof(int));
            obj.Columns.Add("RPT_MST_KEY");
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("KIND");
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