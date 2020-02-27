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
    public partial class FrmStudbStudentStatistics : BaseForm, InputDataAction<StudbStudentStatistics>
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

        public FrmStudbStudentStatistics()
        {
            InitializeComponent();
        }

        public FrmStudbStudentStatistics(string strGet)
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
            List<StudbStudentStatistics> requirementList = new List<StudbStudentStatistics>();
            while (rows.MoveNext())
            {
                //DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                StudbStudentStatistics objRequirement = new StudbStudentStatistics();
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

        public void StatImportFormatby108(string headerValue, string cellValue, ref StudbStudentStatistics objRequirement)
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
            if (headerValue.Trim() == "博士班")
            {
                objRequirement.DetailInfos.Add(new DetailInfo() { EdySystemId = "D", Count = int.Parse(cellValue.ToString()) });
            }
            if (headerValue.Trim() == "碩士班(日間)")
            {
                objRequirement.DetailInfos.Add(new DetailInfo() { EdySystemId = "MR", Count = int.Parse(cellValue.ToString()) });
            }
            if (headerValue.Trim() == "碩士在職專班")
            {
                objRequirement.DetailInfos.Add(new DetailInfo() { EdySystemId = "MT", Count = int.Parse(cellValue.ToString()) });
            }
            if (headerValue.Trim() == "學士班(日間)")
            {
                objRequirement.DetailInfos.Add(new DetailInfo() { EdySystemId = "4R", Count = int.Parse(cellValue.ToString()) });
            }
            if (headerValue.Trim() == "學士班(進修)")
            {
                objRequirement.DetailInfos.Add(new DetailInfo() { EdySystemId = "4T", Count = int.Parse(cellValue.ToString()) });
            }
            if (headerValue.Trim() == "二專(日間)")
            {
                objRequirement.DetailInfos.Add(new DetailInfo() { EdySystemId = "2R", Count = int.Parse(cellValue.ToString()) });
            }
            if (headerValue.Trim() == "二專(進修)")
            {
                objRequirement.DetailInfos.Add(new DetailInfo() { EdySystemId = "2T", Count = int.Parse(cellValue.ToString()) });
            }
            if (headerValue.Trim() == "五專")
            {
                objRequirement.DetailInfos.Add(new DetailInfo() { EdySystemId = "5", Count = int.Parse(cellValue.ToString()) });
            }
        }

        public void Execute(IEnumerable<StudbStudentStatistics> dataList)
        {
            dataList.ToList().ForEach(x => x.DataSource = DataSource);
            List<string> lstsql = new List<string>();
            int i = 0;
            DataTable insertDataTable = Data();
            int dataRowCount = dataList.FirstOrDefault().DetailInfos.Count();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count() * dataRowCount);
            insertDataTable.TableName = "STUDB_STUDENT_STATISTICS";
            foreach (var data in dataList)
            {
                foreach (var detail in data.DetailInfos)
                {
                    DataRow dr = insertDataTable.NewRow();
                    dr["STUDB_STUDENT_KEY"] = key[i].Replace('[', ' ').Replace(']', ' ').Trim();
                    dr["STUDB_STUDENT_SERIAL_KEY"] = 1;
                    dr["YEAR"] = data.Year;
                    dr["DATA_SOURCE"] = data.DataSource;
                    dr["UNIVERSITY_KEY"] = data.UniversityKey;
                    dr["EDU_SYSTEM_ID"] = detail.EdySystemId;
                    dr["COUNT"] = detail.Count;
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
            obj.Columns.Add("STUDB_STUDENT_KEY");
            obj.Columns.Add("STUDB_STUDENT_SERIAL_KEY", typeof(int));
            obj.Columns.Add("YEAR", typeof(int));
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("EDU_SYSTEM_ID");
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