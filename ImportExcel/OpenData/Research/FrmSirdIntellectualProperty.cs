using ImportExcel.Interface;
using IP_Web.DataAccess.IP;
using IP_Web.Domain.Research.Entities.SridIntellectualProperty;
using IP_Web.Domain.Research.Entities.SridIntellectualProperty.API.Commands;
using IP_Web.Domain.Research.Entities.SridIntellectualProperty.API.Model;
using IP_Web.Domain.Research.Entities.SridIntellectualProperty.Domain;
using IP_Web.Domain.Research.FileOperation;
using IP_Web.Domain.Research.FileOperation.SridIntellectualProperty;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ImportExcel.OpenData
{
    public partial class FrmSirdIntellectualProperty : BaseForm, InputDataAction<IntellectualPropertyOperation>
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
        private IFileMapping<IntellectualPropertyDto> fileColumnMapping;
        private bool IsTest = false;
        private Stopwatch timer;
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
            if (FileName.Contains("測試"))
                IsTest = true;
            timer = new Stopwatch();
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
                        timer.Start();
                        StudentImport(ISheet);
                    }
                    catch (Exception ex)
                    {
                    }
                }
                timer.Stop();
                Console.WriteLine($"total time  {timer.ElapsedMilliseconds}ms");
                workbook = null;
                ISheet = null;
            }
            return true;
        }

        public bool StudentImport(ISheet Sheet)
        {
            Console.WriteLine($"file data begin  {timer.ElapsedMilliseconds}ms");
            DataFormatter dataFormatter = new DataFormatter(CultureInfo.CurrentCulture);
            IRow iheaderRow = ISheet.GetRow(0);
            IEnumerator rows = ISheet.GetRowEnumerator();
            string[] contentHeader = iheaderRow.Cells.Select(x => x.ToString()).ToArray();
            fileColumnMapping = new IntellectualPropertyOperationFileMapping();
            fileColumnMapping.GetContentHeader(contentHeader);
            while (rows.MoveNext())
            {
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值
                string[] contentValue = row.Cells.Select(x => x.ToString()).ToArray();
                fileColumnMapping.CreateDataFormFile(contentHeader, contentValue);
                //    ///科技部	經濟部	農委會	內政部	衛生福利部	原子能委員會	勞動部	中研院	故宮博物院	其他部會	不須繳交科發基金之金額
                //    ///A:科技部
                //    //B: 經濟部
                //    // C:農委會
                //    // D:內政部
                //    // E:衛生福利部
                //    // H:原子能委員會
                //    // I:勞動部
                //    // J:中研院
                //    // K:故宮博物院
                //    // L:其他部會
                //    // M:不須繳交科發基金之金額
                #endregion Cell填值
            }
            //report.AddDataRowRange(fileColumnMapping.DataList);

            CreateIntellectualPropertyFromFileCommand command = new CreateIntellectualPropertyFromFileCommand(DataSource, fileColumnMapping.DataList.ToList());
            CreateIntellectualPropertyFromFileCommandHandler handler = new CreateIntellectualPropertyFromFileCommandHandler();
            handler.Handle(command, CancellationToken.None);

            Console.WriteLine($"file data readed  {timer.ElapsedMilliseconds}ms");
            Console.WriteLine($"file validate if other dollar bigger then zero then comment must be have value begin  {timer.ElapsedMilliseconds}ms");
            if (handler.Report.Where(x=>x.KindId == "Other").Any(x =>x.OrganizeList.Any(other=> other.Dollar>0 && (other.Comment=="-" || string.IsNullOrEmpty(other.Comment)))))
            {
                IEnumerable<IntellectualPropertyOperation> selectedData = handler.Report.Where(x => x.KindId == "Other").Where(x => x.OrganizeList.Any(other => other.Dollar > 0 && (other.Comment == "-" || string.IsNullOrEmpty(other.Comment))));
                foreach(var item in selectedData)
                {
                    Console.WriteLine($"年度：{item.Year},學校代碼：{item.UniversityId},學校名稱：{item.UniversityName},方式{item.Kind},其他合計金,錯誤原因：{"其他合計金額大於0時其他項目說明不可空白"}");
                }
            }
            Console.WriteLine($"file validate if other dollar bigger then zero then comment must be have value end  {timer.ElapsedMilliseconds}ms");

            Console.WriteLine($"file validate if  shares bigger than zero then price of shares must be bigger than zero begin  {timer.ElapsedMilliseconds}ms");
            var stocks = handler.Report.Where(x => x.KindId == "Shares")
                .Join(
                    handler.Report.Where(x => x.KindId == "Price of shares"),
                    share => share.UniversityId, 
                    price => price.UniversityId, 
                    (share, price) => 
                        new { 
                            share.Year,
                            share.UniversityId, 
                            share.UniversityName,
                            StockDetailList = share.OrganizeList
                                .Join(price.OrganizeList,
                                shareDetial=>shareDetial.Name,
                                priceDetail=>priceDetail.Name,
                                (shareDetial, priceDetail)=> new { shareDetial.Name, Shares=shareDetial.Dollar, Price=priceDetail.Dollar })
                        });
            foreach (var item in stocks)
            {
                var WhenSharesBiggerThan0ThenPriceShouldBiggerThan0 = item.StockDetailList.Where(x => x.Shares > 0 && x.Price == 0);
                foreach(var PriceException in WhenSharesBiggerThan0ThenPriceShouldBiggerThan0)
                {
                    Console.WriteLine($"年度：{item.Year},學校代碼：{item.UniversityId},學校名稱：{item.UniversityName},股票股數：{PriceException.Shares},股票股價：{PriceException.Price},錯誤原因：{"股數大於0時股價不可等於0"}");
                }
                var WhenPriceBiggerThan0ThenSharesShouldBiggerThan0 = item.StockDetailList.Where(x => x.Shares == 0 && x.Price > 0);
                foreach(var sharesException in WhenPriceBiggerThan0ThenSharesShouldBiggerThan0)
                {
                    Console.WriteLine($"年度：{item.Year},學校代碼：{item.UniversityId},學校名稱：{item.UniversityName},股票股數：{sharesException.Shares},股票股價：{sharesException.Price},錯誤原因：{"股價大於0時股數不可等於0"}");
                }
            }
            Console.WriteLine($"file validate if  shares bigger than zero then price of shares must be bigger than zero end  {timer.ElapsedMilliseconds}ms");
            Execute(handler.Report);
            return true;
        }

        public void Execute(IEnumerable<IntellectualPropertyOperation> dataList)
        {
            Console.WriteLine($"data start insert into datatable  {timer.ElapsedMilliseconds}ms");
            dataList.ToList().ForEach(x => x.DataSource = DataSource);
            int dataRowCount = dataList.FirstOrDefault().OrganizeList.Count();
            List<string> lstsql = new List<string>();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count() * dataRowCount);
            int i = 0;
            DataTable insertDataTable = Data();
            insertDataTable.TableName = "SIRD_INTELLECTUAL_PROPERTY_STATISTICS";
            DataTable univeristyData = Public.GetUniversity();
            
            foreach (var data in dataList)
            {
                DataRow[] drKey = univeristyData.Select($"UNIVERSITY_ID = '{data.UniversityId}'");
                foreach (var item in data.OrganizeList)
                {
                    DataRow dr = insertDataTable.NewRow();
                    dr["INTELLECTUAL_KEY"] = key[i].Replace('[', ' ').Replace(']', ' ').Trim();
                    dr["INTELLECTUAL_SERIAL_KEY"] = 1;
                    dr["YEAR"] = data.Year;
                    dr["DATA_SOURCE"] = data.DataSource;
                    dr["UNIVERSITY_KEY"] = drKey.Length==0?"-": drKey[0]["UNIVERSITY_KEY"];
                    dr["KIND"] = data.KindId;
                    dr["REPRESENTATIVE_UNIT"] = data.RepresentativeUnit;
                    dr["ORGANIZE"] = item.Id;
                    dr["DOLLAR"] = item.Dollar;
                    dr["COMMENT"] = item.Comment??"-";
                    dr["HAVE_DATA"] = Public.YN.Y.ToString();
                    dr["ACTIVE"] = Public.YN.N.ToString();
                    dr["TRX_DATE"] = IPEntities.GetSysDateTime();
                    dr["TRX_USER_KEY"] = "Robot";
                    dr["TRX_USER_SERIAL_KEY"] = 1;
                    
                    insertDataTable.Rows.Add(dr);
                    i++;
                }
            }
            Console.WriteLine($"data finish insert  {timer.ElapsedMilliseconds}ms");
            string Error = string.Empty;
            if(!IsTest)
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
            obj.Columns.Add("REPRESENTATIVE_UNIT");
            return obj;
        }
    }
}