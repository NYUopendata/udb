using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using NPOI.XSSF.UserModel;
using System.IO;
using NPOI.SS.UserModel;
using ImportExcel.Tool;
using ImportExcel.OpenDataInputModel.Student.SirdContinuingEducationAndExchangeStudents;
using ImportExcel.OpenDataInputModel;
using ConsoleApp1;

namespace ImportExcel
{
    public partial class FrmStringLevenshteinDistance : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        XSSFWorkbook workbook;
        ISheet ISheet;

        public FrmStringLevenshteinDistance()
        {
            InitializeComponent();
        }

        public FrmStringLevenshteinDistance(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }


        private void FrmStringLevenshteinDistance_Load(object sender, EventArgs e)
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

        private List<CooperationOrganize> UniversityList()
        {
            string sql = $@"select distinct COOPERATION_NAME,COOPERATION_E_NAME
from SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS exc
left join SYS_B_UNIVERSITY u on exc.UNIVERSITY_KEY=u.UNIVERSITY_KEY
left join SYS_RPT_MST rm on exc.RPT_MST_KEY=rm.RPT_MST_KEY
where rm.YEAR=105
order by COOPERATION_E_NAME";
            DataTable dt = Agent_Conn.ActiveucClient.GetDataReader(sql, "");
            var result = new List<CooperationOrganize>();
            foreach(DataRow dr in dt.Rows)
            {
                result.Add(CooperationOrganize.FromString(
                  dr["COOPERATION_NAME"].ToString().Trim().Replace(" ", ""),
                    dr["COOPERATION_E_NAME"].ToString().Trim().Replace(" ", "")
                  ));
            }
            return result;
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

        public bool StudentImport(ISheet ISheet, ref DataTable dt)
        {
            var universities = UniversityList().Distinct();
            ValidateUniversity(universities);
            return true;
        }

        private void ValidateUniversity(IEnumerable<CooperationOrganize> universities)
        {
            var compareList = universities.Select(x => $"{x.ChineseName}-{x.EnglishName}").ToList();
            var issueList = new List<CompareString>();
            var ChineseIssueList = new List<NameIssue>();
            var EnglishIssueList = new List<NameIssue>();
            LevenshteinDistanceService distance = new LevenshteinDistanceService();
            List<string> exclusionSet;
            int row = 1;
            foreach (var name in universities)
            {
                Console.WriteLine($"{row}: {name} begin");
                if (!ValidateTool.ValidateDegreeChinese(name.ChineseName))
                {
                    Console.WriteLine($"{name.ChineseName} validate error");
                    ChineseIssueList.Add(new NameIssue(name.ChineseName, "含有不知名字元"));
                }
                    
                if (!ValidateTool.ValidateDegreeEnglish(name.EnglishName))
                {
                    Console.WriteLine($"{name.EnglishName} validate error");
                    EnglishIssueList.Add(new NameIssue(name.EnglishName, "含有不知名字元"));
                }
                if (issueList.Select(x => x.Compare).Contains(name))
                    continue;
                if (issueList.Count() > 0)
                    exclusionSet = compareList.Except(issueList.Select(x => x.Compare).Union(issueList.Select(x => x.Compare).Except(compareList))).ToList();
                else
                    exclusionSet = compareList;
                if (distance.Compares.Count() > 0)
                    distance.Clear();
                distance.Calculate(name, exclusionSet);
                var total = distance.Compares.Count();
                var orderby = distance.Compares.OrderBy(x => x.Value);
                var firstPosition = total * 0.25;
                var thirdPosition = total * 0.75;
                var q1 = double.Parse(orderby.ElementAt(int.Parse(Math.Floor(firstPosition).ToString())).Value.ToString());
                var q3 = double.Parse(orderby.ElementAt(int.Parse(Math.Floor(thirdPosition).ToString())).Value.ToString());
                var iqr = q3 - q1;
                var minLimit = q1 - (iqr * 1.5);
                var maxLimit = q3 + (iqr * 1.5);
                var outlier = distance.Compares.Where(x => double.Parse(x.Value.ToString()) > maxLimit).Where(x=>double.Parse(x.Value.ToString()) >0.9);
                if (outlier.Count() > 0)
                    issueList.AddRange(outlier.Distinct());
                row++;
            }
            string[] chineseHeaders = { "對方學校中文名稱", "原因" };
            CreateExcelFile(ChineseIssueList, "中文亂碼", "105學年度", chineseHeaders);

            string[] englishHeaders = { "對方學校英文名稱", "原因" };
            CreateExcelFile(EnglishIssueList, "英文亂碼", "105學年度", englishHeaders);

            string[] distanceHeaders = { "目標字串", "比對字串", "相似度" };
            CreateExcelFile(issueList, "相似度比對", "105學年度", distanceHeaders);
        }

        public void CreateExcelFile(IEnumerable<ValueObject> source,string fileName,string sheetName,string[] headers)
        {
            //建立Excel 2003檔案

            ////建立Excel 2007檔案
            IWorkbook wb = new XSSFWorkbook();
            ISheet ws = wb.CreateSheet(sheetName);
            ws.CreateRow(0);
            int headerColumnIndex = 0;
            foreach (var header in headers)
            {
                ws.GetRow(0).CreateCell(headerColumnIndex).SetCellValue(header);
                headerColumnIndex++;
            }
            int dataRowIndex = 1;
            foreach (var data in source)
            {
                ws.CreateRow(dataRowIndex);
                int dataColumnIndex = 0;
                foreach (var value in data.GetAtomicValues())
                {
                    ws.GetRow(dataRowIndex).CreateCell(dataColumnIndex).SetCellValue(value.ToString());
                    dataColumnIndex++;
                }
                dataRowIndex++;
            }
            FileStream file = new FileStream($@"e:\{sheetName}-{fileName}.xlsx", FileMode.Create);//產生檔案
            wb.Write(file);
            file.Close();
        }
    

        public void SqlExecute(DataTable data)
        {
            List<string> lstsql = new List<string>();
            foreach (DataRow dr in data.Rows)
            {
                string key = Agent_Conn.ActiveucClient.GetHexKey(Agent_Conn.ActiveucClient.GetSysKey("SEQ_RPT"));
                string Sql = string.Format(@"
INSERT INTO SYS_B_LEVENSHTEIN
(LEVENSHTEIN_KEY,LEVENSHTEIN_SERIAL_KEY
,CUSTOMIEZ_UNIVERSITY_ID,UNIVERSITY_ID,UNIVERSITY_NAME
,CUSTOMIEZ_COL_ID,COLLEGE_NAME
,CUSTOMIEZ_DEP_ID,DEPARTMENT_ID,DEPARTMENT_NAME
,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}')"
                    , key, 1
                    , dr["UNIVERSITY_ID"], dr["UNIVERSITY_ID"], dr["UNIVERSITY_NAME"]
                    , dr["CUSTOMIEZ_COL_ID"], dr["COLLEGE_NAME"]
                    , dr["CUSTOMIEZ_DEP_ID"], dr["DEPARTMENT_ID"], dr["DEPARTMENT_NAME"]
                    , 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "0000001", 1);
                lstsql.Add(Sql);
                string UniversityId = dr["UNIVERSITY_ID"].ToString();
                string DEPARTMENT_NAME = dr["DEPARTMENT_NAME"].ToString();
                DataRow[] stringdr = data.Select(string.Format(@"UNIVERSITY_ID='{0}' AND DEPARTMENT_NAME NOT IN ('{1}')", UniversityId, DEPARTMENT_NAME));
                    foreach (DataRow checkdr in stringdr)
                    {
                        decimal per = LevenshteinDistance.LevenshteinDistancePercent(dr["DEPARTMENT_NAME"].ToString(), checkdr["DEPARTMENT_NAME"].ToString());
                        string detkey = Agent_Conn.ActiveucClient.GetHexKey(Agent_Conn.ActiveucClient.GetSysKey("SEQ_RPT"));
                        string DetSql = string.Format(@"
INSERT INTO SYS_B_LEVENSHTEIN_DET
(LEVENSHTEIN_DET_KEY,LEVENSHTEIN_DET_SERIAL_KEY
,LEVENSHTEIN_KEY
,CUSTOMIEZ_DEP_ID,DEPARTMENT_ID,DEPARTMENT_NAME,DISTANCE_PERCENT
,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}')"
    , detkey, 1
    , key
    , checkdr["CUSTOMIEZ_DEP_ID"], checkdr["DEPARTMENT_ID"], checkdr["DEPARTMENT_NAME"], per
    , 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "0000001", 1);
                        lstsql.Add(DetSql);
                    }
            }
            string Error = string.Empty;
            Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
        }

        public DataTable Data()
        {
            DataTable obj = new DataTable();
            obj.Columns.Add("UNIVERSITY_ID");
            obj.Columns.Add("UNIVERSITY_NAME");
            obj.Columns.Add("CUSTOMIEZ_COL_ID");
            obj.Columns.Add("COLLEGE_NAME");
            obj.Columns.Add("CUSTOMIEZ_DEP_ID");
            obj.Columns.Add("DEPARTMENT_ID");
            obj.Columns.Add("DEPARTMENT_NAME");
            obj.Columns.Add("DISTANCE_PERCENT");
            return obj;
        }

        public class NameIssue : ValueObject
        {
            public string Name { get; private set; }
            public string Error { get; private set; }
            public NameIssue(string name, string error)
            {
                Name = name;
                Error = error;
            }
            public override IEnumerable<object> GetAtomicValues()
            {
                yield return Name;
                yield return Error;
            }
        }
    }
}
