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
    public partial class FrmSirdResearchAuthorization : BaseForm, InputDataAction<SIRD_RESEARCH_AUTHORIZATION_STATISTICS>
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
            List<SIRD_RESEARCH_AUTHORIZATION_STATISTICS> requirementList = new List<SIRD_RESEARCH_AUTHORIZATION_STATISTICS>();
            while (rows.MoveNext())
            {
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;


                #region Cell填值

                SIRD_RESEARCH_AUTHORIZATION_STATISTICS objRequirement = new SIRD_RESEARCH_AUTHORIZATION_STATISTICS();
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();
                    string HeaderValue = iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim();
                    if (HeaderValue == "年度")
                    {
                        objRequirement.YEAR = int.Parse(cellValue.ToString());
                        continue;
                    }
                    if (HeaderValue.Trim() == "學校代碼")
                    {
                        objRequirement.UNIVERSITY_ID = cellValue.ToString().PadLeft(4, '0');
                        objRequirement.UNIVERSITY_KEY = Public.GetUniversityKey(objRequirement.UNIVERSITY_ID.ToString());
                        continue;
                    }
                    // 中華民國:ROC
                    //美國: US
                    // 其他國家:OTHER
                    // 已授權:AUTHORISED
                    //專利權：PATENT
                    //新品種：NEW_ITEM
                    //專利權、新品種：TOTAL

                    ///高教 中華民國有實體審查專利公告數	中華民國有實體審查新品種數	
                    ///美國專利公告數	
                    ///其他國家有實體審查專利公告數	其他國家有實體審查新品種數	
                    ///已授權專利公告數	已授權新品種數

                    if (HeaderValue.Trim() == "中華民國有實體審查專利公告數")
                    {
                        objRequirement.AuthorizationList.Add(new Authorization { INVESTIGATE = "ROC", TYPE= "PATENT", COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "中華民國有實體審查新品種數")
                    {
                        objRequirement.AuthorizationList.Add(new Authorization { INVESTIGATE = "ROC", TYPE = "NEW_ITEM", COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "中華民國專利")
                    {
                        objRequirement.AuthorizationList.Add(new Authorization { INVESTIGATE = "ROC", TYPE = "TOTAL", COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "美國專利公告數")
                    {
                        objRequirement.AuthorizationList.Add(new Authorization { INVESTIGATE = "US", TYPE = "PATENT", COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "其他國家有實體審查專利公告數")
                    {
                        objRequirement.AuthorizationList.Add(new Authorization { INVESTIGATE = "OTHER", TYPE = "PATENT", COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "其他國家有實體審查新品種數")
                    {
                        objRequirement.AuthorizationList.Add(new Authorization { INVESTIGATE = "OTHER", TYPE = "NEW_ITEM", COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "國外專利")
                    {
                        objRequirement.AuthorizationList.Add(new Authorization { INVESTIGATE = "OTHER", TYPE = "TOTAL", COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "已授權專利公告數")
                    {
                        objRequirement.AuthorizationList.Add(new Authorization { INVESTIGATE = "AUTHORISED", TYPE = "PATENT", COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "已授權新品種數")
                    {
                        objRequirement.AuthorizationList.Add(new Authorization { INVESTIGATE = "AUTHORISED", TYPE = "NEW_ITEM", COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "授權數")
                    {
                        objRequirement.AuthorizationList.Add(new Authorization { INVESTIGATE = "AUTHORISED", TYPE = "TOTAL", COUNT = int.Parse(cellValue) });
                        continue;
                    }
                }
                #endregion Cell填值

                requirementList.Add(objRequirement);

            }
            Console.WriteLine($"file datas have readed  {timer.ElapsedMilliseconds}ms");
            Console.WriteLine($"file datas are validate begin  {timer.ElapsedMilliseconds}ms");
            Console.WriteLine($"file datas have validated   {timer.ElapsedMilliseconds}ms");
            Console.WriteLine($"datas start insert into datatable  {timer.ElapsedMilliseconds}ms");
            Execute(requirementList);
            return true;
        }

        public void Execute(IEnumerable<SIRD_RESEARCH_AUTHORIZATION_STATISTICS> dataList)
        {
            dataList.ToList().ForEach(x => x.DATA_SOURCE = DataSource);
            int dataRowCount = dataList.FirstOrDefault().AuthorizationList.Count();
            List<string> lstsql = new List<string>();
            //SysSeq api = new SysSeq();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count() * dataRowCount);
            int i = 0;

            DataTable insertDataTable = Data();
            insertDataTable.TableName = "SIRD_RESEARCH_AUTHORIZATION_STATISTICS";
            foreach (var data in dataList)
            {
                foreach (var item in data.AuthorizationList)
                {
                    DataRow dr = insertDataTable.NewRow();
                    dr["RESEARCH_AUTH_KEY"] = key[i].Replace('[', ' ').Replace(']', ' ').Trim();
                    dr["RESEARCH_AUTH_SERIAL_KEY"] = 1;
                    dr["YEAR"] = data.YEAR;
                    dr["DATA_SOURCE"] = data.DATA_SOURCE;
                    dr["UNIVERSITY_KEY"] = data.UNIVERSITY_KEY;
                    dr["INVESTIGATE"] = item.INVESTIGATE;
                    dr["TYPE"] = item.TYPE;
                    dr["COUNT"] = item.COUNT;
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
            Console.WriteLine($"data finish insert  {timer.ElapsedMilliseconds}ms");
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
            return obj;
        }
    }
}
