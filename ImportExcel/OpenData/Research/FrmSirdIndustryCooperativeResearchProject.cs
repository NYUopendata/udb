using ImportExcel.Interface;
using IP_Web.DataAccess.IP;
using IP_Web.Domain.Research.Entities.SirdIndustryCooperativeResearchProject.API.DomainEventHandlers.CreateDataVerfied;
using IP_Web.Domain.Research.Entities.SirdIndustryCooperativeResearchProject.Domain;
using IP_Web.Domain.Research.Entities.SirdIndustryCooperativeResearchProject.Domain.Events;
using IP_Web.Domain.Research.FileOperation;
using IP_Web.Domain.Research.FileOperation.SirdIndustryCooperativeResearchProject;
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
    public partial class FrmSirdIndustryCooperativeResearchProject : BaseForm, InputDataAction<IndustryCooperativeResearchProject>
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public string DataSource = string.Empty;
        public string StudentStatus = string.Empty;
        public string FileName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;
        private bool IsTest = false;
        private Stopwatch timer;
        private IndustryCooperativeResearchProjectReport report;
        private IFileMapping<IndustryCooperativeResearchProject> fileColumnMapping;
        public FrmSirdIndustryCooperativeResearchProject()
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
                        timer.Start();
                        Console.WriteLine($"file datas start to read begin  {timer.ElapsedMilliseconds}ms");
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

        public  bool StudentImport(ISheet Sheet)
        {
            DataFormatter dataFormatter = new DataFormatter(CultureInfo.CurrentCulture);
            IRow iheaderRow = ISheet.GetRow(0);
            IEnumerator rows = ISheet.GetRowEnumerator();
            report = new IndustryCooperativeResearchProjectReport();
            fileColumnMapping = new IndustryCooperativeResearchProjectFileMapping();
            string[] contentHeader = iheaderRow.Cells.Select(x => x.ToString()).ToArray();
           fileColumnMapping.GetContentHeader(contentHeader);
            while (rows.MoveNext())
            {
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;
                #region Cell填值
                fileColumnMapping.CreateDataFormFile(contentHeader, row.Cells.Select(x => x.ToString()).ToArray());
                #endregion Cell填值
            }
            Console.WriteLine($"file datas have readed  {timer.ElapsedMilliseconds}ms");
            report.AddDataRowRange(fileColumnMapping.DataList);
            Console.WriteLine($"file datas are validate begin  {timer.ElapsedMilliseconds}ms");

            NegativeNumberVerfiedDomainEvent negativeNumberEvent= new NegativeNumberVerfiedDomainEvent(DataSource, report.DataList.ToList());
            NegativeNumberVerfiedDomainEventHandler negativeNumber = new NegativeNumberVerfiedDomainEventHandler();
            negativeNumber.Handle(negativeNumberEvent, CancellationToken.None).GetAwaiter();
            if(negativeNumber.ErrorList!=null)
            {
                foreach (var errorSpec in negativeNumber.ErrorList.Errors)
                {
                    Console.WriteLine($"{errorSpec.Message}");
                }
            }
            Console.WriteLine($"file datas have validated   {timer.ElapsedMilliseconds}ms");
            Console.WriteLine($"datas start insert into datatable  {timer.ElapsedMilliseconds}ms");
            Execute(report.DataList);
            return true;
        }

        public string CreateSql(IndustryCooperativeResearchProject obj, ResearchProject detial, string key)
        {
            
            
            string ExecuteSql = string.Format(@"INSERT INTO SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT
            (
            RESEARCH_PROJECT_KEY
            ,RESEARCH_PROJECT_SERIAL_KEY
            ,DATA_SOURCE
            ,YEAR
            ,UNIVERSITY_KEY
            ,REPRESENTATIVE_UNIT
            ,FUND_CATEGORY
            ,PROJECT_CATEGORY
            ,NT
            ,HAVE_DATA
            ,ACTIVE
            ,TRX_DATE
            ,TRX_USER_KEY
            ,TRX_USER_SERIAL_KEY)
            VALUES
            ('{0}','{1}','{2}','{3}'
            ,'{4}','{5}','{6}','{7}','{8}'
            ,'{9}','{10}','{11}','{12}','{13}')",
key
, 1
, obj.DataSource
, obj.Year
, obj.UniversityKey
, obj.RepresentativeUnit
, detial.FundCategoryId
, detial.ProjectCategoryId
, detial.Dollar
, 'Y'
, 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "Robot", 1);
            return ExecuteSql;
        }

        public void Execute(IEnumerable<IndustryCooperativeResearchProject> dataList)
        {
            dataList.ToList().ForEach(x => x.DataSource = DataSource);
            List<string> lstsql = new List<string>();
            //SysSeq api = new SysSeq();
            int dataRowCount = dataList.FirstOrDefault().ResearchProjects.Count();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count() * dataRowCount);
            DataTable univeristyData = Public.GetUniversity();
            int i = 0;
            foreach (var data in dataList)
            {
                DataRow[] drKey = univeristyData.Select($"UNIVERSITY_ID = '{data.UniversityId}'");
                data.UniversityKey = drKey.Length == 0 ? "-" : drKey[0]["UNIVERSITY_KEY"].ToString();
                foreach (var project in data.ResearchProjects)
                {
                    lstsql.Add(CreateSql(data, project, key[i].Replace('[', ' ').Replace(']', ' ').Trim()));
                    i++;
                }
            }
            string Error = string.Empty;
            if (!IsTest)
                Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
        }
    }
}