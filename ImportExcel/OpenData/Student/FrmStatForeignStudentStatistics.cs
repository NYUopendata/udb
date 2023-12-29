using ImportExcel.Interface;
using ImportExcel.OpenDataInputModel;
using ImportExcel.Queries;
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
    public partial class FrmStatForeignStudentStatistics : BaseForm, InputDataAction<STAT_FOREIGN_STUDENT_STATISTICS>
    {
        public string DataSource = string.Empty;
        public string StudentStatus = string.Empty;
        public string FileName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;
        private IUniversityQueryService _university;

        public FrmStatForeignStudentStatistics(IUniversityQueryService university)
        {
            InitializeComponent();
            _university = university;
        }

        public FrmStatForeignStudentStatistics(string strGet)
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
                StudentStatus = "G";
            if (FileName.Contains("外籍生"))
                StudentStatus = "Foreign";
            if (FileName.Contains("陸生"))
                StudentStatus = "China";
            if (FileName.Contains("僑生"))
                StudentStatus = "Overseas";
            if (FileName.Contains("港澳生"))
                StudentStatus = "Hk";
            if (FileName.Contains("在學生"))
                StudentStatus = "-";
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
            List<STAT_FOREIGN_STUDENT_STATISTICS> requirementList = new List<STAT_FOREIGN_STUDENT_STATISTICS>();
            while (rows.MoveNext())
            {
                //DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                STAT_FOREIGN_STUDENT_STATISTICS objRequirement = new STAT_FOREIGN_STUDENT_STATISTICS();
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();
                    string HeaderValue = iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim();
                    StatImportFormatby107(HeaderValue, cellValue, ref objRequirement);
                }

                #endregion Cell填值
                if (string.IsNullOrEmpty(objRequirement.NATION))
                    objRequirement.NATION = "-";
                if(objRequirement.NATION=="000")
                    Console.WriteLine($"第{row.RowNum}列：國別代碼為中華民國");
                requirementList.Add(objRequirement);
            }
            Execute(requirementList);
            return true;
        }

        public void Execute(IEnumerable<STAT_FOREIGN_STUDENT_STATISTICS> dataList)
        {
            string Mstkey = Public.GetRptMstKey(dataList.FirstOrDefault().YEAR, dataList.FirstOrDefault().SEMESTER);
            dataList.ToList().ForEach(x => x.RPT_MST_KEY = Mstkey);
            dataList.ToList().ForEach(x => x.DATA_SOURCE = DataSource);
            if(dataList.Any(x=>x.NATION!="-"))
                dataList.ToList().ForEach(x => x.DATA_TYPE = "NATION");
            else
                dataList.ToList().ForEach(x => x.DATA_TYPE = "PERCENTAGE");
            List<string> lstsql = new List<string>();
            //SysSeq api = new SysSeq();
            //int.Parse(dataList.Select(x => new { Count = x.DetialStudentList.Count() }).SingleOrDefault().ToString());
            int dataRowCount = dataList.FirstOrDefault().DetialStudentList.Count();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count() * dataRowCount);

            int i = 0;
            DataTable insertDataTable = Data();
            insertDataTable.TableName = "STAT_FOREIGN_STUDENT_STATISTICS";
            foreach (var data in dataList)
            {
                foreach (var student in data.DetialStudentList)
                {
                    DataRow dr = insertDataTable.NewRow();
                    dr["DATA_TYPE"] = data.DATA_TYPE;
                    dr["FOREIGN_STUDENT_KEY"] = key[i].Replace('[', ' ').Replace(']', ' ').Trim();
                    dr["FOREIGN_STUDENT_SERIAL_KEY"] = 1;
                    dr["RPT_MST_KEY"] = data.RPT_MST_KEY;
                    dr["DATA_SOURCE"] = data.DATA_SOURCE;
                    dr["UNIVERSITY_KEY"] = data.UNIVERSITY_KEY;
                    dr["DEPARTMENT_ID"] = data.DEPARTMENT_ID == null ? "-" : data.DEPARTMENT_ID; ;
                    dr["DEPARTMENT_NAME"] = data.DEPARTMENT_NAME == null ? "-" : data.DEPARTMENT_NAME; ;
                    dr["LEVEL"] = data.LEVEL == null ? "-" : data.LEVEL;
                    dr["DNS"] = data.DNS == null ? "-" : data.DNS; ;
                    dr["NATION"] = data.NATION == null ? "-" : data.NATION;
                    dr["AREA_NAME"] = data.AREA_NAME == null ? "-" : data.AREA_NAME;
                    dr["IDENTITY_STATUS"] = student.STUDENT_STATUS;
                    dr["ADMISSION"] = student.ADMISSION == null ? "-" : student.ADMISSION;
                    dr["CLASS"] = data.CLASS;
                    dr["FOREIGN_PERCENT"] = data.FOREIGN_PERCENT;
                    dr["GRADE"] = student.GRADE == null ? "-" : student.GRADE; ;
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
            Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(insertDataTable);
        }

        public DataTable Data()
        {
            DataTable obj = new DataTable();
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("FOREIGN_STUDENT_KEY");
            obj.Columns.Add("FOREIGN_STUDENT_SERIAL_KEY", typeof(int));
            obj.Columns.Add("RPT_MST_KEY");
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("DEPARTMENT_ID");
            obj.Columns.Add("DEPARTMENT_NAME");
            obj.Columns.Add("LEVEL");
            obj.Columns.Add("DNS");
            obj.Columns.Add("NATION");
            obj.Columns.Add("AREA_NAME");
            obj.Columns.Add("IDENTITY_STATUS");
            obj.Columns.Add("ADMISSION");
            obj.Columns.Add("CLASS");
            obj.Columns.Add("FOREIGN_PERCENT", typeof(decimal));
            obj.Columns.Add("GRADE");
            obj.Columns.Add("GENDER");
            obj.Columns.Add("COUNT", typeof(int));
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            obj.Columns.Add("DATA_TYPE");
            return obj;
        }

        public void StatImportFormatby106(string headerValue, string cellValue, ref STAT_FOREIGN_STUDENT_STATISTICS objRequirement)
        {
            if (headerValue == "學年度")
            {
                objRequirement.YEAR = cellValue.ToString();
            }
            if (headerValue == "學期")
            {
                objRequirement.SEMESTER = cellValue.ToString();
            }
            if (headerValue.Trim() == "學校代碼")
            {
                objRequirement.UNIVERSITY_ID = cellValue.ToString().PadLeft(4, '0');
                objRequirement.UNIVERSITY_KEY = Public.GetUniversityKey(objRequirement.UNIVERSITY_ID.ToString());
            }
            if (headerValue.Trim() == "科系代碼")
            {
                objRequirement.DEPARTMENT_ID = cellValue.ToString();
            }
            if (headerValue.Trim() == "科系名稱")
            {
                objRequirement.DEPARTMENT_NAME = cellValue.ToString();
            }
            if (headerValue.Trim() == "日夜別")
            {
                objRequirement.DNS = cellValue.ToString();
            }
            if (headerValue.Trim() == "等級別")
            {
                objRequirement.LEVEL = cellValue.ToString();
            }

            //類別 國別代碼    國別名稱
            if (headerValue.Trim() == "就學辦法")
            {
                objRequirement.ADMISSION = cellValue.ToString();
            }
            if (headerValue.Trim() == "國別代碼")
            {
                objRequirement.NATION = cellValue.ToString();
            }
            if (headerValue.Trim() == "國別名稱")
            {
                objRequirement.AREA_NAME = cellValue.ToString();
            }
            if (headerValue.Trim() == "班次")
            {
                objRequirement.CLASS = cellValue.ToString();
            }
            if (headerValue.Trim() == "日間學制境外學位生比例")
            {
                objRequirement.FOREIGN_PERCENT = Math.Round(decimal.Parse(cellValue.ToString()), 2, MidpointRounding.AwayFromZero);
            }
            if (headerValue.Trim() == "一年級男生")
            {
                objRequirement.DetialStudentList.Add(new StatStudent { GRADE = "1", GENDER = Public.Gender.Male.ToString(), COUNT = int.Parse(cellValue) });
            }
            if (headerValue.Trim() == "二年級男生")
            {
                objRequirement.DetialStudentList.Add(new StatStudent { GRADE = "2", GENDER = Public.Gender.Male.ToString(), COUNT = int.Parse(cellValue) });
            }
            if (headerValue.Trim() == "三年級男生")
            {
                objRequirement.DetialStudentList.Add(new StatStudent { GRADE = "3", GENDER = Public.Gender.Male.ToString(), COUNT = int.Parse(cellValue) });
            }
            if (headerValue.Trim() == "四年級男生")
            {
                objRequirement.DetialStudentList.Add(new StatStudent { GRADE = "4", GENDER = Public.Gender.Male.ToString(), COUNT = int.Parse(cellValue) });
            }
            if (headerValue.Trim() == "五年級男生")
            {
                objRequirement.DetialStudentList.Add(new StatStudent { GRADE = "5", GENDER = Public.Gender.Male.ToString(), COUNT = int.Parse(cellValue) });
            }
            if (headerValue.Trim() == "六年級男生")
            {
                objRequirement.DetialStudentList.Add(new StatStudent { GRADE = "6", GENDER = Public.Gender.Male.ToString(), COUNT = int.Parse(cellValue) });
            }
            if (headerValue.Trim() == "七年級男生")
            {
                objRequirement.DetialStudentList.Add(new StatStudent { GRADE = "7", GENDER = Public.Gender.Male.ToString(), COUNT = int.Parse(cellValue) });
            }
            if (headerValue.Trim() == "一年級女生")
            {
                objRequirement.DetialStudentList.Add(new StatStudent { GRADE = "1", GENDER = Public.Gender.Female.ToString(), COUNT = int.Parse(cellValue) });
            }
            if (headerValue.Trim() == "二年級女生")
            {
                objRequirement.DetialStudentList.Add(new StatStudent { GRADE = "2", GENDER = Public.Gender.Female.ToString(), COUNT = int.Parse(cellValue) });
            }
            if (headerValue.Trim() == "三年級女生")
            {
                objRequirement.DetialStudentList.Add(new StatStudent { GRADE = "3", GENDER = Public.Gender.Female.ToString(), COUNT = int.Parse(cellValue) });
            }
            if (headerValue.Trim() == "四年級女生")
            {
                objRequirement.DetialStudentList.Add(new StatStudent { GRADE = "4", GENDER = Public.Gender.Female.ToString(), COUNT = int.Parse(cellValue) });
            }
            if (headerValue.Trim() == "五年級女生")
            {
                objRequirement.DetialStudentList.Add(new StatStudent { GRADE = "5", GENDER = Public.Gender.Female.ToString(), COUNT = int.Parse(cellValue) });
            }
            if (headerValue.Trim() == "六年級女生")
            {
                objRequirement.DetialStudentList.Add(new StatStudent { GRADE = "6", GENDER = Public.Gender.Female.ToString(), COUNT = int.Parse(cellValue) });
            }
            if (headerValue.Trim() == "七年級女生")
            {
                objRequirement.DetialStudentList.Add(new StatStudent { GRADE = "7", GENDER = Public.Gender.Female.ToString(), COUNT = int.Parse(cellValue) });
            }
            if (headerValue.Trim() == "延修生男生")
            {
                objRequirement.DetialStudentList.Add(new StatStudent { GRADE = "0", GENDER = Public.Gender.Male.ToString(), COUNT = int.Parse(cellValue) });
            }
            if (headerValue.Trim() == "延修生女生")
            {
                objRequirement.DetialStudentList.Add(new StatStudent { GRADE = "0", GENDER = Public.Gender.Female.ToString(), COUNT = int.Parse(cellValue) });
            }
            if (headerValue.Trim() == "畢業男生")
            {
                objRequirement.DetialStudentList.Add(new StatStudent { GRADE = "0", GENDER = Public.Gender.Male.ToString(), COUNT = int.Parse(cellValue) });
            }
            if (headerValue.Trim() == "畢業女生")
            {
                objRequirement.DetialStudentList.Add(new StatStudent { GRADE = "0", GENDER = Public.Gender.Female.ToString(), COUNT = int.Parse(cellValue) });
            }
        }

        public void StatImportFormatby107(string headerValue, string cellValue, ref STAT_FOREIGN_STUDENT_STATISTICS objRequirement)
        {
            if (headerValue == "學年度")
            {
                objRequirement.YEAR = cellValue.ToString();
            }
            if (headerValue == "學期")
            {
                objRequirement.SEMESTER = cellValue.ToString();
            }
            if (headerValue.Trim() == "學校代碼")
            {
                objRequirement.UNIVERSITY_ID = cellValue.ToString().PadLeft(4, '0');
                objRequirement.UNIVERSITY_KEY = _university.Find(objRequirement.UNIVERSITY_ID).UniversityKey;
            }
            if (headerValue.Trim() == "科系代碼")
            {
                objRequirement.DEPARTMENT_ID = cellValue.ToString();
            }
            if (headerValue.Trim() == "科系名稱")
            {
                objRequirement.DEPARTMENT_NAME = cellValue.ToString();
            }
            if (headerValue.Trim() == "日夜別")
            {
                objRequirement.DNS = cellValue.ToString();
            }
            if (headerValue.Trim() == "等級別")
            {
                objRequirement.LEVEL = cellValue.ToString();
            }

            if (headerValue.Trim() == "年級")
            {
                StudentStatus = cellValue.ToString();
            }

            //類別 國別代碼    國別名稱
            if (headerValue.Trim() == "就學辦法")
            {
                objRequirement.ADMISSION = cellValue.ToString();
            }
            if (headerValue.Trim() == "國別代碼")
            {
                objRequirement.NATION = cellValue.ToString();
            }
            if (headerValue.Trim() == "國別名稱")
            {
                objRequirement.AREA_NAME = cellValue.ToString();
            }
            if (headerValue.Trim() == "班次")
            {
                objRequirement.CLASS = cellValue.ToString();
            }
            if (headerValue.Trim() == "日間學制境外學位生比例")
            {
                objRequirement.FOREIGN_PERCENT = Math.Round(decimal.Parse(cellValue.ToString()), 2, MidpointRounding.AwayFromZero);
            }
            if (headerValue.Trim() == "境外男")
            {
                objRequirement.DetialStudentList.Add(new StatStudent { STUDENT_STATUS = "ForeignTotal", GRADE = StudentStatus, GENDER = Public.Gender.Male.ToString(), COUNT = int.Parse(cellValue) });
            }
            if (headerValue.Trim() == "境外女")
            {
                objRequirement.DetialStudentList.Add(new StatStudent { STUDENT_STATUS = "ForeignTotal", GRADE = StudentStatus, GENDER = Public.Gender.Female.ToString(), COUNT = int.Parse(cellValue) });
            }
            //在學總學生 外籍生 僑生 港澳生 陸生

            if (headerValue.Trim() == "在學總學生")
            {
                objRequirement.DetialStudentList.Add(new StatStudent { STUDENT_STATUS = "NormalTotal", GRADE = StudentStatus, GENDER = "-", COUNT = int.Parse(cellValue) });
            }

            if (headerValue.Trim() == "外籍生")
            {
                objRequirement.DetialStudentList.Add(new StatStudent { STUDENT_STATUS = "Foreign", GRADE = StudentStatus, GENDER = "-", COUNT = int.Parse(cellValue) });
            }
            if (headerValue.Trim() == "外籍生男")
            {
                objRequirement.DetialStudentList.Add(new StatStudent { STUDENT_STATUS = "Foreign", GRADE = StudentStatus, GENDER = Public.Gender.Male.ToString(), COUNT = int.Parse(cellValue) });
            }
            if (headerValue.Trim() == "外籍生女")
            {
                objRequirement.DetialStudentList.Add(new StatStudent { STUDENT_STATUS = "Foreign", GRADE = StudentStatus, GENDER = Public.Gender.Female.ToString(), COUNT = int.Parse(cellValue) });
            }
            //

            if (headerValue.Trim() == "畢業外國學生男")
            {
                objRequirement.DetialStudentList.Add(new StatStudent { STUDENT_STATUS = "Foreign", GRADE = "G", GENDER = Public.Gender.Male.ToString(), COUNT = int.Parse(cellValue) });
            }
            if (headerValue.Trim() == "畢業外國學生女")
            {
                objRequirement.DetialStudentList.Add(new StatStudent { STUDENT_STATUS = "Foreign", GRADE = "G", GENDER = Public.Gender.Female.ToString(), COUNT = int.Parse(cellValue) });
            }

            if (headerValue.Trim() == "僑生")
            {
                objRequirement.DetialStudentList.Add(new StatStudent { STUDENT_STATUS = "Overseas", GRADE = StudentStatus, GENDER = "-", COUNT = int.Parse(cellValue) });
            }
            if (headerValue.Trim() == "僑生男")
            {
                objRequirement.DetialStudentList.Add(new StatStudent { STUDENT_STATUS = "Overseas", GRADE = StudentStatus, GENDER = Public.Gender.Male.ToString(), COUNT = int.Parse(cellValue) });
            }
            if (headerValue.Trim() == "僑生女")
            {
                objRequirement.DetialStudentList.Add(new StatStudent { STUDENT_STATUS = "Overseas", GRADE = StudentStatus, GENDER = Public.Gender.Female.ToString(), COUNT = int.Parse(cellValue) });
            }
            //畢業僑生男	畢業僑生女
            if (headerValue.Trim() == "畢業僑生男")
            {
                objRequirement.DetialStudentList.Add(new StatStudent { STUDENT_STATUS = "Overseas", GRADE = "G", GENDER = Public.Gender.Male.ToString(), COUNT = int.Parse(cellValue) });
            }
            if (headerValue.Trim() == "畢業僑生女")
            {
                objRequirement.DetialStudentList.Add(new StatStudent { STUDENT_STATUS = "Overseas", GRADE = "G", GENDER = Public.Gender.Female.ToString(), COUNT = int.Parse(cellValue) });
            }

            if (headerValue.Trim() == "港澳生")
            {
                objRequirement.DetialStudentList.Add(new StatStudent { STUDENT_STATUS = "Hk", GRADE = StudentStatus, GENDER = "-", COUNT = int.Parse(cellValue) });
            }

            if (headerValue.Trim() == "港澳生男")
            {
                objRequirement.DetialStudentList.Add(new StatStudent { STUDENT_STATUS = "Hk", GRADE = StudentStatus, GENDER = Public.Gender.Male.ToString(), COUNT = int.Parse(cellValue) });
            }
            if (headerValue.Trim() == "港澳生女")
            {
                objRequirement.DetialStudentList.Add(new StatStudent { STUDENT_STATUS = "Hk", GRADE = StudentStatus, GENDER = Public.Gender.Female.ToString(), COUNT = int.Parse(cellValue) });
            }

            //畢業港澳男	畢業港澳女
            if (headerValue.Trim() == "畢業港澳男")
            {
                objRequirement.DetialStudentList.Add(new StatStudent { STUDENT_STATUS = "Hk", GRADE = "G", GENDER = Public.Gender.Male.ToString(), COUNT = int.Parse(cellValue) });
            }
            if (headerValue.Trim() == "畢業港澳女")
            {
                objRequirement.DetialStudentList.Add(new StatStudent { STUDENT_STATUS = "Hk", GRADE = "G", GENDER = Public.Gender.Female.ToString(), COUNT = int.Parse(cellValue) });
            }

            if (headerValue.Trim() == "陸生")
            {
                objRequirement.DetialStudentList.Add(new StatStudent { STUDENT_STATUS = "China", GRADE = StudentStatus, GENDER = "-", COUNT = int.Parse(cellValue) });
            }
            if (headerValue.Trim() == "陸生男")
            {
                objRequirement.DetialStudentList.Add(new StatStudent { STUDENT_STATUS = "China", GRADE = StudentStatus, GENDER = Public.Gender.Male.ToString(), COUNT = int.Parse(cellValue) });
            }
            if (headerValue.Trim() == "陸生女")
            {
                objRequirement.DetialStudentList.Add(new StatStudent { STUDENT_STATUS = "China", GRADE = StudentStatus, GENDER = Public.Gender.Female.ToString(), COUNT = int.Parse(cellValue) });
            }

            //畢業大陸男	畢業大陸女
            if (headerValue.Trim() == "畢業大陸男")
            {
                objRequirement.DetialStudentList.Add(new StatStudent { STUDENT_STATUS = "China", GRADE = "G", GENDER = Public.Gender.Male.ToString(), COUNT = int.Parse(cellValue) });
            }
            if (headerValue.Trim() == "畢業大陸女")
            {
                objRequirement.DetialStudentList.Add(new StatStudent { STUDENT_STATUS = "China", GRADE = "G", GENDER = Public.Gender.Female.ToString(), COUNT = int.Parse(cellValue) });
            }
        }

        public string status { get; set; }

        public void SirdImportFormatbyHedb108(string headerValue, string cellValue, ref STAT_FOREIGN_STUDENT_STATISTICS objRequirement)
        {
            //string status = "-";
            if (headerValue == "學年度")
                objRequirement.YEAR = cellValue.ToString();
            if (headerValue == "學期")
            {
                switch (cellValue.ToString())
                {
                    case "上":
                        objRequirement.SEMESTER = "1";
                        break;

                    case "下":
                        objRequirement.SEMESTER = "2";
                        break;

                    default:
                        objRequirement.SEMESTER = cellValue.ToString();
                        break;
                }
            }

            if (headerValue.Trim() == "學校代碼")
            {
                objRequirement.UNIVERSITY_ID = cellValue.ToString().PadLeft(4, '0');
                objRequirement.UNIVERSITY_KEY = Public.GetUniversityKey(objRequirement.UNIVERSITY_ID.ToString());
            }
            if (headerValue.Trim() == "科系代碼")
                objRequirement.DEPARTMENT_ID = cellValue.ToString();
            if (headerValue.Trim() == "科系名稱")
                objRequirement.DEPARTMENT_NAME = cellValue.ToString();
            if (headerValue.Trim() == "國別代碼")
            {
                //objRequirement.NATION = cellValue.ToString().PadLeft(3, '0');
                objRequirement.NATION = cellValue.ToString();
            }

            if (headerValue.Trim() == "學制代碼")
            {
                StatEduSystem eduSystem = Public.GetStatSchoolSystembyID(cellValue.ToString());
                objRequirement.DNS = eduSystem.Dns;
                objRequirement.LEVEL = eduSystem.Level;
            }

            if (headerValue.Trim() == "學制名稱")
            {
                StatEduSystem eduSystem = Public.GetStatSchoolSystembyName(cellValue.ToString());
                objRequirement.DNS = eduSystem.Dns;
                objRequirement.LEVEL = eduSystem.Level;
            }

            if (headerValue.Trim() == "身份類別")
            {
                switch (cellValue)
                {
                    case "僑生":
                        status = "Overseas";
                        break;

                    case "大陸地區來臺學生":
                        status = "China";
                        break;

                    case "陸生":
                        status = "China";
                        break;

                    case "港澳生":
                        status = "Hk";
                        break;

                    case "外國學生":
                        status = "Foreign";
                        break;

                    case "外國學生(雙聯學制)":
                        status = "Foreign";
                        break;
                }
                //objRequirement.DetialStudentList.Add(new StatStudent { STUDENT_STATUS = status });
            }
            if (headerValue.Trim() == "年級")
            {
                StudentStatus = cellValue.ToString();
            }
            if (headerValue.Trim() == "男")
            {
                objRequirement.DetialStudentList.Add(new StatStudent
                {
                    STUDENT_STATUS = status,
                    ADMISSION = "-",
                    GRADE = StudentStatus,
                    GENDER = Public.Gender.Male.ToString(),
                    COUNT = int.Parse(cellValue.ToString())
                });
            }

            if (headerValue.Trim() == "女")
            {
                objRequirement.DetialStudentList.Add(new StatStudent
                {
                    STUDENT_STATUS = status,
                    ADMISSION = "-",
                    GRADE = StudentStatus,
                    GENDER = Public.Gender.Female.ToString(),
                    COUNT = int.Parse(cellValue.ToString())
                });
            }

            if (headerValue.Trim() == "畢業生人數-男")
            {
                objRequirement.DetialStudentList.Add(new StatStudent
                {
                    STUDENT_STATUS = status,
                    ADMISSION = "-",
                    GRADE = StudentStatus,
                    GENDER = Public.Gender.Male.ToString(),
                    COUNT = int.Parse(cellValue.ToString())
                });
            }

            if (headerValue.Trim() == "畢業生人數-女")
            {
                objRequirement.DetialStudentList.Add(new StatStudent
                {
                    STUDENT_STATUS = status,
                    ADMISSION = "-",
                    GRADE = StudentStatus,
                    GENDER = Public.Gender.Female.ToString(),
                    COUNT = int.Parse(cellValue.ToString())
                });
            }

            //依就學辦法來臺男	依就學辦法來臺女	依一般升學管道就學者男	依一般升學管道就學者女	境外專班外國畢業學生人數男	境外專班外國畢業學生人數女	在臺雙聯學制外國畢業學生人數男	在臺雙聯學制外國畢業學生人數女
            if (headerValue.Trim() == "依就學辦法來臺男")
            {
                objRequirement.DetialStudentList.Add(new StatStudent
                {
                    STUDENT_STATUS = status,
                    ADMISSION = "A",
                    GRADE = StudentStatus,
                    GENDER = Public.Gender.Male.ToString(),
                    COUNT = int.Parse(cellValue.ToString())
                });
            }
            if (headerValue.Trim() == "依就學辦法來臺女")
            {
                objRequirement.DetialStudentList.Add(new StatStudent
                {
                    STUDENT_STATUS = status,
                    ADMISSION = "A",
                    GRADE = StudentStatus,
                    GENDER = Public.Gender.Female.ToString(),
                    COUNT = int.Parse(cellValue.ToString())
                });
            }
            if (headerValue.Trim() == "依一般升學管道就學者男")
            {
                objRequirement.DetialStudentList.Add(new StatStudent
                {
                    STUDENT_STATUS = status,
                    ADMISSION = "D",
                    GRADE = StudentStatus,
                    GENDER = Public.Gender.Male.ToString(),
                    COUNT = int.Parse(cellValue.ToString())
                });
            }
            if (headerValue.Trim() == "依一般升學管道就學者女")
            {
                objRequirement.DetialStudentList.Add(new StatStudent
                {
                    STUDENT_STATUS = status,
                    ADMISSION = "D",
                    GRADE = StudentStatus,
                    GENDER = Public.Gender.Female.ToString(),
                    COUNT = int.Parse(cellValue.ToString())
                });
            }
            if (headerValue.Trim() == "境外專班外國學生人數男")
            {
                objRequirement.DetialStudentList.Add(new StatStudent
                {
                    STUDENT_STATUS = "Foreign",
                    ADMISSION = "C",
                    GRADE = StudentStatus,
                    GENDER = Public.Gender.Male.ToString(),
                    COUNT = int.Parse(cellValue.ToString())
                });
            }
            if (headerValue.Trim() == "境外專班外國學生人數女")
            {
                objRequirement.DetialStudentList.Add(new StatStudent
                {
                    STUDENT_STATUS = "Foreign",
                    ADMISSION = "C",
                    GRADE = StudentStatus,
                    GENDER = Public.Gender.Female.ToString(),
                    COUNT = int.Parse(cellValue.ToString())
                });
            }
            if (headerValue.Trim() == "在臺雙聯學制外國學生人數男")
            {
                objRequirement.DetialStudentList.Add(new StatStudent
                {
                    STUDENT_STATUS = status,
                    ADMISSION = "B",
                    GRADE = StudentStatus,
                    GENDER = Public.Gender.Male.ToString(),
                    COUNT = int.Parse(cellValue.ToString())
                });
            }
            if (headerValue.Trim() == "在臺雙聯學制外國學生人數女")
            {
                objRequirement.DetialStudentList.Add(new StatStudent
                {
                    STUDENT_STATUS = status,
                    ADMISSION = "B",
                    GRADE = StudentStatus,
                    GENDER = Public.Gender.Female.ToString(),
                    COUNT = int.Parse(cellValue.ToString())
                });
            }
        }
    }
}