using ImportExcel.Interface;
using ImportExcel.OpenDataInputModel.Teacher.MoePartTimeTeacherEmploymentStituation;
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

namespace ImportExcel.OpenData.Teacher
{
    public partial class FrmMoePartTimeTeacherEmploymentSituation : BaseForm, InputDataAction<MoePartTimeTeacherEmploymentStituation>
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

        public FrmMoePartTimeTeacherEmploymentSituation()
        {
            InitializeComponent();
        }

        public FrmMoePartTimeTeacherEmploymentSituation(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        public DataTable Data()
        {
            DataTable obj = new DataTable();
            DataColumn dc = obj.Columns.Add("RptSeq", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("EMPLOYMENT_SITUATION_KEY");
            obj.Columns.Add("EMPLOYMENT_SITUATION_SERIAL_KEY", typeof(int));
            obj.Columns.Add("PERIOD_KEY");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("HAS_MAIN_JOB");
            obj.Columns.Add("EMPLOYMENT_TYPE");
            obj.Columns.Add("REASON");
            obj.Columns.Add("COUNT");
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }

        public bool Check()
        {
            throw new NotImplementedException();
        }

        public void Execute(IEnumerable<MoePartTimeTeacherEmploymentStituation> dataList)
        {
            var periods = dataList.Select(x => new { Year = x.Year, Semester = x.Semester }).Distinct().ToList();
            foreach (var period in periods)
            {
                string Mstkey = Public.GetRptMstKey(period.Year.ToString(), period.Semester);
                dataList.Where(x => x.Year.Equals(period.Year) && x.Semester.Equals(period.Semester)).ToList().ForEach(x => x.PeriodKey = Mstkey);
            }
            dataList.ToList().ForEach(x => x.DataSource = DataSource);
            string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Sum(x => x.Rows.Count()));
            DataTable insertDataTable = Data();
            insertDataTable.TableName = "MOE_PART_TIME_TEACHER_EMPLOYMENT_SITUATION";
            int i = 0;
            foreach (var data in dataList)
            {
                foreach (var dataItem in data.Rows)
                {
                    DataRow dr = insertDataTable.NewRow();
                    dr["EMPLOYMENT_SITUATION_KEY"] = key[i].Replace('[', ' ').Replace(']', ' ').Trim();
                    dr["EMPLOYMENT_SITUATION_SERIAL_KEY"] = 1;
                    dr["PERIOD_KEY"] = data.PeriodKey;
                    dr["DATA_SOURCE"] = data.DataSource;
                    dr["UNIVERSITY_KEY"] = data.UniversityKey;
                    dr["HAS_MAIN_JOB"] = data.HasMainJob;
                    dr["EMPLOYMENT_TYPE"] = dataItem.Situation;
                    dr["REASON"] = dataItem.Reason;
                    dr["COUNT"] = dataItem.Count;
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

        public bool Initial()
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
                if (openFileDialog.FileName.Contains("高教"))
                    DataSource = "HEDB";
                if (openFileDialog.FileName.Contains("技專"))
                    DataSource = "TVEDB";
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
            List<MoePartTimeTeacherEmploymentStituation> requirementList = new List<MoePartTimeTeacherEmploymentStituation>();
            while (rows.MoveNext())
            {
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                MoePartTimeTeacherEmploymentStituation objRequirement = new MoePartTimeTeacherEmploymentStituation();
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();
                    string headerValue = iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim();
                    if (headerValue.Equals("學年度"))
                        objRequirement.Year = cellValue;
                    if (headerValue.Equals("學期"))
                    {
                        switch (cellValue)
                        {
                            case "上":
                                objRequirement.Semester = "1";
                                break;

                            case "下":
                                objRequirement.Semester = "2";
                                break;

                            default:
                                objRequirement.Semester = cellValue;
                                break;
                        }
                    }
                    if (headerValue.Equals("學校代碼"))
                    {
                        objRequirement.UniversityId = cellValue;
                        objRequirement.UniversityKey = Public.GetUniversityKey(objRequirement.UniversityId);
                    }
                    if (headerValue.Equals("學校名稱"))
                        objRequirement.UniversityName = cellValue;
                    if (headerValue.Equals("兼任教師類別"))
                    {
                        objRequirement.HasMainJob = cellValue.Trim();
                    }
                    if (headerValue.Equals("前一學期兼任教師聘任人數(A)"))
                    {
                        objRequirement.AddEmploymentStituation("EX","N/A",int.Parse(cellValue.Trim()));
                    }

                    if (headerValue.Equals("當學期兼任教師聘任人數再聘(B)"))
                    {
                        objRequirement.AddEmploymentStituation("REPEAT", "N/A", int.Parse(cellValue.Trim()));
                    }
                    if (headerValue.Equals("當學期兼任教師聘任人數再聘新聘(C)"))
                    {
                        objRequirement.AddEmploymentStituation("NEW", "N/A", int.Parse(cellValue.Trim()));
                    }
                    if (headerValue.Equals("當學期兼任教師聘任人數不再續聘"))
                    {
                        objRequirement.AddEmploymentStituation("NO", "N/A", int.Parse(cellValue.Trim()));
                    }
                //僅規劃單一學期開課: SINGLE_SEMESTER
                //課程調整無開課需求:NO_CLASS
                //兼任教師專業與課程不符:CLASS_NOT_MATCH
                //原開設課程改由專任教師授課:REGULAR_TEACHER_TEACH
                //原開設課程改由其他兼任教師授課:ADJUNCT_TEACHER_TEACH
                //轉任校內專任教師:TRANSFER_REGULAR_TEACHER
                //轉任校內其他職務:TRANSFER_OTHER_POST
                //無繼續任教意願:UNWILLING
                //教學滿意度不佳:POOR_SATISFACTION
                //因學生選課人數未達開課標準:NOT_ENOUGH
                //轉任其他單位專任職務:TRANSFER_OTHER_UNIT
                //兼任教師本職機關未同意授課:NOT_AGREE_TEACH
                //未能配合課程安排時間:NOT_ARRANGE_TIME
                //兼任教師個人健康因素:HEALTH
                //兼任教師個人生涯規劃:CAREER_PLANNING
                //經學校聘任程序審議後，未通過聘任: NOT_RENEW
                //死亡:DEATH
                //其他因素:OTHER
                    if (headerValue.Equals("僅規劃單一學期開課"))
                    {
                        objRequirement.AddEmploymentStituation("NO", headerValue, int.Parse(cellValue.Trim()));
                    }
                    if (headerValue.Equals("課程調整無開課需求"))
                    {
                        objRequirement.AddEmploymentStituation("NO", headerValue, int.Parse(cellValue.Trim()));
                    }
                    if (headerValue.Equals("兼任教師專業與課程不符"))
                    {
                        objRequirement.AddEmploymentStituation("NO", headerValue, int.Parse(cellValue.Trim()));
                    }
                    if (headerValue.Equals("原開設課程改由專任教師授課"))
                    {
                        objRequirement.AddEmploymentStituation("NO", headerValue, int.Parse(cellValue.Trim()));
                    }
                    if (headerValue.Equals("原開設課程改由其他兼任教師授課"))
                    {
                        objRequirement.AddEmploymentStituation("NO", headerValue, int.Parse(cellValue.Trim()));
                    }
                    if (headerValue.Equals("轉任校內專任教師"))
                    {
                        objRequirement.AddEmploymentStituation("NO", headerValue, int.Parse(cellValue.Trim()));
                    }
                    if (headerValue.Equals("轉任校內其他職務"))
                    {
                        objRequirement.AddEmploymentStituation("NO", headerValue, int.Parse(cellValue.Trim()));
                    }
                    if (headerValue.Equals("無繼續任教意願"))
                    {
                        objRequirement.AddEmploymentStituation("NO", headerValue, int.Parse(cellValue.Trim()));
                    }
                    if (headerValue.Equals("教學滿意度不佳"))
                    {
                        objRequirement.AddEmploymentStituation("NO", headerValue, int.Parse(cellValue.Trim()));
                    }
                    if (headerValue.Equals("因學生選課人數未達開課標準"))
                    {
                        objRequirement.AddEmploymentStituation("NO", headerValue, int.Parse(cellValue.Trim()));
                    }
                    if (headerValue.Equals("轉任其他單位專任職務"))
                    {
                        objRequirement.AddEmploymentStituation("NO", headerValue, int.Parse(cellValue.Trim()));
                    }
                    if (headerValue.Equals("兼任教師本職機關未同意授課"))
                    {
                        objRequirement.AddEmploymentStituation("NO", headerValue, int.Parse(cellValue.Trim()));
                    }
                    if (headerValue.Equals("未能配合課程安排時間"))
                    {
                        objRequirement.AddEmploymentStituation("NO", headerValue, int.Parse(cellValue.Trim()));
                    }
                    if (headerValue.Equals("兼任教師個人健康因素"))
                    {
                        objRequirement.AddEmploymentStituation("NO", headerValue, int.Parse(cellValue.Trim()));
                    }
                    if (headerValue.Equals("兼任教師個人生涯規劃"))
                    {
                        objRequirement.AddEmploymentStituation("NO", headerValue, int.Parse(cellValue.Trim()));
                    }
                    if (headerValue.Equals("經學校聘任程序審議後，未通過聘任"))
                    {
                        objRequirement.AddEmploymentStituation("NO", headerValue, int.Parse(cellValue.Trim()));
                    }
                    if (headerValue.Equals("死亡"))
                    {
                        objRequirement.AddEmploymentStituation("NO", headerValue, int.Parse(cellValue.Trim()));
                    }
                    if (headerValue.Equals("其他因素"))
                    {
                        objRequirement.AddEmploymentStituation("NO", headerValue, int.Parse(cellValue.Trim()));
                    }
                }

                #endregion Cell填值
                requirementList.Add(objRequirement);
            }
            Execute(requirementList);
            return true;
        }
    }
}
