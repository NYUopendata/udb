using HEIP.Web.Api;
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
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ImportExcel.OpenData
{
    public partial class FrmStatStudentStatistics : BaseForm, InputDataAction<STAT_STUDENT_STATISTICS>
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
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmStatStudentStatistics()
        {
            InitializeComponent();
        }

        public FrmStatStudentStatistics(string strGet)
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
            if (FileName.Contains("學生人數"))
                StudentStatus = "Normal";
            if (FileName.Contains("畢業生"))
                StudentStatus = "Graduate";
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
            List<STAT_STUDENT_STATISTICS> requirementList = new List<STAT_STUDENT_STATISTICS>();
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

                STAT_STUDENT_STATISTICS objRequirement = new STAT_STUDENT_STATISTICS();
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
                    if (HeaderValue.Trim() == "班次")
                    {
                        objRequirement.CLASS = cellValue.ToString();
                        continue;
                    }
                    if (HeaderValue.Trim() == "一年級男生")
                    {
                        objRequirement.DetialStudentList.Add(new StatStudent { GRADE = 1, GENDER = Public.Gender.Male.ToString(), COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "二年級男生")
                    {
                        objRequirement.DetialStudentList.Add(new StatStudent { GRADE = 2, GENDER = Public.Gender.Male.ToString(), COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "三年級男生")
                    {
                        objRequirement.DetialStudentList.Add(new StatStudent { GRADE = 3, GENDER = Public.Gender.Male.ToString(), COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "四年級男生")
                    {
                        objRequirement.DetialStudentList.Add(new StatStudent { GRADE = 4, GENDER = Public.Gender.Male.ToString(), COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "五年級男生")
                    {
                        objRequirement.DetialStudentList.Add(new StatStudent { GRADE = 5, GENDER = Public.Gender.Male.ToString(), COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "六年級男生")
                    {
                        objRequirement.DetialStudentList.Add(new StatStudent { GRADE = 6, GENDER = Public.Gender.Male.ToString(), COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "七年級男生")
                    {
                        objRequirement.DetialStudentList.Add(new StatStudent { GRADE = 7, GENDER = Public.Gender.Male.ToString(), COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "一年級女生")
                    {
                        objRequirement.DetialStudentList.Add(new StatStudent { GRADE = 1, GENDER = Public.Gender.Female.ToString(), COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "二年級女生")
                    {
                        objRequirement.DetialStudentList.Add(new StatStudent { GRADE = 2, GENDER = Public.Gender.Female.ToString(), COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "三年級女生")
                    {
                        objRequirement.DetialStudentList.Add(new StatStudent { GRADE = 3, GENDER = Public.Gender.Female.ToString(), COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "四年級女生")
                    {
                        objRequirement.DetialStudentList.Add(new StatStudent { GRADE = 4, GENDER = Public.Gender.Female.ToString(), COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "五年級女生")
                    {
                        objRequirement.DetialStudentList.Add(new StatStudent { GRADE = 5, GENDER = Public.Gender.Female.ToString(), COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "六年級女生")
                    {
                        objRequirement.DetialStudentList.Add(new StatStudent { GRADE = 6, GENDER = Public.Gender.Female.ToString(), COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "七年級女生")
                    {
                        objRequirement.DetialStudentList.Add(new StatStudent { GRADE = 7, GENDER = Public.Gender.Female.ToString(), COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "延修生男生")
                    {
                        objRequirement.DetialStudentList.Add(new StatStudent { GRADE = 0, GENDER = Public.Gender.Male.ToString(), COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "延修生女生")
                    {
                        objRequirement.DetialStudentList.Add(new StatStudent { GRADE = 0, GENDER = Public.Gender.Female.ToString(), COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "畢業男生")
                    {
                        objRequirement.DetialStudentList.Add(new StatStudent { GRADE = 0, GENDER = Public.Gender.Male.ToString(), COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "畢業女生")
                    {
                        objRequirement.DetialStudentList.Add(new StatStudent { GRADE = 0, GENDER = Public.Gender.Female.ToString(), COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "男")
                    {
                        objRequirement.DetialStudentList.Add(new StatStudent { GRADE = 0, GENDER = Public.Gender.Male.ToString(), COUNT = int.Parse(cellValue, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "女")
                    {
                        objRequirement.DetialStudentList.Add(new StatStudent { GRADE = 0, GENDER = Public.Gender.Female.ToString(), COUNT = int.Parse(cellValue, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "縣市名稱")
                    {
                        objRequirement.COUNTY_ID = Public.GetCountID(Regex.Replace(cellValue, @"[\d-]", string.Empty).ToString().Trim());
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

        public string CreateSql(STAT_STUDENT_STATISTICS obj, StatStudent detail, string key)
        {
            string ExecuteSql = string.Format(@"INSERT INTO STAT_STUDENT_STATISTICS
            (
            STAT_STUDENT_KEY
            ,STAT_STUDENT_SERIAL_KEY
            ,RPT_MST_KEY
            ,DATA_SOURCE
            ,UNIVERSITY_KEY
            ,DEPARTMENT_ID
 ,DEPARTMENT_NAME
 ,LEVEL
 ,DNS
 ,STATUS
 ,COUNTY_ID
 ,GENDER
 ,GRADE
 ,COUNT
            ,HAVE_DATA
            ,ACTIVE
            ,TRX_DATE
            ,TRX_USER_KEY
            ,TRX_USER_SERIAL_KEY)
            VALUES
            ('{0}','{1}','{2}','{3}'
            ,'{4}',N'{5}','{6}','{7}','{8}'
            ,'{9}','{10}','{11}','{12}','{13}','{14}'
            ,'{15}','{16}','{17}'
            ,'{18}')",
key
, 1
, obj.RPT_MST_KEY
, obj.DATA_SOURCE
, obj.UNIVERSITY_KEY
, obj.DEPARTMENT_ID
, obj.DEPARTMENT_NAME
, obj.LEVEL
, obj.DNS
, obj.STATUS
, obj.COUNTY_ID
, detail.GENDER
, detail.GRADE
, detail.COUNT
, 'Y'
, 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "Robot", 1);
            return ExecuteSql;
        }

        public void Execute(IEnumerable<STAT_STUDENT_STATISTICS> dataList)
        {
            string Mstkey = Public.GetRptMstKey(dataList.FirstOrDefault().YEAR, dataList.FirstOrDefault().SEMESTER);
            dataList.ToList().ForEach(x => x.RPT_MST_KEY = Mstkey);
            dataList.ToList().ForEach(x => x.DATA_SOURCE = DataSource);
            //dataList.ToList().ForEach(x => x.STATUS = "Normal");
            dataList.ToList().ForEach(x => x.STATUS = StudentStatus);
            int dataRowCount = dataList.FirstOrDefault().DetialStudentList.Count();
            List<string> lstsql = new List<string>();
            //SysSeq api = new SysSeq();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count() * dataRowCount);
            int i = 0;

            DataTable insertDataTable = Data();
            insertDataTable.TableName = "STAT_STUDENT_STATISTICS";
            foreach (var data in dataList)
            {
                foreach (var student in data.DetialStudentList)
                {
                    DataRow dr = insertDataTable.NewRow();
                    dr["STAT_STUDENT_KEY"] = key[i].Replace('[', ' ').Replace(']', ' ').Trim();
                    dr["STAT_STUDENT_SERIAL_KEY"] = 1;
                    dr["RPT_MST_KEY"] = data.RPT_MST_KEY;
                    dr["DATA_SOURCE"] = data.DATA_SOURCE;
                    dr["UNIVERSITY_KEY"] = data.UNIVERSITY_KEY;
                    dr["DEPARTMENT_ID"] = data.DEPARTMENT_ID;
                    dr["DEPARTMENT_NAME"] = data.DEPARTMENT_NAME;
                    dr["COUNTY_ID"] = data.COUNTY_ID == null ? "-" : data.COUNTY_ID;
                    dr["LEVEL"] = data.LEVEL;
                    dr["DNS"] = data.DNS;
                    dr["CLASS"] = data.CLASS;
                    dr["STATUS"] = data.STATUS;
                    dr["GRADE"] = student.GRADE;
                    dr["GENDER"] = student.GENDER;
                    dr["COUNT"] = student.COUNT;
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
            obj.Columns.Add("STAT_STUDENT_KEY");
            obj.Columns.Add("STAT_STUDENT_SERIAL_KEY", typeof(int));
            obj.Columns.Add("RPT_MST_KEY");
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("DEPARTMENT_ID");
            obj.Columns.Add("DEPARTMENT_NAME");
            obj.Columns.Add("LEVEL");
            obj.Columns.Add("DNS");
            obj.Columns.Add("STATUS");
            obj.Columns.Add("GRADE", typeof(int));
            obj.Columns.Add("GENDER");
            obj.Columns.Add("COUNTY_ID");
            obj.Columns.Add("COUNT", typeof(int));
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            obj.Columns.Add("CLASS");
            return obj;
        }
    }
}