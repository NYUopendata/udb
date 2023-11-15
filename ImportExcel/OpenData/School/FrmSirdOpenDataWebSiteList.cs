using ImportExcel.Interface;
using ImportExcel.OpenDataInputModel.School;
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
            List<SirdOpenDataWebSiteList> requirementList = new List<SirdOpenDataWebSiteList>();
            while (rows.MoveNext())
            {
                //DataRow dr = dt.NewRow();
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
                    string HeaderValue = iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim();
                    //學年度 學校代碼   學校名稱 學校財團法人名稱    類別 性別  姓名 本屆屆數    本屆任期起日 本屆任期迄日

                    if (HeaderValue == "學年度")
                    {
                        objRequirement.Year = cellValue.ToString();
                    }
                    if (HeaderValue.Trim() == "學校代碼")
                    {
                        objRequirement.UniversityId = cellValue.ToString().PadLeft(4, '0');
                        objRequirement.UniversityKey = Public.GetUniversityKey(
                            objRequirement.UniversityId.ToString());
                    }
                    //課程資訊公開：COURSE
                    //採購案件公告：PURCHASE
                    //學校資訊公開：IR

                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("課程資訊公開網址"))
                    {
                        objRequirement.WebSiteList.Add(new WebSite { Category = "COURSE", WebAddress = cellValue });
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("採購案件公告網址"))
                    {
                        objRequirement.WebSiteList.Add(new WebSite { Category = "PURCHASE", WebAddress = cellValue });
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("採購案件公告網址2"))
                    {
                        objRequirement.WebSiteList.Add(new WebSite { Category = "PURCHASE2", WebAddress = cellValue });
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學校資訊公開網址"))
                    {
                        objRequirement.WebSiteList.Add(new WebSite { Category = "IR", WebAddress = cellValue });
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
            Execute(requirementList);
            return true;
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