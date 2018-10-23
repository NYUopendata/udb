using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using NPOI.XSSF.UserModel;
using System.Collections;
using NPOI.SS.UserModel;

namespace ImportExcel
{
    public partial class FrmChartResearch6 : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        XSSFWorkbook workbook;
        ISheet Sheet;
        public FrmChartResearch6()
        {
            InitializeComponent();
        }
        public FrmChartResearch6(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        private void FrmChartResearch6_Load(object sender, EventArgs e)
        {

        }

        public bool ProcessSummary()
        {
            string SQL = string.Format(@"SELECT *
FROM
(
SELECT YEAR,SEMESTER,UKIND,'Reg' AS UTYPE,
CASE WHEN UKIND = 'Public' THEN '公立' ELSE '私立' END  + '大學校院' AS D_1_COUNT,
D_8_COUNT,
D_9_COUNT,
SUM(D_10_COUNT) AS D_10_COUNT,
MONEY_SOURCE,
SORTING_CODE
FROM
ResearchType_ForChartResearch2
WHERE UTYPE IS NOT NULL AND UTYPE NOT IN ('Mil','Air') AND UTYPE IN ('Reg','Rel')
GROUP BY
YEAR,SEMESTER,UKIND,D_8_COUNT,D_9_COUNT,MONEY_SOURCE,SORTING_CODE
UNION
SELECT YEAR,SEMESTER,UKIND,'Tech' AS UTYPE,
CASE WHEN UKIND = 'Public' THEN '公立' ELSE '私立' END  + '技專校院' AS D_1_COUNT,
D_8_COUNT,
D_9_COUNT,
SUM(D_10_COUNT) AS D_10_COUNT,
MONEY_SOURCE,
SORTING_CODE
FROM
ResearchType_ForChartResearch2
WHERE UTYPE IS NOT NULL  AND UTYPE ='Tech'
GROUP BY
YEAR,SEMESTER,UKIND,D_8_COUNT,D_9_COUNT,MONEY_SOURCE,SORTING_CODE
) A
ORDER BY YEAR,SEMESTER, UTYPE, UKIND DESC, MONEY_SOURCE,SORTING_CODE");
            DataTable Targetdt = Agent_Conn.ActiveucClient.GetDataReader(SQL, "");
            string InsertSql = string.Format("SELECT * FROM SYS_CHART_RESEARCH6");
            DataTable Insertdt = Agent_Conn.ActiveucClient.GetDataReader(InsertSql, "");
            List<string> InsertColumns = new List<string>();
            List<string> InsertValues = new List<string>();
            int i = 0;
            foreach (DataColumn Col in Insertdt.Columns)
            {
                InsertColumns.Add(Col.Caption);
                InsertValues.Add("'{" + i + "}'");
                i++;
            }

            List<string> lstsql = new List<string>();
            foreach (DataRow dr in Targetdt.Rows)
            {
                try
                {
                    string key = Agent_Conn.ActiveucClient.GetHexKey(Agent_Conn.ActiveucClient.GetSysKey("SEQ_RPT"));
                    string Sql = string.Format(@"INSERT INTO SYS_CHART_RESEARCH6({0})VALUES({1})"
                        , string.Join(",", InsertColumns.ToArray())
                        , string.Join(",", InsertValues.ToArray()));
                    ArrayList Values = new ArrayList();
                    Values.Add(key);
                    Values.AddRange(dr.ItemArray);
                    string ExecSql = string.Format(Sql, Values.ToArray());
                    lstsql.Add(ExecSql);
                }
                catch (Exception ex)
                {
                }
            }
            string Error = string.Empty;
            Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
            return true;
        }

        public bool StudentImport(ISheet ISheet, ref DataTable dt)
        {
            throw new NotImplementedException();
        }

        public void SqlExecute(DataTable data)
        {
            throw new NotImplementedException();
        }

        public DataTable Data()
        {
            throw new NotImplementedException();
        }
    }
}
