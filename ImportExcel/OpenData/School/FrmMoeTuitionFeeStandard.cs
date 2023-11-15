using ImportExcel.Interface;
using ImportExcel.OpenDataInputModel;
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

namespace ImportExcel.OpenData
{
    public partial class FrmMoeTuitionFeeStandard : BaseForm, InputDataAction<MOE_TUITION_FEE_STANDARD>
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        private string FileName = string.Empty;
        public string DataSource = string.Empty;
        public string Regular = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        XSSFWorkbook workbook;
        ISheet ISheet;

        public FrmMoeTuitionFeeStandard()
        {
            InitializeComponent();
        }

        public FrmMoeTuitionFeeStandard(string strGet)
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
            if (FileName.Contains("教育部"))
                DataSource = "MOE";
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
            List<MOE_TUITION_FEE_STANDARD> requirementList = new List<MOE_TUITION_FEE_STANDARD>();
            while (rows.MoveNext())
            {
                //DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                MOE_TUITION_FEE_STANDARD objRequirement = new MOE_TUITION_FEE_STANDARD();
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學年度"))
                        objRequirement.YEAR = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學校代碼"))
                    {
                        objRequirement.UNIVERSITY_ID = cellValue;
                        objRequirement.UNIVERSITY_KEY = Public.GetUniversityKey(objRequirement.UNIVERSITY_ID);
                    }
                    // 日間學制學士班學雜費收費基準醫學系: DB1
                    // 日間學制學士班學雜費收費基準牙醫學系:DB2
                    // 日間學制學士班學雜費收費基準醫學院:DB3
                    // 日間學制學士班學雜費收費基準工學院:DB4
                    // 日間學制學士班學雜費收費基準理農學院:DB5
                    // 日間學制學士班學雜費收費基準商學院:DB6
                    // 日間學制學士班學雜費收費基準文法學院:DB7
                    // 日間學制學士班學雜費收費基準其他:DB8
                    //日間學制副學士班學雜費收費基準(五專後2年、二專)工業類: D21
                    //日間學制副學士班學雜費收費基準(五專後2年、二專)商管類: D22
                    //日間學制副學士班學雜費收費基準(五專後2年、二專)醫護類: D23
                    //日間學制副學士班學雜費收費基準(五專後2年、二專)其他: D24
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("日間學制學士班學雜費收費基準醫學系"))
                    {
                        objRequirement.ClassificationList.Add(new Classification { CLASSIFICATION = "DB1", FEE = cellValue });
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("日間學制學士班學雜費收費基準牙醫學系"))
                    {
                        objRequirement.ClassificationList.Add(new Classification { CLASSIFICATION = "DB2", FEE = cellValue });
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("日間學制學士班學雜費收費基準醫學院"))
                    {
                        objRequirement.ClassificationList.Add(new Classification { CLASSIFICATION = "DB3", FEE = cellValue });
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("日間學制學士班學雜費收費基準工學院"))
                    {
                        objRequirement.ClassificationList.Add(new Classification { CLASSIFICATION = "DB4", FEE = cellValue });
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("日間學制學士班學雜費收費基準理農學院"))
                    {
                        objRequirement.ClassificationList.Add(new Classification { CLASSIFICATION = "DB5", FEE = cellValue});
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("日間學制學士班學雜費收費基準商學院"))
                    {
                        objRequirement.ClassificationList.Add(new Classification { CLASSIFICATION = "DB6", FEE = cellValue });
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("日間學制學士班學雜費收費基準文法學院"))
                    {
                        objRequirement.ClassificationList.Add(new Classification { CLASSIFICATION = "DB7", FEE = cellValue });
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("日間學制學士班學雜費收費基準其他"))
                    {
                        objRequirement.ClassificationList.Add(new Classification { CLASSIFICATION = "DB8", FEE = cellValue});
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("日間學制副學士班學雜費收費基準(五專後2年、二專)工業類"))
                    {
                        objRequirement.ClassificationList.Add(new Classification { CLASSIFICATION = "D21", FEE = cellValue});
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("日間學制副學士班學雜費收費基準(五專後2年、二專)商管類"))
                    {
                        objRequirement.ClassificationList.Add(new Classification { CLASSIFICATION = "D22", FEE = cellValue});
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("日間學制副學士班學雜費收費基準(五專後2年、二專)醫護類"))
                    {
                        objRequirement.ClassificationList.Add(new Classification { CLASSIFICATION = "D23", FEE = cellValue});
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("日間學制副學士班學雜費收費基準(五專後2年、二專)其他"))
                    {
                        objRequirement.ClassificationList.Add(new Classification { CLASSIFICATION = "D24", FEE = cellValue});
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("日間學制副學士班學雜費收費基準(五專後2年、二專)護理類"))
                    {
                        objRequirement.ClassificationList.Add(new Classification { CLASSIFICATION = "D25", FEE = cellValue });
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("日間學制副學士班學雜費收費基準(五專後2年、二專)衛生類"))
                    {
                        objRequirement.ClassificationList.Add(new Classification { CLASSIFICATION = "D26", FEE = cellValue });
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("日間學制副學士班學雜費收費基準(五專後2年、二專)家事類"))
                    {
                        objRequirement.ClassificationList.Add(new Classification { CLASSIFICATION = "D27", FEE = cellValue });
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("日間學制副學士班學雜費收費基準(五專後2年、二專)商業類"))
                    {
                        objRequirement.ClassificationList.Add(new Classification { CLASSIFICATION = "D28", FEE = cellValue });
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("日間學制副學士班學雜費收費基準(五專後2年、二專)農業與食品類"))
                    {
                        objRequirement.ClassificationList.Add(new Classification { CLASSIFICATION = "D29", FEE = cellValue });
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("日間學制副學士班學雜費收費基準(五專後2年、二專)餐旅類"))
                    {
                        objRequirement.ClassificationList.Add(new Classification { CLASSIFICATION = "D30", FEE = cellValue });
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("日間學制副學士班學雜費收費基準(五專後2年、二專)藝術與設計類"))
                    {
                        objRequirement.ClassificationList.Add(new Classification { CLASSIFICATION = "D31", FEE = cellValue });
                        continue;
                    }
                }
                #endregion Cell填值

                requirementList.Add(objRequirement);
            }
            Execute(requirementList);
            return true;
        }

        public void Execute(IEnumerable<MOE_TUITION_FEE_STANDARD> dataList)
        {
            dataList.ToList().ForEach(x => x.DATA_SOURCE = DataSource);
            int dataRowCount = dataList.FirstOrDefault().ClassificationList.Count();
            List<string> lstsql = new List<string>();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count() * dataRowCount);
            int i = 0;
            DataTable insertDataTable = Data();
            insertDataTable.TableName = "MOE_TUITION_FEE_STANDARD";
            foreach (var data in dataList)
            {
                foreach (var item in data.ClassificationList)
                {
                    DataRow dr = insertDataTable.NewRow();
                    dr["TUITION_FEE_STANDARD_KEY"] = key[i].Replace('[', ' ').Replace(']', ' ').Trim();
                    dr["TUITION_FEE_STANDARD_SERIAL_KEY"] = 1;
                    dr["YEAR"] = data.YEAR ;
                    dr["DATA_SOURCE"] = data.DATA_SOURCE;
                    dr["UNIVERSITY_KEY"] = data.UNIVERSITY_KEY;
                    dr["CLASSIFICATION"] = item.CLASSIFICATION;
                    dr["FEE"] = item.FEE;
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
            obj.Columns.Add("TUITION_FEE_STANDARD_KEY");
            obj.Columns.Add("TUITION_FEE_STANDARD_SERIAL_KEY", typeof(int));
            obj.Columns.Add("YEAR", typeof(int));
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("CLASSIFICATION");
            obj.Columns.Add("FEE");
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }
    }
}
