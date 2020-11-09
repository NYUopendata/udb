using ImportExcel.Interface;
using ImportExcel.OpenDataInputModel;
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

namespace ImportExcel.OpenData
{
    public partial class FrmSirdIntellectualProperty : BaseForm, InputDataAction<SIRD_INTELLECTUAL_PROPERTY_STATISTICS>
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
        private XSSFWorkbook workbook;
        private ISheet ISheet;
        private SirdIntellectualPropertyStatisticsReport report;
        public FrmSirdIntellectualProperty()
        {
            InitializeComponent();
        }

        public FrmSirdIntellectualProperty(string strGet)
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
            report = new SirdIntellectualPropertyStatisticsReport();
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

        private void SetOrganizeData(SIRD_INTELLECTUAL_PROPERTY_STATISTICS objRequirement,IReadOnlyCollection<SIRD_INTELLECTUAL_PROPERTY_STATISTICS> requirementList,string organize, string cellvalue)
        {
            Console.WriteLine($"年度：{objRequirement.YEAR},學校代碼：{objRequirement.UNIVERSITY_ID},學校名稱：{objRequirement.UniversityName},方式：{objRequirement.Kind},單位：{organize},欄位值：{cellvalue},執行中");
            bool OtherDataisExist = requirementList.Any(x => x.UNIVERSITY_ID == objRequirement.UNIVERSITY_ID && x.KindId == "Other");
            string itemType = string.Empty;
            if (objRequirement.Kind == "其他項目說明"|| objRequirement.Kind == "其他-項目說明")
                itemType = "otherComment";
            if (objRequirement.Kind == "其他項目金額"|| objRequirement.Kind == "其他-合計金額")
                itemType = "otherDollar";
                switch (itemType)
                {
                    case "otherComment":
                        if(OtherDataisExist)
                            requirementList.Where(x => x.UNIVERSITY_ID == objRequirement.UNIVERSITY_ID && x.KindId == "Other").FirstOrDefault().SetComment(organize, cellvalue);
                        else
                            objRequirement.SetComment(organize, cellvalue);
                        break;
                    case "otherDollar":
                        if (OtherDataisExist)
                            requirementList.Where(x => x.UNIVERSITY_ID == objRequirement.UNIVERSITY_ID && x.KindId == "Other").FirstOrDefault().SetOtherDollar(organize, decimal.Parse(cellvalue));
                        else
                            objRequirement.SetOtherDollar(organize, decimal.Parse(cellvalue));
                        break;
                    default:
                        objRequirement.AddOrganize(organize, decimal.Parse(cellvalue));
                        break;
                }
        }

