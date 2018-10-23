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
            int startRowCnt = 1;
            //if (!GetFirstRowData(ref ISheet))
            //{
            //    return false;
            //}
            string SheetName = ISheet.SheetName;
            for (int i = startRowCnt; i < ISheet.LastRowNum + 1; i++)
            {
                DataRow dr = dt.NewRow();
                IRow crow = ISheet.GetRow(i);
                IRow headerRow = ISheet.GetRow(0);
                if (crow == null)
                    continue;
                Student1 S1 = new Student1();
                string GroupName = string.Empty;
                string GroupId = string.Empty;
                bool Insert = true;
                for (int j = crow.FirstCellNum; j < crow.LastCellNum; j++)
                {
                    if (crow != null && crow.GetCell(j) != null && crow.GetCell(j).ToString().Trim() != string.Empty)
                    {
                        if (headerRow.GetCell(j).ToString() == "學校代碼")
                        {

                            dr["UNIVERSITY_ID"] = crow.GetCell(j).ToString().PadLeft(4, '0');
                        }
                        if (headerRow.GetCell(j).ToString() == "學校名稱")
                        {
                            dr["UNIVERSITY_NAME"] = crow.GetCell(j).ToString();
                            UniName = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學院代碼")
                        {
                            dr["CUSTOMIEZ_COL_ID"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString() == "學院名稱")
                        {
                            dr["COLLEGE_NAME"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString() == "學系代碼")
                        {
                            dr["CUSTOMIEZ_DEP_ID"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString() == "學系統計處代碼")
                        {
                            dr["DEPARTMENT_ID"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString() == "學系名稱")
                        {
                            dr["DEPARTMENT_NAME"] = crow.GetCell(j).ToString();
                        }
                    }
                }
                if (!string.IsNullOrEmpty(dr["UNIVERSITY_ID"].ToString().Trim()))
                {
                        dt.Rows.Add(dr);
                }
            }
            SqlExecute(dt);
            return true;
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

                LevenshteinDistance levenshtein = new LevenshteinDistance();

                string UniversityId = dr["UNIVERSITY_ID"].ToString();
                string DEPARTMENT_NAME = dr["DEPARTMENT_NAME"].ToString();
                DataRow[] stringdr = data.Select(string.Format(@"UNIVERSITY_ID='{0}' AND DEPARTMENT_NAME NOT IN ('{1}')", UniversityId, DEPARTMENT_NAME));
                    foreach (DataRow checkdr in stringdr)
                    {
                        decimal per = levenshtein.LevenshteinDistancePercent(dr["DEPARTMENT_NAME"].ToString(), checkdr["DEPARTMENT_NAME"].ToString());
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
    }

    public class LevenshteinDistance
    {
        /// <summary>
        /// 取最小的一位数
        /// </summary>
        /// <param name="first"></param>
        /// <param name="second"></param>
        /// <param name="third"></param>
        /// <returns></returns>
        private int LowerOfThree(int first, int second, int third)
        {
            int min = Math.Min(first, second);
            return Math.Min(min, third);
        }

        private int Levenshtein_Distance(string str1, string str2)
        {
            int[,] Matrix;
            int n = str1.Length;
            int m = str2.Length;

            int temp = 0;
            char ch1;
            char ch2;
            int i = 0;
            int j = 0;
            if (n == 0)
            {
                return m;
            }
            if (m == 0)
            {

                return n;
            }
            Matrix = new int[n + 1, m + 1];

            for (i = 0; i <= n; i++)
            {
                //初始化第一列
                Matrix[i, 0] = i;
            }

            for (j = 0; j <= m; j++)
            {
                //初始化第一行
                Matrix[0, j] = j;
            }

            for (i = 1; i <= n; i++)
            {
                ch1 = str1[i - 1];
                for (j = 1; j <= m; j++)
                {
                    ch2 = str2[j - 1];
                    if (ch1.Equals(ch2))
                    {
                        temp = 0;
                    }
                    else
                    {
                        temp = 1;
                    }
                    Matrix[i, j] = LowerOfThree(Matrix[i - 1, j] + 1, Matrix[i, j - 1] + 1, Matrix[i - 1, j - 1] + temp);
                }
            }
            for (i = 0; i <= n; i++)
            {
                for (j = 0; j <= m; j++)
                {
                    Console.Write(" {0} ", Matrix[i, j]);
                }
                Console.WriteLine("");
            }

            return Matrix[n, m];
        }

        /// <summary>
        /// 计算字符串相似度
        /// </summary>
        /// <param name="str1"></param>
        /// <param name="str2"></param>
        /// <returns></returns>
        public decimal LevenshteinDistancePercent(string str1, string str2)
        {
            //int maxLenth = str1.Length > str2.Length ? str1.Length : str2.Length;
            int val = Levenshtein_Distance(str1, str2);
            return 1 - (decimal)val / Math.Max(str1.Length, str2.Length);
        }
    }
}
