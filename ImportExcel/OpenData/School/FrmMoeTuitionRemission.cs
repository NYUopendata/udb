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
    public partial class FrmMoeTuitionRemission : BaseForm, InputDataAction<MOE_TUITION_REMISSION>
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

        public FrmMoeTuitionRemission()
        {
            InitializeComponent();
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
            List<MOE_TUITION_REMISSION> requirementList = new List<MOE_TUITION_REMISSION>();
            while (rows.MoveNext())
            {
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                MOE_TUITION_REMISSION objRequirement = new MOE_TUITION_REMISSION();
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
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("性別"))
                    {
                        switch(cellValue)
                        {
                            case "男":
                                objRequirement.GENDER = "Male";
                                break;
                            case "女":
                                objRequirement.GENDER = "Female";
                                break;
                            default:
                                objRequirement.GENDER = cellValue;
                                break;
                        }

                    }

                    string[] HeaderColumn = {
                        "軍公教遺族子女卹內人數", "軍公教遺族子女卹內金額",
                        "軍公教遺族子女卹滿人數", "軍公教遺族子女卹滿金額",
                        "現役軍人子女人數", "現役軍人子女金額",
                        "身心障礙學生重度人數", "身心障礙學生重度金額",
                        "身心障礙學生中度人數", "身心障礙學生中度金額",
                        "身心障礙學生輕度人數", "身心障礙學生輕度金額",
                        "身心障礙人士子女重度人數", "身心障礙人士子女重度金額",
                        "身心障礙人士子女中度人數", "身心障礙人士子女中度金額",
                        "身心障礙人士子女輕度人數", "身心障礙人士子女輕度金額",
                        "低收入戶學生人數", "低收入戶學生金額",
                        "中低收入戶學生人數", "中低收入戶學生人數",
                        "原住民學生人數", "原住民學生人數",
                        "特殊境遇家庭之子女人數", "特殊境遇家庭之子女金額",
                    };
                    //軍公教遺族子女卹內人數 軍公教遺族子女卹內金額
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("軍公教遺族子女卹內人數"))
                    {
                        objRequirement.TuitionRemissionTypeList.Add(new TuitionRemissionType { KIND = "A", TYPE = "IN", COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("軍公教遺族子女卹內金額"))
                    {
                        objRequirement.TuitionRemissionTypeList.Where(x => x.KIND.Equals("A") && x.TYPE.Equals("IN")).FirstOrDefault().DOLLAR = int.Parse(cellValue);
                        continue;
                    }
                    //軍公教遺族子女卹滿人數 軍公教遺族子女卹滿金額
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("軍公教遺族子女卹滿人數"))
                    {
                        objRequirement.TuitionRemissionTypeList.Add(new TuitionRemissionType { KIND = "A", TYPE = "FULL", COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("軍公教遺族子女卹滿金額"))
                    {
                        objRequirement.TuitionRemissionTypeList.Where(x => x.KIND.Equals("A") && x.TYPE.Equals("FULL")).FirstOrDefault().DOLLAR = int.Parse(cellValue);
                        continue;
                    }
                    //現役軍人子女人數 現役軍人子女金額
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("現役軍人子女人數"))
                    {
                        objRequirement.TuitionRemissionTypeList.Add(new TuitionRemissionType { KIND = "B", TYPE = "-", COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("現役軍人子女金額"))
                    {
                        objRequirement.TuitionRemissionTypeList.Where(x => x.KIND.Equals("B")).FirstOrDefault().DOLLAR = int.Parse(cellValue);
                        continue;
                    }
                    //身心障礙學生重度人數 身心障礙學生重度金額
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("身心障礙學生重度人數"))
                    {
                        objRequirement.TuitionRemissionTypeList.Add(new TuitionRemissionType { KIND = "C", TYPE = "HEAVY", COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("身心障礙學生重度金額"))
                    {
                        objRequirement.TuitionRemissionTypeList.Where(x => x.KIND.Equals("C") && x.TYPE.Equals("HEAVY")).FirstOrDefault().DOLLAR = int.Parse(cellValue);
                        continue;
                    }
                    //身心障礙學生中度人數 身心障礙學生中度金額
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("身心障礙學生中度人數"))
                    {
                        objRequirement.TuitionRemissionTypeList.Add(new TuitionRemissionType { KIND = "C", TYPE = "MIDDLE", COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("身心障礙學生中度金額"))
                    {
                        objRequirement.TuitionRemissionTypeList.Where(x => x.KIND.Equals("C") && x.TYPE.Equals("MIDDLE")).FirstOrDefault().DOLLAR = int.Parse(cellValue);
                        continue;
                    }
                    //身心障礙學生輕度人數 身心障礙學生輕度金額
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("身心障礙學生輕度人數"))
                    {
                        objRequirement.TuitionRemissionTypeList.Add(new TuitionRemissionType { KIND = "C", TYPE = "LIGHT", COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("身心障礙學生輕度金額"))
                    {
                        objRequirement.TuitionRemissionTypeList.Where(x => x.KIND.Equals("C") && x.TYPE.Equals("LIGHT")).FirstOrDefault().DOLLAR = int.Parse(cellValue);
                        continue;
                    }
                    //身心障礙人士子女重度人數 身心障礙人士子女重度金額
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("身心障礙人士子女重度人數"))
                    {
                        objRequirement.TuitionRemissionTypeList.Add(new TuitionRemissionType { KIND = "D", TYPE = "HEAVY", COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("身心障礙人士子女重度金額"))
                    {
                        objRequirement.TuitionRemissionTypeList.Where(x => x.KIND.Equals("D") && x.TYPE.Equals("HEAVY")).FirstOrDefault().DOLLAR = int.Parse(cellValue);
                        continue;
                    }
                    //身心障礙人士子女中度人數 身心障礙人士子女中度金額
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("身心障礙人士子女中度人數"))
                    {
                        objRequirement.TuitionRemissionTypeList.Add(new TuitionRemissionType { KIND = "D", TYPE = "MIDDLE", COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("身心障礙人士子女中度金額"))
                    {
                        objRequirement.TuitionRemissionTypeList.Where(x => x.KIND.Equals("D") && x.TYPE.Equals("MIDDLE")).FirstOrDefault().DOLLAR = int.Parse(cellValue);
                        continue;
                    }
                    //身心障礙人士子女輕度人數 身心障礙人士子女輕度金額
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("身心障礙人士子女輕度人數"))
                    {
                        objRequirement.TuitionRemissionTypeList.Add(new TuitionRemissionType { KIND = "D", TYPE = "LIGHT", COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("身心障礙人士子女輕度金額"))
                    {
                        objRequirement.TuitionRemissionTypeList.Where(x => x.KIND.Equals("D") && x.TYPE.Equals("LIGHT")).FirstOrDefault().DOLLAR = int.Parse(cellValue);
                        continue;
                    }
                    //低收入戶學生人數 低收入戶學生金額
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("低收入戶學生人數"))
                    {
                        objRequirement.TuitionRemissionTypeList.Add(new TuitionRemissionType { KIND = "E", TYPE = "-", COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("低收入戶學生金額"))
                    {
                        objRequirement.TuitionRemissionTypeList.Where(x => x.KIND.Equals("E")).FirstOrDefault().DOLLAR = int.Parse(cellValue);
                        continue;
                    }
                    //中低收入戶學生人數 中低收入戶學生金額
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("中低收入戶學生人數"))
                    {
                        objRequirement.TuitionRemissionTypeList.Add(new TuitionRemissionType { KIND = "F", TYPE = "-", COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("中低收入戶學生金額"))
                    {
                        objRequirement.TuitionRemissionTypeList.Where(x => x.KIND.Equals("F")).FirstOrDefault().DOLLAR = int.Parse(cellValue);
                        continue;
                    }
                    //原住民學生人數 原住民學生金額
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("原住民學生人數"))
                    {
                        objRequirement.TuitionRemissionTypeList.Add(new TuitionRemissionType { KIND = "G", TYPE = "-", COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("原住民學生金額"))
                    {
                        objRequirement.TuitionRemissionTypeList.Where(x => x.KIND.Equals("G")).FirstOrDefault().DOLLAR = int.Parse(cellValue);
                        continue;
                    }
                    //特殊境遇家庭之子女人數 特殊境遇家庭之子女金額
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("特殊境遇家庭之子女人數"))
                    {
                        objRequirement.TuitionRemissionTypeList.Add(new TuitionRemissionType { KIND = "H", TYPE = "-", COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("特殊境遇家庭之子女金額"))
                    {
                        objRequirement.TuitionRemissionTypeList.Where(x => x.KIND.Equals("H")).FirstOrDefault().DOLLAR = int.Parse(cellValue);
                        continue;
                    }
                    //65歲以上
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("65歲以上人數"))
                    {
                        objRequirement.TuitionRemissionTypeList.Add(new TuitionRemissionType { KIND = "I", TYPE = "-", COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("65歲以上金額"))
                    {
                        objRequirement.TuitionRemissionTypeList.Where(x => x.KIND.Equals("I")).FirstOrDefault().DOLLAR = int.Parse(cellValue);
                        continue;
                    }
                }

                #endregion Cell填值

                requirementList.Add(objRequirement);
            }
            Execute(requirementList);
            return true;
        }

        public void Execute(IEnumerable<MOE_TUITION_REMISSION> dataList)
        {
            var periods = dataList.Select(x => new { Year = x.YEAR, Semester = x.SEMESTER }).Distinct().ToList();
            foreach (var period in periods)
            {
                string Mstkey = Public.GetRptMstKey(period.Year, period.Semester);
                dataList.Where(x => x.YEAR.Equals(period.Year) && x.SEMESTER.Equals(period.Semester)).ToList().ForEach(x => x.RPT_MST_KEY = Mstkey);
            }
            dataList.ToList().ForEach(x => x.DATA_SOURCE = DataSource);
            int dataRowCount = dataList.FirstOrDefault().TuitionRemissionTypeList.Count();
            List<string> lstsql = new List<string>();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count() * dataRowCount);
            int i = 0;
            DataTable insertDataTable = Data();
            insertDataTable.TableName = "MOE_TUITION_REMISSION";
            foreach (var data in dataList)
            {
                foreach (var item in data.TuitionRemissionTypeList)
                {
                    DataRow dr = insertDataTable.NewRow();
                    dr["TUITION_REMISSION_KEY"] = key[i].Trim();
                    dr["TUITION_REMISSION_SERIAL_KEY"] = 1;
                    dr["RPT_MST_KEY"] = data.RPT_MST_KEY;
                    dr["DATA_SOURCE"] = data.DATA_SOURCE;
                    dr["UNIVERSITY_KEY"] = data.UNIVERSITY_KEY;
                    dr["GENDER"] = data.GENDER;
                    dr["KIND"] = item.KIND;
                    dr["TYPE"] = item.TYPE;
                    dr["COUNT"] = item.COUNT;
                    dr["DOLLAR"] = item.DOLLAR;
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
            obj.Columns.Add("TUITION_REMISSION_KEY");
            obj.Columns.Add("TUITION_REMISSION_SERIAL_KEY", typeof(int));
            obj.Columns.Add("RPT_MST_KEY");
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("KIND");
            obj.Columns.Add("TYPE");
            obj.Columns.Add("GENDER");
            obj.Columns.Add("COUNT");
            obj.Columns.Add("DOLLAR");
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }
    }
}