using ImportExcel.Interface;
using ImportExcel.OpenDataInputModel.School;
using ImportExcel.UlistInputModel.Validations;
using IP_Web.DataAccess.IP;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ImportExcel.OpenData.School
{
    public partial class FrmSirdOpenDataWebSiteList : BaseForm, InputDataAction<SirdOpenDataWebSiteList>
    {
        public string DataSource = string.Empty;
        public string FileName = string.Empty;
        public string Regular = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;
        private string fileDirectory;

        public FrmSirdOpenDataWebSiteList()
        {
            InitializeComponent();
        }

        public FrmSirdOpenDataWebSiteList(string strGet)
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
            if (FileName.Contains("專任"))
                Regular = Public.RegularTeacher.Full.ToString();
            if (FileName.Contains("兼任"))
                Regular = Public.RegularTeacher.Part.ToString();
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
                string filePath = openFileDialog.FileName;
                if (!File.Exists(filePath))
                {
                    return false;
                }
                fileDirectory = Path.GetDirectoryName(filePath);
                FileStream fs = File.OpenRead(openFileDialog.FileName);
                this.FileName = Path.GetFileName(openFileDialog.FileName);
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
            List<SirdOpenDataWebSiteList> requirementList = new List<SirdOpenDataWebSiteList>();
            UrlValidation urlChecker = new UrlValidation();
            // Set the number of concurrent requests
            urlChecker.SetMaxCurrentRequests(10);
            urlChecker.SetBatchSize(10);
            while (rows.MoveNext())
            {
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                SirdOpenDataWebSiteList objRequirement = new SirdOpenDataWebSiteList();
                string PromoionType = string.Empty;
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();
                    string headerValue = iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim();
                    //學年度	學校代碼	學校名稱	課程資訊公開網址	採購案件公告網址	學校資訊公開網址
                    if (headerValue == "學年度")
                    {
                        objRequirement.Year = cellValue.ToString();
                    }
                    if (headerValue.Trim() == "學校代碼")
                    {
                        objRequirement.UniversityId = cellValue.ToString().PadLeft(4, '0');
                        objRequirement.UniversityKey = Public.GetUniversityKey(objRequirement.UniversityId.ToString());
                    }
                    //課程資訊公開：COURSE
                    //採購案件公告：PURCHASE
                    //學校資訊公開：IR
                    if (headerValue.Trim() == "學校名稱")
                    {
                        objRequirement.UniversityName = cellValue.ToString();
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("課程資訊公開網址"))
                    {
                        objRequirement.WebSiteList.Add(new WebSite { Category = "COURSE", WebAddress = cellValue });
                        urlChecker.AddUrl(objRequirement.UniversityId, cellValue);
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("採購案件公告網址"))
                    {
                        objRequirement.WebSiteList.Add(new WebSite { Category = "PURCHASE", WebAddress = cellValue });
                        urlChecker.AddUrl(objRequirement.UniversityId, cellValue);
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("採購案件公告網址2"))
                    {
                        objRequirement.WebSiteList.Add(new WebSite { Category = "PURCHASE2", WebAddress = cellValue });
                        urlChecker.AddUrl(objRequirement.UniversityId, cellValue);
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學校資訊公開網址"))
                    {
                        objRequirement.WebSiteList.Add(new WebSite { Category = "IR", WebAddress = cellValue });
                        urlChecker.AddUrl(objRequirement.UniversityId, cellValue);
                        continue;
                    }
                }

                #endregion Cell填值

                if (objRequirement.WebSiteList.Any(x => x.Category.Equals("COURSE") && string.IsNullOrEmpty(x.WebAddress)))
                {
                    Console.WriteLine(string.Format("學校代碼：{0}；網址類別：{1}；網址：{2}", objRequirement.UniversityId, "課程資訊公開網址", "空白"));
                    objRequirement.WebSiteList.Where(x => x.Category.Equals("COURSE")).FirstOrDefault().WebAddress = "-";
                }
                if (objRequirement.WebSiteList.Any(x => x.Category.Equals("PURCHASE") && string.IsNullOrEmpty(x.WebAddress)))
                {
                    Console.WriteLine(string.Format("學校代碼：{0}；網址類別：{1}；網址：{2}", objRequirement.UniversityId, "採購案件公告網址", "空白"));
                    objRequirement.WebSiteList.Where(x => x.Category.Equals("PURCHASE")).FirstOrDefault().WebAddress = "-";
                }
                if (objRequirement.WebSiteList.Any(x => x.Category.Equals("IR") && string.IsNullOrEmpty(x.WebAddress)))
                {
                    Console.WriteLine(string.Format("學校代碼：{0}；網址類別：{1}；網址：{2}", objRequirement.UniversityId, "學校資訊公開網址", "空白"));
                    objRequirement.WebSiteList.Where(x => x.Category.Equals("IR")).FirstOrDefault().WebAddress = "-";
                }
                requirementList.Add(objRequirement);
            }
            var inaccessibleUrls = Task.Run(() => urlChecker.ValidateUrlsAsync()).GetAwaiter().GetResult();

            var errorData = requirementList
           .Select(data => new
           {
               data.Year,
               data.UniversityId,
               data.UniversityName,
               CurriculumUrl = data.WebSiteList.FirstOrDefault(w => w.Category == "COURSE")?.WebAddress ?? "",
               ProcurementUrl = data.WebSiteList.FirstOrDefault(w => w.Category == "PURCHASE")?.WebAddress ?? "",
               OpenDataUrl = data.WebSiteList.FirstOrDefault(w => w.Category == "IR")?.WebAddress ?? "",
               ErrorMessage = string.Join(";\n", inaccessibleUrls
               .Where(e => e.id == data.UniversityId && e.isAccessible is false)
               .Select(e => $"{e.url}: {e.isAccessible}"))
           })
           .Where(data => !string.IsNullOrEmpty(data.ErrorMessage))
           .ToList();
            string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(FileName);
            string fileExtension = Path.GetExtension(FileName);
            string errorReportPath = Path.Combine(fileDirectory, $"{fileNameWithoutExtension}問題.{fileExtension}");
            CreateErrorReport(errorData, errorReportPath);
            Execute(requirementList);
            return true;
        }

        public void CreateErrorReport(IEnumerable<dynamic> errorData, string filePath)
        {
            IWorkbook workbook = new XSSFWorkbook();
            ISheet sheet = workbook.CreateSheet("Error Report");

            // Create header row
            IRow headerRow = sheet.CreateRow(0);

            string[] headers = new string[] { "學年度", "學校代碼", "學校名稱", "課程資訊公開網址", "採購案件公告網址", "學校資訊公開網址", "錯誤訊息" };
            for (int i = 0; i < headers.Length; i++)
            {
                headerRow.CreateCell(i).SetCellValue(headers[i]);
            }

            int rowIndex = 1;
            foreach (var item in errorData)
            {
                IRow row = sheet.CreateRow(rowIndex++);
                row.CreateCell(0).SetCellValue(item.Year == null ? " " : item.Year);
                row.CreateCell(1).SetCellValue(item.UniversityId == null ? " " : item.UniversityId);
                row.CreateCell(2).SetCellValue(item.UniversityName == null ? " " : item.UniversityName);
                row.CreateCell(3).SetCellValue(item.CurriculumUrl == null ? " " : item.CurriculumUrl);
                row.CreateCell(4).SetCellValue(item.ProcurementUrl == null ? " " : item.ProcurementUrl);
                row.CreateCell(5).SetCellValue(item.OpenDataUrl == null ? " " : item.OpenDataUrl);
                row.CreateCell(6).SetCellValue(item.ErrorMessage == null ? " " : item.ErrorMessage);
            }

            //Auto - size columns
            for (int i = 0; i < headers.Length; i++)
            {
                sheet.AutoSizeColumn(i);
            }

            // Write the workbook to a file
            using (var fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write))
            {
                workbook.Write(fileStream);
            }
        }

        public void Execute(IEnumerable<SirdOpenDataWebSiteList> dataList)
        {
            dataList.ToList().ForEach(x => x.DataSource = DataSource);
            List<string> lstsql = new List<string>();
            int dataRowCount = dataList.Max(x => x.WebSiteList.Count());
            string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count() * dataRowCount);
            int i = 0;
            DataTable insertDataTable = Data();
            insertDataTable.TableName = "SIRD_OPENDATA_WEBSITE_LIST";
            foreach (var data in dataList)
            {
                foreach (var website in data.WebSiteList)
                {
                    DataRow dr = insertDataTable.NewRow();
                    dr["OPENDATA_WEBSITE_KEY"] = key[i];
                    dr["OPENDATA_WEBSITE_SERIAL_KEY"] = 1;
                    dr["YEAR"] = data.Year;
                    dr["DATA_SOURCE"] = data.DataSource;
                    dr["UNIVERSITY_KEY"] = data.UniversityKey;
                    dr["CATEGORY"] = website.Category;
                    dr["WEB_ADDRESS"] = website.WebAddress;
                    dr["HAVE_DATA"] = Public.YN.Y.ToString();
                    dr["ACTIVE"] = Public.YN.N.ToString();
                    dr["TRX_DATE"] = IPEntities.GetSysDateTime();
                    dr["TRX_USER_KEY"] = "Robot";
                    dr["TRX_USER_SERIAL_KEY"] = 1;
                    insertDataTable.Rows.Add(dr);
                    i++;
                }
            }
            Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(insertDataTable);
        }

        public DataTable Data()
        {
            DataTable obj = new DataTable();
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("OPENDATA_WEBSITE_KEY");
            obj.Columns.Add("OPENDATA_WEBSITE_SERIAL_KEY", typeof(int));
            obj.Columns.Add("YEAR", typeof(int));
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("CATEGORY");
            obj.Columns.Add("WEB_ADDRESS");
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }
    }
}