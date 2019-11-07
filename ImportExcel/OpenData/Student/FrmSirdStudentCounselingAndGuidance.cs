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
    public partial class FrmSirdStudentCounselingAndGuidance : BaseForm, InputDataAction<SirdStudentCounselingAndGuidanceImportModel>
    {
        private string FileName = string.Empty;
        public string DataSource = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmSirdStudentCounselingAndGuidance()
        {
            InitializeComponent();
        }

        public FrmSirdStudentCounselingAndGuidance(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        public bool Check()
        {
            throw new NotImplementedException();
        }

        public void Execute(IEnumerable<SirdStudentCounselingAndGuidanceImportModel> dataList)
        {
            var periods = dataList.Select(x => new { x.Year, x.Semester }).Distinct().ToList();
            foreach (var period in periods)
            {
                string Mstkey = Public.GetRptMstKey(period.Year, period.Semester);
                dataList.Where(x => x.Year.Equals(period.Year) && x.Semester.Equals(period.Semester)).ToList().ForEach(x => x.Period = Mstkey);
            }
            dataList.ToList().ForEach(x => x.DataSource = DataSource);
            int dataRowCount = dataList.FirstOrDefault().CounselingItems.Count();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count() * dataRowCount);
            DataTable insertDataTable = Data();
            insertDataTable.TableName = "SIRD_STUDENT_COUNSELING_AND_GUIDANCE	";
            int i = 0;
            foreach (var data in dataList)
            {
                foreach (var item in data.CounselingItems)
                {
                    DataRow dr = insertDataTable.NewRow();
                    dr["STUDENT_COUNSELING_KEY"] = key[i].Replace('[', ' ').Replace(']', ' ').Trim();
                    dr["STUDENT_COUNSELING_SERIAL_KEY"] = 1;
                    dr["RPT_MST_KEY"] = data.Period;
                    dr["DATA_SOURCE"] = data.DataSource;
                    dr["UNIVERSITY_KEY"] = data.UniversityKey;
                    dr["GUIDANCE_ITEM"] = item.ItemName ?? "-";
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
            obj.Columns.Add("STUDENT_COUNSELING_KEY");
            obj.Columns.Add("STUDENT_COUNSELING_SERIAL_KEY", typeof(int));
            obj.Columns.Add("RPT_MST_KEY");
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("GUIDANCE_ITEM");
            obj.Columns.Add("COUNT", typeof(int));
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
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
            List<SirdStudentCounselingAndGuidanceImportModel> requirementList = new List<SirdStudentCounselingAndGuidanceImportModel>();
            while (rows.MoveNext())
            {
                //DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                SirdStudentCounselingAndGuidanceImportModel objRequirement = new SirdStudentCounselingAndGuidanceImportModel();
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學年度"))
                        objRequirement.Year = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學期"))
                    {
                        switch (cellValue)
                        {
                            case "上":
                                objRequirement.Semester = "1";
                                break;

                            case "下":
                                objRequirement.Semester = "2";
                                break;

                            default:
                                objRequirement.Semester = cellValue;
                                break;
                        }
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("設立別"))
                        objRequirement.BuildType = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學校類別"))
                        objRequirement.UniversityType = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學校代碼"))
                    {
                        objRequirement.UniversityId = cellValue;
                        objRequirement.UniversityKey = Public.GetUniversityKey(objRequirement.UniversityId);
                    }
                    //個別諮商人次 個別諮商人數  團體輔導人次 團體輔導場次  班級輔導人次 班級輔導場次

                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("個別諮商人次"))
                        objRequirement.CounselingItems.Add(new CounselingItem { ItemName = "IndividualConsultationPersonTime", Count = int.Parse(cellValue) });
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("個別諮商人數"))
                        objRequirement.CounselingItems.Add(new CounselingItem { ItemName = "IndividualConsultationPerson", Count = int.Parse(cellValue) });
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("團體輔導人次"))
                        objRequirement.CounselingItems.Add(new CounselingItem { ItemName = "GroupCounselingPersonTime", Count = int.Parse(cellValue) });
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("團體輔導場次"))
                        objRequirement.CounselingItems.Add(new CounselingItem { ItemName = "GroupCounselingSessionTime", Count = int.Parse(cellValue) });
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("班級輔導人次"))
                        objRequirement.CounselingItems.Add(new CounselingItem { ItemName = "ClassCounselingPersonTime", Count = int.Parse(cellValue) });
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("班級輔導場次"))
                        objRequirement.CounselingItems.Add(new CounselingItem { ItemName = "ClassCounselingSessionTime", Count = int.Parse(cellValue) });
                }

                #endregion Cell填值

                requirementList.Add(objRequirement);
            }
            Execute(requirementList);
            return true;
        }
    }
}