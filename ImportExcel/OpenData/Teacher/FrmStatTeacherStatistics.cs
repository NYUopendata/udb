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
    public partial class FrmStatTeacherStatistics : BaseForm, InputDataAction<STAT_TEACHER_STATISTICS>
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public string DataSource = string.Empty;
        public string StudentStatus = string.Empty;
        public string FileName = string.Empty;
        public string Regular = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmStatTeacherStatistics()
        {
            InitializeComponent();
        }

        public FrmStatTeacherStatistics(string strGet)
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
                Regular = Public.RegularTeacher.Full.ToString();
            if (FileName.Contains("兼任"))
                Regular = Public.RegularTeacher.Part.ToString();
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
            List<STAT_TEACHER_STATISTICS> requirementList = new List<STAT_TEACHER_STATISTICS>();
            while (rows.MoveNext())
            {
                //DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                STAT_TEACHER_STATISTICS objRequirement = new STAT_TEACHER_STATISTICS();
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
                    objRequirement.DNS = "D";
                    if (HeaderValue.Trim() == "縣市名稱")
                    {
                        objRequirement.COUNTY_ID = Public.GetCountID(Regex.Replace(cellValue, @"[\d-]", string.Empty).ToString().Trim());
                    }
                    //教授男 教授女
                    //副教授男 副教授女
                    //助理教授男 助理教授女
                    //講師男 講師女
                    if (HeaderValue.Trim().Contains("教授男") && !HeaderValue.Trim().Contains("副") && !HeaderValue.Trim().Contains("助理"))
                    {
                        objRequirement.TeacherList.Add(new DetialTeacher { OFFICIAL_POST = GetOfficialPost(HeaderValue), CONTRACT_RANK = "教授", GENDER = Public.Gender.Male.ToString(), COUNT = int.Parse(cellValue) });
                    }
                    if (HeaderValue.Trim().Contains("教授女") && !HeaderValue.Trim().Contains("副") && !HeaderValue.Trim().Contains("助理"))
                    {
                        objRequirement.TeacherList.Add(new DetialTeacher { OFFICIAL_POST = GetOfficialPost(HeaderValue), CONTRACT_RANK = "教授", GENDER = Public.Gender.Female.ToString(), COUNT = int.Parse(cellValue) });
                    }
                    if (HeaderValue.Trim().Contains("副教授男"))
                    {
                        objRequirement.TeacherList.Add(new DetialTeacher { OFFICIAL_POST = GetOfficialPost(HeaderValue), CONTRACT_RANK = "副教授", GENDER = Public.Gender.Male.ToString(), COUNT = int.Parse(cellValue) });
                    }
                    if (HeaderValue.Trim().Contains("副教授女"))
                    {
                        objRequirement.TeacherList.Add(new DetialTeacher { OFFICIAL_POST = GetOfficialPost(HeaderValue), CONTRACT_RANK = "副教授", GENDER = Public.Gender.Female.ToString(), COUNT = int.Parse(cellValue) });
                    }
                    if (HeaderValue.Trim().Contains("助理教授男"))
                    {
                        objRequirement.TeacherList.Add(new DetialTeacher { OFFICIAL_POST = GetOfficialPost(HeaderValue), CONTRACT_RANK = "助理教授", GENDER = Public.Gender.Male.ToString(), COUNT = int.Parse(cellValue) });
                    }
                    if (HeaderValue.Trim().Contains("助理教授女"))
                    {
                        objRequirement.TeacherList.Add(new DetialTeacher { OFFICIAL_POST = GetOfficialPost(HeaderValue), CONTRACT_RANK = "助理教授", GENDER = Public.Gender.Female.ToString(), COUNT = int.Parse(cellValue) });
                    }
                    if (HeaderValue.Trim().Contains("講師男"))
                    {
                        objRequirement.TeacherList.Add(new DetialTeacher { OFFICIAL_POST = GetOfficialPost(HeaderValue), CONTRACT_RANK = "講師", GENDER = Public.Gender.Male.ToString(), COUNT = int.Parse(cellValue) });
                    }
                    if (HeaderValue.Trim().Contains("講師女"))
                    {
                        objRequirement.TeacherList.Add(new DetialTeacher { OFFICIAL_POST = GetOfficialPost(HeaderValue), CONTRACT_RANK = "講師", GENDER = Public.Gender.Female.ToString(), COUNT = int.Parse(cellValue) });
                    }
                    //教官男 教官女
                    //護理教師男 護理教師女
                    //護理臨床指導教師男 護理臨床指導教師女
                    //運動教練男 運動教練女
                    //助教男 助教女

                    if (HeaderValue.Trim() == "教官男")
                    {
                        objRequirement.TeacherList.Add(new DetialTeacher { CONTRACT_RANK = "教官", GENDER = Public.Gender.Male.ToString(), COUNT = int.Parse(cellValue) });
                    }
                    if (HeaderValue.Trim() == "教官女")
                    {
                        objRequirement.TeacherList.Add(new DetialTeacher { CONTRACT_RANK = "教官", GENDER = Public.Gender.Female.ToString(), COUNT = int.Parse(cellValue) });
                    }
                    if (HeaderValue.Trim() == "護理教師男")
                    {
                        objRequirement.TeacherList.Add(new DetialTeacher { CONTRACT_RANK = "護理教師", GENDER = Public.Gender.Male.ToString(), COUNT = int.Parse(cellValue) });
                    }
                    if (HeaderValue.Trim() == "護理教師女")
                    {
                        objRequirement.TeacherList.Add(new DetialTeacher { CONTRACT_RANK = "護理教師", GENDER = Public.Gender.Female.ToString(), COUNT = int.Parse(cellValue) });
                    }
                    if (HeaderValue.Trim() == "護理臨床指導教師男")
                    {
                        objRequirement.TeacherList.Add(new DetialTeacher { CONTRACT_RANK = "護理臨床指導教師", GENDER = Public.Gender.Male.ToString(), COUNT = int.Parse(cellValue) });
                    }
                    if (HeaderValue.Trim() == "護理臨床指導教師女")
                    {
                        objRequirement.TeacherList.Add(new DetialTeacher { CONTRACT_RANK = "護理臨床指導教師", GENDER = Public.Gender.Female.ToString(), COUNT = int.Parse(cellValue) });
                    }
                    if (HeaderValue.Trim() == "運動教練男")
                    {
                        objRequirement.TeacherList.Add(new DetialTeacher { CONTRACT_RANK = "運動教練", GENDER = Public.Gender.Male.ToString(), COUNT = int.Parse(cellValue) });
                    }
                    if (HeaderValue.Trim() == "運動教練女")
                    {
                        objRequirement.TeacherList.Add(new DetialTeacher { CONTRACT_RANK = "運動教練", GENDER = Public.Gender.Female.ToString(), COUNT = int.Parse(cellValue) });
                    }
                    if (HeaderValue.Trim() == "助教男")
                    {
                        objRequirement.TeacherList.Add(new DetialTeacher { CONTRACT_RANK = "助教", GENDER = Public.Gender.Male.ToString(), COUNT = int.Parse(cellValue) });
                    }
                    if (HeaderValue.Trim() == "助教女")
                    {
                        objRequirement.TeacherList.Add(new DetialTeacher { CONTRACT_RANK = "助教", GENDER = Public.Gender.Female.ToString(), COUNT = int.Parse(cellValue) });
                    }
                    if (HeaderValue.Trim().Contains("其他教師男"))
                    {
                        objRequirement.TeacherList.Add(new DetialTeacher { OFFICIAL_POST = GetOfficialPost(HeaderValue), CONTRACT_RANK = "其他教師", GENDER = Public.Gender.Male.ToString(), COUNT = int.Parse(cellValue) });
                    }
                    if (HeaderValue.Trim().Contains("其他教師女"))
                    {
                        objRequirement.TeacherList.Add(new DetialTeacher { OFFICIAL_POST = GetOfficialPost(HeaderValue), CONTRACT_RANK = "其他教師", GENDER = Public.Gender.Female.ToString(), COUNT = int.Parse(cellValue) });
                    }
                }
                if (string.IsNullOrEmpty(objRequirement.COUNTY_ID))
                    objRequirement.COUNTY_ID = "-";

                #endregion Cell填值

                requirementList.Add(objRequirement);
            }
            Execute(requirementList);
            return true;
        }

        private string GetOfficialPost(string Header)
        {
            string _OfficialPost = string.Empty;
            if (Header.Trim().Contains("編制內"))
                _OfficialPost = "IN";
            if (Header.Trim().Contains("編制外"))
                _OfficialPost = "OUT";
            if (string.IsNullOrEmpty(_OfficialPost))
                _OfficialPost = "-";
            return _OfficialPost;
        }

        public void Execute(IEnumerable<STAT_TEACHER_STATISTICS> dataList)
        {
            string Mstkey = Public.GetRptMstKey(dataList.FirstOrDefault().YEAR, dataList.FirstOrDefault().SEMESTER);
            dataList.ToList().ForEach(x => x.RPT_MST_KEY = Mstkey);
            dataList.ToList().ForEach(x => x.DATA_SOURCE = DataSource);
            dataList.ToList().ForEach(x => x.REGULAR = Regular);
            int dataRowCount = dataList.FirstOrDefault().TeacherList.Count();
            List<string> lstsql = new List<string>();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count() * dataRowCount);
            DataTable insertDataTable = Data();
            insertDataTable.TableName = "STAT_TEACHER_STATISTICS";
            int i = 0;
            foreach (var data in dataList)
            {
                foreach (var item in data.TeacherList)
                {
                    DataRow dr = insertDataTable.NewRow();
                    dr["STAT_TEACHER_KEY"] = key[i].Trim();
                    dr["STAT_TEACHER_SERIAL_KEY"] = 1;
                    dr["RPT_MST_KEY"] = data.RPT_MST_KEY;
                    dr["DATA_SOURCE"] = data.DATA_SOURCE;
                    dr["UNIVERSITY_KEY"] = data.UNIVERSITY_KEY;
                    dr["DEPARTMENT_ID"] = data.DEPARTMENT_ID;
                    dr["DEPARTMENT_NAME"] = data.DEPARTMENT_NAME;
                    dr["DNS"] = data.DNS;
                    dr["OFFICIAL_POST"] = item.OFFICIAL_POST;
                    dr["REGULAR"] = data.REGULAR;
                    dr["COUNTY_ID"] = data.COUNTY_ID;
                    dr["CONTRACT_RANK"] = item.CONTRACT_RANK;
                    dr["GENDER"] = item.GENDER;
                    dr["COUNT"] = item.COUNT;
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
            obj.Columns.Add("STAT_TEACHER_KEY");
            obj.Columns.Add("STAT_TEACHER_SERIAL_KEY", typeof(int));
            obj.Columns.Add("RPT_MST_KEY");
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("DEPARTMENT_ID");
            obj.Columns.Add("DEPARTMENT_NAME");
            obj.Columns.Add("DNS");
            obj.Columns.Add("REGULAR");
            obj.Columns.Add("COUNTY_ID");
            obj.Columns.Add("CONTRACT_RANK");
            obj.Columns.Add("GENDER");
            obj.Columns.Add("COUNT", typeof(int));
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            obj.Columns.Add("OFFICIAL_POST");
            return obj;
        }
    }
}