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
    public partial class FrmStatRegularTeacherGrowthRate : BaseForm, InputDataAction<STAT_REGULAR_TEACHER_GROWTH_RATE>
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

        public FrmStatRegularTeacherGrowthRate()
        {
            InitializeComponent();
        }

        public FrmStatRegularTeacherGrowthRate(string strGet)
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
            if (FileName.Contains("專任"))
                Regular = "Full";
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
            List<STAT_REGULAR_TEACHER_GROWTH_RATE> requirementList = new List<STAT_REGULAR_TEACHER_GROWTH_RATE>();
            while (rows.MoveNext())
            {
                //DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                STAT_REGULAR_TEACHER_GROWTH_RATE objRequirement = new STAT_REGULAR_TEACHER_GROWTH_RATE();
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
                    ///專任教師數106學年 專任教師數105學年度 專任教師數104學年 專任教師數103學年度

                    if (HeaderValue.Trim() == $"專任教師數{int.Parse(objRequirement.YEAR)}學年度")
                    {
                        objRequirement.CURRENT_TEACHER_COUNT = int.Parse(cellValue.ToString());
                        continue;
                    }
                    if (HeaderValue.Trim() == $"專任教師數{int.Parse(objRequirement.YEAR) - 1}學年度")
                    {
                        objRequirement.NEARLY_1_TEACHER_COUNT = int.Parse(cellValue.ToString());
                        continue;
                    }

                    if (HeaderValue.Trim() == $"專任教師數{int.Parse(objRequirement.YEAR) - 2}學年度")
                    {
                        objRequirement.NEARLY_2_TEACHER_COUNT = int.Parse(cellValue.ToString());
                        continue;
                    }

                    if (HeaderValue.Trim() == $"專任教師數{int.Parse(objRequirement.YEAR) - 3}學年度")
                    {
                        objRequirement.NEARLY_3_TEACHER_COUNT = int.Parse(cellValue.ToString());
                        continue;
                    }
                    ///專任教師增減比率106學年度	專任教師增減比率105學年度	專任教師增減比率104學年度
                    if (HeaderValue.Trim() == $"專任教師增減比率{int.Parse(objRequirement.YEAR)}學年度")
                    {
                        objRequirement.CURRENT_GROWTH_RATE = Math.Floor( decimal.Parse(cellValue.ToString(), NumberStyles.Number)*10000)/10000;
                        continue;
                    }

                    if (HeaderValue.Trim() == $"專任教師增減比率{int.Parse(objRequirement.YEAR) - 1}學年度")
                    {
                        objRequirement.NEARLY_1_GROWTH_RATE = Math.Floor(decimal.Parse(cellValue.ToString(), NumberStyles.Number) * 10000) / 10000;
                        continue;
                    }

                    if (HeaderValue.Trim() == $"專任教師增減比率{int.Parse(objRequirement.YEAR) - 2}學年度")
                    {
                        objRequirement.NEARLY_2_GROWTH_RATE = Math.Floor(decimal.Parse(cellValue.ToString(), NumberStyles.Number) * 10000) / 10000;
                        continue;
                    }
                }

                #endregion Cell填值

                requirementList.Add(objRequirement);
            }
            Execute(requirementList);
            return true;
        }

        public void Execute(IEnumerable<STAT_REGULAR_TEACHER_GROWTH_RATE> dataList)
        {
            dataList.ToList().ForEach(x => x.DATA_SOURCE = DataSource);

            dataList.ToList().ForEach(x => x.REGULAR = this.Regular);
            List<string> lstsql = new List<string>();
            //SysSeq api = new SysSeq();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count());
            int i = 0;

            DataTable insertDataTable = Data();
            insertDataTable.TableName = "STAT_REGULAR_TEACHER_GROWTH_RATE";
            foreach (var data in dataList)
            {
                DataRow dr = insertDataTable.NewRow();
                dr["TEACHER_GROWTH_RATE_KEY"] = key[i].Replace('[', ' ').Replace(']', ' ').Trim();
                dr["TEACHER_GROWTH_RATE_SERIAL_KEY"] = 1;
                dr["YEAR"] = data.YEAR;
                dr["DATA_SOURCE"] = data.DATA_SOURCE;
                dr["UNIVERSITY_KEY"] = data.UNIVERSITY_KEY;
                dr["REGULAR"] = data.REGULAR;
                dr["CURRENT_TEACHER_COUNT"] = data.CURRENT_TEACHER_COUNT;
                dr["NEARLY_1_TEACHER_COUNT"] = data.NEARLY_1_TEACHER_COUNT;
                dr["NEARLY_2_TEACHER_COUNT"] = data.NEARLY_2_TEACHER_COUNT;
                dr["NEARLY_3_TEACHER_COUNT"] = data.NEARLY_3_TEACHER_COUNT;
                dr["CURRENT_GROWTH_RATE"] = data.CURRENT_GROWTH_RATE;
                dr["NEARLY_1_GROWTH_RATE"] = data.NEARLY_1_GROWTH_RATE;
                dr["NEARLY_2_GROWTH_RATE"] = data.NEARLY_2_GROWTH_RATE;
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
            obj.Columns.Add("TEACHER_GROWTH_RATE_KEY");
            obj.Columns.Add("TEACHER_GROWTH_RATE_SERIAL_KEY", typeof(int));
            obj.Columns.Add("YEAR");
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("REGULAR");
            obj.Columns.Add("CURRENT_TEACHER_COUNT", typeof(int));
            obj.Columns.Add("NEARLY_1_TEACHER_COUNT", typeof(int));
            obj.Columns.Add("NEARLY_2_TEACHER_COUNT", typeof(int));
            obj.Columns.Add("NEARLY_3_TEACHER_COUNT", typeof(int));
            obj.Columns.Add("CURRENT_GROWTH_RATE", typeof(decimal));
            obj.Columns.Add("NEARLY_1_GROWTH_RATE", typeof(decimal));
            obj.Columns.Add("NEARLY_2_GROWTH_RATE", typeof(decimal));
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }
    }
}