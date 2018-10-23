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
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ImportExcel.OpenData
{
    public partial class FrmStatUniversityAreaOfLand : BaseForm, InputDataAction<STAT_UNIVERSITY_AREA_OF_LAND>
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

        public FrmStatUniversityAreaOfLand()
        {
            InitializeComponent();
        }

        public FrmStatUniversityAreaOfLand(string strGet)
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
            List<STAT_UNIVERSITY_AREA_OF_LAND> requirementList = new List<STAT_UNIVERSITY_AREA_OF_LAND>();
            while (rows.MoveNext())
            {
                //DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;


                #region Cell填值

                STAT_UNIVERSITY_AREA_OF_LAND objRequirement = new STAT_UNIVERSITY_AREA_OF_LAND();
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
                    if (HeaderValue.Trim() == "縣市別")
                    {
                        objRequirement.COUNTY_ID = Public.GetCountID(Regex.Replace(cellValue, @"[\d-]", string.Empty).ToString().Trim());
                    }
                    //校舍總樓地板面積 校地面積總計  校舍基地    露天運動場地 其他校地    無法使用校地
                    //A:校舍總樓地板面積
                    //B: 學生宿舍床位數
                    //C:教職員宿舍單身床位
                    //D:教職員宿舍有眷戶數
                    //E:校地面積總計
                    //F:校舍基地
                    //G:露天運動場地
                    //H:其他校地
                    //I:無法使用校地
                    //J:室外游泳池
                    //L:室內游泳池
                    if (HeaderValue.Trim() == "校舍總樓地板面積")
                    {
                        objRequirement.ArchitectrueList.Add(new Architectrue { ARCHITECTRUE_TYPE = "A", AREA = int.Parse(cellValue, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "校地面積總計")
                    {
                        objRequirement.ArchitectrueList.Add(new Architectrue { ARCHITECTRUE_TYPE = "E", AREA = int.Parse(cellValue, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "校舍基地")
                    {
                        objRequirement.ArchitectrueList.Add(new Architectrue { ARCHITECTRUE_TYPE = "F", AREA = int.Parse(cellValue, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "露天運動場地")
                    {
                        objRequirement.ArchitectrueList.Add(new Architectrue { ARCHITECTRUE_TYPE = "G", AREA = int.Parse(cellValue, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "其他校地")
                    {
                        objRequirement.ArchitectrueList.Add(new Architectrue { ARCHITECTRUE_TYPE = "H", AREA = int.Parse(cellValue, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "無法使用校地")
                    {
                        objRequirement.ArchitectrueList.Add(new Architectrue { ARCHITECTRUE_TYPE = "I", AREA = int.Parse(cellValue, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign) });
                        continue;
                    }
                }
                #endregion Cell填值

                requirementList.Add(objRequirement);

            }
            Execute(requirementList);
            return true;
        }

        public void Execute(IEnumerable<STAT_UNIVERSITY_AREA_OF_LAND> dataList)
        {
            dataList.ToList().ForEach(x => x.DATA_SOURCE = DataSource);
            int dataRowCount = dataList.FirstOrDefault().ArchitectrueList.Count();
            List<string> lstsql = new List<string>();
            //SysSeq api = new SysSeq();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count() * dataRowCount);
            int i = 0;

            DataTable insertDataTable = Data();
            insertDataTable.TableName = "STAT_UNIVERSITY_AREA_OF_LAND";
            foreach (var data in dataList)
            {
                foreach (var item in data.ArchitectrueList)
                {
                    DataRow dr = insertDataTable.NewRow();
                    dr["LAND_KEY"] = key[i].Replace('[', ' ').Replace(']', ' ').Trim();
                    dr["LAND_SERIAL_KEY"] = 1;
                    dr["YEAR"] = data.YEAR;
                    dr["DATA_SOURCE"] = data.DATA_SOURCE;
                    dr["UNIVERSITY_KEY"] = data.UNIVERSITY_KEY;
                    dr["COUNTY_ID"] = data.COUNTY_ID;
                    dr["ARCHITECTRUE_TYPE"] = item.ARCHITECTRUE_TYPE;
                    dr["AREA"] = item.AREA;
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
            obj.Columns.Add("LAND_KEY");
            obj.Columns.Add("LAND_SERIAL_KEY", typeof(int));
            obj.Columns.Add("YEAR");
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("COUNTY_ID");
            obj.Columns.Add("ARCHITECTRUE_TYPE");
            obj.Columns.Add("Area", typeof(int));
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }
    }
}
