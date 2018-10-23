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
    public partial class FrmSirdIndustryCooperativeResearchProject : BaseForm, InputDataAction<SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT>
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

        public FrmSirdIndustryCooperativeResearchProject()
        {
            InitializeComponent();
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
            List<SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT> requirementList = new List<SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT>();
            while (rows.MoveNext())
            {
                //DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT objRequirement = new SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT();
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();
                    string HeaderValue = iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim();
                    if (HeaderValue == "年度")
                    {
                        objRequirement.YEAR = cellValue.ToString();
                    }
                    if (HeaderValue.Trim() == "學校代碼")
                    {
                        objRequirement.UNIVERSITY_ID = cellValue.ToString().PadLeft(4, '0');
                        objRequirement.UNIVERSITY_KEY = Public.GetUniversityKey(objRequirement.UNIVERSITY_ID.ToString());
                    }
                    //FUND_CATEGORY
                    //G:政府部分資助
                    //E: 企業部門資助
                    //O:其他單位資助
                    // T:全校總經費

                    //PROJECT_CATEGORY
                    //A:產學合作計畫
                    //B: 產學合作基礎／環境建構之補助計畫
                    //C:學術研究計畫
                    //D:委訓計畫
                    //E1:其他計畫
                    //N:全校總經費

                    //全校總經費
                    //政府部門資助產學合作計畫
                    //政府部門資助產學合作基礎/環境建構之補助計畫
                    //政府部門資助學術研究計畫
                    //政府部門資助委訓計畫
                    //政府部門資助其他計畫
                    if (HeaderValue.Trim() == "全校總經費")
                    {

                        decimal count = 0;
                        count = decimal.Parse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign);
                        objRequirement.DetailProject.Add(new ResearchProject { FUND_CATEGORY = "T", PROJECT_CATEGORY="N", NT = Math.Round(count, 0, MidpointRounding.AwayFromZero) });
                    }
                    if (HeaderValue.Trim() == "政府部門資助產學合作計畫")
                    {
                        decimal count = 0;
                        decimal.TryParse(cellValue.ToString(), out count);
                        count = decimal.Parse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign);
                        objRequirement.DetailProject.Add(new ResearchProject { FUND_CATEGORY = "G", PROJECT_CATEGORY = "A", NT = Math.Round(count, 0, MidpointRounding.AwayFromZero) });
                    }
                    if (HeaderValue.Trim() == "政府部門資助產學合作基礎/環境建構之補助計畫")
                    {
                        decimal count = 0;
                        count = decimal.Parse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign);
                        objRequirement.DetailProject.Add(new ResearchProject { FUND_CATEGORY = "G", PROJECT_CATEGORY = "B", NT = Math.Round(count, 0, MidpointRounding.AwayFromZero) });
                    }
                    if (HeaderValue.Trim() == "政府部門資助學術研究計畫")
                    {
                        decimal count = 0;
                        count = decimal.Parse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign);
                        objRequirement.DetailProject.Add(new ResearchProject { FUND_CATEGORY = "G", PROJECT_CATEGORY = "C", NT = Math.Round(count, 0, MidpointRounding.AwayFromZero) });
                    }
                    if (HeaderValue.Trim() == "政府部門資助委訓計畫")
                    {
                        decimal count = 0;
                        count = decimal.Parse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign);
                        objRequirement.DetailProject.Add(new ResearchProject { FUND_CATEGORY = "G", PROJECT_CATEGORY = "D", NT = Math.Round(count, 0, MidpointRounding.AwayFromZero) });
                    }
                    if (HeaderValue.Trim() == "政府部門資助其他計畫")
                    {
                        decimal count = 0;
                        count = decimal.Parse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign);
                        objRequirement.DetailProject.Add(new ResearchProject { FUND_CATEGORY = "G", PROJECT_CATEGORY = "E1", NT = Math.Round(count, 0, MidpointRounding.AwayFromZero) });
                    }
                    //企業部門資助產學合作計畫
                    //企業部門資助產學合作基礎/環境建構之補助計畫
                    //企業部門資助委訓計畫
                    if (HeaderValue.Trim() == "企業部門資助產學合作計畫")
                    {
                        decimal count = 0;
                        count = decimal.Parse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign);
                        objRequirement.DetailProject.Add(new ResearchProject { FUND_CATEGORY = "E", PROJECT_CATEGORY = "A", NT = Math.Round(count, 0, MidpointRounding.AwayFromZero) });
                    }
                    if (HeaderValue.Trim() == "企業部門資助產學合作基礎/環境建構之補助計畫")
                    {
                        decimal count = 0;
                        count = decimal.Parse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign);
                        objRequirement.DetailProject.Add(new ResearchProject { FUND_CATEGORY = "E", PROJECT_CATEGORY = "B", NT = Math.Round(count, 0, MidpointRounding.AwayFromZero) });
                    }
                    if (HeaderValue.Trim() == "企業部門資助委訓計畫")
                    {
                        decimal count = 0;
                        count = decimal.Parse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign);
                        objRequirement.DetailProject.Add(new ResearchProject { FUND_CATEGORY = "E", PROJECT_CATEGORY = "D", NT = Math.Round(count, 0, MidpointRounding.AwayFromZero) });
                    }

                    //其他單位資助產學合作計畫
                    //其他單位資助產學合作基礎/環境建構之補助計畫
                    //其他單位資助委訓計畫
                    if (HeaderValue.Trim() == "其他單位資助產學合作計畫")
                    {
                        decimal count = 0;
                        count = decimal.Parse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign);
                        objRequirement.DetailProject.Add(new ResearchProject { FUND_CATEGORY = "O", PROJECT_CATEGORY = "A", NT = Math.Round(count, 0, MidpointRounding.AwayFromZero) });
                    }
                    if (HeaderValue.Trim() == "其他單位資助產學合作基礎/環境建構之補助計畫")
                    {
                        decimal count = 0;
                        count = decimal.Parse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign);
                        objRequirement.DetailProject.Add(new ResearchProject { FUND_CATEGORY = "O", PROJECT_CATEGORY = "B", NT = Math.Round(count, 0, MidpointRounding.AwayFromZero) });
                    }
                    if (HeaderValue.Trim() == "其他單位資助委訓計畫")
                    {
                        decimal count = 0;
                        count = decimal.Parse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign);
                        objRequirement.DetailProject.Add(new ResearchProject { FUND_CATEGORY = "O", PROJECT_CATEGORY = "D", NT = Math.Round(count, 0, MidpointRounding.AwayFromZero) });
                    }
                }
                #endregion Cell填值

                requirementList.Add(objRequirement);
            }
            Execute(requirementList);
            return true;
        }

        public string CreateSql(SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT obj, ResearchProject detial, string key)
        {
            string ExecuteSql = string.Format(@"INSERT INTO SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT
            (
            RESEARCH_PROJECT_KEY
            ,RESEARCH_PROJECT_SERIAL_KEY
            ,DATA_SOURCE
            ,YEAR
            ,UNIVERSITY_KEY
            ,FUND_CATEGORY
            ,PROJECT_CATEGORY
            ,NT
            ,HAVE_DATA
            ,ACTIVE
            ,TRX_DATE
            ,TRX_USER_KEY
            ,TRX_USER_SERIAL_KEY)
            VALUES
            ('{0}','{1}','{2}','{3}'
            ,'{4}','{5}','{6}','{7}','{8}'
            ,'{9}','{10}','{11}','{12}')",
key
, 1
, obj.DATA_SOURCE
, obj.YEAR
, obj.UNIVERSITY_KEY
, detial.FUND_CATEGORY
, detial.PROJECT_CATEGORY
, detial.NT
, 'Y'
, 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "Robot", 1);
            return ExecuteSql;
        }

        public void Execute(IEnumerable<SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT> dataList)
        {
            dataList.ToList().ForEach(x => x.DATA_SOURCE = DataSource);
            List<string> lstsql = new List<string>();
            //SysSeq api = new SysSeq();
            int dataRowCount = dataList.FirstOrDefault().DetailProject.Count();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count() * dataRowCount);
            int i = 0;
            foreach (var data in dataList)
            {
                foreach (var project in data.DetailProject)
                {
                    lstsql.Add(CreateSql(data, project, key[i].Replace('[', ' ').Replace(']', ' ').Trim()));
                    i++;
                }

            }
            string Error = string.Empty;
            Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
        }
    }
}
