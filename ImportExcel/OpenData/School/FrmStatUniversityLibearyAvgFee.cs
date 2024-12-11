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
    public partial class FrmStatUniversityLibearyAvgFee : BaseForm, InputDataAction<STAT_UNIVERSITY_LIBEARY_AVG_FEE>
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

        public FrmStatUniversityLibearyAvgFee()
        {
            InitializeComponent();
        }

        public FrmStatUniversityLibearyAvgFee(string strGet)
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
            List<STAT_UNIVERSITY_LIBEARY_AVG_FEE> requirementList = new List<STAT_UNIVERSITY_LIBEARY_AVG_FEE>();
            while (rows.MoveNext())
            {
                //DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                STAT_UNIVERSITY_LIBEARY_AVG_FEE objRequirement = new STAT_UNIVERSITY_LIBEARY_AVG_FEE();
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
                    ///104學年度購買圖書經費    104學年度學生數   104學年度每生平均圖書經費
                    ///103學年度購買圖書經費    103學年度學生數   103學年度每生平均圖書經費
                    ///102學年度購買圖書經費    102學年度學生數   102學年度每生平均圖書經費
                    ///近3學年度圖書經費之平均

                    if (HeaderValue.Trim() == $"{int.Parse(objRequirement.YEAR) - 2}學年度購買圖書經費")
                    {
                        objRequirement.CURRENT_BOOK_FEE = Math.Round(decimal.Parse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign), 0, MidpointRounding.AwayFromZero);
                        continue;
                    }
                    if (HeaderValue.Trim() == $"{int.Parse(objRequirement.YEAR) - 2}學年度學生數")
                    {
                        objRequirement.CURRENT_STUDENT_COUNT = int.Parse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign);
                        continue;
                    }

                    if (HeaderValue.Trim() == $"{int.Parse(objRequirement.YEAR) - 2}學年度每生平均圖書經費")
                    {
                        objRequirement.CURRENT_STUDENT_AVG_FEE = Math.Round(decimal.Parse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign), 0, MidpointRounding.AwayFromZero);
                        continue;
                    }

                    if (HeaderValue.Trim() == $"{int.Parse(objRequirement.YEAR) - 3}學年度購買圖書經費")
                    {
                        objRequirement.NEARLY_1_BOOK_FEE = Math.Round(decimal.Parse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign), 0, MidpointRounding.AwayFromZero);
                        continue;
                    }
                    if (HeaderValue.Trim() == $"{int.Parse(objRequirement.YEAR) - 3}學年度學生數")
                    {
                        objRequirement.NEARLY_1_STUDENT_COUNT = int.Parse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign);
                        continue;
                    }

                    if (HeaderValue.Trim() == $"{int.Parse(objRequirement.YEAR) - 3}學年度每生平均圖書經費")
                    {
                        objRequirement.NEARLY_1_STUDENT_AVG_FEE = Math.Round(decimal.Parse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign), 0, MidpointRounding.AwayFromZero);
                        continue;
                    }

                    if (HeaderValue.Trim() == $"{int.Parse(objRequirement.YEAR) - 4}學年度購買圖書經費")
                    {
                        objRequirement.NEARLY_2_BOOK_FEE = Math.Round(decimal.Parse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign), 0, MidpointRounding.AwayFromZero);
                        continue;
                    }
                    if (HeaderValue.Trim() == $"{int.Parse(objRequirement.YEAR) - 4}學年度學生數")
                    {
                        objRequirement.NEARLY_2_STUDENT_COUNT = int.Parse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign);
                        continue;
                    }
                    if (HeaderValue.Trim() == $"{int.Parse(objRequirement.YEAR) - 4}學年度每生平均圖書經費")
                    {
                        objRequirement.NEARLY_2_STUDENT_AVG_FEE = Math.Round(decimal.Parse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign), 0, MidpointRounding.AwayFromZero);
                        continue;
                    }
                    if (HeaderValue.Trim() == "近3學年度圖書經費之平均")
                    {
                        objRequirement.NEARLY_3_BOOK_FEE = Math.Round(decimal.Parse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign), 0, MidpointRounding.AwayFromZero);
                        continue;
                    }
                }

                #endregion Cell填值

                requirementList.Add(objRequirement);
            }
            Execute(requirementList);
            return true;
        }

        public void Execute(IEnumerable<STAT_UNIVERSITY_LIBEARY_AVG_FEE> dataList)
        {
            dataList.ToList().ForEach(x => x.DATA_SOURCE = DataSource);
            List<string> lstsql = new List<string>();
            //SysSeq api = new SysSeq();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count());
            int i = 0;

            DataTable insertDataTable = Data();
            insertDataTable.TableName = "STAT_UNIVERSITY_LIBEARY_AVG_FEE";
            foreach (var data in dataList)
            {
                DataRow dr = insertDataTable.NewRow();
                dr["LIBEARY_AVG_FEE_KEY"] = key[i].Replace('[', ' ').Replace(']', ' ').Trim();
                dr["LIBEARY_AVG_FEE_SERIAL_KEY"] = 1;
                dr["YEAR"] = data.YEAR;
                dr["DATA_SOURCE"] = data.DATA_SOURCE;
                dr["UNIVERSITY_KEY"] = data.UNIVERSITY_KEY;
                dr["CURRENT_BOOK_FEE"] = data.CURRENT_BOOK_FEE;
                dr["CURRENT_STUDENT_COUNT"] = data.CURRENT_STUDENT_COUNT;
                dr["CURRENT_STUDENT_AVG_FEE"] = data.CURRENT_STUDENT_AVG_FEE;

                dr["NEARLY_1_BOOK_FEE"] = data.NEARLY_1_BOOK_FEE;
                dr["NEARLY_1_STUDENT_COUNT"] = data.NEARLY_1_STUDENT_COUNT;
                dr["NEARLY_1_STUDENT_AVG_FEE"] = data.NEARLY_1_STUDENT_AVG_FEE;

                dr["NEARLY_2_BOOK_FEE"] = data.NEARLY_2_BOOK_FEE;
                dr["NEARLY_2_STUDENT_COUNT"] = data.NEARLY_2_STUDENT_COUNT;
                dr["NEARLY_2_STUDENT_AVG_FEE"] = data.NEARLY_2_STUDENT_AVG_FEE;

                dr["NEARLY_3_BOOK_FEE"] = data.NEARLY_3_BOOK_FEE;
                dr["HAVE_DATA"] = Public.YN.Y.ToString();
                dr["ACTIVE"] = Public.YN.N.ToString();
                dr["TRX_DATE"] = IPEntities.GetSysDateTime();
                dr["TRX_USER_KEY"] = "Robot";
                dr["TRX_USER_SERIAL_KEY"] = 1;
                insertDataTable.Rows.Add(dr);
                //lstsql.Add(CreateSql(data, student, key[i].Replace('[', ' ').Replace(']', ' ').Trim()));
                i++;
            }
            string Error = string.Empty;
            Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(insertDataTable);
        }

        public DataTable Data()
        {
            DataTable obj = new DataTable();
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("LIBEARY_AVG_FEE_KEY");
            obj.Columns.Add("LIBEARY_AVG_FEE_SERIAL_KEY", typeof(int));
            obj.Columns.Add("YEAR");
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("CURRENT_BOOK_FEE", typeof(decimal));
            obj.Columns.Add("CURRENT_STUDENT_COUNT", typeof(int));
            obj.Columns.Add("CURRENT_STUDENT_AVG_FEE", typeof(decimal));

            obj.Columns.Add("NEARLY_1_BOOK_FEE", typeof(decimal));
            obj.Columns.Add("NEARLY_1_STUDENT_COUNT", typeof(int));
            obj.Columns.Add("NEARLY_1_STUDENT_AVG_FEE", typeof(decimal));

            obj.Columns.Add("NEARLY_2_BOOK_FEE", typeof(decimal));
            obj.Columns.Add("NEARLY_2_STUDENT_COUNT", typeof(int));
            obj.Columns.Add("NEARLY_2_STUDENT_AVG_FEE", typeof(decimal));

            obj.Columns.Add("NEARLY_3_BOOK_FEE", typeof(decimal));
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }
    }
}