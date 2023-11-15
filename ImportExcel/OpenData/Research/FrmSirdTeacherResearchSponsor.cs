using ImportExcel.Interface;
using ImportExcel.OpenDataInputModel;
using IP_Web.DataAccess.IP;
using IP_Web.Domain.Research.Entities.SirdTeacherResearchSponsor.Domain;
using IP_Web.Domain.Research.FileOperation;
using IP_Web.Domain.Research.FileOperation.SirdTeacherResearchSponsor;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace ImportExcel.OpenData
{
    public partial class FrmSirdTeacherResearchSponsor : BaseForm, InputDataAction<TeacherResearchSponsor>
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
        private TeacherResearchSponsorReport report;
        private IFileMapping<TeacherResearchSponsor> fileColumnMapping;
        private bool IsTest = false;
        private Stopwatch timer;
        private string ErrorPath;

        public FrmSirdTeacherResearchSponsor()
        {
            InitializeComponent();
        }

        public FrmSirdTeacherResearchSponsor(string strGet)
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
                ErrorPath = Path.Combine(Path.GetDirectoryName(FileName), "問題");
                if (!Directory.Exists(ErrorPath))
                    Directory.CreateDirectory(ErrorPath);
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
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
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
            report = new TeacherResearchSponsorReport();
            fileColumnMapping = new TeacherResearchSponsorFileMapping();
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

                //requirementList.Add(objRequirement);
            }
            Console.WriteLine($"file datas have readed  {timer.ElapsedMilliseconds}ms");
            report.AddDataRowRange(fileColumnMapping.DataList);
            Console.WriteLine($"file datas are validate begin  {timer.ElapsedMilliseconds}ms");

            Console.WriteLine($"file datas have validated   {timer.ElapsedMilliseconds}ms");
            Console.WriteLine($"datas start insert into datatable  {timer.ElapsedMilliseconds}ms");
            Execute(report.DataList);
            return true;
        }

        public void Execute(IEnumerable<TeacherResearchSponsor> dataList)
        {
            dataList.ToList().ForEach(x => x.DataSource = DataSource);
            int dataRowCount = dataList.FirstOrDefault().Sponsors.Count();
            List<string> lstsql = new List<string>();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count() * dataRowCount);
            int i = 0;
            DataTable insertDataTable = Data();
            insertDataTable.TableName = "SIRD_TEACHER_RESEARCH_SPONSOR";
            DataTable univeristyData = Public.GetUniversity();
            foreach (var data in dataList)
            {
                DataRow[] drKey = univeristyData.Select($"UNIVERSITY_ID = '{data.UniversityId}'");
                if (data.Sponsors.Any(x => x.Dollar < 0))
                    Console.WriteLine($"學校代碼：{data.UniversityId},學校名稱：{data.UniversityName},學系代碼：{data.DepartmentName},學系名稱：{data.DepartmentName},計畫名稱：{data.ProjectName},金額負數");

                foreach (var item in data.Sponsors)
                {
                    DataRow dr = insertDataTable.NewRow();
                    dr["RESEARCH_SPONSOR_KEY"] = key[i].Replace('[', ' ').Replace(']', ' ').Trim();
                    dr["RESEARCH_SPONSOR_SERIAL_KEY"] = 1;
                    dr["YEAR"] = data.Year;
                    dr["DATA_SOURCE"] = data.DataSource;
                    dr["UNIVERSITY_KEY"] = drKey.Length == 0 ? "-" : drKey[0]["UNIVERSITY_KEY"];
                    dr["DEPARTMENT_ID"] = data.ISECEDId;
                    dr["ISCED_ID"] = data.ISECEDId;
                    dr["DEPARTMENT_NAME"] = data.DepartmentName;
                    dr["DIRECTOR_TYPE"] = data.DirectorTypeId;
                    dr["DIRECTOR"] = "-";
                    dr["PROJECT_ID"] = "-";
                    dr["PROJECT_NAME"] = data.ProjectName;
                    dr["SPONSOR"] = item.Id;
                    dr["DOLLAR"] = item.Dollar;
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
            if (!IsTest)
                Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(insertDataTable);
        }

        public DataTable Data()
        {
            DataTable obj = new DataTable();
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("RESEARCH_SPONSOR_KEY");
            obj.Columns.Add("RESEARCH_SPONSOR_SERIAL_KEY", typeof(int));
            obj.Columns.Add("YEAR", typeof(int));
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("DEPARTMENT_ID");
            obj.Columns.Add("ISCED_ID");
            obj.Columns.Add("DEPARTMENT_NAME");
            obj.Columns.Add("DIRECTOR_TYPE");
            obj.Columns.Add("DIRECTOR");
            obj.Columns.Add("PROJECT_ID");
            obj.Columns.Add("PROJECT_NAME");
            obj.Columns.Add("SPONSOR");
            obj.Columns.Add("DOLLAR", typeof(int));
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }
    }
}