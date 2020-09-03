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
    public partial class FrmStatUniversityDropOutStudentStatistics : BaseForm, InputDataAction<STAT_DROP_OUT_STUDENT_STATISTICS>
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

        public FrmStatUniversityDropOutStudentStatistics()
        {
            InitializeComponent();
        }

        public FrmStatUniversityDropOutStudentStatistics(string strGet)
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
            List<STAT_DROP_OUT_STUDENT_STATISTICS> requirementList = new List<STAT_DROP_OUT_STUDENT_STATISTICS>();
            while (rows.MoveNext())
            {
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                STAT_DROP_OUT_STUDENT_STATISTICS objRequirement = new STAT_DROP_OUT_STUDENT_STATISTICS();
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();
                    string HeaderValue = iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim();
                    if (HeaderValue == "學年度")
                    {
                        objRequirement.YEAR = cellValue.ToString();
                    }
                    if (HeaderValue == "學期")
                    {
                        objRequirement.SEMESTER = cellValue.ToString();
                    }
                    if (HeaderValue.Trim() == "學校代碼")
                    {
                        objRequirement.UNIVERSITY_ID = cellValue.ToString().PadLeft(4, '0');
                        objRequirement.UNIVERSITY_KEY = Public.GetUniversityKey(objRequirement.UNIVERSITY_ID.ToString());
                    }
                    if (HeaderValue.Trim() == "日夜別")
                    {
                        objRequirement.DNS = cellValue.ToString();
                    }
                    if (HeaderValue.Trim() == "等級別")
                    {
                        objRequirement.LEVEL = cellValue.ToString();
                    }
                    if (HeaderValue.Trim() == "性別")
                    {
                        switch (cellValue)
                        {
                            case "男":
                                objRequirement.GENDER = Public.Gender.Male.ToString();
                                break;

                            case "女":
                                objRequirement.GENDER = Public.Gender.Female.ToString();
                                break;

                            default:
                                objRequirement.GENDER = cellValue.ToString();
                                break;
                        }
                    }
                    if (HeaderValue.Trim() == "班次")
                    {
                        objRequirement.CLASS = cellValue.ToString();
                    }
                    //因學業成績至學期底總退學人數 因操行成績至學期底總退學人數
                    //因志趣不合至學期底總退學人數 因逾期未註冊至學期底總退學人數
                    //因休學逾期未復學至學期底總退學人數 因懷孕至學期底總退學人數
                    //因育嬰至學期底總退學人數 因病至學期底總退學人數
                    //因工作需求至學期底總退學人數 其他至學期底總退學人數
                    if (HeaderValue.Trim() == "學生總人數")
                    {
                        SetStatDropOutStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }
                    if (HeaderValue.Trim() == "因學業成績至學期底總退學人數")
                    {
                        SetStatDropOutStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }
                    if (HeaderValue.Trim() == "因操行成績至學期底總退學人數")
                    {
                        SetStatDropOutStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }
                    if (HeaderValue.Trim() == "因志趣不合至學期底總退學人數")
                    {
                        SetStatDropOutStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }
                    if (HeaderValue.Trim() == "因逾期未註冊至學期底總退學人數")
                    {
                        SetStatDropOutStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }
                    if (HeaderValue.Trim() == "因休學逾期未復學至學期底總退學人數")
                    {
                        SetStatDropOutStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }
                    if (HeaderValue.Trim() == "因懷孕至學期底總退學人數")
                    {
                        SetStatDropOutStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }
                    if (HeaderValue.Trim() == "因育嬰至學期底總退學人數")
                    {
                        SetStatDropOutStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }
                    if (HeaderValue.Trim() == "因病至學期底總退學人數")
                    {
                        SetStatDropOutStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }
                    if (HeaderValue.Trim() == "因工作需求至學期底總退學人數")
                    {
                        SetStatDropOutStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }
                    if (HeaderValue.Trim() == "其他(不含死亡)至學期底總退學人數")
                    {
                        SetStatDropOutStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }
                    if (HeaderValue.Trim() == "因經濟困難至學期底總退學人數")
                    {
                        SetStatDropOutStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }
                    if (HeaderValue.Trim() == "因生涯規劃至學期底總退學人數")
                    {
                        SetStatDropOutStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }

                    if (HeaderValue.Trim() == "因傷病至學期底總退學人數")
                    {
                        SetStatDropOutStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }
                }

                #endregion Cell填值

                requirementList.Add(objRequirement);
            }
            Execute(requirementList);
            return true;
        }

        private void SetStatDropOutStudentData(ref STAT_DROP_OUT_STUDENT_STATISTICS TargetData, string HeaderValue, int CellValue)
        {
            TargetData.DetailFactor.Add(new FactorCount
            {
                //KEY = RowKey,
                STUDENT_STATUS = GetStudentStatus(HeaderValue),
                TERM = GetTermId(HeaderValue),
                FACTOR = GetFactorId(HeaderValue),
                COUNT = CellValue
            });
        }

        private string GetStudentStatus(string HeaderValue)
        {
            string _Status = string.Empty;
            if (HeaderValue.Trim().Contains("學生"))
                _Status = "Normal";
            if (HeaderValue.Trim().Contains("休學"))
                _Status = "Suspend";
            if (HeaderValue.Trim().Contains("退學"))
                _Status = "DropOut";
            if (string.IsNullOrEmpty(_Status))
                _Status = "-";
            return _Status;
        }

        private string GetTermId(string HeaderValue)
        {
            string _TermId = string.Empty;
            if (HeaderValue.Trim().Contains("學期內新辦理"))
                _TermId = "NEW";
            if (HeaderValue.Trim().Contains("至學期底"))
                _TermId = "TOTAL";
            if (string.IsNullOrEmpty(_TermId))
                _TermId = "-";
            return _TermId;
        }

        private string GetFactorId(string HeaderValue)
        {
            string _FactorId = string.Empty;
            if (HeaderValue.Trim().Contains("因學業成績"))
                _FactorId = "001";
            if (HeaderValue.Trim().Contains("因操行成績"))
                _FactorId = "002";
            if (HeaderValue.Trim().Contains("因志趣不合"))
                _FactorId = "003";
            if (HeaderValue.Trim().Contains("因逾期未註冊"))
                _FactorId = "004";
            if (HeaderValue.Trim().Contains("因休學逾期未復學"))
                _FactorId = "005";
            if (HeaderValue.Trim().Contains("因懷孕"))
                _FactorId = "006";
            if (HeaderValue.Trim().Contains("因育嬰"))
                _FactorId = "007";
            if (HeaderValue.Trim().Contains("因病"))
                _FactorId = "011";
            if (HeaderValue.Trim().Contains("因工作需求"))
                _FactorId = "012";
            if (HeaderValue.Trim().Contains("其他(不含死亡)"))
                _FactorId = "008";
            if (HeaderValue.Trim().Contains("因經濟困難"))
                _FactorId = "013";
            if (HeaderValue.Trim().Contains("因生涯規劃"))
                _FactorId = "014";
            if (HeaderValue.Trim().Contains("因傷病"))
                _FactorId = "015";
            if (string.IsNullOrEmpty(_FactorId))
                _FactorId = "-";
            return _FactorId;
        }

        public void Execute(IEnumerable<STAT_DROP_OUT_STUDENT_STATISTICS> dataList)
        {
            var periods = dataList.Select(x => new { Year = x.YEAR, Semester = x.SEMESTER }).Distinct().ToList();
            foreach (var period in periods)
            {
                string Mstkey = Public.GetRptMstKey(period.Year, period.Semester);
                dataList.Where(x => x.YEAR.Equals(period.Year) && x.SEMESTER.Equals(period.Semester)).ToList().ForEach(x => x.RPT_MST_KEY = Mstkey);
            }
            dataList.ToList().ForEach(x => x.DATA_SOURCE = DataSource);
            List<string> lstsql = new List<string>();
            //SysSeq api = new SysSeq();
            //int.Parse(dataList.Select(x => new { Count = x.DetialStudentList.Count() }).SingleOrDefault().ToString());
            //int dataRowCount = dataList.FirstOrDefault().DetailFactor.Count();
            //string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count() * dataRowCount);
            int i = 0;
            DataTable insertDataTable = Data();
            insertDataTable.TableName = "STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS";
            foreach (var data in dataList)
            {
                foreach (var student in data.DetailFactor)
                {
                    DataRow dr = insertDataTable.NewRow();
                    //dr["DROP_OUT_KEY"] = key[i].Replace('[', ' ').Replace(']', ' ').Trim();
                    //dr["DROP_OUT_SERIAL_KEY"] = 1;
                    dr["RPT_MST_KEY"] = data.RPT_MST_KEY;
                    dr["DATA_SOURCE"] = data.DATA_SOURCE;
                    dr["UNIVERSITY_KEY"] = data.UNIVERSITY_KEY;
                    dr["LEVEL"] = data.LEVEL;
                    dr["DNS"] = data.DNS;
                    dr["FACTOR"] = student.FACTOR == null ? "-" : student.FACTOR;
                    dr["IDENTITY_STATUS"] = student.STUDENT_STATUS;
                    dr["GENDER"] = data.GENDER;
                    dr["COUNT"] = student.COUNT;
                    //dr["HAVE_DATA"] = Public.YN.Y.ToString();
                    //dr["ACTIVE"] = Public.YN.N.ToString();
                    //dr["TRX_DATE"] = IPEntities.GetSysDateTime();
                    //dr["TRX_USER_KEY"] = "Robot";
                    //dr["TRX_USER_SERIAL_KEY"] = 1;
                    insertDataTable.Rows.Add(dr);
                    //lstsql.Add(CreateSql(data, student, key[i].Replace('[', ' ').Replace(']', ' ').Trim()));
                    i++;
                }
            }
            string Error = string.Empty;
            var query = from t in insertDataTable.AsEnumerable()
                        group t by new
                        {
                            RPT_MST_KEY = t.Field<string>("RPT_MST_KEY"),
                            DATA_SOURCE = t.Field<string>("DATA_SOURCE"),
                            UNIVERSITY_KEY = t.Field<string>("UNIVERSITY_KEY"),
                            LEVEL = t.Field<string>("LEVEL"),
                            DNS = t.Field<string>("DNS"),
                            FACTOR = t.Field<string>("FACTOR"),
                            IDENTITY_STATUS = t.Field<string>("IDENTITY_STATUS"),
                            GENDER = t.Field<string>("GENDER"),
                        } into StatUniversitySuspendStudent
                        select new
                        {
                            StatUniversitySuspendStudent.Key.RPT_MST_KEY,
                            StatUniversitySuspendStudent.Key.DATA_SOURCE,
                            StatUniversitySuspendStudent.Key.UNIVERSITY_KEY,
                            StatUniversitySuspendStudent.Key.LEVEL,
                            StatUniversitySuspendStudent.Key.DNS,
                            StatUniversitySuspendStudent.Key.FACTOR,
                            StatUniversitySuspendStudent.Key.IDENTITY_STATUS,
                            StatUniversitySuspendStudent.Key.GENDER,
                            COUNT = StatUniversitySuspendStudent.Sum(n => n.Field<int>("COUNT"))
                        };
            DataTable SumaryDataTable = Data();
            int RowIndex = 0;
            string[] key = IPEntities.GetsysKey("SEQ_RPT", query.Count());
            SumaryDataTable.TableName = "STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS";
            foreach (var row in query)
            {
                DataRow dr = SumaryDataTable.NewRow();
                dr["DROP_OUT_KEY"] = key[RowIndex].Trim();
                dr["DROP_OUT_SERIAL_KEY"] = 1;
                dr["RPT_MST_KEY"] = row.RPT_MST_KEY;
                dr["DATA_SOURCE"] = row.DATA_SOURCE;
                dr["UNIVERSITY_KEY"] = row.UNIVERSITY_KEY;
                dr["LEVEL"] = row.LEVEL;
                dr["DNS"] = row.DNS;
                dr["FACTOR"] = row.FACTOR == null ? "-" : row.FACTOR;
                dr["IDENTITY_STATUS"] = row.IDENTITY_STATUS;
                dr["GENDER"] = row.GENDER;
                dr["COUNT"] = row.COUNT;
                dr["HAVE_DATA"] = Public.YN.Y.ToString();
                dr["ACTIVE"] = Public.YN.N.ToString();
                dr["TRX_DATE"] = IPEntities.GetSysDateTime();
                dr["TRX_USER_KEY"] = "Robot";
                dr["TRX_USER_SERIAL_KEY"] = 1;
                SumaryDataTable.Rows.Add(dr);
                RowIndex++;
            }
            //Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
            Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(SumaryDataTable);
        }

        public DataTable Data()
        {
            DataTable obj = new DataTable();
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("DROP_OUT_KEY");
            obj.Columns.Add("DROP_OUT_SERIAL_KEY", typeof(int));
            obj.Columns.Add("RPT_MST_KEY");
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("LEVEL");
            obj.Columns.Add("DNS");
            obj.Columns.Add("FACTOR");
            obj.Columns.Add("IDENTITY_STATUS");
            obj.Columns.Add("GENDER");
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