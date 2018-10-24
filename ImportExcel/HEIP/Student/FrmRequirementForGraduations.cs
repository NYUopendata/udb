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
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ImportExcel.ExternalInputModel;
using IP_Web.DataAccess.IP;

namespace ImportExcel
{
    public partial class FrmRequirementForGraduations : BaseForm, ImportAction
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

        public FrmRequirementForGraduations()
        {
            InitializeComponent();
        }

        public FrmRequirementForGraduations(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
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
                if (openFileDialog.FileName.Contains("高教"))
                    DataSource = "HEDB";
                if (openFileDialog.FileName.Contains("技專"))
                    DataSource = "TVEDB";
                workbook = new XSSFWorkbook(fs);
                for (int i = 0; i < 1; i++)
                {
                    ISheet = workbook.GetSheetAt(i);

                    DataTable table = Data();
                    if (ISheet == null)
                        continue;
                    try
                    {
                        StudentImport(ISheet, ref table);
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
            DataFormatter dataFormatter = new DataFormatter(CultureInfo.CurrentCulture);
            IRow iheaderRow = ISheet.GetRow(0);
            IEnumerator rows = ISheet.GetRowEnumerator();
            List<RequirementForGraduationInput> requirementList = new List<RequirementForGraduationInput>();

            while (rows.MoveNext())
            {
                DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                RequirementForGraduationInput objRequirement = new RequirementForGraduationInput();
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell);
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學年度")
                        objRequirement.YEAR = cellValue.ToString();
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學期")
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
                    if ((iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學校代碼"))
                    {
                        objRequirement.UNIVERSITY_ID = cellValue.PadLeft(4, '0');
                        objRequirement.UNIVERSITY_KEY = Public.GetUniversityKey(objRequirement.UNIVERSITY_ID);
                    }
                    if ((iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "設有全校性英語能力畢業門檻"))
                    {
                        switch (cellValue)
                        {
                            case "是":
                                objRequirement.REQUIRED = "Y";
                                break;

                            case "否":
                                objRequirement.REQUIRED = "N";
                                break;

                            default:
                                objRequirement.REQUIRED = cellValue;
                                break;
                        }
                    }
                    //學年度 學期  學校代碼 學校名稱    設有全校性英語能力畢業門檻 英語檢測名稱  等級 / 分數 / 通過標準  是否達CEFB1等級(含以上) 通過全校性畢業門檻男 通過全校性畢業門檻女  未通過門檻男 未通過門檻女

                    if ((iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "英語檢測中文名稱"))
                    {
                        objRequirement.EXAMINATION_CHT_NAME = cellValue;
                    }
                    if ((iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "英語檢測英文名稱"))
                    {
                        objRequirement.EXAMINATION_ENG_NAME = cellValue;
                    }
                    if ((iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "等級/分數/通過標準"))
                    {
                        objRequirement.SCORE = cellValue;
                    }
                    if ((iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "是否達CEFB1等級(含以上)"))
                    {
                        switch (cellValue)
                        {
                            case "是":
                                objRequirement.TARGET = "Y";
                                break;

                            case "否":
                                objRequirement.TARGET = "N";
                                break;

                            default:
                                objRequirement.TARGET = cellValue;
                                break;
                        }
                    }
                    if ((iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "通過全校性畢業門檻男"))
                    {
                        objRequirement.Y_MALE = cellValue;
                    }
                    if ((iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "通過全校性畢業門檻女"))
                    {
                        objRequirement.Y_FEMALE = cellValue;
                    }
                    if ((iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "未通過門檻男"))
                    {
                        objRequirement.N_MALE = cellValue;
                    }
                    if ((iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "未通過門檻女"))
                    {
                        objRequirement.N_FEMALE = cellValue;
                    }
                }
                if (DataSource.Equals("HEDB"))
                {
                    if (!string.IsNullOrEmpty(objRequirement.N_FEMALE) && !string.IsNullOrEmpty(objRequirement.N_MALE))
                    {
                        int NfemaleValue, NmaleValue;
                        if (int.TryParse(objRequirement.N_FEMALE, out NfemaleValue) && int.TryParse(objRequirement.N_MALE, out NmaleValue))
                            if (NfemaleValue > 0 || NmaleValue > 0)
                            {
                                int YfemaleValue, YmaleValue;
                                if (int.TryParse(objRequirement.Y_FEMALE, out YfemaleValue) && int.TryParse(objRequirement.Y_MALE, out YmaleValue))
                                    if (YfemaleValue > 0 || YmaleValue > 0)
                                        objRequirement.GRADUATION = "Y";
                                    else
                                        objRequirement.GRADUATION = "N";
                            }
                            else if (NfemaleValue == 0 || NmaleValue == 0)
                                objRequirement.GRADUATION = "Y";
                    }
                }
                else
                {
                    if (string.IsNullOrEmpty(objRequirement.N_FEMALE) && string.IsNullOrEmpty(objRequirement.N_MALE))
                        objRequirement.GRADUATION = "Y";
                    else
                        objRequirement.GRADUATION = "N";
                }
                if (string.IsNullOrEmpty(objRequirement.GRADUATION))
                    objRequirement.GRADUATION = "undefined";
                requirementList.Add(objRequirement);

                #endregion Cell填值
            }
            SqlobjExecute(requirementList);
            return true;
        }

        public void SqlobjExecute(List<RequirementForGraduationInput> requirementList)
        {
            List<string> lstsql = new List<string>();
            string Mstkey = Public.GetRptMstKey(requirementList.FirstOrDefault().YEAR, requirementList.FirstOrDefault().SEMESTER);
            List<string> UniversityList = requirementList.Select(x => x.UNIVERSITY_KEY).Distinct().ToList();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", UniversityList.Count());
            int i = 0;
            foreach (string uniKey in UniversityList)
            {
                requirementList.Where(u => u.UNIVERSITY_KEY.Equals(uniKey)).ToList()
                    .ForEach(x =>
                    {
                        x.UNIVERSITY_REQUIREMENT_KEY = key[i].Replace('[', ' ').Replace(']', ' ').Trim();
                        x.UNIVERSITY_REQUIREMENT_SERIAL_KEY = 1;
                        x.RPT_MST_KEY = Mstkey;
                    });
                i++;
            }
            var MstUniversityQuery = requirementList.Select(x => new
            {
                UNIVERSITY_REQUIREMENT_KEY = x.UNIVERSITY_REQUIREMENT_KEY
                ,
                UNIVERSITY_REQUIREMENT_SERIAL_KEY = x.UNIVERSITY_REQUIREMENT_SERIAL_KEY
                ,
                RPT_MST_KEY = x.RPT_MST_KEY
                ,
                UNIVERSITY_KEY = x.UNIVERSITY_KEY
                ,
                REQUIRED = x.REQUIRED
            }).Distinct().ToList();

            foreach (var obj in MstUniversityQuery)
            {
                string Sql = string.Format(@"
INSERT INTO SBR_REQUIREMENT_FOR_GRADUATION
(UNIVERSITY_REQUIREMENT_KEY
,UNIVERSITY_REQUIREMENT_SERIAL_KEY
,RPT_MST_KEY
,UNIVERSITY_KEY
,REQUIRED
,ACTIVE
,TRX_DATE
,TRX_USER_KEY
,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}')"
                    , obj.UNIVERSITY_REQUIREMENT_KEY, obj.UNIVERSITY_REQUIREMENT_SERIAL_KEY, obj.RPT_MST_KEY, obj.UNIVERSITY_KEY, obj.REQUIRED
                    , 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "Robot", 1);
                lstsql.Add(Sql);
            }

            var YMaleQuery = requirementList.Where(x => x.REQUIRED.Equals("Y") && x.GRADUATION.Equals("Y")).ToList();
            string[] YMaleQuerykey = IPEntities.GetsysKey("SEQ_RPT", YMaleQuery.Count());
            int intYMaleQuery = 0;
            foreach (RequirementForGraduationInput obj in YMaleQuery)
            {
                int Count = 0;
                int.TryParse(obj.Y_MALE, out Count);
                lstsql.Add(CreateSql(obj, YMaleQuerykey[intYMaleQuery].Replace('[', ' ').Replace(']', ' ').Trim(), "Male", Count));
                intYMaleQuery++;
            }

            var YFemaleQuery = requirementList.Where(x => x.REQUIRED.Equals("Y") && x.GRADUATION.Equals("Y")).ToList();
            string[] YFemaleQuerykey = IPEntities.GetsysKey("SEQ_RPT", YFemaleQuery.Count());
            int intYFemaleQuery = 0;
            foreach (RequirementForGraduationInput obj in YFemaleQuery)
            {
                int Count = 0;
                int.TryParse(obj.Y_FEMALE, out Count);
                lstsql.Add(CreateSql(obj, YFemaleQuerykey[intYFemaleQuery].Replace('[', ' ').Replace(']', ' ').Trim(), "Female", Count));
                intYFemaleQuery++;
            }

            if (DataSource.Equals("HEDB"))
            {
                var nMaleQuery = requirementList.Where(x => x.REQUIRED.Equals("Y") && x.GRADUATION.Equals("N")).ToList();
                string[] nMaleQuerykey = IPEntities.GetsysKey("SEQ_RPT", nMaleQuery.Count());
                int intnMaleQuery = 0;
                foreach (RequirementForGraduationInput obj in nMaleQuery)
                {
                    int Count = 0;
                    int.TryParse(obj.N_MALE, out Count);
                    lstsql.Add(CreateSql(obj, nMaleQuerykey[intnMaleQuery].Replace('[', ' ').Replace(']', ' ').Trim(), "Male", Count));
                    intnMaleQuery++;
                }

                var nFemaleQuery = requirementList.Where(x => x.REQUIRED.Equals("Y") && x.GRADUATION.Equals("N")).ToList();
                string[] nFemaleQuerykey = IPEntities.GetsysKey("SEQ_RPT", nFemaleQuery.Count());
                int intnFemaleQuery = 0;
                foreach (RequirementForGraduationInput obj in nFemaleQuery)
                {
                    int Count = 0;
                    int.TryParse(obj.N_FEMALE, out Count);
                    lstsql.Add(CreateSql(obj, nFemaleQuerykey[intnFemaleQuery].Replace('[', ' ').Replace(']', ' ').Trim(), "Female", Count));
                    intnFemaleQuery++;
                }
            }
            else
            {
                var ntevedQuery = requirementList.Where(x => x.REQUIRED.Equals("Y") && x.GRADUATION.Equals("N")).ToList();
                string[] nMaleQuerykey = IPEntities.GetsysKey("SEQ_RPT", ntevedQuery.Count() * 2);
                int intteved = 0;
                foreach (RequirementForGraduationInput obj in ntevedQuery)
                {
                    int Count = 0;
                    int.TryParse(obj.N_MALE, out Count);
                    lstsql.Add(CreateSql(obj, nMaleQuerykey[intteved].Replace('[', ' ').Replace(']', ' ').Trim(), "Male", Count));
                    intteved++;
                    int.TryParse(obj.N_FEMALE, out Count);
                    lstsql.Add(CreateSql(obj, nMaleQuerykey[intteved].Replace('[', ' ').Replace(']', ' ').Trim(), "Female", Count));
                    intteved++;
                }
            }
            string Error = string.Empty;
            Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
        }

        public string CreateSql(RequirementForGraduationInput obj, string key, string Gender, int Count)
        {
            string SubYMaleQuerySql = string.Format(@"INSERT INTO ENGLISH_REQUIREMENT_FOR_GRADUATION
(RPT_KEY
,RPT_SERIAL_KEY
,REQUIREMENT_KEY
,GRADUATION
,EXAMINATION_CHT_NAME
,EXAMINATION_ENG_NAME
,SCORE
,TARGET
,GENDER
,COUNT
,HAVE_DATA
,ACTIVE
,TRX_DATE
,TRX_USER_KEY
,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}')",
key
, 1
, obj.UNIVERSITY_REQUIREMENT_KEY
, obj.GRADUATION
, obj.EXAMINATION_CHT_NAME == string.Empty ? "N" : obj.EXAMINATION_CHT_NAME
, obj.EXAMINATION_ENG_NAME == string.Empty ? "N" : obj.EXAMINATION_ENG_NAME
, obj.SCORE == string.Empty ? "N" : obj.SCORE
, obj.TARGET == string.Empty ? "N" : obj.TARGET
, Gender
, Count, "Y"
, 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "Robot", 1);
            return SubYMaleQuerySql;
        }

        public void SqlExecute(DataTable data)
        {
            throw new NotImplementedException();
        }

        public DataTable Data()
        {
            DataTable obj = new DataTable();
            obj.Columns.Add("YEAR");
            obj.Columns.Add("SEMESTER");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("UNIVERSITY_ID");
            obj.Columns.Add("UNIVERSITY_NAME");
            obj.Columns.Add("DEPARTMENT_KEY");
            obj.Columns.Add("DEPARTMENT_ID");
            obj.Columns.Add("DEPARTMENT_NAME");
            obj.Columns.Add("GROUP_ID");
            obj.Columns.Add("GROUP_NAME");
            obj.Columns.Add("DEP_DET_ID");
            obj.Columns.Add("STATUS");
            obj.Columns.Add("GENDER");
            obj.Columns.Add("FACTOR");
            obj.Columns.Add("COUNT", typeof(int));
            return obj;
        }
    }
}