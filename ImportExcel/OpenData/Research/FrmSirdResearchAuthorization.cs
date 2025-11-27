using ImportExcel.Interface;
using ImportExcel.OpenDataInputModel;
using IP_Web.DataAccess.IP;
using IP_Web.Domain.Research.Entities.SirdResearchAuthorization.Domain;
using IP_Web.Domain.Research.FileOperation;
using IP_Web.Domain.Research.FileOperation.ResearchAuthorizationItem;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ImportExcel.OpenData
{
    public partial class FrmSirdResearchAuthorization : BaseForm, InputDataAction<ResearchAuthorization>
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
        private bool IsTest = false;
        private Stopwatch timer;
        private ResearchAuthorizationReport report;
        private IFileMapping<ResearchAuthorization> fileColumnMapping;
        private const string TABLE_NAME = "SIRD_RESEARCH_AUTHORIZATION_STATISTICS";

        public FrmSirdResearchAuthorization()
        {
            InitializeComponent();
        }

        public FrmSirdResearchAuthorization(string strGet)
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
                        Console.WriteLine($"file datas start to read begin  {timer.ElapsedMilliseconds}ms");
                        StudentImport(ISheet);
                    }
                    catch (SqlException ex)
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
            DataFormatter dataFormatter = new DataFormatter(CultureInfo.CurrentCulture);
            IRow iheaderRow = ISheet.GetRow(0);
            IEnumerator rows = ISheet.GetRowEnumerator();
            string[] contentHeader = iheaderRow.Cells.Select(x => x.ToString()).ToArray();
            report = new ResearchAuthorizationReport();
            fileColumnMapping = new ResearchAuthorizationFileMapping();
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
                #endregion Cell填值
            }
            report.AddDataRowRange(fileColumnMapping.DataList);
            Console.WriteLine($"file datas have readed  {timer.ElapsedMilliseconds}ms");
            Console.WriteLine($"file datas are validate begin  {timer.ElapsedMilliseconds}ms");
            Console.WriteLine($"file datas have validated   {timer.ElapsedMilliseconds}ms");
            Console.WriteLine($"datas start insert into datatable  {timer.ElapsedMilliseconds}ms");
            Execute(report.DataList);
            return true;
        }

        public void Execute(IEnumerable<ResearchAuthorization> dataList)
        {
            dataList.ToList().ForEach(x => x.DataSource = DataSource);
            int dataRowCount = dataList.FirstOrDefault().AuthorizationItems.Count();
            List<string> lstsql = new List<string>();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count() * dataRowCount);
            int i = 0;

            DataTable insertDataTable = Data();
            insertDataTable.TableName = TABLE_NAME;
            DataTable univeristyData = Public.GetUniversity();
            foreach (var data in dataList)
            {
                DataRow[] drKey = univeristyData.Select($"UNIVERSITY_ID = '{data.UniversityId}'");
                foreach (var item in data.AuthorizationItems)
                {
                    DataRow dr = insertDataTable.NewRow();
                    dr["RESEARCH_AUTH_KEY"] = key[i].Replace('[', ' ').Replace(']', ' ').Trim();
                    dr["RESEARCH_AUTH_SERIAL_KEY"] = 1;
                    dr["YEAR"] = data.Year;
                    dr["DATA_SOURCE"] = data.DataSource;
                    dr["UNIVERSITY_KEY"] = drKey.Length == 0 ? "-" : drKey[0]["UNIVERSITY_KEY"];
                    dr["REPRESENTATIVE_UNIT"]=data.RepresentativeUnit;
                    dr["INVESTIGATE"] = item.Investigate;
                    dr["TYPE"] = item.Item;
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
            Console.WriteLine($"data finish insert  {timer.ElapsedMilliseconds}ms");
            Console.WriteLine($"table name  {TABLE_NAME}");
            string Error = string.Empty;
            if (!IsTest)
                Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(insertDataTable);
        }

        public DataTable Data()
        {

            DataTable obj = new DataTable();
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("RESEARCH_AUTH_KEY");
            obj.Columns.Add("RESEARCH_AUTH_SERIAL_KEY", typeof(int));
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("YEAR", typeof(int));
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("INVESTIGATE");
            obj.Columns.Add("TYPE");
            obj.Columns.Add("COUNT", typeof(int));
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            obj.Columns.Add("REPRESENTATIVE_UNIT");
            return obj;
        }
    }
}
