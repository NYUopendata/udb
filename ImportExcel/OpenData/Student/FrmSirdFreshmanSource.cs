using ImportExcel.Interface;
using ImportExcel.OpenDataInputModel.Student;
using IP_Web.DataAccess.Heip;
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
    public partial class FrmSirdFreshmanSource : BaseForm, InputDataAction<SirdFreshmanSourceStatistics>
    {
        private string FileName = string.Empty;
        public string DataSource = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmSirdFreshmanSource()
        {
            InitializeComponent();
        }

        public FrmSirdFreshmanSource(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        public bool Check()
        {
            return true;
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
            List<SirdFreshmanSourceStatistics> requirementList = new List<SirdFreshmanSourceStatistics>();
            while (rows.MoveNext())
            {
                //DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                SirdFreshmanSourceStatistics objRequirement = new SirdFreshmanSourceStatistics();
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();

                    //學年度 設立別 學校類別 學校名稱    學制班別(日間)    縣市別 區/ 鄉 / 鎮 / 市
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學年度"))
                        objRequirement.Year = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("設立別"))
                        objRequirement.BuildType = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學校類別"))
                        objRequirement.UniversityType = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學校代碼"))
                    {
                        objRequirement.UniversityId = cellValue;
                        objRequirement.UniversityKey = Public.GetUniversityKey(objRequirement.UniversityId);
                    }

                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學制代碼"))
                        objRequirement.SchoolSystem = Public.GetSchoolSystembyID(cellValue); ;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學制名稱"))
                        objRequirement.SchoolSystem = Public.GetSchoolSystembyName(cellValue);
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("縣市別"))
                        objRequirement.County = Public.GetCountID(cellValue.Trim());
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("縣市別代碼"))
                        objRequirement.County = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("區/鄉/鎮/市"))
                        objRequirement.AdministrativeDistrict = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("男"))
                    {
                        objRequirement.FreshmanList.Add(new Freshman { Gender = Public.Gender.Male.ToString(), Count = int.Parse(cellValue) });
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("女"))
                    {
                        objRequirement.FreshmanList.Add(new Freshman { Gender = Public.Gender.Female.ToString(), Count = int.Parse(cellValue) });
                        continue;
                    }
                }

                #endregion Cell填值

                requirementList.Add(objRequirement);
            }
            Execute(requirementList);
            return true;
        }

        public void Execute(IEnumerable<SirdFreshmanSourceStatistics> dataList)
        {
            string Mstkey = Public.GetRptMstKey(dataList.FirstOrDefault().Year, "1");
            dataList.ToList().ForEach(x => x.Period = Mstkey);
            dataList.ToList().ForEach(x => x.DataSource = DataSource);
            int dataRowCount = dataList.FirstOrDefault().FreshmanList.Count();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count() * dataRowCount);
            DataTable insertDataTable = Data();
            insertDataTable.TableName = "SIRD_FRESHMAN_SOURCE_STATISTICS";
            int i = 0;
            foreach (var data in dataList)
            {
                foreach (var item in data.FreshmanList)
                {
                    DataRow dr = insertDataTable.NewRow();
                    dr["FRESHMAN_SOURCE_KEY"] = key[i].Replace('[', ' ').Replace(']', ' ').Trim();
                    dr["FRESHMAN_SOURCE_SERIAL_KEY"] = 1;
                    dr["RPT_MST_KEY"] = data.Year;
                    dr["DATA_SOURCE"] = data.DataSource;
                    dr["UNIVERSITY_KEY"] = data.UniversityKey;
                    dr["SYSTEM_ID"] = data.SchoolSystem;
                    dr["GENDER"] = item.Gender;
                    dr["COUNTY_ID"] = data.County;
                    dr["AREA"] = data.AdministrativeDistrict;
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
            obj.Columns.Add("FRESHMAN_SOURCE_KEY");
            obj.Columns.Add("FRESHMAN_SOURCE_SERIAL_KEY", typeof(int));
            obj.Columns.Add("RPT_MST_KEY");
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("SYSTEM_ID");
            obj.Columns.Add("GENDER");
            obj.Columns.Add("COUNTY_ID");
            obj.Columns.Add("AREA");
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