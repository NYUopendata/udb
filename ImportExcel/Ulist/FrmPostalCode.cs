using ImportExcel.Interface;
using ImportExcel.OpenDataInputModel;
using ImportExcel.UlistInputModel;
using IP_Web.DataAccess.IP;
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
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ImportExcel.Ulist
{
    public partial class FrmPostalCode : BaseForm, InputDataAction<ImportExcel.UlistInputModel.SYS_B_POSTAL_CODE>
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        private string FileName = string.Empty;
        public string DataSource = string.Empty;
        public string StudentStatus = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        XSSFWorkbook workbook;
        ISheet ISheet;

        public FrmPostalCode()
        {
            InitializeComponent();
        }

        public FrmPostalCode(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        public bool Initial()
        {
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
            List<ImportExcel.UlistInputModel.SYS_B_POSTAL_CODE> requirementList = new List<ImportExcel.UlistInputModel.SYS_B_POSTAL_CODE>();
            Stopwatch s = new Stopwatch();
            s.Start();//開始計時
            while (rows.MoveNext())
            {
                //DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;


                #region Cell填值

                ImportExcel.UlistInputModel.SYS_B_POSTAL_CODE objRequirement = new ImportExcel.UlistInputModel.SYS_B_POSTAL_CODE();
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();
                    string HeaderValue = iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim();
                    if (HeaderValue == "郵遞區號")
                    {
                        objRequirement.POSTAL_CODE = cellValue.ToString();
                        continue;
                    }
                    if (HeaderValue == "縣市名稱")
                    {
                        objRequirement.COUNTT_NAME = cellValue.ToString();
                        continue;
                    }
                    if (HeaderValue.Trim() == "鄉鎮市區")
                    {
                        objRequirement.DISTRICT_NAME = cellValue.ToString();
                        continue;
                    }
                    if (HeaderValue.Trim() == "原始路名")
                    {
                        objRequirement.ROAD_NAME = cellValue.ToString();
                        continue;
                    }
                    if (HeaderValue.Trim() == "投遞範圍")
                    {
                        objRequirement.DELIVERY_RANGE = cellValue.ToString();
                        continue;
                    }
                }
                #endregion Cell填值

                requirementList.Add(objRequirement);

            }
            s.Stop();//停止計時
            Console.WriteLine("耗時共: " + (s.ElapsedMilliseconds).ToString() + "毫秒");
            Execute(requirementList);
            return true;
        }

        public void Execute(IEnumerable<ImportExcel.UlistInputModel.SYS_B_POSTAL_CODE> dataList)
        {
            List<string> lstsql = new List<string>();
            //SysSeq api = new SysSeq();
            //string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count());
            //int i = 0;

            DataTable insertDataTable = Data();
            insertDataTable.TableName = "SYS_B_POSTAL_CODE";
            foreach (var data in dataList)
            {
                    DataRow dr = insertDataTable.NewRow();
                    dr["POSTAL_CODE"] = data.POSTAL_CODE ;
                    dr["COUNTT_NAME"] = data.COUNTT_NAME;
                    dr["DISTRICT_NAME"] = data.DISTRICT_NAME;
                    dr["ROAD_NAME"] = data.ROAD_NAME;
                    dr["DELIVERY_RANGE"] = data.DELIVERY_RANGE;
                    dr["ACTIVE"] = Public.YN.N.ToString();
                    dr["TRX_DATE"] = IPEntities.GetSysDateTime();
                    dr["TRX_USER_KEY"] = "Robot";
                    dr["TRX_USER_SERIAL_KEY"] = 1;
                    insertDataTable.Rows.Add(dr);
                    //lstsql.Add(CreateSql(data, student, key[i].Replace('[', ' ').Replace(']', ' ').Trim()));
                    //i++;
            }
            string Error = string.Empty;
            //Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
            Stopwatch s = new Stopwatch();
            s.Start();//開始計時
            Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(insertDataTable);
            s.Stop();//停止計時
            MessageBox.Show("總和: " + insertDataTable.Rows.Count.ToString() + "\n" + "耗時共: " + (s.ElapsedMilliseconds).ToString() + "毫秒");
        }

        public DataTable Data()
        {

            DataTable obj = new DataTable();
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("POSTAL_CODE");
            obj.Columns.Add("COUNTT_NAME");
            obj.Columns.Add("DISTRICT_NAME");
            obj.Columns.Add("ROAD_NAME");
            obj.Columns.Add("DELIVERY_RANGE");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }
    }
}
