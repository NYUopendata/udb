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
    public partial class FrmStatUniversityLibeary : BaseForm, InputDataAction<STAT_UNIVERSITY_LIBEARY>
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

        public FrmStatUniversityLibeary()
        {
            InitializeComponent();
        }

        public FrmStatUniversityLibeary(string strGet)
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
            List<STAT_UNIVERSITY_LIBEARY> requirementList = new List<STAT_UNIVERSITY_LIBEARY>();
            while (rows.MoveNext())
            {
                //DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;


                #region Cell填值

                STAT_UNIVERSITY_LIBEARY objRequirement = new STAT_UNIVERSITY_LIBEARY();
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();
                    string HeaderValue = iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim();
                    if (HeaderValue == "學年度")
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
                    //總類 哲學類 宗教類 自然科學類	應用科學類	社會科學類	史地類(含世界史地類)	語言文學類	藝術類	外文圖書	期刊合訂本(含未以圖書編目 / 冊數)
                    // C1:總類
                    //C2: 哲學類
                    // C3:宗教類
                    // C4:自然科學類
                    // C5:應用科學類
                    // C6:社會科學類
                    // C7:史地類(含世界史地類)
                    //C8: 語言文學類
                    // C9:藝術類
                    // F1:外文圖書
                    // P1:期刊合訂本(未以圖書編目)
                    if (HeaderValue.Trim() == "總類")
                    {
                        objRequirement.LibearyItemList.Add(new LibearyItem { MIDEA ="C1", COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "哲學類")
                    {
                        objRequirement.LibearyItemList.Add(new LibearyItem { MIDEA = "C2", COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "宗教類")
                    {
                        objRequirement.LibearyItemList.Add(new LibearyItem { MIDEA = "C3", COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "自然科學類")
                    {
                        objRequirement.LibearyItemList.Add(new LibearyItem { MIDEA = "C4", COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "應用科學類")
                    {
                        objRequirement.LibearyItemList.Add(new LibearyItem { MIDEA = "C5", COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "社會科學類")
                    {
                        objRequirement.LibearyItemList.Add(new LibearyItem { MIDEA = "C6", COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "史地類(含世界史地類)")
                    {
                        objRequirement.LibearyItemList.Add(new LibearyItem { MIDEA = "C7", COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "語言文學類")
                    {
                        objRequirement.LibearyItemList.Add(new LibearyItem { MIDEA = "C8", COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "藝術類")
                    {
                        objRequirement.LibearyItemList.Add(new LibearyItem { MIDEA = "C9", COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "外文圖書")
                    {
                        objRequirement.LibearyItemList.Add(new LibearyItem { MIDEA = "F1", COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "期刊合訂本(含未以圖書編目/冊數)")
                    {
                        objRequirement.LibearyItemList.Add(new LibearyItem { MIDEA = "P1", COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    ///線上資料庫(種)	光碟及其他類型資料庫(種)	電子期刊(種)	電子書(種)	視聽資料(件)	報紙(種)	期刊中日文(種)	期刊西文(種)	
                     //E1: 線上資料庫
                    // E2:光碟及其他類型資料庫
                    // E3:電子期刊
                    // E4:電子書
                    // M1:微縮影片(單片)
                    //M2: 微縮影片(捲片)
                    //M3: 視聽資料
                    // O1:其他資料
                    // P2:報紙
                    // P3:期刊(中日文)
                    //P4: 期刊(西文)
                    if (HeaderValue.Trim() == "線上資料庫(種)")
                    {
                        objRequirement.LibearyItemList.Add(new LibearyItem { MIDEA = "E1", COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "光碟及其他類型資料庫(種)")
                    {
                        objRequirement.LibearyItemList.Add(new LibearyItem { MIDEA = "E2", COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "電子期刊(種)")
                    {
                        objRequirement.LibearyItemList.Add(new LibearyItem { MIDEA = "E3", COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "電子書(種)")
                    {
                        objRequirement.LibearyItemList.Add(new LibearyItem { MIDEA = "E4", COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "視聽資料(件)")
                    {
                        objRequirement.LibearyItemList.Add(new LibearyItem { MIDEA = "M3", COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "報紙(種)")
                    {
                        objRequirement.LibearyItemList.Add(new LibearyItem { MIDEA = "P2", COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "期刊中日文(種)")
                    {
                        objRequirement.LibearyItemList.Add(new LibearyItem { MIDEA = "P3", COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "期刊西文(種)")
                    {
                        objRequirement.LibearyItemList.Add(new LibearyItem { MIDEA = "P4", COUNT = int.Parse(cellValue) });
                        continue;
                    }

                    ///圖書閱覽座位數	借書(含視聽資料及其他館藏)人次	圖書(含視聽資料及其他館藏)借閱冊數	線上及光碟資料庫(含電子書及電子期刊)人次
                         //S1: 圖書閱覽座位數
                    // S2：借書(含視聽資料及其他館藏)人次
                    // S3：圖書(含視聽資料及其他館藏)借閱冊數
                    // S4：線上及光碟資料庫(含電子書及電子期刊)檢索人次
                    if (HeaderValue.Trim() == "圖書閱覽座位數")
                    {
                        objRequirement.LibearyItemList.Add(new LibearyItem { MIDEA = "S1", COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "借書(含視聽資料及其他館藏)人次")
                    {
                        objRequirement.LibearyItemList.Add(new LibearyItem { MIDEA = "S2", COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "圖書(含視聽資料及其他館藏)借閱冊數")
                    {
                        objRequirement.LibearyItemList.Add(new LibearyItem { MIDEA = "S3", COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "線上及光碟資料庫(含電子書及電子期刊)人次")
                    {
                        objRequirement.LibearyItemList.Add(new LibearyItem { MIDEA = "S4", COUNT = int.Parse(cellValue) });
                        continue;
                    }
                }
                #endregion Cell填值

                requirementList.Add(objRequirement);

            }
            Execute(requirementList);
            return true;
        }

        public void Execute(IEnumerable<STAT_UNIVERSITY_LIBEARY> dataList)
        {
            dataList.ToList().ForEach(x => x.DATA_SOURCE = DataSource);
            int dataRowCount = dataList.FirstOrDefault().LibearyItemList.Count();
            List<string> lstsql = new List<string>();
            //SysSeq api = new SysSeq();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count() * dataRowCount);
            int i = 0;

            DataTable insertDataTable = Data();
            insertDataTable.TableName = "STAT_UNIVERSITY_LIBEARY";
            foreach (var data in dataList)
            {
                foreach (var item in data.LibearyItemList)
                {
                    DataRow dr = insertDataTable.NewRow();
                    dr["UNIVERSITY_LIBEARY_KEY"] = key[i].Replace('[', ' ').Replace(']', ' ').Trim();
                    dr["UNIVERSITY_LIBEARY_SERIAL_KEY"] = 1;
                    dr["YEAR"] = data.YEAR;
                    dr["DATA_SOURCE"] = data.DATA_SOURCE;
                    dr["UNIVERSITY_KEY"] = data.UNIVERSITY_KEY;
                    dr["MIDEA"] = item.MIDEA;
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
            string Error = string.Empty;
            //Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
            Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(insertDataTable);
        }

        public DataTable Data()
        {

            DataTable obj = new DataTable();
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("UNIVERSITY_LIBEARY_KEY");
            obj.Columns.Add("UNIVERSITY_LIBEARY_SERIAL_KEY", typeof(int));
            obj.Columns.Add("YEAR");
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("MIDEA");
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
