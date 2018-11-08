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
    public partial class FrmSirdUniversityRegularResearchers : BaseForm, InputDataAction<SirdUniversityRegularResearchers>
    {
        private string FileName = string.Empty;
        public string DataSource = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmSirdUniversityRegularResearchers()
        {
            InitializeComponent();
        }

        public FrmSirdUniversityRegularResearchers(string strGet)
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
            List<SirdUniversityRegularResearchers> requirementList = new List<SirdUniversityRegularResearchers>();
            while (rows.MoveNext())
            {
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                SirdUniversityRegularResearchers objRequirement = new SirdUniversityRegularResearchers();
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
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("國別代碼"))
                        objRequirement.NationArea = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("研究員"))
                    {
                        objRequirement.RegularResearcherList.Add(new RegularResearcher
                        { Level = "1", Count = int.Parse(cellValue) });
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("副研究員"))
                    {
                        objRequirement.RegularResearcherList.Add(new RegularResearcher
                        { Level = "2", Count = int.Parse(cellValue) });
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("助理研究員"))
                    {
                        objRequirement.RegularResearcherList.Add(new RegularResearcher
                        { Level = "3", Count = int.Parse(cellValue) });
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("研究助理"))
                    {
                        objRequirement.RegularResearcherList.Add(new RegularResearcher
                        { Level = "4", Count = int.Parse(cellValue) });
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("博士後研究人員數"))
                    {
                        objRequirement.RegularResearcherList.Add(new RegularResearcher
                        { Level = "5", Count = int.Parse(cellValue) });
                    }
                }

                #endregion Cell填值

                requirementList.Add(objRequirement);
            }
            Execute(requirementList);
            return true;
        }

        public void Execute(IEnumerable<SirdUniversityRegularResearchers> dataList)
        {
            string Mstkey = Public.GetRptMstKey(dataList.FirstOrDefault().Year, dataList.FirstOrDefault().Semester);
            dataList.ToList().ForEach(x => x.Period = Mstkey);
            dataList.ToList().ForEach(x => x.DataSource = DataSource);
            int dataRowCount = dataList.FirstOrDefault().RegularResearcherList.Count();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count() * dataRowCount);
            DataTable insertDataTable = Data();
            insertDataTable.TableName = "SIRD_REGULAR_RESEARCHERS_STATISTICS";
            int i = 0;
            foreach (var data in dataList)
            {
                foreach (var item in data.RegularResearcherList)
                {
                    DataRow dr = insertDataTable.NewRow();
                    dr["REGULAR_RESEARCHERS_KEY"] = key[i].Replace('[', ' ').Replace(']', ' ').Trim();
                    dr["REGULAR_RESEARCHERS_SERIAL_KEY"] = 1;
                    dr["DATA_SOURCE"] = data.DataSource;
                    dr["RPT_MST_KEY"] = data.Period;
                    dr["UNIVERSITY_KEY"] = data.UniversityKey;
                    dr["ISCED_ID"] = "-";
                    dr["DEPARTMENT_NAME"] = "-";
                    dr["RESEARCH_LEVEL"] = item.Level;
                    dr["IS_PAY"] = "-";
                    dr["GENDER"] = "-";
                    dr["NATION"] = data.NationArea;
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
            obj.Columns.Add("REGULAR_RESEARCHERS_KEY");
            obj.Columns.Add("REGULAR_RESEARCHERS_SERIAL_KEY", typeof(int));
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("RPT_MST_KEY");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("ISCED_ID");
            obj.Columns.Add("DEPARTMENT_NAME");
            obj.Columns.Add("RESEARCH_LEVEL");
            obj.Columns.Add("IS_PAY");
            obj.Columns.Add("GENDER");
            obj.Columns.Add("NATION");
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