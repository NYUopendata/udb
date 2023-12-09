using ImportExcel.Interface;
using ImportExcel.OpenDataInputModel;
using IP_Web.DataAccess.IP;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace ImportExcel.OpenData
{
    public partial class FrmStatSuspendStudentStatistics : BaseForm, InputDataAction<STAT_SUSPEND_STUDENT_STATISTICS>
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

        public FrmStatSuspendStudentStatistics()
        {
            InitializeComponent();
        }

        public FrmStatSuspendStudentStatistics(string strGet)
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
            List<STAT_SUSPEND_STUDENT_STATISTICS> requirementList = new List<STAT_SUSPEND_STUDENT_STATISTICS>();
            while (rows.MoveNext())
            {
                //DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                STAT_SUSPEND_STUDENT_STATISTICS objRequirement = new STAT_SUSPEND_STUDENT_STATISTICS();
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
                    if (HeaderValue == "學期")
                    {
                        objRequirement.SEMESTER = cellValue.ToString();
                        continue;
                    }
                    if (HeaderValue.Trim() == "學校代碼")
                    {
                        objRequirement.UNIVERSITY_ID = cellValue.ToString().PadLeft(4, '0');
                        objRequirement.UNIVERSITY_KEY = Public.GetUniversityKey(objRequirement.UNIVERSITY_ID.ToString());
                        continue;
                    }
                    if (HeaderValue.Trim() == "科系代碼")
                    {
                        objRequirement.DEPARTMENT_ID = cellValue.ToString();
                        continue;
                    }
                    if (HeaderValue.Trim() == "科系名稱")
                    {
                        objRequirement.DEPARTMENT_NAME = cellValue.ToString();
                        continue;
                    }
                    if (HeaderValue.Trim() == "日夜別")
                    {
                        objRequirement.DNS = cellValue.ToString();
                        continue;
                    }
                    if (HeaderValue.Trim() == "等級別")
                    {
                        objRequirement.LEVEL = cellValue.ToString();
                        continue;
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
                        continue;
                    }
                    if (HeaderValue.Trim() == "班次")
                    {
                        objRequirement.CLASS = cellValue.ToString();
                        continue;
                    }
                    //因病學期內新辦理休學人數 因經濟困難學期內新辦理休學人數 因學業成績學期內新辦理休學人數
                    //因志趣不合學期內新辦理休學人數 因工作需求學期內新辦理休學人數
                    //因懷孕學期內新辦理休學人數   因育嬰學期內新辦理休學人數 其他學期內新辦理休學人數
                    if (HeaderValue.Trim() == "學生總人數")
                    {
                        SetStatSuspendStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }

                    if (HeaderValue.Trim() == "因病學期內新辦理休學人數")
                    {
                        SetStatSuspendStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }
                    if (HeaderValue.Trim() == "因經濟困難學期內新辦理休學人數")
                    {
                        SetStatSuspendStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }
                    if (HeaderValue.Trim() == "因學業成績學期內新辦理休學人數")
                    {
                        SetStatSuspendStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }
                    if (HeaderValue.Trim() == "因志趣不合學期內新辦理休學人數")
                    {
                        SetStatSuspendStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }
                    if (HeaderValue.Trim() == "因工作需求學期內新辦理休學人數")
                    {
                        SetStatSuspendStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }
                    if (HeaderValue.Trim() == "因懷孕學期內新辦理休學人數")
                    {
                        SetStatSuspendStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }
                    if (HeaderValue.Trim() == "因育嬰學期內新辦理休學人數")
                    {
                        SetStatSuspendStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }
                    if (HeaderValue.Trim() == "其他學期內新辦理休學人數")
                    {
                        SetStatSuspendStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }
                    //因兵役學期內新辦理休學人數
                    if (HeaderValue.Trim() == "因兵役學期內新辦理休學人數")
                    {
                        SetStatSuspendStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }
                    //因出國學期內新辦理休學人數
                    if (HeaderValue.Trim() == "因出國學期內新辦理休學人數")
                    {
                        SetStatSuspendStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }
                    //因論文學期內新辦理休學人數
                    if (HeaderValue.Trim() == "因論文學期內新辦理休學人數")
                    {
                        SetStatSuspendStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }
                    //因適應不良學期內新辦理休學人數
                    if (HeaderValue.Trim() == "因適應不良學期內新辦理休學人數")
                    {
                        SetStatSuspendStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }
                    //因家人傷病學期內新辦理休學人數
                    if (HeaderValue.Trim() == "因家人傷病學期內新辦理休學人數")
                    {
                        SetStatSuspendStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }
                    //因考試訓練學期內新辦理休學人數
                    if (HeaderValue.Trim() == "因考試訓練學期內新辦理休學人數")
                    {
                        SetStatSuspendStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }
                    //因傷病學期內新辦理休學人數
                    if (HeaderValue.Trim() == "因傷病學期內新辦理休學人數")
                    {
                        SetStatSuspendStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }
                    //因逾期未註冊、繳費、選課學期內新辦理休學人數
                    if (HeaderValue.Trim() == "因逾期未註冊、繳費、選課學期內新辦理休學人數")
                    {
                        SetStatSuspendStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }

                    //因病至學期底總休學人數 因經濟困難至學期底總休學人數  因學業成績至學期底總休學人數
                    //因志趣不合至學期底總休學人數  因工作需求至學期底總休學人數
                    //因懷孕至學期底總休學人數    因育嬰至學期底總休學人數 其他至學期底總休學人數

                    if (HeaderValue.Trim() == "因病至學期底總休學人數")
                    {
                        SetStatSuspendStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }
                    if (HeaderValue.Trim() == "因經濟困難至學期底總休學人數")
                    {
                        SetStatSuspendStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }
                    if (HeaderValue.Trim() == "因學業成績至學期底總休學人數")
                    {
                        SetStatSuspendStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }
                    if (HeaderValue.Trim() == "因志趣不合至學期底總休學人數")
                    {
                        SetStatSuspendStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }
                    if (HeaderValue.Trim() == "因工作需求至學期底總休學人數")
                    {
                        SetStatSuspendStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }
                    if (HeaderValue.Trim() == "因懷孕至學期底總休學人數")
                    {
                        SetStatSuspendStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }
                    if (HeaderValue.Trim() == "因育嬰至學期底總休學人數")
                    {
                        SetStatSuspendStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }
                    if (HeaderValue.Trim() == "其他至學期底總休學人數")
                    {
                        SetStatSuspendStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }
                    //因兵役學期內新辦理休學人數
                    if (HeaderValue.Trim() == "因兵役至學期底總休學人數")
                    {
                        SetStatSuspendStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }
                    //因出國學期內新辦理休學人數
                    if (HeaderValue.Trim() == "因出國至學期底總休學人數")
                    {
                        SetStatSuspendStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }
                    //因論文學期內新辦理休學人數
                    if (HeaderValue.Trim() == "因論文至學期底總休學人數")
                    {
                        SetStatSuspendStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }
                    //因適應不良學期內新辦理休學人數
                    if (HeaderValue.Trim() == "因適應不良至學期底總休學人數")
                    {
                        SetStatSuspendStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }
                    //因家人傷病學期內新辦理休學人數
                    if (HeaderValue.Trim() == "因家人傷病至學期底總休學人數")
                    {
                        SetStatSuspendStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }
                    //因考試訓練學期內新辦理休學人數
                    if (HeaderValue.Trim() == "因考試訓練至學期底總休學人數")
                    {
                        SetStatSuspendStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }
                    //因考試訓練學期內新辦理休學人數
                    if (HeaderValue.Trim() == "因傷病至學期底總休學人數")
                    {
                        SetStatSuspendStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }
                    //因考試訓練學期內新辦理休學人數
                    if (HeaderValue.Trim() == "因逾期未註冊、繳費、選課至學期底總休學人數")
                    {
                        SetStatSuspendStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }
                    //傷病學生自請休學原因至學期底總休學人數
                    //經濟困難學生自請休學原因至學期底總休學人數
                    //就讀學校、科系不符期待學生自請休學原因至學期底總休學人數
                    //學業成績不佳學生自請休學原因至學期底總休學人數
                    //工作學生自請休學原因至學期底總休學人數
                    //懷孕學生自請休學原因至學期底總休學人數
                    //育嬰學生自請休學原因至學期底總休學人數
                    //兵役學生自請休學原因至學期底總休學人數
                    //出國學生自請休學原因至學期底總休學人數
                    //論文撰寫學生自請休學原因至學期底總休學人數
                    //就學環境學生自請休學原因至學期底總休學人數
                    //家務或家人照顧學生自請休學原因至學期底總休學人數
                    //考試訓練學生自請休學原因至學期底總休學人數
                    //其他學生自請休學原因至學期底總休學人數
                    //違反校規學校勒令休學原因至學期底總休學人數
                    //其他學校勒令休學原因至學期底總休學人數
                    if (HeaderValue.Trim() == "傷病學生自請休學原因至學期底總休學人數")
                    {
                        SetStatSuspendStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }
                    if (HeaderValue.Trim() == "經濟困難學生自請休學原因至學期底總休學人數")
                    {
                        SetStatSuspendStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }
                    if (HeaderValue.Trim() == "就讀學校、科系不符期待學生自請休學原因至學期底總休學人數")
                    {
                        SetStatSuspendStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }
                    if (HeaderValue.Trim() == "學業成績不佳學生自請休學原因至學期底總休學人數")
                    {
                        SetStatSuspendStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }
                    if (HeaderValue.Trim() == "工作學生自請休學原因至學期底總休學人數")
                    {
                        SetStatSuspendStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }
                    if (HeaderValue.Trim() == "懷孕學生自請休學原因至學期底總休學人數")
                    {
                        SetStatSuspendStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }
                    if (HeaderValue.Trim() == "育嬰學生自請休學原因至學期底總休學人數")
                    {
                        SetStatSuspendStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }
                    if (HeaderValue.Trim() == "兵役學生自請休學原因至學期底總休學人數")
                    {
                        SetStatSuspendStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }
                    if (HeaderValue.Trim() == "出國學生自請休學原因至學期底總休學人數")
                    {
                        SetStatSuspendStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }
                    if (HeaderValue.Trim() == "論文撰寫學生自請休學原因至學期底總休學人數")
                    {
                        SetStatSuspendStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }
                    if (HeaderValue.Trim() == "就學環境學生自請休學原因至學期底總休學人數")
                    {
                        SetStatSuspendStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }
                    if (HeaderValue.Trim() == "家務或家人照顧學生自請休學原因至學期底總休學人數")
                    {
                        SetStatSuspendStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }
                    if (HeaderValue.Trim() == "考試訓練學生自請休學原因至學期底總休學人數")
                    {
                        SetStatSuspendStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }
                    if (HeaderValue.Trim() == "其他學生自請休學原因至學期底總休學人數")
                    {
                        SetStatSuspendStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }
                    if (HeaderValue.Trim() == "違反校規學校勒令休學原因至學期底總休學人數")
                    {
                        SetStatSuspendStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }
                    if (HeaderValue.Trim() == "其他學校勒令休學原因至學期底總休學人數")
                    {
                        SetStatSuspendStudentData(ref objRequirement, HeaderValue, int.Parse(cellValue));
                        continue;
                    }
                }

                #endregion Cell填值

                requirementList.Add(objRequirement);
            }
            Execute(requirementList);
            return true;
        }

        private void SetStatSuspendStudentData(ref STAT_SUSPEND_STUDENT_STATISTICS TargetData, string HeaderValue, int CellValue)
        {
            TargetData.DetailFactor.Add(Factor.FromString(HeaderValue, CellValue));
        }

        private string GetFactorId(string HeaderValue)
        {
            string _FactorId = string.Empty;
            if (HeaderValue.Trim().Contains("因傷病"))
                _FactorId = "001";
            if (HeaderValue.Trim().Contains("因經濟困難"))
                _FactorId = "002";
            if (HeaderValue.Trim().Contains("因學業成績"))
                _FactorId = "010";
            if (HeaderValue.Trim().Contains("因志趣不合"))
                _FactorId = "011";
            if (HeaderValue.Trim().Contains("因工作需求"))
                _FactorId = "004";
            if (HeaderValue.Trim().Contains("因懷孕"))
                _FactorId = "005";
            if (HeaderValue.Trim().Contains("因育嬰"))
                _FactorId = "006";
            if (HeaderValue.Trim().Contains("其他"))
                _FactorId = "008";
            if (HeaderValue.Trim().Contains("因兵役"))
                _FactorId = "012";
            if (HeaderValue.Trim().Contains("因出國"))
                _FactorId = "013";
            if (HeaderValue.Trim().Contains("因論文"))
                _FactorId = "014";
            if (HeaderValue.Trim().Contains("因適應不良"))
                _FactorId = "015";
            if (HeaderValue.Trim().Contains("因家人傷病"))
                _FactorId = "016";
            if (HeaderValue.Trim().Contains("因考試訓練"))
                _FactorId = "017";
            //if (HeaderValue.Trim().Contains("因傷病"))
            //    _FactorId = "019";
            if (HeaderValue.Trim().Contains("因逾期未註冊、繳費、選課"))
                _FactorId = "020";
            if (string.IsNullOrEmpty(_FactorId))
                _FactorId = "-";
            return _FactorId;
        }

        public void Execute(IEnumerable<STAT_SUSPEND_STUDENT_STATISTICS> dataList)
        {
            var periods = dataList.Select(x => new { Year = x.YEAR, Semester = x.SEMESTER }).Distinct().ToList();
            foreach (var period in periods)
            {
                string Mstkey = Public.GetRptMstKey(period.Year, period.Semester);
                dataList.Where(x => x.YEAR.Equals(period.Year) && x.SEMESTER.Equals(period.Semester)).ToList().ForEach(x => x.RPT_MST_KEY = Mstkey);
            }
            dataList.ToList().ForEach(x => x.DATA_SOURCE = DataSource);
            int dataRowCount = dataList.FirstOrDefault().DetailFactor.Count;
            string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count() * dataRowCount);
            int i = 0;
            DataTable insertDataTable = Data();
            insertDataTable.TableName = "STAT_SUSPEND_STUDENT_STATISTICS";
            foreach (var data in dataList)
            {
                foreach (var student in data.DetailFactor)
                {
                    DataRow dr = insertDataTable.NewRow();
                    dr["SUSPEND_KEY"] = key[i].Replace('[', ' ').Replace(']', ' ').Trim();
                    dr["SUSPEND_SERIAL_KEY"] = 1;
                    dr["RPT_MST_KEY"] = data.RPT_MST_KEY;
                    dr["DATA_SOURCE"] = data.DATA_SOURCE;
                    dr["UNIVERSITY_KEY"] = data.UNIVERSITY_KEY;
                    dr["DEPARTMENT_ID"] = data.DEPARTMENT_ID;
                    dr["DEPARTMENT_NAME"] = data.DEPARTMENT_NAME;
                    dr["LEVEL"] = data.LEVEL;
                    dr["DNS"] = data.DNS;
                    dr["TERM"] = student.TERM == null ? "-" : student.TERM;
                    dr["FACTOR"] = student.FACTOR == null ? "-" : student.FACTOR;
                    dr["CLASS"] = data.CLASS;
                    dr["SUSPEND_STATUS"] = student.Applicants;
                    dr["IDENTITY_STATUS"] = student.STUDENT_STATUS;
                    dr["GENDER"] = data.GENDER;
                    dr["COUNT"] = student.COUNT;
                    dr["HAVE_DATA"] = Public.YN.Y.ToString();
                    dr["ACTIVE"] = Public.YN.N.ToString();
                    dr["TRX_DATE"] = IPEntities.GetSysDateTime();
                    dr["TRX_USER_KEY"] = "Robot";
                    dr["TRX_USER_SERIAL_KEY"] = 1;
                    insertDataTable.Rows.Add(dr);
                    i++;
                }
            }
            Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(insertDataTable);
            Summarize(insertDataTable);
        }

        private void Summarize(DataTable dataTable)
        {
            var query = from t in dataTable.AsEnumerable()
                        group t by new
                        {
                            RPT_MST_KEY = t.Field<string>("RPT_MST_KEY"),
                            DATA_SOURCE = t.Field<string>("DATA_SOURCE"),
                            UNIVERSITY_KEY = t.Field<string>("UNIVERSITY_KEY"),
                            LEVEL = t.Field<string>("LEVEL"),
                            DNS = t.Field<string>("DNS"),
                            TERM = t.Field<string>("TERM"),
                            FACTOR = t.Field<string>("FACTOR"),
                            IDENTITY_STATUS = t.Field<string>("IDENTITY_STATUS"),
                            SUSPEND_STATUS = t.Field<string>("SUSPEND_STATUS"),
                            GENDER = t.Field<string>("GENDER"),
                        } into StatUniversitySuspendStudent
                        select new
                        {
                            StatUniversitySuspendStudent.Key.RPT_MST_KEY,
                            StatUniversitySuspendStudent.Key.DATA_SOURCE,
                            StatUniversitySuspendStudent.Key.UNIVERSITY_KEY,
                            StatUniversitySuspendStudent.Key.LEVEL,
                            StatUniversitySuspendStudent.Key.DNS,
                            StatUniversitySuspendStudent.Key.TERM,
                            StatUniversitySuspendStudent.Key.FACTOR,
                            StatUniversitySuspendStudent.Key.IDENTITY_STATUS,
                            StatUniversitySuspendStudent.Key.SUSPEND_STATUS,
                            StatUniversitySuspendStudent.Key.GENDER,
                            COUNT = StatUniversitySuspendStudent.Sum(n => n.Field<int>("COUNT"))
                        };
            DataTable summarize = SummarizeData();
            int RowIndex = 0;
            string[] key = IPEntities.GetsysKey("SEQ_RPT", query.Count());
            summarize.TableName = "STAT_UNIVERSITY_SUSPEND_STUDENT_STATISTICS";
            foreach (var row in query)
            {
                DataRow dr = summarize.NewRow();
                dr["SUSPEND_KEY"] = key[RowIndex].Trim();
                dr["SUSPEND_SERIAL_KEY"] = 1;
                dr["RPT_MST_KEY"] = row.RPT_MST_KEY;
                dr["DATA_SOURCE"] = row.DATA_SOURCE;
                dr["UNIVERSITY_KEY"] = row.UNIVERSITY_KEY;
                dr["LEVEL"] = row.LEVEL;
                dr["DNS"] = row.DNS;
                dr["TERM"] = row.TERM == null ? "-" : row.TERM;
                dr["FACTOR"] = row.FACTOR == null ? "-" : row.FACTOR;
                dr["SUSPEND_STATUS"] = row.SUSPEND_STATUS;
                dr["IDENTITY_STATUS"] = row.IDENTITY_STATUS;
                dr["GENDER"] = row.GENDER;
                dr["COUNT"] = row.COUNT;
                dr["HAVE_DATA"] = Public.YN.Y.ToString();
                dr["ACTIVE"] = Public.YN.N.ToString();
                dr["TRX_DATE"] = IPEntities.GetSysDateTime();
                dr["TRX_USER_KEY"] = "Robot";
                dr["TRX_USER_SERIAL_KEY"] = 1;
                summarize.Rows.Add(dr);
                RowIndex++;
            }
            Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(summarize);
        }

        public DataTable Data()
        {
            DataTable obj = new DataTable();
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("SUSPEND_KEY");
            obj.Columns.Add("SUSPEND_SERIAL_KEY", typeof(int));
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("RPT_MST_KEY");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("DEPARTMENT_ID");
            obj.Columns.Add("DEPARTMENT_NAME");
            obj.Columns.Add("LEVEL");
            obj.Columns.Add("DNS");
            obj.Columns.Add("TERM");
            obj.Columns.Add("FACTOR");
            obj.Columns.Add("GENDER");
            obj.Columns.Add("COUNT", typeof(int));
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            obj.Columns.Add("CLASS");
            obj.Columns.Add("IDENTITY_STATUS");
            obj.Columns.Add("SUSPEND_STATUS");
            return obj;
        }

        public DataTable SummarizeData()
        {
            DataTable obj = new DataTable();
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("SUSPEND_KEY");
            obj.Columns.Add("SUSPEND_SERIAL_KEY", typeof(int));
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("RPT_MST_KEY");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("LEVEL");
            obj.Columns.Add("DNS");
            obj.Columns.Add("TERM");
            obj.Columns.Add("FACTOR");
            obj.Columns.Add("IDENTITY_STATUS");
            obj.Columns.Add("GENDER");
            obj.Columns.Add("COUNT", typeof(int));
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            obj.Columns.Add("SUSPEND_STATUS");
            return obj;
        }
    }
}