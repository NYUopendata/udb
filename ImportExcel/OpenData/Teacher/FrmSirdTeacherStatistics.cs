using ImportExcel.Interface;
using ImportExcel.OpenDataInputModel;
using Infrastructure.Helper.Extension;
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
    public partial class FrmSirdTeacherStatistics : BaseForm, InputDataAction<SIRD_TEACHER_STATISTICS>
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public string DataSource = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmSirdTeacherStatistics()
        {
            InitializeComponent();
        }

        public FrmSirdTeacherStatistics(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        public bool Initial()
        {
            throw new NotImplementedException();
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

                if (openFileDialog.FileName.Contains("高教"))
                    DataSource = "HEDB";
                if (openFileDialog.FileName.Contains("技專"))
                    DataSource = "TVEDB";
                FileStream fs = File.OpenRead(openFileDialog.FileName);
                //FileStream fs =  new FileStream(openFileDialog.FileName, FileMode.Open,
                //             FileAccess.Read, FileShare.ReadWrite);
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
            List<SIRD_TEACHER_STATISTICS> requirementList = new List<SIRD_TEACHER_STATISTICS>();
            while (rows.MoveNext())
            {
                //DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                SIRD_TEACHER_STATISTICS objRequirement = new SIRD_TEACHER_STATISTICS();
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();
                    string HeaderValue = iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim();
                    if (HeaderValue.Trim() == "學年度")
                    {
                        objRequirement.YEAR = cellValue.ToString();
                        continue;
                    }
                    if (HeaderValue.Trim() == "學期")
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
                        continue;
                    }
                    if (HeaderValue.Trim() == "學校代碼")
                    {
                        objRequirement.UNIVERSITY_ID = cellValue.ToString().PadLeft(4, '0');
                        objRequirement.UNIVERSITY_KEY = Public.GetUniversityKey(objRequirement.UNIVERSITY_ID);
                        continue;
                    }
                    //if (HeaderValue.Trim() == "學校名稱")
                    //{
                    //    objRequirement.UNIVERSITY_NAME = cellValue.ToString();
                    //    UniName = cellValue.ToString();
                    //    continue;
                    //}
                    if (HeaderValue.Trim() == "姓名")
                    {
                        try
                        {
                            if (cellValue.ToString().ContainNumber() && cellValue.ToString().IsChinese())
                                objRequirement.NAME = cellValue.ToString().HtmlDecodeGenerateCorrectWord().Replace("'", "''");
                            else
                                objRequirement.NAME = cellValue.ToString().Replace("'", "''");
                        }
                        catch (Exception ex)
                        {
                            objRequirement.NAME = cellValue.ToString().Replace("'", "''");
                        }
                        continue;
                    }

                    if (HeaderValue.Trim() == "性別")
                    {
                        switch (cellValue.ToString().Trim())
                        {
                            case "男":
                                objRequirement.GENDER = Public.Gender.Male.ToString();
                                break;

                            case "女":
                                objRequirement.GENDER = Public.Gender.Female.ToString();
                                break;

                            default:
                                objRequirement.GENDER = cellValue.ToString().Trim();
                                break;
                        }
                        continue;
                    }
                    if (HeaderValue.Trim() == "出生年月日")
                    {
                        try
                        {
                            ///日期若無法轉型，應推算MM是否正常，若正常DD=15，若MM無法轉型，推算該年07/01，若YYYY錯誤，通報校庫格式錯誤
                            DateTime Time = DateTime.Parse(cellValue.ToString());
                            objRequirement.BIRTH_DATE = Time.ToString("yyyy/MM/dd");
                            continue;
                        }
                        catch (Exception)
                        {
                        }
                    }
                    if (HeaderValue.Trim() == "出生年月")
                    {
                        //string[] date = cellValue.ToString().Trim().Split('/');
                        //DateTime Time = DateTime.Parse(string.Format("19{0}/{1}/{2}", date[2], date[0], date[1]));
                        //dr["BIRTH_DATE"] = Time.ToString("yyyy/MM/dd");
                        objRequirement.BIRTH_DATE = cellValue.ToString().Trim();
                        continue;
                    }
                    //if (HeaderValue.Trim() == "出生年")
                    //{
                    //    BirthYear = cellValue.ToString();
                    //    continue;
                    //}
                    //if (HeaderValue.Trim() == "出生月")
                    //{
                    //    BirthMonth = cellValue.ToString();
                    //    continue;
                    //}
                    if (HeaderValue.Trim() == "資料庫教師識別碼")
                    {
                        objRequirement.EXTERNAL_TEACHER_ID = cellValue.ToString().Trim();
                        continue;
                    }
                    if (HeaderValue.Trim() == "國籍")
                    {
                        objRequirement.NATION = Public.GetNationid(cellValue.ToString().Trim());
                        continue;
                    }

                    if (HeaderValue.Trim() == "國籍代碼")
                    {
                        objRequirement.NATION = cellValue.ToString().Trim();
                        continue;
                    }

                    if (HeaderValue.Trim() == "專兼任")
                    {
                        switch (cellValue.ToString().Trim())
                        {
                            case "專任":
                                objRequirement.POSITION = Public.RegularTeacher.Full.ToString();
                                break;

                            case "兼任":
                                objRequirement.POSITION = Public.RegularTeacher.Part.ToString();
                                break;

                            default:
                                objRequirement.POSITION = cellValue.ToString().Trim();
                                break;
                        }
                        continue;
                    }
                    if (HeaderValue.Trim() == "主聘單位")
                    {
                        objRequirement.HOST_HIRES = cellValue.ToString().Trim().Replace("'", "''");
                        continue;
                    }
                    if (HeaderValue.Trim() == "主聘單位代碼")
                    {
                        objRequirement.ISCED_ID = cellValue.ToString().Trim().Replace("'", "''");
                        continue;
                    }
                    if (HeaderValue.Trim() == "資料庫主聘單位識別碼")
                    {
                        objRequirement.EXTERNAL_DEPARTMENT_ID = cellValue.ToString().Trim().Replace("'", "''");
                        continue;
                    }
                    if (HeaderValue.Trim() == "主聘單位代碼")
                    {
                        objRequirement.HOST_HIRES_ID = cellValue.ToString().Trim().Replace("'", "''");
                        continue;
                    }

                    if (HeaderValue.Trim() == "合聘單位")
                    {
                        objRequirement.GATHERS_HIRES = cellValue.ToString().Trim().Replace("'", "''");
                        continue;
                    }

                    if (HeaderValue.Trim() == "合聘單位代碼")
                    {
                        objRequirement.GATHERS_HIRES_ID = cellValue.ToString().Trim().Replace("'", "''");
                        continue;
                    }

                    if (HeaderValue.Trim() == "教師分類")
                    {
                        objRequirement.TEACHER_KIND = cellValue.ToString().Trim().Replace("'", "''");
                        continue;
                    }

                    if (HeaderValue.Trim() == "聘書職級")
                    {
                        objRequirement.CONTRACT_RANK = cellValue.ToString().Trim().Replace("'", "''");
                        continue;
                    }

                    if (HeaderValue.Trim() == "證書職級")
                    {
                        switch (cellValue.ToString().Trim())
                        {
                            case "1":
                                objRequirement.EDU_RANK = "教授";
                                break;

                            case "2":
                                objRequirement.EDU_RANK = "副教授";
                                break;

                            case "3":
                                objRequirement.EDU_RANK = "助理教授";
                                break;

                            case "4":
                                objRequirement.EDU_RANK = "講師";
                                break;

                            case "5":
                                objRequirement.EDU_RANK = "86年03月21日前之助教";
                                break;

                            case "0":
                                objRequirement.EDU_RANK = "無";
                                break;

                            default:
                                objRequirement.EDU_RANK = cellValue.ToString().Trim();
                                break;
                        }
                        continue;
                    }

                    if (HeaderValue.Trim() == "聘書字號")
                    {
                        objRequirement.CONTRACT_ID = cellValue.ToString().Trim().Replace("'", "''");
                        continue;
                    }

                    if (HeaderValue.Trim() == "最高學歷學校")
                    {
                        objRequirement.HIGHEST_BACKGROUND = cellValue.ToString().Trim().Replace("'", "''");
                        continue;
                    }

                    if (HeaderValue.Trim() == "最高學歷學系")
                    {
                        objRequirement.HIGHEST_DEPARTMENT = cellValue.ToString().Trim().Replace("'", "''");
                        continue;
                    }

                    if (HeaderValue.Trim() == "最高學位")
                    {
                        objRequirement.HIGHEST_DEGREE = cellValue.ToString().Trim();
                        continue;
                    }

                    if (HeaderValue.Trim() == "每周授課時數")
                    {
                        Decimal.TryParse(cellValue.ToString(), out decimal Hours);
                        objRequirement.CLASS_HOUR = Hours.ToString();
                        continue;
                    }
                    if (HeaderValue.Trim() == "編制內/外")
                    {
                        switch (cellValue.ToString().Trim())
                        {
                            case "編制內":
                                objRequirement.IN_OUT = Public.InOut.IN.ToString();
                                break;

                            case "編制外":
                                objRequirement.IN_OUT = Public.InOut.OUT.ToString();
                                break;

                            default:
                                objRequirement.IN_OUT = cellValue.ToString().Trim();
                                break;
                        }
                        continue;
                    }
                    if (HeaderValue.Trim() == "借調")
                    {
                        objRequirement.TEMPORARILY = cellValue.ToString().Trim();
                        continue;
                    }

                    if (HeaderValue.Trim() == "教師證書資格審定別")
                    {
                        objRequirement.QUALIFY = cellValue.ToString().Trim();
                        continue;
                    }

                    if (HeaderValue.Trim() == "專任教師是否擔任產學合作計畫或委訓計畫主持人")
                    {
                        objRequirement.IS_MANAGER = cellValue.ToString().Trim();
                        continue;
                    }
                    if (HeaderValue.Trim() == "是否列帳於薪資帳冊")
                    {
                        switch (cellValue.ToString().Trim())
                        {
                            case "是":
                                objRequirement.IS_BOOK = Public.YN.Y.ToString();
                                break;

                            case "否":
                                objRequirement.IS_BOOK = Public.YN.N.ToString();
                                break;

                            default:
                                objRequirement.IS_BOOK = cellValue.ToString().Trim();
                                break;
                        }
                        continue;
                    }
                    if (HeaderValue.Trim() == "是否支領彈性薪資")
                    {
                        switch (cellValue.ToString().Trim())
                        {
                            case "是":
                                objRequirement.ELASTICITY_PAY = Public.YN.Y.ToString();
                                break;

                            case "否":
                                objRequirement.ELASTICITY_PAY = Public.YN.N.ToString();
                                break;

                            default:
                                objRequirement.ELASTICITY_PAY = cellValue.ToString().Trim();
                                break;
                        }
                        continue;
                    }
                    if (HeaderValue.Trim() == "任職狀態")
                    {
                        switch (cellValue.ToString().Trim())
                        {
                            case "新任":
                                objRequirement.STATUS = "001";
                                break;

                            case "續聘":
                                objRequirement.STATUS = "001";
                                break;

                            case "續聘/再聘":
                                objRequirement.STATUS = "001";
                                break;

                            case "留職停薪_因育嬰":
                                objRequirement.STATUS = "003";
                                break;

                            case "留職停薪_因進修、研究、學術交流":
                                objRequirement.STATUS = "003";
                                break;

                            case "留職停薪_其他因素":
                                objRequirement.STATUS = "003";
                                break;

                            case "留職停薪_因侍親":
                                objRequirement.STATUS = "003";
                                break;

                            case "帶職帶薪_因進修、研究、學術交流":
                                objRequirement.STATUS = "002";
                                break;

                            case "帶職帶薪_其他因素":
                                objRequirement.STATUS = "002";
                                break;

                            default:
                                objRequirement.STATUS = cellValue.ToString().Trim().PadLeft(3, '0');
                                break;
                        }
                        continue;
                    }
                    if (HeaderValue.Trim() == "是否第1次擔任專任助理教授者")
                    {
                        switch (cellValue.ToString().Trim())
                        {
                            case "是":
                                objRequirement.FIRST_FULL_A = Public.YN.Y.ToString();
                                break;

                            case "否":
                                objRequirement.FIRST_FULL_A = Public.YN.N.ToString();
                                break;

                            default:
                                objRequirement.FIRST_FULL_A = cellValue.ToString().Trim();
                                break;
                        }
                        continue;
                    }
                    if (HeaderValue.Trim() == "兼任教師是否具本(全)職工作者")
                    {
                        switch (cellValue.ToString().Trim())
                        {
                            case "是":
                                objRequirement.HAVE_PERMANENT_JOB = Public.YN.Y.ToString();
                                break;

                            case "否":
                                objRequirement.HAVE_PERMANENT_JOB = Public.YN.N.ToString();
                                break;

                            default:
                                objRequirement.HAVE_PERMANENT_JOB = cellValue.ToString().Trim();
                                break;
                        }
                        continue;
                    }
                    if (HeaderValue.Trim() == "專任教師是否為原住民籍")
                    {
                        switch (cellValue.ToString().Trim())
                        {
                            case "是":
                                objRequirement.IS_NATIVE = Public.YN.Y.ToString();
                                break;

                            case "否":
                                objRequirement.IS_NATIVE = Public.YN.N.ToString();
                                break;

                            default:
                                objRequirement.IS_NATIVE = cellValue.ToString().Trim();
                                break;
                        }
                        continue;
                    }

                    if (HeaderValue.Trim() == "教學屬性")
                    {
                        switch (cellValue.ToString().Trim())
                        {
                            case "藝術展演類":
                                objRequirement.SUBJECT_CLASSIFICATION = Public.TeacherSubjectClassification.Art.ToString();
                                break;

                            case "設計類":
                                objRequirement.SUBJECT_CLASSIFICATION = Public.TeacherSubjectClassification.Design.ToString();
                                break;

                            case "運動競技類":
                                objRequirement.SUBJECT_CLASSIFICATION = Public.TeacherSubjectClassification.Sports.ToString();
                                break;

                            case "其他":
                                objRequirement.SUBJECT_CLASSIFICATION = Public.TeacherSubjectClassification.Other.ToString();
                                break;

                            default:
                                objRequirement.SUBJECT_CLASSIFICATION = cellValue.ToString().Trim();
                                break;
                        }
                        continue;
                    }

                    if (HeaderValue.Trim() == "兼任教師聘任情形")
                    {
                        switch (cellValue.ToString().Trim())
                        {
                            case "再聘":
                                objRequirement.ADJUNT_TEACHER_APPOINTMENT_STATUS = Public.AppointmentStatus.Rehire.ToString();
                                break;

                            case "續聘/再聘":
                                objRequirement.ADJUNT_TEACHER_APPOINTMENT_STATUS = Public.AppointmentStatus.Rehire.ToString();
                                break;

                            case "新聘":
                                objRequirement.ADJUNT_TEACHER_APPOINTMENT_STATUS = Public.AppointmentStatus.Newhire.ToString();
                                break;

                            default:
                                objRequirement.ADJUNT_TEACHER_APPOINTMENT_STATUS = cellValue.ToString().Trim();
                                break;
                        }
                        continue;
                    }
                    if (HeaderValue.Trim() == "主要授課語言別")
                    {
                        switch (cellValue.ToString().Trim())
                        {
                            case "中文":
                                objRequirement.LANGUAGE_OF_TEACHING = "C";
                                break;

                            case "英語":
                                objRequirement.LANGUAGE_OF_TEACHING = "E";
                                break;

                            case "中文及英語":
                                objRequirement.LANGUAGE_OF_TEACHING = "C&E";
                                break;

                            case "其他外語":
                                objRequirement.LANGUAGE_OF_TEACHING = "O";
                                break;

                            default:
                                objRequirement.LANGUAGE_OF_TEACHING = cellValue.ToString().Trim();
                                break;
                        }
                        continue;
                    }

                    if (HeaderValue.Trim() == "專任教師是否僅授課(任教)於進修學制系所")
                    {
                        switch (cellValue.ToString().Trim())
                        {
                            case "是":
                                objRequirement.ONLY_TEACHING_DCE = Public.YN.Y.ToString();
                                break;

                            case "否":
                                objRequirement.ONLY_TEACHING_DCE = Public.YN.N.ToString();
                                break;

                            default:
                                objRequirement.ONLY_TEACHING_DCE = cellValue.ToString().Trim();
                                break;
                        }
                        continue;
                    }
                }

                #endregion Cell填值
                if(objRequirement.HIGHEST_DEPARTMENT.Equals("-")|| string.IsNullOrEmpty(objRequirement.HIGHEST_DEPARTMENT))
                {
                    Console.WriteLine($"{objRequirement.EXTERNAL_TEACHER_ID}");
                }
                requirementList.Add(objRequirement);
            }
            Execute(requirementList);
            return true;
        }

        public string CreateSql(SIRD_TEACHER_STATISTICS obj, string key)
        {
            string ExecuteSql = string.Format(@"INSERT INTO SIRD_TEACHER_STATISTICS
(
TEACHER_KEY
,TEACHER_SERIAL_KEY
,RPT_MST_KEY
,DATA_SOURCE
,UNIVERSITY_KEY
,NAME,GENDER,BIRTH_DATE,NATION
,POSITION,ISCED_ID,EXTERNAL_DEPARTMENT_ID,HOST_HIRES_ID,HOST_HIRES,GATHERS_HIRES_ID,GATHERS_HIRES,TEACHER_KIND
,SUBJECT_CLASSIFICATION
,EDU_RANK
,CONTRACT_RANK
,CONTRACT_ID
,IN_OUT
,TEMPORARILY
,HIGHEST_BACKGROUND
,HIGHEST_DEPARTMENT
,HIGHEST_DEGREE
,CLASS_HOUR
,ELASTICITY_PAY
,STATUS
,ADJUNT_TEACHER_APPOINTMENT_STATUS
,LANGUAGE_OF_TEACHING
,QUALIFY
,IS_BOOK,IS_MANAGER,ONLY_TEACHING_DCE,FIRST_FULL_A,HAVE_PERMANENT_JOB,IS_NATIVE
,HAVE_DATA
,ACTIVE
,TRX_DATE
,TRX_USER_KEY
,TRX_USER_SERIAL_KEY,EXTERNAL_TEACHER_ID)
VALUES
('{0}','{1}','{2}','{3}'
,'{4}',N'{5}','{6}','{7}','{8}'
,'{9}','{10}','{11}','{12}','{13}','{14}'
,N'{15}',N'{16}','{17}'
,'{18}','{19}','{20}','{21}','{22}','{23}','{24}','{25}','{26}','{27}','{28}'
,'{29}','{30}','{31}','{32}','{33}','{34}','{35}','{36}','{37}','{38}','{39}','{40}','{41}','{42}','{43}')",
key
, 1
, obj.RPT_MST_KEY
, obj.DATA_SOURCE
, obj.UNIVERSITY_KEY
, obj.NAME, obj.GENDER, obj.BIRTH_DATE, obj.NATION
, obj.POSITION, obj.ISCED_ID, obj.EXTERNAL_DEPARTMENT_ID, obj.HOST_HIRES_ID, obj.HOST_HIRES, obj.GATHERS_HIRES_ID, obj.GATHERS_HIRES
, obj.TEACHER_KIND, obj.SUBJECT_CLASSIFICATION, obj.EDU_RANK, obj.CONTRACT_RANK, obj.CONTRACT_ID, obj.IN_OUT, obj.TEMPORARILY
, obj.HIGHEST_BACKGROUND, obj.HIGHEST_DEPARTMENT, obj.HIGHEST_DEGREE
, obj.CLASS_HOUR, obj.ELASTICITY_PAY, obj.STATUS
, obj.ADJUNT_TEACHER_APPOINTMENT_STATUS, obj.LANGUAGE_OF_TEACHING, obj.QUALIFY
, obj.IS_BOOK, obj.IS_MANAGER, obj.ONLY_TEACHING_DCE, obj.FIRST_FULL_A, obj.HAVE_PERMANENT_JOB, obj.IS_NATIVE
, 'Y'
, 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "Robot", 1, obj.EXTERNAL_TEACHER_ID == null ? "N" : obj.EXTERNAL_TEACHER_ID);
            return ExecuteSql;
        }

        public void Execute(IEnumerable<SIRD_TEACHER_STATISTICS> dataList)
        {
            string Mstkey = Public.GetRptMstKey(dataList.FirstOrDefault().YEAR, dataList.FirstOrDefault().SEMESTER);
            dataList.ToList().ForEach(x => x.RPT_MST_KEY = Mstkey);
            dataList.ToList().ForEach(x => x.DATA_SOURCE = DataSource);
            List<string> lstsql = new List<string>();
            //SysSeq api = new SysSeq();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count());
            int i = 0;
            DataTable insertDataTable = Data();
            insertDataTable.TableName = "SIRD_TEACHER_STATISTICS";
            MaxValueLengthList(dataList);
            foreach (var data in dataList)
            {
                DataRow dr = insertDataTable.NewRow();
                dr["TEACHER_KEY"] = key[i].Replace('[', ' ').Replace(']', ' ').Trim();
                dr["TEACHER_SERIAL_KEY"] = 1;
                dr["RPT_MST_KEY"] = data.RPT_MST_KEY;
                dr["DATA_SOURCE"] = data.DATA_SOURCE;
                dr["UNIVERSITY_KEY"] = data.UNIVERSITY_KEY;
                dr["EXTERNAL_TEACHER_ID"] = data.EXTERNAL_TEACHER_ID ?? "N";
                dr["NAME"] = data.NAME;
                dr["GENDER"] = data.GENDER;
                dr["BIRTH_DATE"] = data.BIRTH_DATE;
                dr["NATION"] = data.NATION;
                dr["POSITION"] = data.POSITION;
                dr["ISCED_ID"] = data.ISCED_ID ?? "-" ;
                dr["EXTERNAL_DEPARTMENT_ID"] = data.EXTERNAL_DEPARTMENT_ID ?? "N";
                dr["HOST_HIRES_ID"] = data.HOST_HIRES_ID;
                dr["HOST_HIRES"] = data.HOST_HIRES;
                dr["GATHERS_HIRES_ID"] = data.GATHERS_HIRES_ID;
                dr["GATHERS_HIRES"] = data.GATHERS_HIRES;
                dr["TEACHER_KIND"] = data.TEACHER_KIND;
                dr["SUBJECT_CLASSIFICATION"] = data.SUBJECT_CLASSIFICATION ?? "-";
                dr["CONTRACT_RANK"] = data.CONTRACT_RANK;
                dr["CONTRACT_ID"] = data.CONTRACT_ID ?? "-";
                dr["EDU_RANK"] = data.EDU_RANK;
                dr["IN_OUT"] = data.IN_OUT;
                dr["TEMPORARILY"] = data.TEMPORARILY ?? "-";
                dr["HIGHEST_BACKGROUND"] = data.HIGHEST_BACKGROUND;
                dr["HIGHEST_DEPARTMENT"] = data.HIGHEST_DEPARTMENT??"-";
                dr["HIGHEST_DEGREE"] = data.HIGHEST_DEGREE;
                dr["CLASS_HOUR"] = decimal.Parse(data.CLASS_HOUR);
                dr["ELASTICITY_PAY"] = data.ELASTICITY_PAY;
                dr["STATUS"] = data.STATUS;
                dr["ADJUNT_TEACHER_APPOINTMENT_STATUS"] = data.ADJUNT_TEACHER_APPOINTMENT_STATUS ?? "-";
                dr["LANGUAGE_OF_TEACHING"] = data.LANGUAGE_OF_TEACHING ?? "-";
                dr["QUALIFY"] = data.QUALIFY ?? "-";
                dr["IS_BOOK"] = data.IS_BOOK ?? "-";
                dr["IS_MANAGER"] = data.IS_MANAGER ?? "-";
                dr["ONLY_TEACHING_DCE"] = data.ONLY_TEACHING_DCE ?? "-";
                dr["FIRST_FULL_A"] = data.FIRST_FULL_A ?? "-";
                dr["HAVE_PERMANENT_JOB"] = data.HAVE_PERMANENT_JOB ?? "-";
                dr["IS_NATIVE"] = data.IS_NATIVE ?? "-";
                dr["HAVE_DATA"] = Public.YN.Y.ToString();
                dr["ACTIVE"] = Public.YN.N.ToString();
                dr["TRX_DATE"] = IPEntities.GetSysDateTime();
                dr["TRX_USER_KEY"] = "Robot";
                dr["TRX_USER_SERIAL_KEY"] = 1;
                insertDataTable.Rows.Add(dr);
                //lstsql.Add(CreateSql(data, key[i].Replace('[', ' ').Replace(']', ' ').Trim()));
                i++;
            }

            string Error = string.Empty;
            Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(insertDataTable);
            //Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
        }

        private void MaxValueLengthList(IEnumerable<SIRD_TEACHER_STATISTICS> dataList)
        {
            Console.WriteLine($"{nameof(SIRD_TEACHER_STATISTICS.DATA_SOURCE)}：MaxLength={ dataList.Max(x => x.DATA_SOURCE.Length)}");
            Console.WriteLine($"{nameof(SIRD_TEACHER_STATISTICS.UNIVERSITY_KEY)}：MaxLength={ dataList.Max(x => x.UNIVERSITY_KEY.Length)}");
            Console.WriteLine($"{nameof(SIRD_TEACHER_STATISTICS.EXTERNAL_TEACHER_ID)}：MaxLength={ dataList.Max(x => x.EXTERNAL_TEACHER_ID?.Length)}");
            Console.WriteLine($"{nameof(SIRD_TEACHER_STATISTICS.NAME)}：MaxLength={ dataList.Max(x => x.NAME?.Length)}");
            Console.WriteLine($"{nameof(SIRD_TEACHER_STATISTICS.GENDER)}：MaxLength={ dataList.Max(x => x.GENDER?.Length)}");
            Console.WriteLine($"{nameof(SIRD_TEACHER_STATISTICS.BIRTH_DATE)}：MaxLength={ dataList.Max(x => x.BIRTH_DATE?.Length)}");
            Console.WriteLine($"{nameof(SIRD_TEACHER_STATISTICS.NATION)}：MaxLength={ dataList.Max(x => x.NATION?.Length)}");
            Console.WriteLine($"{nameof(SIRD_TEACHER_STATISTICS.POSITION)}：MaxLength={ dataList.Max(x => x.POSITION?.Length)}");
            Console.WriteLine($"{nameof(SIRD_TEACHER_STATISTICS.ISCED_ID)}：MaxLength={ dataList.Max(x => x.ISCED_ID?.Length)}");
            Console.WriteLine($"{nameof(SIRD_TEACHER_STATISTICS.EXTERNAL_DEPARTMENT_ID)}：MaxLength={ dataList.Max(x => x.EXTERNAL_DEPARTMENT_ID?.Length)}");
            Console.WriteLine($"{nameof(SIRD_TEACHER_STATISTICS.HOST_HIRES_ID)}：MaxLength={ dataList.Max(x => x.HOST_HIRES_ID?.Length)}");
            Console.WriteLine($"{nameof(SIRD_TEACHER_STATISTICS.HOST_HIRES)}：MaxLength={ dataList.Max(x => x.HOST_HIRES?.Length)}");
            Console.WriteLine($"{nameof(SIRD_TEACHER_STATISTICS.GATHERS_HIRES_ID)}：MaxLength={ dataList.Max(x => x.GATHERS_HIRES_ID?.Length)}");
            Console.WriteLine($"{nameof(SIRD_TEACHER_STATISTICS.GATHERS_HIRES)}：MaxLength={ dataList.Max(x => x.GATHERS_HIRES?.Length)}");
            Console.WriteLine($"{nameof(SIRD_TEACHER_STATISTICS.TEACHER_KIND)}：MaxLength={ dataList.Max(x => x.TEACHER_KIND?.Length)}");
            Console.WriteLine($"{nameof(SIRD_TEACHER_STATISTICS.SUBJECT_CLASSIFICATION)}：MaxLength={ dataList.Max(x => x.SUBJECT_CLASSIFICATION?.Length)}");
            Console.WriteLine($"{nameof(SIRD_TEACHER_STATISTICS.CONTRACT_RANK)}：MaxLength={ dataList.Max(x => x.CONTRACT_RANK?.Length)}");
            Console.WriteLine($"{nameof(SIRD_TEACHER_STATISTICS.CONTRACT_ID)}：MaxLength={ dataList.Max(x => x.CONTRACT_ID?.Length)}");
            Console.WriteLine($"{nameof(SIRD_TEACHER_STATISTICS.EDU_RANK)}：MaxLength={ dataList.Max(x => x.EDU_RANK?.Length)}");
            Console.WriteLine($"{nameof(SIRD_TEACHER_STATISTICS.IN_OUT)}：MaxLength={ dataList.Max(x => x.IN_OUT?.Length)}");
            Console.WriteLine($"{nameof(SIRD_TEACHER_STATISTICS.TEMPORARILY)}：MaxLength={ dataList.Max(x => x.TEMPORARILY?.Length)}");
            Console.WriteLine($"{nameof(SIRD_TEACHER_STATISTICS.HIGHEST_BACKGROUND)}：MaxLength={ dataList.Max(x => x.HIGHEST_BACKGROUND?.Length)}");
            Console.WriteLine($"{nameof(SIRD_TEACHER_STATISTICS.HIGHEST_DEPARTMENT)}：MaxLength={ dataList.Max(x => x.HIGHEST_DEPARTMENT?.Length)}");
            Console.WriteLine($"{nameof(SIRD_TEACHER_STATISTICS.HIGHEST_DEGREE)}：MaxLength={ dataList.Max(x => x.HIGHEST_DEGREE?.Length)}");
            Console.WriteLine($"{nameof(SIRD_TEACHER_STATISTICS.CLASS_HOUR)}：MaxLength={ dataList.Max(x => x.CLASS_HOUR?.Length)}；Value={dataList.Max(x => x.CLASS_HOUR?.Length).Value}");
            Console.WriteLine($"{nameof(SIRD_TEACHER_STATISTICS.ELASTICITY_PAY)}：MaxLength={ dataList.Max(x => x.ELASTICITY_PAY?.Length)}");
            Console.WriteLine($"{nameof(SIRD_TEACHER_STATISTICS.STATUS)}：MaxLength={ dataList.Max(x => x.STATUS?.Length)}");
            Console.WriteLine($"{nameof(SIRD_TEACHER_STATISTICS.ADJUNT_TEACHER_APPOINTMENT_STATUS)}：MaxLength={ dataList.Max(x => x.ADJUNT_TEACHER_APPOINTMENT_STATUS?.Length)}");
            Console.WriteLine($"{nameof(SIRD_TEACHER_STATISTICS.LANGUAGE_OF_TEACHING)}：MaxLength={ dataList.Max(x => x.LANGUAGE_OF_TEACHING?.Length)}");
            Console.WriteLine($"{nameof(SIRD_TEACHER_STATISTICS.QUALIFY)}：MaxLength={ dataList.Max(x => x.QUALIFY?.Length)}");
            Console.WriteLine($"{nameof(SIRD_TEACHER_STATISTICS.IS_BOOK)}：MaxLength={ dataList.Max(x => x.IS_BOOK?.Length)}");
            Console.WriteLine($"{nameof(SIRD_TEACHER_STATISTICS.IS_MANAGER)}：MaxLength={ dataList.Max(x => x.IS_MANAGER?.Length)}");
            Console.WriteLine($"{nameof(SIRD_TEACHER_STATISTICS.ONLY_TEACHING_DCE)}：MaxLength={ dataList.Max(x => x.ONLY_TEACHING_DCE?.Length)}");
            Console.WriteLine($"{nameof(SIRD_TEACHER_STATISTICS.FIRST_FULL_A)}：MaxLength={ dataList.Max(x => x.FIRST_FULL_A?.Length)}");
            Console.WriteLine($"{nameof(SIRD_TEACHER_STATISTICS.IS_NATIVE)}：MaxLength={ dataList.Max(x => x.IS_NATIVE?.Length)}");
            Console.WriteLine($"{nameof(SIRD_TEACHER_STATISTICS.HAVE_DATA)}：MaxLength={ dataList.Max(x => x.HAVE_DATA?.Length)}");
            //Console.WriteLine($"{nameof(SIRD_TEACHER_STATISTICS.ACTIVE)}：MaxLength={ dataList.Max(x => x.ACTIVE?.Length)}");
            //Console.WriteLine($"{nameof(SIRD_TEACHER_STATISTICS.TRX_DATE)}：MaxLength={ dataList.Max(x => x.TRX_DATE?.Length)}");
            //Console.WriteLine($"{nameof(SIRD_TEACHER_STATISTICS.TRX_USER_KEY)}：MaxLength={ dataList.Max(x => x.TRX_USER_KEY?.Length)}");
            //Console.WriteLine($"{nameof(SIRD_TEACHER_STATISTICS.TRX_USER_SERIAL_KEY)}：MaxLength={ dataList.Max(x => x.TRX_USER_SERIAL_KEY.ToString()?.Length)}");
        }

        public DataTable Data()
        {
            DataTable obj = new DataTable();
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("TEACHER_KEY");
            obj.Columns.Add("TEACHER_SERIAL_KEY", typeof(int));
            obj.Columns.Add("RPT_MST_KEY");
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("EXTERNAL_TEACHER_ID");
            obj.Columns.Add("NAME");
            obj.Columns.Add("GENDER");
            obj.Columns.Add("BIRTH_DATE");
            obj.Columns.Add("NATION");
            obj.Columns.Add("POSITION");
            obj.Columns.Add("ISCED_ID");
            obj.Columns.Add("EXTERNAL_DEPARTMENT_ID");
            obj.Columns.Add("HOST_HIRES_ID");
            obj.Columns.Add("HOST_HIRES");
            obj.Columns.Add("GATHERS_HIRES_ID");
            obj.Columns.Add("GATHERS_HIRES");
            obj.Columns.Add("TEACHER_KIND");
            obj.Columns.Add("SUBJECT_CLASSIFICATION");
            obj.Columns.Add("CONTRACT_RANK");
            obj.Columns.Add("CONTRACT_ID");
            obj.Columns.Add("EDU_RANK");
            obj.Columns.Add("IN_OUT");
            obj.Columns.Add("TEMPORARILY");
            obj.Columns.Add("HIGHEST_BACKGROUND");
            obj.Columns.Add("HIGHEST_DEPARTMENT");
            obj.Columns.Add("HIGHEST_DEGREE");
            obj.Columns.Add("CLASS_HOUR", typeof(decimal));
            obj.Columns.Add("ELASTICITY_PAY");
            obj.Columns.Add("STATUS");
            obj.Columns.Add("ADJUNT_TEACHER_APPOINTMENT_STATUS");
            obj.Columns.Add("LANGUAGE_OF_TEACHING");
            obj.Columns.Add("QUALIFY");
            obj.Columns.Add("IS_BOOK");
            obj.Columns.Add("IS_MANAGER");
            obj.Columns.Add("ONLY_TEACHING_DCE");
            obj.Columns.Add("FIRST_FULL_A");
            obj.Columns.Add("HAVE_PERMANENT_JOB");
            obj.Columns.Add("IS_NATIVE");
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }
    }
}