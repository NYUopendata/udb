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
        XSSFWorkbook workbook;
        ISheet ISheet;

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
            return true;
        }

        public bool Check()
        {
            throw new NotImplementedException();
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

                    if (HeaderValue.Trim() == "科技部")
                    {
                        objRequirement.OrganizeList.Add(new Organize { ORGANIZE = "A", DOLLAR = int.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "經濟部")
                    {
                        objRequirement.OrganizeList.Add(new Organize { ORGANIZE = "B", DOLLAR = int.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "農委會")
                    {
                        objRequirement.OrganizeList.Add(new Organize { ORGANIZE = "C", DOLLAR = int.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "內政部")
                    {
                        objRequirement.OrganizeList.Add(new Organize { ORGANIZE = "D", DOLLAR = int.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "衛生福利部")
                    {
                        objRequirement.OrganizeList.Add(new Organize { ORGANIZE = "E", DOLLAR = int.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "原子能委員會")
                    {
                        objRequirement.OrganizeList.Add(new Organize { ORGANIZE = "H", DOLLAR = int.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "勞動部")
                    {
                        objRequirement.OrganizeList.Add(new Organize { ORGANIZE = "I", DOLLAR = int.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "中研院")
                    {
                        objRequirement.OrganizeList.Add(new Organize { ORGANIZE = "J", DOLLAR = int.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "故宮博物院")
                    {
                        objRequirement.OrganizeList.Add(new Organize { ORGANIZE = "K", DOLLAR = int.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "其他部會")
                    {
                        objRequirement.OrganizeList.Add(new Organize { ORGANIZE = "L", DOLLAR = int.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "不須繳交科發基金之金額")
                    {
                        objRequirement.OrganizeList.Add(new Organize { ORGANIZE = "M", DOLLAR = int.Parse(cellValue) });
                        continue;
                    }
                }
                #endregion Cell填值

                requirementList.Add(objRequirement);

            }
            Execute(requirementList);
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
                    dr["ORGANIZE"] = item.ORGANIZE;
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
            obj.Columns.Add("INTELLECTUAL_KEY");
            obj.Columns.Add("INTELLECTUAL_SERIAL_KEY", typeof(int));
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("YEAR", typeof(int));
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("ORGANIZE");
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
