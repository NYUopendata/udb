using ImportExcel.ExternalInputModel;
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
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ImportExcel
{
    public partial class FrmDepartmentRequirementForGraduations : BaseForm, ImportAction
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

        public FrmDepartmentRequirementForGraduations()
        {
            InitializeComponent();
        }

        public FrmDepartmentRequirementForGraduations(string strGet)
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
            List<DepRequirementForGraduation> requirementList = new List<DepRequirementForGraduation>();

            while (rows.MoveNext())
            {
                //DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                DepRequirementForGraduation objRequirement = new DepRequirementForGraduation();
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
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "新制學系代碼")
                    {
                        objRequirement.ISCED_ID = cellValue.ToString();
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "舊制學系代碼")
                    {
                        objRequirement.DEPARTMENT_ID = cellValue.ToString();
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學系名稱")
                    {
                        objRequirement.DEPARTMENT_NAME = cellValue.ToString();
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學制代碼")
                        objRequirement.DEP_DET_ID = Public.GetSchoolSystembyID(cellValue.ToString().Trim());
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學制名稱")
                        objRequirement.DEP_DET_ID = Public.GetSchoolSystembyName(cellValue.ToString().Trim());
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "系所類別")
                    {
                        switch (cellValue)
                        {
                            case "是":
                                objRequirement.IS_ENGLISH_CLASS = "Y";
                                break;

                            case "否":
                                objRequirement.IS_ENGLISH_CLASS = "N";
                                break;

                            case "英語類":
                                objRequirement.IS_ENGLISH_CLASS = "Y";
                                break;

                            case "非英語類":
                                objRequirement.IS_ENGLISH_CLASS = "N";
                                break;

                            default:
                                objRequirement.IS_ENGLISH_CLASS = cellValue.ToString();
                                break;
                        }
                    }

                    if ((iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "設有系(學位學程)英語能力畢業門檻"))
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
                    if ((iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "通過系(學位學程)畢業門檻男"))
                    {
                        objRequirement.Y_MALE = cellValue;
                    }
                    if ((iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "通過系(學位學程)畢業門檻女"))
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

        public void SqlobjExecute(List<DepRequirementForGraduation> requirementList)
        {
            List<string> lstsql = new List<string>();
            int i = 0;
            try
            {
                string Mstkey = Public.GetRptMstKey(requirementList.FirstOrDefault().YEAR, requirementList.FirstOrDefault().SEMESTER);
                var UniversityList = requirementList.Select(x => new
                {
                    UNIVERSITY_KEY = x.UNIVERSITY_KEY
                    ,
                    ISCED_ID = x.ISCED_ID
                    ,
                    DEPARTMENT_ID = x.DEPARTMENT_ID
                    ,
                    DEPARTMENT_NAME = x.DEPARTMENT_NAME
                    ,
                    REQUIRED = x.REQUIRED
                    ,
                    IS_ENGLSIH_CLASS = x.IS_ENGLISH_CLASS
                    ,
                    DEP_DET_ID = x.DEP_DET_ID
                }).Distinct().ToList();
                string[] key = IPEntities.GetsysKey("SEQ_RPT", UniversityList.Count());

                foreach (var uniKey in UniversityList)
                {
                    requirementList.Where(
                       u => u.UNIVERSITY_KEY.Equals(uniKey.UNIVERSITY_KEY)
                    && u.ISCED_ID.Equals(uniKey.ISCED_ID)
                    && u.DEPARTMENT_ID.Equals(uniKey.DEPARTMENT_ID)
                    && u.DEPARTMENT_NAME.Equals(uniKey.DEPARTMENT_NAME)
                    && u.REQUIRED.Equals(uniKey.REQUIRED)
                    && u.IS_ENGLISH_CLASS.Equals(uniKey.IS_ENGLSIH_CLASS)
                    && u.DEP_DET_ID.Equals(uniKey.DEP_DET_ID)
                    ).ToList()
                        .ForEach(x =>
                        {
                            x.DEPARTMENT_REQUIREMENT_KEY = key[i].Replace('[', ' ').Replace(']', ' ').Trim();
                            x.DEPARTMENT_REQUIREMENT_SERIAL_KEY = 1;
                            x.RPT_MST_KEY = Mstkey;
                        });
                    i++;
                }
                var MstUniversityQuery = requirementList.Select(x => new
                {
                    DEPARTMENT_REQUIREMENT_KEY = x.DEPARTMENT_REQUIREMENT_KEY,
                    DEPARTMENT_REQUIREMENT_SERIAL_KEY = x.DEPARTMENT_REQUIREMENT_SERIAL_KEY,
                    RPT_MST_KEY = x.RPT_MST_KEY,
                    UNIVERSITY_KEY = x.UNIVERSITY_KEY,
                    ISCED_ID = x.ISCED_ID,
                    DEPARTMENT_ID = x.DEPARTMENT_ID,
                    DEPARTMENT_NAME = x.DEPARTMENT_NAME,
                    REQUIRED = x.REQUIRED,
                    IS_ENGLSIH_CLASS = x.IS_ENGLISH_CLASS,
                    DEP_DET_ID = x.DEP_DET_ID,
                }).Distinct().ToList();

                foreach (var obj in MstUniversityQuery)
                {
                    string Sql = string.Format(@"
INSERT INTO SBR_DEPARTMENT_REQUIREMENT_FOR_GRADUATION
(DEPARTMENT_REQUIREMENT_KEY
,DEPARTMENT_REQUIREMENT_SERIAL_KEY
,RPT_MST_KEY
,UNIVERSITY_KEY
,DEPARTMENT_ID
,DEPARTMENT_NAME
,REQUIRED
,IS_ENGLISH_CLASS
,DEP_DET_ID
,HAVE_DATA
,ACTIVE
,TRX_DATE
,TRX_USER_KEY
,TRX_USER_SERIAL_KEY
,ISCED_ID
)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}')"
                        , obj.DEPARTMENT_REQUIREMENT_KEY, obj.DEPARTMENT_REQUIREMENT_SERIAL_KEY
                        , obj.RPT_MST_KEY, obj.UNIVERSITY_KEY, obj.DEPARTMENT_ID, obj.DEPARTMENT_NAME, obj.REQUIRED, obj.IS_ENGLSIH_CLASS, obj.DEP_DET_ID, "Y"
                        , 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "Robot", 1, obj.ISCED_ID);
                    lstsql.Add(Sql);

                    var YDetailQuery = requirementList.Where(x => x.UNIVERSITY_KEY.Equals(obj.UNIVERSITY_KEY)
                    && x.ISCED_ID.Equals(obj.ISCED_ID)
                     && x.DEPARTMENT_ID.Equals(obj.DEPARTMENT_ID)
                 && x.DEPARTMENT_NAME.Equals(obj.DEPARTMENT_NAME)
                 && x.REQUIRED.Equals(obj.REQUIRED)
                 && x.IS_ENGLISH_CLASS.Equals(obj.IS_ENGLSIH_CLASS)
                 && x.DEP_DET_ID.Equals(obj.DEP_DET_ID) && x.GRADUATION.Equals("Y")
                 ).ToList();
                    var NDetailQuery = requirementList.Where(x => x.UNIVERSITY_KEY.Equals(obj.UNIVERSITY_KEY)
                    && x.ISCED_ID.Equals(obj.ISCED_ID)
                     && x.DEPARTMENT_ID.Equals(obj.DEPARTMENT_ID)
                 && x.DEPARTMENT_NAME.Equals(obj.DEPARTMENT_NAME)
                 && x.REQUIRED.Equals(obj.REQUIRED)
                 && x.IS_ENGLISH_CLASS.Equals(obj.IS_ENGLSIH_CLASS)
                 && x.DEP_DET_ID.Equals(obj.DEP_DET_ID) && x.GRADUATION.Equals("N")
                 ).Select(n => new DepRequirementForGraduation
                 {
                     DEPARTMENT_REQUIREMENT_KEY = n.DEPARTMENT_REQUIREMENT_KEY,
                     GRADUATION = n.GRADUATION,
                     EXAMINATION_CHT_NAME = n.EXAMINATION_CHT_NAME,
                     EXAMINATION_ENG_NAME = n.EXAMINATION_ENG_NAME,
                     SCORE = n.SCORE,
                     TARGET = n.TARGET,
                     N_MALE = n.N_MALE,
                     N_FEMALE = n.N_FEMALE,
                 }).Where(x => x.N_MALE != "0" || x.N_FEMALE != "0").Distinct().ToList();
                    if (NDetailQuery != null || NDetailQuery.Count() > 0)
                    {
                        string[] DetailQuerykey = IPEntities.GetsysKey("SEQ_RPT", NDetailQuery.Count() * 2);
                        int intDetailQuery = 0;
                        foreach (DepRequirementForGraduation Detailobj in NDetailQuery)
                        {
                            int Count = 0;
                            int.TryParse(Detailobj.N_MALE, out Count);
                            if (Count > 0)
                            {
                                lstsql.Add(CreateSql(Detailobj, DetailQuerykey[intDetailQuery].Replace('[', ' ').Replace(']', ' ').Trim(), "Male", Count));
                                intDetailQuery++;
                            }
                            int.TryParse(Detailobj.N_FEMALE, out Count);
                            if (Count > 0)
                            {
                                lstsql.Add(CreateSql(Detailobj, DetailQuerykey[intDetailQuery].Replace('[', ' ').Replace(']', ' ').Trim(), "Female", Count));
                                intDetailQuery++;
                            }
                        }
                    }
                    if (YDetailQuery != null || YDetailQuery.Count() > 0)
                    {
                        string[] DetailQuerykey = IPEntities.GetsysKey("SEQ_RPT", YDetailQuery.Count() * 2);
                        int intDetailQuery = 0;
                        foreach (DepRequirementForGraduation Detailobj in YDetailQuery)
                        {
                            if (Detailobj.GRADUATION.Equals("Y"))
                            {
                                int Count = 0;
                                int.TryParse(Detailobj.Y_MALE, out Count);
                                lstsql.Add(CreateSql(Detailobj, DetailQuerykey[intDetailQuery].Replace('[', ' ').Replace(']', ' ').Trim(), "Male", Count));
                                intDetailQuery++;
                                int.TryParse(Detailobj.Y_FEMALE, out Count);
                                lstsql.Add(CreateSql(Detailobj, DetailQuerykey[intDetailQuery].Replace('[', ' ').Replace(']', ' ').Trim(), "Female", Count));
                                intDetailQuery++;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                int error = i;
            }
            string Error = string.Empty;
            Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
        }

        public string CreateSql(DepRequirementForGraduation obj, string key, string Gender, int Count)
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
, obj.DEPARTMENT_REQUIREMENT_KEY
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

        public Dictionary<string, string> TitleMatch()
        {
            Dictionary<string, string> titleDictionary = new Dictionary<string, string>();
            titleDictionary.Add("學年度", "YEAR");
            titleDictionary.Add("學期", "SEMESTER");
            titleDictionary.Add("學校代碼", "UNIVERSITY_ID");
            titleDictionary.Add("學系代碼", "DEPARTMENT_ID");
            titleDictionary.Add("學系名稱", "DEPARTMENT_NAME");
            titleDictionary.Add("學制代碼", "DEP_DET_ID");
            titleDictionary.Add("學制名稱", "DEP_DET_ID");
            titleDictionary.Add("設有系(學位學程)英語能力畢業門檻", "REQUIRED");
            titleDictionary.Add("英語檢測中文名稱", "EXAMINATION_CHT_NAME");
            titleDictionary.Add("英語檢測英文名稱", "EXAMINATION_ENG_NAME");
            titleDictionary.Add("等級/分數/通過標準", "SCORE");
            titleDictionary.Add("是否達CEFB1等級(含以上)", "TARGET");
            titleDictionary.Add("通過系(學位學程)畢業門檻男", "Y_MALE");
            titleDictionary.Add("通過系(學位學程)畢業門檻女", "Y_FEMALE");
            titleDictionary.Add("未通過門檻男", "N_MALE");
            titleDictionary.Add("未通過門檻女", "N_FEMALE");
            return titleDictionary;
        }

        public DataTable Data()
        {
            DataTable obj = new DataTable();
            return obj;
        }
    }
}