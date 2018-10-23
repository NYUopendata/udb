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
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
        XSSFWorkbook workbook;
        ISheet ISheet;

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
                    if (HeaderValue.Trim() == "科系代碼")
                    {
                        objRequirement.DEPARTMENT_ID = cellValue.ToString();
                    }
                    if (HeaderValue.Trim() == "科系名稱")
                    {
                        objRequirement.DEPARTMENT_NAME = cellValue.ToString();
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
                        switch(cellValue)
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
                    //因病學期內新辦理休學人數 因經濟困難學期內新辦理休學人數 因學業成績學期內新辦理休學人數 
                    //因志趣不合學期內新辦理休學人數 因工作需求學期內新辦理休學人數 
                    //因懷孕學期內新辦理休學人數   因育嬰學期內新辦理休學人數 其他學期內新辦理休學人數
                    if (HeaderValue.Trim() == "學生總人數")
                    {
                        objRequirement.DetailFactor.Add(new FactorCount { STUDENT_STATUS= "Normal", TERM = "-", FACTOR = "-", COUNT = int.Parse(cellValue) });
                    }

                    if (HeaderValue.Trim() == "因病學期內新辦理休學人數")
                    {
                        objRequirement.DetailFactor.Add(new FactorCount { STUDENT_STATUS = "Suspend", TERM = "NEW", FACTOR = "001", COUNT = int.Parse(cellValue) });
                        }
                    if (HeaderValue.Trim() == "因經濟困難學期內新辦理休學人數")
                    {
                        objRequirement.DetailFactor.Add(new FactorCount { STUDENT_STATUS = "Suspend", TERM = "NEW", FACTOR = "002", COUNT = int.Parse(cellValue) });
                    }
                    if (HeaderValue.Trim() == "因學業成績學期內新辦理休學人數")
                    {
                        objRequirement.DetailFactor.Add(new FactorCount { STUDENT_STATUS = "Suspend", TERM = "NEW", FACTOR = "010", COUNT = int.Parse(cellValue) });
                        }
                    if (HeaderValue.Trim() == "因志趣不合學期內新辦理休學人數")
                    {
                        objRequirement.DetailFactor.Add(new FactorCount { STUDENT_STATUS = "Suspend", TERM = "NEW", FACTOR = "011", COUNT = int.Parse(cellValue) });
                        }
                    if (HeaderValue.Trim() == "因工作需求學期內新辦理休學人數")
                    {
                        objRequirement.DetailFactor.Add(new FactorCount { STUDENT_STATUS = "Suspend", TERM = "NEW", FACTOR = "004", COUNT = int.Parse(cellValue) });
                        }
                    if (HeaderValue.Trim() == "因懷孕學期內新辦理休學人數")
                    {
                        objRequirement.DetailFactor.Add(new FactorCount { STUDENT_STATUS = "Suspend", TERM = "NEW", FACTOR = "005", COUNT = int.Parse(cellValue) });
                        }
                    if (HeaderValue.Trim() == "因育嬰學期內新辦理休學人數")
                    {
                        objRequirement.DetailFactor.Add(new FactorCount { STUDENT_STATUS = "Suspend", TERM = "NEW", FACTOR = "006", COUNT = int.Parse(cellValue) });
                        }
                    if (HeaderValue.Trim() == "其他學期內新辦理休學人數")
                    {
                        objRequirement.DetailFactor.Add(new FactorCount { STUDENT_STATUS = "Suspend", TERM = "NEW", FACTOR = "008", COUNT = int.Parse(cellValue) });
                        }
                    //因病至學期底總休學人數 因經濟困難至學期底總休學人數  因學業成績至學期底總休學人數 
                    //因志趣不合至學期底總休學人數  因工作需求至學期底總休學人數 
                    //因懷孕至學期底總休學人數    因育嬰至學期底總休學人數 其他至學期底總休學人數


                    if (HeaderValue.Trim() == "因病至學期底總休學人數")
                    {
                        objRequirement.DetailFactor.Add(new FactorCount { STUDENT_STATUS = "Suspend", TERM = "TOTAL", FACTOR = "001", COUNT = int.Parse(cellValue) });
                    }
                    if (HeaderValue.Trim() == "因經濟困難至學期底總休學人數")
                    {
                        objRequirement.DetailFactor.Add(new FactorCount { STUDENT_STATUS = "Suspend", TERM = "TOTAL", FACTOR = "002", COUNT = int.Parse(cellValue) });
                    }
                    if (HeaderValue.Trim() == "因學業成績至學期底總休學人數")
                    {
                        objRequirement.DetailFactor.Add(new FactorCount { STUDENT_STATUS = "Suspend", TERM = "TOTAL", FACTOR = "010", COUNT = int.Parse(cellValue) });
                        }
                    if (HeaderValue.Trim() == "因志趣不合至學期底總休學人數")
                    {
                        objRequirement.DetailFactor.Add(new FactorCount { STUDENT_STATUS = "Suspend", TERM = "TOTAL", FACTOR = "011", COUNT = int.Parse(cellValue) });
                        }
                    if (HeaderValue.Trim() == "因工作需求至學期底總休學人數")
                    {
                        objRequirement.DetailFactor.Add(new FactorCount { STUDENT_STATUS = "Suspend", TERM = "TOTAL", FACTOR = "004", COUNT = int.Parse(cellValue) });
                        }
                    if (HeaderValue.Trim() == "因懷孕至學期底總休學人數")
                    {
                        objRequirement.DetailFactor.Add(new FactorCount { STUDENT_STATUS = "Suspend", TERM = "TOTAL", FACTOR = "005", COUNT = int.Parse(cellValue) });
                        }
                    if (HeaderValue.Trim() == "因育嬰至學期底總休學人數")
                    {
                        objRequirement.DetailFactor.Add(new FactorCount { STUDENT_STATUS = "Suspend", TERM = "TOTAL", FACTOR = "006", COUNT = int.Parse(cellValue) });
                        }
                    if (HeaderValue.Trim() == "其他至學期底總休學人數")
                    {
                        objRequirement.DetailFactor.Add(new FactorCount { STUDENT_STATUS = "Suspend", TERM = "TOTAL", FACTOR = "008", COUNT = int.Parse(cellValue) });
                        }

                }
                #endregion Cell填值

                requirementList.Add(objRequirement);
            }
            Execute(requirementList);
            return true;
        }
        public string CreateSql(STAT_SUSPEND_STUDENT_STATISTICS obj, FactorCount detail, string key)
        {
            string ExecuteSql = string.Format(@"INSERT INTO STAT_SUSPEND_STUDENT_STATISTICS
            (
            SUSPEND_KEY
            ,SUSPEND_SERIAL_KEY
            ,RPT_MST_KEY
            ,DATA_SOURCE
            ,UNIVERSITY_KEY
            ,DEPARTMENT_ID
 ,DEPARTMENT_NAME
 ,LEVEL
 ,DNS
 ,TERM
 ,FACTOR
 ,GENDER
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
            ,'{15}','{16}','{17}')",
key
, 1
, obj.RPT_MST_KEY
, obj.DATA_SOURCE
, obj.UNIVERSITY_KEY
, obj.DEPARTMENT_ID
, obj.DEPARTMENT_NAME
, obj.LEVEL
, obj.DNS == string.Empty ? "N" : obj.DNS
, detail.TERM
, detail.FACTOR
, obj.GENDER
, detail.COUNT
, 'Y'
, 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "Robot", 1);
            return ExecuteSql;
        }
        public void Execute(IEnumerable<STAT_SUSPEND_STUDENT_STATISTICS> dataList)
        {
            string Mstkey = Public.GetRptMstKey(dataList.FirstOrDefault().YEAR, dataList.FirstOrDefault().SEMESTER);
            dataList.ToList().ForEach(x => x.RPT_MST_KEY = Mstkey);
            dataList.ToList().ForEach(x => x.DATA_SOURCE = DataSource);
            List<string> lstsql = new List<string>();
            //SysSeq api = new SysSeq();
            int dataRowCount = dataList.FirstOrDefault().DetailFactor.Count();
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
                    dr["IDENTITY_STATUS"] = student.STUDENT_STATUS;
                    dr["GENDER"] = data.GENDER;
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
            Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(insertDataTable);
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
            return obj;
        }
    }


}
