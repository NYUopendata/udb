using HEIP.Web.Api;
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

namespace ImportExcel
{
    public partial class FrmRptTeacher1 : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmRptTeacher1()
        {
            InitializeComponent();
        }

        public FrmRptTeacher1(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        private void FrmRptTeacher1_Load(object sender, EventArgs e)
        {
            if (strAuto != "Y") return;
            try
            {
                ProcessSummary();
            }
            catch (Exception ex)
            {
            }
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
                workbook = new XSSFWorkbook(fs);
                for (int i = 0; i < 1; i++)
                {
                    ISheet = workbook.GetSheetAt(i);

                    DataTable table = Data();
                    if (ISheet == null)
                        continue;
                    try
                    {
                        DateTime time_start = DateTime.Now;//計時開始 取得目前時間
                        Console.WriteLine(string.Format("開始時間：{0}", time_start.ToString()));
                        StudentImport(ISheet, ref table);
                        System.Threading.Thread.Sleep(1000);
                        DateTime time_end = DateTime.Now;
                        Console.WriteLine(string.Format("結束時間：{0}", time_end.ToString()));
                        //計時結束 取得目前時間
                        //後面的時間減前面的時間後 轉型成TimeSpan即可印出時間差
                        string result2 = ((TimeSpan)(time_end - time_start)).TotalMilliseconds.ToString();
                        Console.WriteLine(string.Format("總執行時間：{0}", result2));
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

        public bool StudentImport(ISheet Sheet, ref DataTable dt)
        {
            int startRowCnt = 1;
            //if (!GetFirstRowData(ref ISheet))
            //{
            //    return false;
            //}
            string SheetName = ISheet.SheetName;
            string GradeCol = string.Empty;
            string GradeValue = string.Empty;
            string GenderCol = string.Empty;
            string GenderValue = string.Empty;
            string strYear = string.Empty;
            string BirthYear = string.Empty;
            string BirthMonth = string.Empty;
            string Year = string.Empty;
            string Semester = string.Empty;
            DataFormatter dataFormatter = new DataFormatter(CultureInfo.CurrentCulture);
            IRow iheaderRow = ISheet.GetRow(0);
            IEnumerator rows = ISheet.GetRowEnumerator();
            while (rows.MoveNext())
            {
                DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell);
                    string HeaderValue = iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim();
                    if (HeaderValue.Trim() == "學年度")
                    {
                        dr["YEAR"] = cellValue.ToString();
                        continue;
                    }
                    if (HeaderValue.Trim() == "學期")
                    {
                        switch (cellValue.ToString())
                        {
                            case "上":
                                dr["SEMESTER"] = 1;
                                break;
                            case "下":
                                dr["SEMESTER"] = 2;
                                break;
                            default:
                                dr["SEMESTER"] = cellValue.ToString();
                                break;
                        }
                        continue;
                    }
                    if (HeaderValue.Trim() == "學校代碼")
                    {
                        dr["UNIVERSITY_ID"] = cellValue.ToString().PadLeft(4, '0');
                        dr["UNIVERSITY_KEY"] = Public.GetUniversityKey(dr["UNIVERSITY_ID"].ToString());
                        continue;
                    }
                    if (HeaderValue.Trim() == "學校名稱")
                    {
                        dr["UNIVERSITY_NAME"] = cellValue.ToString();
                        UniName = cellValue.ToString();
                        continue;
                    }
                    if (HeaderValue.Trim() == "姓名")
                    {
                        dr["NAME"] = cellValue.ToString().Replace("'", "''");
                        continue;
                    }
                        
                    if (HeaderValue.Trim() == "性別")
                    {
                        switch (cellValue.ToString().Trim())
                        {
                            case "男":
                                dr["GENDER"] = "Male";
                                break;

                            case "女":
                                dr["GENDER"] = "Female";
                                break;

                            default:
                                dr["GENDER"] = cellValue.ToString().Trim();
                                break;
                        }
                        continue;
                    }
                    if (HeaderValue.Trim() == "出生年月日")
                    {
                        DateTime Time = DateTime.Parse(cellValue.ToString());
                        dr["BIRTH_DATE"] = Time.ToString("yyyy/MM/dd");
                        continue;
                    }
                    if (HeaderValue.Trim() == "出生年月")
                    {
                        //string[] date = cellValue.ToString().Trim().Split('/');
                        //DateTime Time = DateTime.Parse(string.Format("19{0}/{1}/{2}", date[2], date[0], date[1]));

                        //dr["BIRTH_DATE"] = Time.ToString("yyyy/MM/dd");
                        dr["BIRTH_DATE"] = cellValue.ToString().Trim();
                        continue;
                    }
                    if (HeaderValue.Trim() == "出生年")
                    {
                        BirthYear = cellValue.ToString();
                        continue;
                    }
                    if (HeaderValue.Trim() == "出生月")
                    {
                        BirthMonth = cellValue.ToString();
                        continue;
                    }
                    if (HeaderValue.Trim() == "國籍")
                    {
                        dr["NATION"] = Public.GetNationid(cellValue.ToString().Trim());
                        continue;
                    }
                        
                    if (HeaderValue.Trim() == "國籍代碼")
                    {
                        dr["NATION"] = cellValue.ToString().Trim();
                        continue;
                    }
                       
                    if (HeaderValue.Trim() == "專兼任")
                    {
                        switch (cellValue.ToString().Trim())
                        {
                            case "專任":
                                dr["POSITION"] = "Full";
                                break;

                            case "兼任":
                                dr["POSITION"] = "Part";
                                break;

                            default:
                                dr["POSITION"] = cellValue.ToString().Trim();
                                break;
                        }
                        continue;
                    }
                    if (HeaderValue.Trim() == "主聘單位")
                    {
                        dr["HOST_HIRES"] = cellValue.ToString().Trim().Replace("'", "''");
                        continue;
                    }
                        
                    if (HeaderValue.Trim() == "主聘單位代碼")
                    {
                        dr["HOST_HIRES_ID"] = cellValue.ToString().Trim().Replace("'", "''");
                        continue;
                    }
                    if (HeaderValue.Trim() == "主聘單位新制代碼")
                    {
                        dr["ISCED_ID"] = cellValue.ToString().Trim().Replace("'", "''");
                        continue;
                    }
                    if (HeaderValue.Trim() == "合聘單位")
                    {
                        dr["GATHERS_HIRES"] = cellValue.ToString().Trim().Replace("'", "''");
                        continue;
                    }
                        
                    if (HeaderValue.Trim() == "合聘單位代碼")
                    {
                        dr["GATHERS_HIRES_ID"] = cellValue.ToString().Trim().Replace("'", "''");
                        continue;
                    }
                        
                    if (HeaderValue.Trim() == "教師分類")
                    {
                        dr["TEACHER_KIND"] = cellValue.ToString().Trim().Replace("'", "''");
                        continue;
                    }
                        
                    if (HeaderValue.Trim() == "聘書職級")
                    {
                        dr["CONTRACT_RANK"] = cellValue.ToString().Trim().Replace("'", "''");
                        continue;
                    }
                        
                    if (HeaderValue.Trim() == "證書職級")
                    {
                        switch (cellValue.ToString().Trim())
                        {
                            case "1":
                                dr["EDU_RANK"] = "教授";
                                break;

                            case "2":
                                dr["EDU_RANK"] = "副教授";
                                break;
                            case "3":
                                dr["EDU_RANK"] = "助理教授";
                                break;
                            case "4":
                                dr["EDU_RANK"] = "講師";
                                break;
                            case "5":
                                dr["EDU_RANK"] = "86年03月21日前之助教";
                                break;
                            case "0":
                                dr["EDU_RANK"] = "無";
                                break;
                            default:
                                dr["EDU_RANK"] = cellValue.ToString().Trim();
                                break;
                        }
                        continue;
                    }

                    if (HeaderValue.Trim() == "聘書字號")
                    {
                        dr["CONTRACT_ID"] = cellValue.ToString().Trim().Replace("'", "''");
                        continue;
                    }
                        
                    if (HeaderValue.Trim() == "最高學歷學校")
                    {
                        dr["HIGHEST_BACKGROUND"] = cellValue.ToString().Trim().Replace("'", "''");
                        continue;
                    }
                        
                    if (HeaderValue.Trim() == "最高學歷學系")
                    {
                        dr["HIGHEST_DEPARTMENT"] = cellValue.ToString().Trim().Replace("'", "''");
                        continue;
                    }
                        
                    if (HeaderValue.Trim() == "最高學位")
                    {
                        dr["HIGHEST_DEGREE"] = cellValue.ToString().Trim();
                        continue;
                    }
                        
                    if (HeaderValue.Trim() == "每周授課時數")
                    {
                        Decimal Hours = 0;
                        Decimal.TryParse(cellValue.ToString(), out Hours);
                        dr["CLASS_HOUR"] = Hours.ToString();
                        continue;
                    }
                    if (HeaderValue.Trim() == "編制內/外")
                    {
                        switch (cellValue.ToString().Trim())
                        {
                            case "編制內":
                                dr["IN_OUT"] = "IN";
                                break;

                            case "編制外":
                                dr["IN_OUT"] = "OUT";
                                break;

                            default:
                                dr["IN_OUT"] = cellValue.ToString().Trim();
                                break;
                        }
                        continue;
                    }
                    if (HeaderValue.Trim() == "借調")
                    {
                        dr["TEMPORARILY"] = cellValue.ToString().Trim();
                        continue;
                    }
                        
                    if (HeaderValue.Trim() == "教師證書資格審定別")
                    {
                        dr["QUALIFY"] = cellValue.ToString().Trim();
                        continue;
                    }
                        
                    if (HeaderValue.Trim() == "專任教師是否擔任產學合作計畫或委訓計畫主持人")
                    {
                        dr["IS_MANAGER"] = cellValue.ToString().Trim();
                        continue;
                    }
                    if (HeaderValue.Trim() == "是否列帳於薪資帳冊")
                    {
                        switch (cellValue.ToString().Trim())
                        {
                            case "是":
                                dr["IS_BOOK"] = "Y";
                                break;

                            case "否":
                                dr["IS_BOOK"] = "N";
                                break;

                            default:
                                dr["IS_BOOK"] = cellValue.ToString().Trim();
                                break;
                        }
                        continue;
                    }
                    if (HeaderValue.Trim() == "是否支領彈性薪資")
                    {
                        switch (cellValue.ToString().Trim())
                        {
                            case "是":
                                dr["ELASTICITY_PAY"] = "Y";
                                break;

                            case "否":
                                dr["ELASTICITY_PAY"] = "N";
                                break;

                            default:
                                dr["ELASTICITY_PAY"] = cellValue.ToString().Trim();
                                break;
                        }
                        continue;
                    }
                    if (HeaderValue.Trim() == "任職狀態")
                    {
                        switch (cellValue.ToString().Trim())
                        {
                            case "新任":
                                dr["STATUS"] = "001";
                                break;

                            case "續聘":
                                dr["STATUS"] = "001";
                                break;

                            case "留職停薪_因育嬰":
                                dr["STATUS"] = "003";
                                break;

                            case "留職停薪_因進修、研究、學術交流":
                                dr["STATUS"] = "003";
                                break;

                            case "留職停薪_其他因素":
                                dr["STATUS"] = "003";
                                break;

                            case "留職停薪_因侍親":
                                dr["STATUS"] = "003";
                                break;

                            case "帶職帶薪_因進修、研究、學術交流":
                                dr["STATUS"] = "002";
                                break;

                            case "帶職帶薪_其他因素":
                                dr["STATUS"] = "002";
                                break;

                            default:
                                dr["STATUS"] = cellValue.ToString().Trim().PadLeft(3, '0');
                                break;
                        }
                        continue;
                    }
                    if (HeaderValue.Trim() == "是否第1次擔任專任助理教授者")
                    {
                        switch (cellValue.ToString().Trim())
                        {
                            case "是":
                                dr["FIRST_FULL_A"] = "Y";
                                break;

                            case "否":
                                dr["FIRST_FULL_A"] = "N";
                                break;

                            default:
                                dr["FIRST_FULL_A"] = cellValue.ToString().Trim();
                                break;
                        }
                        continue;
                    }
                    if (HeaderValue.Trim() == "兼任教師是否具本(全)職工作者")
                    {
                        switch (cellValue.ToString().Trim())
                        {
                            case "是":
                                dr["HAVE_PERMANENT_JOB"] = "Y";
                                break;

                            case "否":
                                dr["HAVE_PERMANENT_JOB"] = "N";
                                break;

                            default:
                                dr["HAVE_PERMANENT_JOB"] = cellValue.ToString().Trim();
                                break;
                        }
                        continue;
                    }
                    if (HeaderValue.Trim() == "專任教師是否為原住民籍")
                    {
                        switch (cellValue.ToString().Trim())
                        {
                            case "是":
                                dr["IS_NATIVE"] = "Y";
                                break;

                            case "否":
                                dr["IS_NATIVE"] = "N";
                                break;

                            default:
                                dr["IS_NATIVE"] = cellValue.ToString().Trim();
                                break;
                        }
                        continue;
                    }
                    if (HeaderValue.Trim() == "教學屬性")
                    {
                        switch (cellValue.ToString().Trim())
                        {
                            case "藝術展演類":
                                dr["SUBJECT_CLASSIFICATION"] = "Art";
                                break;

                            case "設計類":
                                dr["SUBJECT_CLASSIFICATION"] = "Design";
                                break;
                            case "運動競技類":
                                dr["SUBJECT_CLASSIFICATION"] = "Sports";
                                break;
                            case "其他":
                                dr["SUBJECT_CLASSIFICATION"] = "Other";
                                break;
                            default:
                                dr["SUBJECT_CLASSIFICATION"] = cellValue.ToString().Trim();
                                break;
                        }
                        continue;
                    }

                    if (HeaderValue.Trim() == "兼任教師聘任情形")
                    {
                        switch (cellValue.ToString().Trim())
                        {
                            case "再聘":
                                dr["ADJUNT_TEACHER_APPOINTMENT_STATUS"] = "Rehire";
                                break;

                            case "新聘":
                                dr["ADJUNT_TEACHER_APPOINTMENT_STATUS"] = "Newhire";
                                break;

                            default:
                                dr["ADJUNT_TEACHER_APPOINTMENT_STATUS"] = cellValue.ToString().Trim();
                                break;
                        }
                        continue;
                    }
                    if (HeaderValue.Trim() == "主要授課語言別")
                    {
                        switch (cellValue.ToString().Trim())
                        {
                            case "中文":
                                dr["LANGUAGE_OF_TEACHING"] = "C";
                                break;

                            case "英語":
                                dr["LANGUAGE_OF_TEACHING"] = "E";
                                break;
                            case "中文及英語":
                                dr["LANGUAGE_OF_TEACHING"] = "C&E";
                                break;
                            case "其他外語":
                                dr["LANGUAGE_OF_TEACHING"] = "O";
                                break;
                            default:
                                dr["LANGUAGE_OF_TEACHING"] = cellValue.ToString().Trim();
                                break;

                        }
                        continue;
                    }

                    if (HeaderValue.Trim() == "專任教師是否僅授課(任教)於進修學制系所")
                    {
                        switch (cellValue.ToString().Trim())
                        {
                            case "是":
                                dr["ONLY_TEACHING_DCE"] = "Y";
                                break;

                            case "否":
                                dr["ONLY_TEACHING_DCE"] = "N";
                                break;

                            default:
                                dr["ONLY_TEACHING_DCE"] = cellValue.ToString().Trim();
                                break;
                        }
                        continue;
                    }
                }
                if (!string.IsNullOrEmpty(dr["UNIVERSITY_ID"].ToString().Trim()))
                {
                    dt.Rows.Add(dr);
                }
            }
            #region 舊程式碼
            //for (int i = startRowCnt; i < ISheet.LastRowNum + 1; i++)
            //{
            //    DataRow dr = dt.NewRow();
            //    IRow crow = ISheet.GetRow(i);
            //    IRow headerRow = ISheet.GetRow(0);
            //    if (crow == null)
            //        continue;
            //    bool Insert = true;
            //    string BirthYear = string.Empty;
            //    string BirthMonth = string.Empty;
            //    string Year = string.Empty;
            //    string Semester = string.Empty;
            //    for (int j = crow.FirstCellNum; j < crow.LastCellNum; j++)
            //    {
            //        if (crow != null && crow.GetCell(j) != null && crow.GetCell(j).ToString().Trim() != string.Empty)
            //        {
            //            if (headerRow.GetCell(j).ToString().Trim() == "學年度")
            //            {
            //                dr["YEAR"] = crow.GetCell(j).ToString();
            //            }
            //            if (headerRow.GetCell(j).ToString().Trim() == "學期")
            //            {
            //                switch (crow.GetCell(j).ToString())
            //                {
            //                    case "上":
            //                        dr["SEMESTER"] = 1;
            //                        break;
            //                    case "下":
            //                        dr["SEMESTER"] = 2;
            //                        break;
            //                    default:
            //                        dr["SEMESTER"] = crow.GetCell(j).ToString();
            //                        break;
            //                }
            //            }
            //            if (headerRow.GetCell(j).ToString().Trim() == "學校代碼")
            //            {
            //                dr["UNIVERSITY_ID"] = crow.GetCell(j).ToString().PadLeft(4, '0');
            //                dr["UNIVERSITY_KEY"] = Public.GetUniversityKey(dr["UNIVERSITY_ID"].ToString());
            //            }
            //            if (headerRow.GetCell(j).ToString().Trim() == "學校名稱")
            //            {
            //                dr["UNIVERSITY_NAME"] = crow.GetCell(j).ToString();
            //                UniName = crow.GetCell(j).ToString();
            //            }
            //            if (headerRow.GetCell(j).ToString().Trim() == "姓名")
            //                dr["NAME"] = crow.GetCell(j).ToString().Replace("'", "''");
            //            if (headerRow.GetCell(j).ToString().Trim() == "性別")
            //            {
            //                switch (crow.GetCell(j).ToString().Trim())
            //                {
            //                    case "男":
            //                        dr["GENDER"] = "Male";
            //                        break;

            //                    case "女":
            //                        dr["GENDER"] = "Female";
            //                        break;

            //                    default:
            //                        dr["GENDER"] = crow.GetCell(j).ToString().Trim();
            //                        break;
            //                }
            //            }
            //            if (headerRow.GetCell(j).ToString().Trim() == "出生年月日")
            //            {
            //                DateTime Time = DateTime.Parse(crow.GetCell(j).ToString());
            //                dr["BIRTH_DATE"] = Time.ToString("yyyy/MM/dd");
            //            }
            //            if (headerRow.GetCell(j).ToString().Trim() == "出生年月")
            //            {
            //                //string[] date = crow.GetCell(j).ToString().Trim().Split('/');
            //                //DateTime Time = DateTime.Parse(string.Format("19{0}/{1}/{2}", date[2], date[0], date[1]));

            //                //dr["BIRTH_DATE"] = Time.ToString("yyyy/MM/dd");
            //                dr["BIRTH_DATE"] = crow.GetCell(j).ToString().Trim();
            //            }
            //            if (headerRow.GetCell(j).ToString().Trim() == "出生年")
            //            {
            //                BirthYear = crow.GetCell(j).ToString();
            //            }
            //            if (headerRow.GetCell(j).ToString().Trim() == "出生月")
            //            {
            //                BirthMonth = crow.GetCell(j).ToString();
            //            }
            //            if (headerRow.GetCell(j).ToString().Trim() == "國籍")
            //                dr["NATION"] = Public.GetNationid(crow.GetCell(j).ToString().Trim());
            //            if (headerRow.GetCell(j).ToString().Trim() == "國籍代碼")
            //                dr["NATION"] = crow.GetCell(j).ToString().Trim();
            //            if (headerRow.GetCell(j).ToString().Trim() == "專兼任")
            //            {
            //                switch (crow.GetCell(j).ToString().Trim())
            //                {
            //                    case "專任":
            //                        dr["POSITION"] = "Full";
            //                        break;

            //                    case "兼任":
            //                        dr["POSITION"] = "Part";
            //                        break;

            //                    default:
            //                        dr["POSITION"] = crow.GetCell(j).ToString().Trim();
            //                        break;
            //                }
            //            }
            //            if (headerRow.GetCell(j).ToString().Trim() == "主聘單位")
            //                dr["HOST_HIRES"] = crow.GetCell(j).ToString().Trim().Replace("'", "''");
            //            if (headerRow.GetCell(j).ToString().Trim() == "主聘單位代碼")
            //                dr["HOST_HIRES_ID"] = crow.GetCell(j).ToString().Trim().Replace("'", "''");
            //            if (headerRow.GetCell(j).ToString().Trim() == "合聘單位")
            //                dr["GATHERS_HIRES"] = crow.GetCell(j).ToString().Trim().Replace("'", "''");
            //            if (headerRow.GetCell(j).ToString().Trim() == "合聘單位代碼")
            //                dr["GATHERS_HIRES_ID"] = crow.GetCell(j).ToString().Trim().Replace("'", "''");
            //            if (headerRow.GetCell(j).ToString().Trim() == "教師分類")
            //                dr["TEACHER_KIND"] = crow.GetCell(j).ToString().Trim().Replace("'", "''");
            //            if (headerRow.GetCell(j).ToString().Trim() == "聘書職級")
            //                dr["CONTRACT_RANK"] = crow.GetCell(j).ToString().Trim().Replace("'", "''");
            //            if (headerRow.GetCell(j).ToString().Trim() == "證書職級")
            //            {
            //                switch (crow.GetCell(j).ToString().Trim())
            //                {
            //                    case "1":
            //                        dr["EDU_RANK"] = "教授";
            //                        break;

            //                    case "2":
            //                        dr["EDU_RANK"] = "副教授";
            //                        break;
            //                    case "3":
            //                        dr["EDU_RANK"] = "助理教授";
            //                        break;
            //                    case "4":
            //                        dr["EDU_RANK"] = "講師";
            //                        break;
            //                    case "5":
            //                        dr["EDU_RANK"] = "86年03月21日前之助教";
            //                        break;
            //                    case "0":
            //                        dr["EDU_RANK"] = "無";
            //                        break;
            //                    default:
            //                        dr["EDU_RANK"] = crow.GetCell(j).ToString().Trim();
            //                        break;
            //                }
            //                //dr["EDU_RANK"] = crow.GetCell(j).ToString().Trim().Replace("'", "''");
            //            }
                            
            //            if (headerRow.GetCell(j).ToString().Trim() == "聘書字號")
            //                dr["CONTRACT_ID"] = crow.GetCell(j).ToString().Trim().Replace("'", "''");
            //            if (headerRow.GetCell(j).ToString().Trim() == "最高學歷學校")
            //                dr["HIGHEST_BACKGROUND"] = crow.GetCell(j).ToString().Trim().Replace("'", "''");
            //            if (headerRow.GetCell(j).ToString().Trim() == "最高學歷學系")
            //                dr["HIGHEST_DEPARTMENT"] = crow.GetCell(j).ToString().Trim().Replace("'", "''");
            //            if (headerRow.GetCell(j).ToString().Trim() == "最高學位")
            //                dr["HIGHEST_DEGREE"] = crow.GetCell(j).ToString().Trim();
            //            if (headerRow.GetCell(j).ToString().Trim() == "每周授課時數")
            //            {
            //                Decimal Hours = 0;
            //                Decimal.TryParse(crow.GetCell(j).ToString(), out Hours);
            //                dr["CLASS_HOUR"] = Hours.ToString();
            //            }
            //            if (headerRow.GetCell(j).ToString().Trim() == "編制內/外")
            //            {
            //                switch (crow.GetCell(j).ToString().Trim())
            //                {
            //                    case "編制內":
            //                        dr["IN_OUT"] = "IN";
            //                        break;

            //                    case "編制外":
            //                        dr["IN_OUT"] = "OUT";
            //                        break;

            //                    default:
            //                        dr["IN_OUT"] = crow.GetCell(j).ToString().Trim();
            //                        break;
            //                }
            //            }
            //            if (headerRow.GetCell(j).ToString().Trim() == "借調")
            //                dr["TEMPORARILY"] = crow.GetCell(j).ToString().Trim();
            //            if (headerRow.GetCell(j).ToString().Trim() == "教師證書資格審定別")
            //                dr["QUALIFY"] = crow.GetCell(j).ToString().Trim();
            //            if (headerRow.GetCell(j).ToString().Trim() == "專任教師是否擔任產學合作計畫或委訓計畫主持人")
            //                dr["IS_MANAGER"] = crow.GetCell(j).ToString().Trim();
            //            if (headerRow.GetCell(j).ToString().Trim() == "是否列帳於薪資帳冊")
            //            {
            //                switch (crow.GetCell(j).ToString().Trim())
            //                {
            //                    case "是":
            //                        dr["IS_BOOK"] = "Y";
            //                        break;

            //                    case "否":
            //                        dr["IS_BOOK"] = "N";
            //                        break;

            //                    default:
            //                        dr["IS_BOOK"] = crow.GetCell(j).ToString().Trim();
            //                        break;
            //                }
            //            }
            //            if (headerRow.GetCell(j).ToString().Trim() == "是否支領彈性薪資")
            //            {
            //                switch (crow.GetCell(j).ToString().Trim())
            //                {
            //                    case "是":
            //                        dr["ELASTICITY_PAY"] = "Y";
            //                        break;

            //                    case "否":
            //                        dr["ELASTICITY_PAY"] = "N";
            //                        break;

            //                    default:
            //                        dr["ELASTICITY_PAY"] = crow.GetCell(j).ToString().Trim();
            //                        break;
            //                }
            //            }
            //            if (headerRow.GetCell(j).ToString().Trim() == "任職狀態")
            //            {
            //                switch (crow.GetCell(j).ToString().Trim())
            //                {
            //                    case "新任":
            //                        dr["STATUS"] = "001";
            //                        break;

            //                    case "續聘":
            //                        dr["STATUS"] = "001";
            //                        break;

            //                    case "留職停薪_因育嬰":
            //                        dr["STATUS"] = "003";
            //                        break;

            //                    case "留職停薪_因進修、研究、學術交流":
            //                        dr["STATUS"] = "003";
            //                        break;

            //                    case "留職停薪_其他因素":
            //                        dr["STATUS"] = "003";
            //                        break;

            //                    case "留職停薪_因侍親":
            //                        dr["STATUS"] = "003";
            //                        break;

            //                    case "帶職帶薪_因進修、研究、學術交流":
            //                        dr["STATUS"] = "002";
            //                        break;

            //                    case "帶職帶薪_其他因素":
            //                        dr["STATUS"] = "002";
            //                        break;

            //                    default:
            //                        dr["STATUS"] = crow.GetCell(j).ToString().Trim().PadLeft(3, '0');
            //                        break;
            //                }
            //            }
            //            if (headerRow.GetCell(j).ToString().Trim() == "是否第1次擔任專任助理教授者")
            //            {
            //                switch (crow.GetCell(j).ToString().Trim())
            //                {
            //                    case "是":
            //                        dr["FIRST_FULL_A"] = "Y";
            //                        break;

            //                    case "否":
            //                        dr["FIRST_FULL_A"] = "N";
            //                        break;

            //                    default:
            //                        dr["FIRST_FULL_A"] = crow.GetCell(j).ToString().Trim();
            //                        break;
            //                }
            //            }
            //            if (headerRow.GetCell(j).ToString().Trim() == "兼任教師是否具本(全)職工作者")
            //            {
            //                switch (crow.GetCell(j).ToString().Trim())
            //                {
            //                    case "是":
            //                        dr["HAVE_PERMANENT_JOB"] = "Y";
            //                        break;

            //                    case "否":
            //                        dr["HAVE_PERMANENT_JOB"] = "N";
            //                        break;

            //                    default:
            //                        dr["HAVE_PERMANENT_JOB"] = crow.GetCell(j).ToString().Trim();
            //                        break;
            //                }
            //            }
            //            if (headerRow.GetCell(j).ToString().Trim() == "專任教師是否為原住民籍")
            //            {
            //                switch (crow.GetCell(j).ToString().Trim())
            //                {
            //                    case "是":
            //                        dr["IS_NATIVE"] = "Y";
            //                        break;

            //                    case "否":
            //                        dr["IS_NATIVE"] = "N";
            //                        break;

            //                    default:
            //                        dr["IS_NATIVE"] = crow.GetCell(j).ToString().Trim();
            //                        break;
            //                }
            //            }
            //        }
            //    }
            //    if (!string.IsNullOrEmpty(dr["UNIVERSITY_ID"].ToString().Trim()))
            //    {
            //        dt.Rows.Add(dr);
            //    }
                //if (TempUniName == string.Empty)
                //    TempUniName = UniName;
                //else if (TempUniName != string.Empty && TempUniName != UniName)
                //{
                //    SqlExecute(dt);
                //    dt.Rows.Clear();
                //    TempUniName = UniName;
                //}
            //}
            #endregion
            SqlExecute(dt);
            return true;
        }

        public void SqlExecute(DataTable data)
        {
            string Mstkey = Public.GetRptMstKey(data.Rows[0]["YEAR"].ToString(), data.Rows[0]["SEMESTER"].ToString());
            List<string> lstsql = new List<string>();
            SysSeq api = new SysSeq();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", data.Rows.Count);
            int i = 0;
            foreach (DataRow dr in data.Rows)
            {
                //string key = Agent_Conn.ActiveucClient.GetHexKey(Agent_Conn.ActiveucClient.GetSysKey("SEQ_RPT"));
                string Sql = string.Format(@"
INSERT INTO SYS_RPT_TEACHER1
(RPT_KEY,RPT_SERIAL_KEY,RPT_MST_KEY,SEMESTER
,UNIVERSITY_KEY,NAME,GENDER,BIRTH_DATE,NATION,

POSITION,HOST_HIRES,HOST_HIRES_ID,GATHERS_HIRES,GATHERS_HIRES_ID,TEACHER_KIND,CONTRACT_RANK,CONTRACT_ID
,HIGHEST_BACKGROUND,HIGHEST_DEPARTMENT,HIGHEST_DEGREE
,CLASS_HOUR,ELASTICITY_PAY,STATUS,FIRST_FULL_A,HAVE_PERMANENT_JOB,IS_NATIVE
,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY
,IN_OUT,TEMPORARILY,IS_BOOK,IS_MANAGER,QUALIFY,EDU_RANK
,SUBJECT_CLASSIFICATION
,ADJUNT_TEACHER_APPOINTMENT_STATUS
,LANGUAGE_OF_TEACHING
,ONLY_TEACHING_DCE,ISCED_ID
)
VALUES
('{0}','{1}','{2}','{3}'
,'{4}',N'{5}','{6}','{7}','{8}'
,'{9}','{10}','{11}','{12}','{13}','{14}'
,N'{15}',N'{16}','{17}'
,'{18}','{19}','{20}','{21}','{22}','{23}','{24}','{25}','{26}','{27}','{28}'
,'{29}','{30}','{31}','{32}','{33}','{34}','{35}','{36}','{37}','{38}','{39}','{40}')"
                    , key[i].Replace('[', ' ').Replace(']', ' ').Trim(), 1, Mstkey, dr["SEMESTER"], dr["UNIVERSITY_KEY"], dr["NAME"], dr["GENDER"], dr["BIRTH_DATE"], dr["NATION"]
                    , dr["POSITION"], dr["HOST_HIRES"], dr["HOST_HIRES_ID"], dr["GATHERS_HIRES"], dr["GATHERS_HIRES_ID"], dr["TEACHER_KIND"], dr["CONTRACT_RANK"], dr["CONTRACT_ID"], dr["HIGHEST_BACKGROUND"]
                    , dr["HIGHEST_DEPARTMENT"], dr["HIGHEST_DEGREE"], dr["CLASS_HOUR"], dr["ELASTICITY_PAY"], dr["STATUS"], dr["FIRST_FULL_A"], dr["HAVE_PERMANENT_JOB"], dr["IS_NATIVE"]
                    , 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "0000001", 1
                    , dr["IN_OUT"], dr["TEMPORARILY"], dr["IS_BOOK"], dr["IS_MANAGER"], dr["QUALIFY"], dr["EDU_RANK"], dr["SUBJECT_CLASSIFICATION"], dr["ADJUNT_TEACHER_APPOINTMENT_STATUS"], dr["LANGUAGE_OF_TEACHING"], dr["ONLY_TEACHING_DCE"], dr["ISCED_ID"]);
                lstsql.Add(Sql);
                i++;
            }
            string Error = string.Empty;
            Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
        }

        public DataTable Data()
        {
            DataTable obj = new DataTable();
            obj.Columns.Add("YEAR");
            obj.Columns.Add("SEMESTER");
            obj.Columns.Add("UNIVERSITY_KEY");

            obj.Columns.Add("UNIVERSITY_NAME");
            obj.Columns.Add("UNIVERSITY_ID");
            obj.Columns.Add("NAME");
            obj.Columns.Add("GENDER");
            obj.Columns.Add("BIRTH_DATE");
            obj.Columns.Add("NATION");
            obj.Columns.Add("POSITION");
            obj.Columns.Add("ISCED_ID");
            obj.Columns.Add("HOST_HIRES_ID");
            obj.Columns.Add("HOST_HIRES");
            obj.Columns.Add("GATHERS_HIRES_ID");
            obj.Columns.Add("GATHERS_HIRES");
            obj.Columns.Add("TEACHER_KIND");
            obj.Columns.Add("CONTRACT_RANK");
            obj.Columns.Add("CONTRACT_ID");
            obj.Columns.Add("HIGHEST_BACKGROUND");
            obj.Columns.Add("HIGHEST_DEPARTMENT");
            obj.Columns.Add("HIGHEST_DEGREE");
            obj.Columns.Add("CLASS_HOUR");
            obj.Columns.Add("ELASTICITY_PAY");
            obj.Columns.Add("STATUS");
            obj.Columns.Add("FIRST_FULL_A");
            obj.Columns.Add("HAVE_PERMANENT_JOB");
            obj.Columns.Add("IS_NATIVE");
            obj.Columns.Add("EDU_RANK");
            obj.Columns.Add("IN_OUT");
            obj.Columns.Add("TEMPORARILY");
            obj.Columns.Add("IS_BOOK");
            obj.Columns.Add("IS_MANAGER");
            obj.Columns.Add("QUALIFY");

            obj.Columns.Add("SUBJECT_CLASSIFICATION");
            obj.Columns.Add("ADJUNT_TEACHER_APPOINTMENT_STATUS");
            obj.Columns.Add("LANGUAGE_OF_TEACHING");
            obj.Columns.Add("ONLY_TEACHING_DCE");
            return obj;
        }
    }
}