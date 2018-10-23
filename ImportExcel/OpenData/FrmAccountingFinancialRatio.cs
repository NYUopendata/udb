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
    public partial class FrmAccountingFinancialRatio : BaseForm, InputDataAction<ACCOUNTING_FINANCIAL_RATIO>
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
        XSSFWorkbook workbook;
        ISheet ISheet;

        public FrmAccountingFinancialRatio()
        {
            InitializeComponent();
        }
        public FrmAccountingFinancialRatio(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        public object Information { get; private set; }

        public bool Check()
        {
            throw new NotImplementedException();
        }

        public void Execute(IEnumerable<ACCOUNTING_FINANCIAL_RATIO> dataList)
        {
            dataList.ToList().ForEach(x => x.DATA_SOURCE = DataSource);
            dataList.ToList().ForEach(x => x.YEAR_TYPE = YearType);

            int dataRowCount = dataList.FirstOrDefault().RatioTypeList.Count();
            List<string> lstsql = new List<string>();
            //SysSeq api = new SysSeq();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count() * dataRowCount);
            int i = 0;

            DataTable insertDataTable = Data();
            insertDataTable.TableName = "ACCOUNTING_FINANCIAL_RATIO";
            foreach (var data in dataList)
            {
                foreach (var item in data.RatioTypeList)
                {
                    DataRow dr = insertDataTable.NewRow();
                    dr["FINANCIAL_RATIO_KEY"] = key[i].Replace('[', ' ').Replace(']', ' ').Trim();
                    dr["FINANCIAL_RATIO_SERIAL_KEY"] = 1;
                    dr["YEAR"] = data.YEAR;
                    dr["DATA_SOURCE"] = data.DATA_SOURCE;
                    dr["UNIVERSITY_KEY"] = data.UNIVERSITY_KEY;
                    dr["ITEM"] = data.ITEM ;
                    dr["RATIO_TYPE"] = item.RATIO_TYPE;
                    dr["VALUE"] = item.LIGHT;
                    dr["RATIO"] = item.RATIO;
                    dr["HAVE_DATA"] = Public.YN.Y.ToString();
                    dr["ACTIVE"] = Public.YN.N.ToString();
                    dr["TRX_DATE"] = IPEntities.GetSysDateTime();
                    dr["TRX_USER_KEY"] = "Robot";
                    dr["TRX_USER_SERIAL_KEY"] = 1;
                    insertDataTable.Rows.Add(dr);
                    //lstsql.Add(CreateSql(data, student, key[i].Replace('[', ' ').Replace(']', ' ').Trim()));
                    i++;
                }
            }
            string Error = string.Empty;
            //Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
            Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(insertDataTable);
        }

        public DataTable Data()
        {
            DataTable obj = new DataTable();
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("FINANCIAL_RATIO_KEY");
            obj.Columns.Add("FINANCIAL_RATIO_SERIAL_KEY", typeof(int));
            obj.Columns.Add("YEAR", typeof(int));
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("ITEM");
            obj.Columns.Add("RATIO_TYPE");
            obj.Columns.Add("VALUE");
            obj.Columns.Add("RATIO", typeof(decimal));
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
            if (FileName.Contains("會計處"))
                DataSource = "ACCOUNTING";
            if (FileName.Contains("公校"))
                YearType = "FY";
            if (FileName.Contains("私校"))
                YearType = "SY";
            return true;
        }

        public bool ProcessSummary()
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.InitialDirectory = "c:\\";
            openFileDialog.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*";
            openFileDialog.FilterIndex = 2;
            openFileDialog.RestoreDirectory = true;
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
            List<ACCOUNTING_FINANCIAL_RATIO> requirementList = new List<ACCOUNTING_FINANCIAL_RATIO>();
            while (rows.MoveNext())
            {
                //DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                ACCOUNTING_FINANCIAL_RATIO objRequirement = new ACCOUNTING_FINANCIAL_RATIO();
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();
                    string HeaderValue = iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim();
                    if (HeaderValue == "年度")
                    {
                        objRequirement.YEAR = int.Parse(cellValue.ToString());
                    }
                    if (HeaderValue == "學年度")
                    {
                        objRequirement.YEAR = int.Parse(cellValue.ToString());
                    }
                    if (HeaderValue.Trim() == "學校代碼")
                    {
                        objRequirement.UNIVERSITY_ID = cellValue.ToString().PadLeft(4, '0');
                        objRequirement.UNIVERSITY_KEY = Public.GetUniversityKey(objRequirement.UNIVERSITY_ID.ToString());
                    }
                    //燈號：LIGHT
                    //數值：RATIO
                    if (HeaderValue.Trim() == "項目")
                    {
                        string ItemValue;
                        switch(cellValue.ToString())
                        {
                            case "燈號":
                                ItemValue = "LIGHT";
                                break;
                            case "數值":
                                ItemValue = "RATIO";
                                break;
                            default:
                                ItemValue = cellValue.ToString();
                                break;
                        }
                        objRequirement.ITEM = ItemValue;
                    }
                    ///累積餘絀比率(%)	扣減不動產前現金餘絀比率(%)	學雜費收入變動率(%)	現金流量比率(%)	速動比率(%)	負債變動率(%)	舉債指數

                    if (HeaderValue.Trim() == "累積餘絀比率(%)")
                    {
                        //紅：Red
                        //黃：Yellow
                        //橘：Orange
                        //藍：Blue
                        //綠：Green
                        decimal count = 0;
                        string Color = string.Empty;
                        bool isNumeric=decimal.TryParse(cellValue.ToString(), out count);
                        if(isNumeric)
                        {
                            count = decimal.Parse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign);
                            objRequirement.RatioTypeList.Add(new RatioType { RATIO_TYPE = "A", LIGHT = string.Empty, RATIO = count });
                        }
                        else
                        {
                            switch(cellValue.ToString())
                            {
                                case"紅色":
                                    Color = "Red";
                                  break;
                                case "藍色":
                                    Color = "Blue";
                                    break;
                                case "綠色":
                                    Color = "Green";
                                    break;
                                case "黃色":
                                    Color = "Yellow";
                                    break;
                                case "橘色":
                                    Color = "Orange";
                                    break;
                                default:
                                    Color = cellValue.ToString();
                                    break;
                            }

                            objRequirement.RatioTypeList.Add(new RatioType { RATIO_TYPE = "A", LIGHT = Color });
                        }

                    }
                    if (HeaderValue.Trim() == "扣減不動產前現金餘絀比率(%)")
                    {
                        decimal count = 0;
                        string Color = string.Empty;
                        bool isNumeric = decimal.TryParse(cellValue.ToString(), out count);
                        if (isNumeric)
                        {
                            count = decimal.Parse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign);
                            objRequirement.RatioTypeList.Add(new RatioType { RATIO_TYPE = "B", LIGHT = string.Empty, RATIO = count });
                        }
                        else
                        {
                            switch (cellValue.ToString())
                            {
                                case "紅色":
                                    Color = "Red";
                                    break;
                                case "藍色":
                                    Color = "Blue";
                                    break;
                                case "綠色":
                                    Color = "Green";
                                    break;
                                case "黃色":
                                    Color = "Yellow";
                                    break;
                                case "橘色":
                                    Color = "Orange";
                                    break;
                                default:
                                    Color = cellValue.ToString();
                                    break;
                            }

                            objRequirement.RatioTypeList.Add(new RatioType { RATIO_TYPE = "B", LIGHT = Color });
                        }
                    }
                    if (HeaderValue.Trim() == "學雜費收入變動率(%)")
                    {
                        decimal count = 0;
                        string Color = string.Empty;
                        bool isNumeric = decimal.TryParse(cellValue.ToString(), out count);
                        if (isNumeric)
                        {
                            count = decimal.Parse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign);
                            objRequirement.RatioTypeList.Add(new RatioType { RATIO_TYPE = "C", LIGHT = string.Empty, RATIO = count });
                        }
                        else
                        {
                            switch (cellValue.ToString())
                            {
                                case "紅色":
                                    Color = "Red";
                                    break;
                                case "藍色":
                                    Color = "Blue";
                                    break;
                                case "綠色":
                                    Color = "Green";
                                    break;
                                case "黃色":
                                    Color = "Yellow";
                                    break;
                                case "橘色":
                                    Color = "Orange";
                                    break;
                                default:
                                    Color = cellValue.ToString();
                                    break;
                            }

                            objRequirement.RatioTypeList.Add(new RatioType { RATIO_TYPE = "C", LIGHT = Color });
                        }
                    }
                    if (HeaderValue.Trim() == "現金流量比率(%)")
                    {
                        decimal count = 0;
                        string Color = string.Empty;
                        bool isNumeric = decimal.TryParse(cellValue.ToString(), out count);
                        if (isNumeric)
                        {
                            count = decimal.Parse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign);
                            objRequirement.RatioTypeList.Add(new RatioType { RATIO_TYPE = "D", LIGHT = string.Empty, RATIO = count });
                        }
                        else
                        {
                            switch (cellValue.ToString())
                            {
                                case "紅色":
                                    Color = "Red";
                                    break;
                                case "藍色":
                                    Color = "Blue";
                                    break;
                                case "綠色":
                                    Color = "Green";
                                    break;
                                case "黃色":
                                    Color = "Yellow";
                                    break;
                                case "橘色":
                                    Color = "Orange";
                                    break;
                                default:
                                    Color = cellValue.ToString();
                                    break;
                            }

                            objRequirement.RatioTypeList.Add(new RatioType { RATIO_TYPE = "D", LIGHT = Color });
                        }
                    }
                    if (HeaderValue.Trim() == "速動比率(%)")
                    {
                        decimal count = 0;
                        string Color = string.Empty;
                        bool isNumeric = decimal.TryParse(cellValue.ToString(), out count);
                        if (isNumeric)
                        {
                            count = decimal.Parse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign);
                            objRequirement.RatioTypeList.Add(new RatioType { RATIO_TYPE = "E", LIGHT = string.Empty, RATIO = count });
                        }
                        else
                        {
                            switch (cellValue.ToString())
                            {
                                case "紅色":
                                    Color = "Red";
                                    break;
                                case "藍色":
                                    Color = "Blue";
                                    break;
                                case "綠色":
                                    Color = "Green";
                                    break;
                                case "黃色":
                                    Color = "Yellow";
                                    break;
                                case "橘色":
                                    Color = "Orange";
                                    break;
                                default:
                                    Color = cellValue.ToString();
                                    break;
                            }

                            objRequirement.RatioTypeList.Add(new RatioType { RATIO_TYPE = "E", LIGHT = Color });
                        }
                    }
                    if (HeaderValue.Trim() == "負債變動率(%)")
                    {
                        decimal count = 0;
                        string Color = string.Empty;
                        bool isNumeric = decimal.TryParse(cellValue.ToString(), out count);
                        if (isNumeric)
                        {
                            count = decimal.Parse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign);
                            objRequirement.RatioTypeList.Add(new RatioType { RATIO_TYPE = "F", LIGHT = string.Empty, RATIO = count });
                        }
                        else
                        {
                            switch (cellValue.ToString())
                            {
                                case "紅色":
                                    Color = "Red";
                                    break;
                                case "藍色":
                                    Color = "Blue";
                                    break;
                                case "綠色":
                                    Color = "Green";
                                    break;
                                case "黃色":
                                    Color = "Yellow";
                                    break;
                                case "橘色":
                                    Color = "Orange";
                                    break;
                                default:
                                    Color = cellValue.ToString();
                                    break;
                            }

                            objRequirement.RatioTypeList.Add(new RatioType { RATIO_TYPE = "F", LIGHT = Color });
                        }
                    }
                    if (HeaderValue.Trim() == "舉債指數")
                    {
                        decimal count = 0;
                        string Color = string.Empty;
                        bool isNumeric = decimal.TryParse(cellValue.ToString(), out count);
                        if (isNumeric)
                        {
                            count = decimal.Parse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign);
                            objRequirement.RatioTypeList.Add(new RatioType { RATIO_TYPE = "G", LIGHT = string.Empty, RATIO = count });
                        }
                        else
                        {
                            switch (cellValue.ToString())
                            {
                                case "紅色":
                                    Color = "Red";
                                    break;
                                case "藍色":
                                    Color = "Blue";
                                    break;
                                case "綠色":
                                    Color = "Green";
                                    break;
                                case "黃色":
                                    Color = "Yellow";
                                    break;
                                case "橘色":
                                    Color = "Orange";
                                    break;
                                default:
                                    Color = cellValue.ToString();
                                    break;
                            }

                            objRequirement.RatioTypeList.Add(new RatioType { RATIO_TYPE = "G", LIGHT = Color });
                        }
                    }
                }
                #endregion Cell填值

                requirementList.Add(objRequirement);
            }
            Execute(requirementList);
            return true;
        }
    }
}