        public bool StudentImport(ISheet Sheet)
        {
            DataFormatter dataFormatter = new DataFormatter(CultureInfo.CurrentCulture);
            IRow iheaderRow = ISheet.GetRow(0);
            IEnumerator rows = ISheet.GetRowEnumerator();
            List<SIRD_INTELLECTUAL_PROPERTY_STATISTICS> requirementList = new List<SIRD_INTELLECTUAL_PROPERTY_STATISTICS>();
            while (rows.MoveNext())
            {
                //DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                SIRD_INTELLECTUAL_PROPERTY_STATISTICS objRequirement = new SIRD_INTELLECTUAL_PROPERTY_STATISTICS();
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();
                    string HeaderValue = iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim();
                    if (HeaderValue == "年度")
                    {
                        objRequirement.YEAR = cellValue.ToString();
                        continue;
                    }
                    if (HeaderValue.Trim() == "學校代碼")
                    {
                        objRequirement.UNIVERSITY_ID = cellValue.ToString().PadLeft(4, '0');
                        objRequirement.UNIVERSITY_KEY = Public.GetUniversityKey(objRequirement.UNIVERSITY_ID.ToString());
                        continue;
                    }
                    if (HeaderValue == "學校名稱")
                    {
                        objRequirement.UniversityName = cellValue.ToString();
                        continue;
                    }
                    ///科技部	經濟部	農委會	內政部	衛生福利部	原子能委員會	勞動部	中研院	故宮博物院	其他部會	不須繳交科發基金之金額
                    ///A:科技部
                    //B: 經濟部
                    // C:農委會
                    // D:內政部
                    // E:衛生福利部
                    // H:原子能委員會
                    // I:勞動部
                    // J:中研院
                    // K:故宮博物院
                    // L:其他部會
                    // M:不須繳交科發基金之金額

                    if (HeaderValue == "方式")
                    {
                        objRequirement.Kind = cellValue;
                        continue;
                    }

                    if (HeaderValue.Trim() == "科技部")
                    {
                        SetOrganizeData(objRequirement, report.DataList, "A", cellValue);
                        continue;
                    }
                    if (HeaderValue.Trim() == "經濟部")
                    {
                        SetOrganizeData(objRequirement, report.DataList, "B", cellValue);
                        continue;
                    }
                    if (HeaderValue.Trim() == "農委會")
                    {
                        SetOrganizeData(objRequirement, report.DataList, "C", cellValue);
                        continue;
                    }
                    if (HeaderValue.Trim() == "內政部")
                    {
                        SetOrganizeData(objRequirement, report.DataList, "D", cellValue);
                        continue;
                    }
                    if (HeaderValue.Trim() == "衛生福利部")
                    {
                        SetOrganizeData(objRequirement, report.DataList, "E", cellValue);
                        continue;
                    }
                    if (HeaderValue.Trim() == "原子能委員會")
                    {
                        SetOrganizeData(objRequirement, report.DataList, "H", cellValue);
                        continue;
                    }
                    if (HeaderValue.Trim() == "勞動部")
                    {
                        SetOrganizeData(objRequirement, report.DataList, "I", cellValue);
                        continue;
                    }
                    if (HeaderValue.Trim() == "中研院")
                    {
                        SetOrganizeData(objRequirement, report.DataList, "J", cellValue);
                        continue;
                    }
                    if (HeaderValue.Trim() == "故宮博物院")
                    {
                        SetOrganizeData(objRequirement, report.DataList, "K", cellValue);
                        continue;
                    }
                    if (HeaderValue.Trim() == "其他部會")
                    {
                        SetOrganizeData(objRequirement, report.DataList, "L", cellValue);
                        continue;
                    }
                    if (HeaderValue.Trim() == "不須繳交科發基金之金額")
                    {
                        SetOrganizeData(objRequirement, report.DataList, "M", cellValue);
                        continue;
                    }
                }

                #endregion Cell填值
                report.AddDataRow(objRequirement);
            }
            if(report.DataList.Where(x=>x.Kind == "Other").Any(x =>x.OrganizeList.Any(other=> other.DOLLAR>0 && (other.Comment=="-" || string.IsNullOrEmpty(other.Comment)))))
            {
                IEnumerable<SIRD_INTELLECTUAL_PROPERTY_STATISTICS> selectedData = report.DataList.Where(x => x.Kind == "Other").Where(x => x.OrganizeList.Any(other => other.DOLLAR > 0 && (other.Comment == "-" || string.IsNullOrEmpty(other.Comment))));
                foreach(var item in selectedData)
                {
                    Console.WriteLine($"年度：{item.YEAR},學校代碼：{item.UNIVERSITY_ID},學校名稱：{item.UniversityName},方式{item.Kind},其他合計金,錯誤原因：{"其他合計金額大於0時其他項目說明不可空白"}");
                }
            }
            var stocks = report.DataList.Where(x => x.KindId == "Shares")
                .Join(
                    requirementList.Where(x => x.KindId == "Price of shares"),
                    share => share.UNIVERSITY_KEY, 
                    price => price.UNIVERSITY_KEY, 
                    (share, price) => 
                        new { 
                            share.YEAR,
                            share.UNIVERSITY_ID, 
                            share.UniversityName,
                            StockDetailList = share.OrganizeList
                                .Join(price.OrganizeList,
                                shareDetial=>shareDetial.ORGANIZE,
                                priceDetail=>priceDetail.ORGANIZE,
                                (shareDetial, priceDetail)=> new { shareDetial.ORGANIZE,Shares=shareDetial.DOLLAR,Price=priceDetail.DOLLAR})
                        });
            foreach (var item in stocks)
            {
                var WhenSharesBiggerThan0ThenPriceShouldBiggerThan0 = item.StockDetailList.Where(x => x.Shares > 0 && x.Price == 0);
                foreach(var PriceException in WhenSharesBiggerThan0ThenPriceShouldBiggerThan0)
                {
                    Console.WriteLine($"年度：{item.YEAR},學校代碼：{item.UNIVERSITY_ID},學校名稱：{item.UniversityName},股票股數：{PriceException.Shares},股票股價：{PriceException.Price},錯誤原因：{"股數大於0時股價不可等於0"}");
                }
                var WhenPriceBiggerThan0ThenSharesShouldBiggerThan0 = item.StockDetailList.Where(x => x.Shares == 0 && x.Price > 0);
                foreach(var sharesException in WhenPriceBiggerThan0ThenSharesShouldBiggerThan0)
                {
                    Console.WriteLine($"年度：{item.YEAR},學校代碼：{item.UNIVERSITY_ID},學校名稱：{item.UniversityName},股票股數：{sharesException.Shares},股票股價：{sharesException.Price},錯誤原因：{"股價大於0時股數不可等於0"}");
                }
            }
            Execute(report.DataList);
            return true;
        }

        public void Execute(IEnumerable<SIRD_INTELLECTUAL_PROPERTY_STATISTICS> dataList)
        {
            dataList.ToList().ForEach(x => x.DATA_SOURCE = DataSource);
            int dataRowCount = dataList.FirstOrDefault().OrganizeList.Count();
            List<string> lstsql = new List<string>();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count() * dataRowCount);
            int i = 0;
            DataTable insertDataTable = Data();
            insertDataTable.TableName = "SIRD_INTELLECTUAL_PROPERTY_STATISTICS";
            foreach (var data in dataList)
            {
                foreach (var item in data.OrganizeList)
                {
                    DataRow dr = insertDataTable.NewRow();
                    dr["INTELLECTUAL_KEY"] = key[i].Replace('[', ' ').Replace(']', ' ').Trim();
                    dr["INTELLECTUAL_SERIAL_KEY"] = 1;
                    dr["YEAR"] = data.YEAR;
                    dr["DATA_SOURCE"] = data.DATA_SOURCE;
                    dr["UNIVERSITY_KEY"] = data.UNIVERSITY_KEY;
                    dr["KIND"] = data.KindId;
                    dr["ORGANIZE"] = item.ORGANIZE;
                    dr["DOLLAR"] = item.DOLLAR;
                    dr["COMMENT"] = item.Comment;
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
            obj.Columns.Add("INTELLECTUAL_KEY");
            obj.Columns.Add("INTELLECTUAL_SERIAL_KEY", typeof(int));
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("YEAR", typeof(int));
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("ORGANIZE");
            obj.Columns.Add("DOLLAR", typeof(decimal));
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            obj.Columns.Add("KIND");
            obj.Columns.Add("COMMENT");
            return obj;
        }
    }
}